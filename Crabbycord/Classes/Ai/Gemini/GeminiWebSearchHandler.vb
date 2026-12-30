Imports Crabbycord.Classes.Ai.PenaltyManagement
Imports Crabbycord.Classes.Ai.Gemini.Classes
Imports Google.GenAI
Imports Google.GenAI.Types

Namespace Classes.Ai.Gemini

    ''' <summary>
    ''' Handles Gemini web search interactions using Google Search Grounding with conversation history and spam protection.
    ''' </summary>
    Friend Class GeminiWebSearchHandler

#Region " Constants "

        ''' <summary>
        ''' Represents the delay time in milliseconds used for asynchronous operations.
        ''' </summary>
        Private Const DelayMilliseconds As Integer = 500

        ''' <summary>
        ''' Maximum number of characters allowed per segment when splitting messages.
        ''' </summary>
        Private Const MaxCharactersPerSegment As Integer = 1900

#End Region ' Constants

#Region " Fields "

#Disable Warning IDE1006 ' Naming Styles
        ''' <summary>
        ''' Represents the instance of spam protection for Gemini Web Search.
        ''' </summary>
        Private Shared WithEvents _spamProtection As SpamProtection
#Enable Warning IDE1006 ' Naming Styles

        ''' <summary>
        ''' Represents the interaction data related to a Discord interaction, including the member, channel, and message.
        ''' </summary>
        Private ReadOnly _botInteractionContext As BotInteractionContext

#End Region ' Fields

#Region " Constructors "

        ''' <summary>
        ''' Initializes a new instance of the <see cref="GeminiWebSearchHandler"/> class with the provided Discord interaction data.
        ''' </summary>
        ''' <param name="botInteractionContext">The data related to the Discord interaction.</param>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="botInteractionContext"/> is <c>Nothing</c>.</exception>
        Friend Sub New(botInteractionContext As BotInteractionContext)
            ArgumentNullException.ThrowIfNull(botInteractionContext, NameOf(botInteractionContext))
            _botInteractionContext = botInteractionContext
        End Sub

#End Region ' Constructors

#Region " Private Helper Methods "

        ''' <summary>
        ''' Initializes and returns an authenticated instance of the Google GenAI Client.
        ''' </summary>
        ''' <returns>An instance of <see cref="Google.GenAI.Client"/> configured with the application API key.</returns>
        Private Shared Function InitializeGeminiClient() As Client
            Dim apiKey As String = AppConfig.BotConfiguration.GeminiApiKey
            Return New Client(apiKey:=apiKey)
        End Function

        ''' <summary>
        ''' Gets the unique identifier for the user from the interaction context.
        ''' </summary>
        ''' <returns>The Discord user ID as a string.</returns>
        Private Function GetUserId() As String
            Return _botInteractionContext.Member.Id.ToString()
        End Function

        ''' <summary>
        ''' Converts internal history into Google GenAI Content types.
        ''' </summary>
        ''' <param name="messages">The conversation history stored as GeminiChatMessage objects.</param>
        ''' <returns>A list of GoogleTypes.Content objects formatted for the API.</returns>
        Private Shared Function MapHistoryToGeminiContent(messages As List(Of GeminiChatMessage)) As List(Of Content)
            Dim contents As New List(Of Content)()

            For Each msg In messages
                Dim part As New Part With {.Text = msg.Content}
                Dim content As New Content With {
                    .Role = msg.Role,
                    .Parts = New List(Of Part) From {part}
                }
                contents.Add(content)
            Next

            Return contents
        End Function

        ''' <summary>
        ''' Splits a message into segments of up to <see cref="MaxCharactersPerSegment"/> characters.
        ''' </summary>
        ''' <param name="message">The text string to split.</param>
        ''' <returns>A list of string segments bounded by the character limit.</returns>
        Private Shared Function SplitMessageIntoSegments(message As String) As List(Of String)
            Dim segments As New List(Of String)()
            Dim regexPattern As String = $".{{1,{MaxCharactersPerSegment}}}(\s+|$)|.{{{MaxCharactersPerSegment}}}"

            Dim matches As MatchCollection = Regex.Matches(message, regexPattern, RegexOptions.Singleline)

            For Each match As Match In matches
                segments.Add(match.Value.Trim())
            Next

            Return segments
        End Function

        ''' <summary>
        ''' Sends a collection of text segments directly to a specified Discord channel with a delay between them.
        ''' </summary>
        ''' <param name="channel">The target Discord channel.</param>
        ''' <param name="segments">The text segments to transmit.</param>
        Private Shared Async Function SendSegmentsToChannelAsync(channel As DiscordChannel, segments As IEnumerable(Of String)) As Task
            For Each segment In From s In segments Where Not String.IsNullOrWhiteSpace(s)
                Await channel.SendMessageAsync(segment).ConfigureAwait(False)
                Await DelayAsync(DelayMilliseconds).ConfigureAwait(False)
            Next
        End Function

        ''' <summary>
        ''' Attempts to deliver the response segments to the member's DMs.
        ''' </summary>
        ''' <param name="member">The target Discord member.</param>
        ''' <param name="segments">The text segments to transmit.</param>
        ''' <returns><c>True</c> if successfully delivered via DM; otherwise <c>False</c>.</returns>
        Private Shared Async Function TryDeliverToDMsAsync(member As DiscordMember, segments As IEnumerable(Of String)) As Task(Of Boolean)
            Try
                Dim dmChannel = Await member.CreateDmChannelAsync().ConfigureAwait(False)

                For Each segment In From s In segments Where Not String.IsNullOrWhiteSpace(s)
                    Await dmChannel.SendMessageAsync(segment).ConfigureAwait(False)
                    Await DelayAsync(DelayMilliseconds).ConfigureAwait(False)
                Next

                Return True
            Catch ex As UnauthorizedException
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Prompts the user via buttons to choose between DM or channel delivery for long responses.
        ''' </summary>
        ''' <param name="channel">The Discord channel to post the prompt in.</param>
        ''' <param name="member">The member initiating the interaction.</param>
        ''' <param name="segmentCount">The number of text segments in the pending response.</param>
        ''' <returns><c>True</c> if the user selected DM delivery or timed out; otherwise <c>False</c>.</returns>
        Private Shared Async Function PromptForLongResponseRoutingAsync(channel As DiscordChannel, member As DiscordMember, segmentCount As Integer) As Task(Of Boolean)
            Dim interactivity = BotInstance.MClient.GetInteractivity()

            Dim dmButton As New DiscordButtonComponent(ButtonStyle.Success, "btn_send_dm", "Yes, Send to DMs")
            Dim channelButton As New DiscordButtonComponent(ButtonStyle.Danger, "btn_send_channel", "No, Post Here anyway")

            Dim promptText As String = $"{member.Mention}, that search response is quite long ({segmentCount} parts). Would you prefer me to send it to your DMs to keep the channel clean?"
            Dim builder As New DiscordMessageBuilder() With {.Content = promptText}
            builder.AddComponents(dmButton, channelButton)

            Dim promptMessage = Await channel.SendMessageAsync(builder).ConfigureAwait(False)
            Dim result = Await interactivity.WaitForButtonAsync(promptMessage, member, TimeSpan.FromSeconds(30)).ConfigureAwait(False)
            Dim routeToDm As Boolean = result.TimedOut OrElse (Not result.TimedOut AndAlso result.Result.Id = "btn_send_dm")

            If Not result.TimedOut Then
                Await result.Result.Interaction.CreateResponseAsync(InteractionResponseType.DeferredMessageUpdate).ConfigureAwait(False)
            End If

            Try
                Await promptMessage.DeleteAsync().ConfigureAwait(False)
            Catch ex As Exception
                ' Silently absorb if already missing
            End Try

            Return routeToDm
        End Function

#End Region ' Private Helper Methods

#Region " Core Request Methods "

        ''' <summary>
        ''' Asynchronously retrieves a web search grounded chat response from Gemini using managed conversation history.
        ''' </summary>
        ''' <param name="userPrompt">The input text provided by the user.</param>
        ''' <returns>The generated response text from the Gemini model incorporating web grounding.</returns>
        Private Async Function GetGeminiWebSearchResponseAsync(userPrompt As String) As Task(Of String)
            Dim userId = GetUserId()
            Dim userConversation = GeminiConversationHistoryManager.GetOrCreateConversationHistory(userId)

            userConversation.AddMessage(GeminiChatMessage.FromUser(userPrompt))

            Dim client As Client = InitializeGeminiClient()
            Dim config As New GenerateContentConfig With {
                .Tools = New List(Of Tool) From {
                                    New Tool With {
                                        .GoogleSearch = New GoogleSearch()
                        }
                    }
            }

            Dim selectedModel As String = AiModels(AiModelType.Gemini)
            Dim historyPayload = MapHistoryToGeminiContent(userConversation.Messages)

            LoggingUtils.LogWithTimestamp($"[GEMINI WEB SEARCH REQUEST] Sending request for User={_botInteractionContext.Member.Username} | Model={selectedModel}")

            Dim rawResponse = Await client.Models.GenerateContentAsync(
                model:=selectedModel,
                contents:=historyPayload,
                config:=config
            ).ConfigureAwait(False)

            Dim responseText As String = rawResponse.Text

            userConversation.AddMessage(GeminiChatMessage.FromModel(responseText))

            LoggingUtils.LogWithTimestamp($"[GEMINI WEB SEARCH RESPONSE RECEIVED] User={_botInteractionContext.Member.Username} | ResponseLength={responseText.Length}")

            Return responseText
        End Function

#End Region ' Core Request Methods

#Region " Public Delivery Methods "

        ''' <summary>
        ''' Displays the Gemini web search interaction response for standard bot interactions.
        ''' </summary>
        Friend Async Function DisplayInteractionResponse() As Task
            If Not IsGeminiEnabled Then
                Await _botInteractionContext.Channel.SendMessageAsync("Gemini is currently disabled. Please try again later.").ConfigureAwait(False)
                Return
            End If

            Dim channel = _botInteractionContext.Channel
            Dim member = _botInteractionContext.Member

            Dim warning = Await PenaltyHandler.TryBeginAsync(member,
                AddressOf GeminiLockManager.TryAcquireLock,
                Function() SpamControlUtils.GetCooldownMessage(_spamProtection) IsNot Nothing).ConfigureAwait(False)

            If warning IsNot Nothing Then
                Await channel.SendMessageAsync(warning).ConfigureAwait(False)
                Return
            End If

            Try
                Dim rawText As String = Await GetGeminiWebSearchResponseAsync(_botInteractionContext.GetAiPrompt()).ConfigureAwait(False)
                Dim responseSegments = SplitMessageIntoSegments(rawText)

                If responseSegments Is Nothing OrElse responseSegments.Count = 0 Then
                    Await channel.SendMessageAsync("Gemini Web Search did not return a response.").ConfigureAwait(False)
                    Return
                End If

                Dim isTooLong As Boolean = responseSegments.Count > 1

                If isTooLong Then
                    Dim sendToDm As Boolean = Await PromptForLongResponseRoutingAsync(channel, member, responseSegments.Count).ConfigureAwait(False)

                    If sendToDm Then
                        Dim dmSuccessful As Boolean = Await TryDeliverToDMsAsync(member, responseSegments).ConfigureAwait(False)

                        If Not dmSuccessful Then
                            Await channel.SendMessageAsync($"{member.Mention} ⚠️ I tried to DM your response, but your privacy settings blocked me. Posting it here instead:").ConfigureAwait(False)
                            Await DelayAsync(DelayMilliseconds).ConfigureAwait(False)
                            Await SendSegmentsToChannelAsync(channel, responseSegments).ConfigureAwait(False)
                        End If
                    Else
                        Await SendSegmentsToChannelAsync(channel, responseSegments).ConfigureAwait(False)
                    End If
                Else
                    Await SendSegmentsToChannelAsync(channel, responseSegments).ConfigureAwait(False)
                End If

            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage(
                    "GeminiWebSearchHandler",
                    NameOf(DisplayInteractionResponse),
                    channel,
                    _botInteractionContext.Message,
                    ex)
            Finally
                If _spamProtection IsNot Nothing Then
                    _spamProtection.Dispose()
                    _spamProtection = Nothing
                End If

                GeminiLockManager.ReleaseLock()
            End Try
        End Function

#End Region ' Public Delivery Methods

    End Class

End Namespace
Imports Betalgo.Ranul.OpenAI
Imports System.Threading.Tasks
Imports System.Collections.Concurrent
Imports Betalgo.Ranul.OpenAI.Managers
Imports Crabbycord.Classes.Ai.Classes
Imports Crabbycord.Classes.Ai.ChatGpt.Classes
Imports Betalgo.Ranul.OpenAI.Contracts.Requests.Image
Imports Betalgo.Ranul.OpenAI.ObjectModels.RequestModels
Imports Betalgo.Ranul.OpenAI.ObjectModels.ResponseModels

Namespace Classes.Ai.ChatGpt

    ''' <summary>
    ''' Represents a class for interacting with the ChatGPT model.
    ''' </summary>
    ''' <remarks>
    ''' When writing slash commands using `slashcommands.InteractionContext`, it's important to note that importing it
    ''' directly may cause conflicts with other events.
    ''' </remarks>
    Friend Class ChatGptInteractionHandler

#Region " Constants "

        ''' <summary>
        ''' Provides a snarky remark when a message triggers moderation.
        ''' </summary>
        Private Const SnarkyModerationResponse As String = "Absolutely not. I'm not getting our API key banned just because you don't know how to behave. Go feed that trash to ChatGPT on your own account."
        
        ''' <summary>
        ''' Represents the ChatGPT unified image model used for generating images.
        ''' </summary>
        ''' <remarks>
        ''' The default image model is used for generating images unless specified otherwise.HandleSpamViolationAsync
        ''' </remarks>
        Private Const DalleModelName As String = "gpt-image-2"

        ''' <summary>
        ''' Represents the default quality setting for image generation.
        ''' </summary>
        ''' <remarks>
        ''' The auto quality setting is used for generating images unless specified otherwise.
        ''' </remarks>
        Private Const DefaultQuality As String = "auto"

        ''' <summary>
        ''' Represents the default user identifier for image generation.
        ''' </summary>
        ''' <remarks>
        ''' The user identifier "user" is used for generating images unless specified otherwise.
        ''' </remarks>
        Private Const DefaultUser As String = "user"

        ''' <summary>
        ''' Prefix for indicating the use of maximum tokens.
        ''' </summary>
        ''' <remarks>
        ''' This constant defines the prefix used in a message to indicate that the maximum token
        ''' limit should be applied, if the user has the necessary permissions.
        ''' </remarks>
        Private Const MaxTokenPrefix As String = "-t"

        ''' <summary>
        ''' Maximum token limit for a single ChatGPT interaction.
        ''' </summary>
        Private Const MaxTokenLimit As Integer = 4096

        ''' <summary>
        ''' Default token limit for ChatGPT interactions when specific role limits are not defined.
        ''' </summary>
        ''' <remarks>
        ''' This constant defines the default number of tokens allowed for ChatGPT interactions
        ''' when no specific role-based limits are configured.
        ''' </remarks>
        Private Const DefaultTokenLimit As Integer = 300

        ''' <summary>
        ''' Represents the delay time in milliseconds used for asynchronous operations.
        ''' </summary>
        Private Const DelayMilliseconds As Integer = 500

        ''' <summary>
        ''' Maximum number of characters allowed per segment when splitting messages.
        ''' </summary>
        ''' <remarks>
        ''' This constant defines the maximum number of characters that can be included in each segment 
        ''' when splitting messages. Segments are used to ensure that messages comply with platform limits,
        ''' such as Discord's 1900-character message length restriction. Adjusting this value affects how 
        ''' messages are segmented to maintain readability and prevent truncation.
        ''' </remarks>
        Private Const MaxCharactersPerSegment As Integer = 1900

        ''' <summary>
        ''' Tracks user spam strikes and timestamps.
        ''' Key: UserId (String), Value: Tuple of (Count As Integer, FirstStrikeTime As DateTime).
        ''' </summary>
        Private Shared ReadOnly UserSpamStrikes As New ConcurrentDictionary(Of String, (Count As Integer, FirstStrikeTime As DateTime))()
#End Region ' Constants

#Region " Fields "

#Disable Warning IDE1006 ' Naming Styles
        ''' <summary>
        ''' Represents the instance of spam protection for ChatGPT.
        ''' </summary>
        ''' <remarks>
        ''' This field holds the instance of the spam protection mechanism used to prevent excessive message sending from ChatGPT.
        ''' The spam protection mechanism ensures that ChatGPT does not send too many messages too quickly, helping to maintain a controlled message flow.
        ''' </remarks>
        Private Shared WithEvents _spamProtection As SpamProtection
#Enable Warning IDE1006 ' Naming Styles

        ''' <summary>
        ''' Represents the interaction data related to a Discord interaction, including the member, channel, and message.
        ''' </summary>
        ''' <remarks>
        ''' This field holds the interaction data for a specific Discord interaction. It encapsulates information such as the Discord member involved,
        ''' the channel where the interaction occurred, and the associated message.
        ''' </remarks>
        Private ReadOnly _botInteractionContext As BotInteractionContext

        ''' <summary>
        ''' The interaction context of the command. Passed to the constructor during initialization.
        ''' </summary>
        Private ReadOnly _interactionContext As InteractionContext

        ''' <summary>
        ''' Dictionary that maps role check functions to token limits for interacting with ChatGPT.
        ''' </summary>
        ''' <remarks>
        ''' This dictionary is used to determine the token limit based on the roles of the Discord member
        ''' interacting with the ChatGPT model. Each entry consists of a role check function and the associated
        ''' token limit. The role check functions evaluate whether the Discord member has specific roles or permissions.
        ''' If a match is found, the corresponding token limit is used. If no match is found, a default token limit
        ''' of 300 is applied.
        ''' </remarks>
        Private ReadOnly _roleTokenLimits As New Dictionary(Of Func(Of DiscordMember, Boolean), Integer) From {
                {Function(member) member.IsBotCreatorOrGuildOwner(), 450},
                {Function(member) member.IsLimitedPowerMember(), 350}
            }

#End Region ' Fields

#Region " Constructor "

        ''' <summary>
        ''' Initializes a new instance of the <see cref="ChatGptInteractionHandler"/> class with the provided Discord interaction data.
        ''' </summary>
        ''' <param name="botInteractionContext">The data related to the Discord interaction.</param>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="botInteractionContext"/> is <c>Nothing</c>.</exception>
        Friend Sub New(botInteractionContext As BotInteractionContext)
            ArgumentNullException.ThrowIfNull(botInteractionContext, NameOf(botInteractionContext))
            _botInteractionContext = botInteractionContext
        End Sub

        ''' <summary>
        ''' Initializes a new instance of the <see cref="ChatGptInteractionHandler"/> class with the provided interaction context.
        ''' </summary>
        ''' <param name="interactionContext">The context in which the slash command is executed.</param>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="interactionContext"/> is <c>Nothing</c>.</exception>
        Friend Sub New(interactionContext As InteractionContext)
            ArgumentNullException.ThrowIfNull(interactionContext, NameOf(interactionContext))
            _botInteractionContext = CreateBotInteractionContext(interactionContext)
            _interactionContext = interactionContext
        End Sub

#End Region ' Constructor

        ''' <summary>
        ''' Creates a new instance of BotInteractionContext with properties set from the provided interaction context.
        ''' </summary>
        ''' <param name="interactionContext">The interaction context from which to set the properties.</param>
        ''' <returns>A new instance of BotInteractionContext.</returns>
        Private Shared Function CreateBotInteractionContext(interactionContext As InteractionContext) As BotInteractionContext
            Return New BotInteractionContext() With {
                    .Channel = interactionContext.Channel,
                    .Member = interactionContext.Member,
                    .Message = String.Empty
                }
        End Function

        ''' <summary>
        ''' Displays a response to a user interaction within a Discord context for generating images with DALL-E.
        ''' </summary>
        ''' <param name="prompt">The prompt or input provided by the user for generating the image.</param>
        ''' <remarks>
        ''' This method is responsible for generating and displaying an image response to a user interaction within a Discord context.
        ''' It takes the prompt or input provided by the user and uses it to generate an image response using the DALL-E model.
        ''' The method constructs an interaction response containing the generated image and sends it back to the user.
        ''' The response is marked as ephemeral, meaning it is visible only to the user who triggered the interaction.
        ''' </remarks>
        Friend Async Function DisplaySlashImageInteractionResponse(prompt As String) As Task
            Try
                If _interactionContext Is Nothing Then
                    Exit Function
                End If

                Await _interactionContext.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource).ConfigureAwait(False)

                Dim imageResponse As String = Await RequestChatGptImageResponse(prompt).ConfigureAwait(False)

                If imageResponse.StartsWith("Error:") Then
                    Await _interactionContext.EditResponseAsync(New DiscordWebhookBuilder().WithContent(imageResponse)).ConfigureAwait(False)
                    Exit Function
                End If

                Dim imageBytes As Byte() = Convert.FromBase64String(imageResponse)
                
                Using ms As New MemoryStream(imageBytes)
                    Dim builder As New DiscordWebhookBuilder()
                    builder.WithContent($"Here is your generation for: **{prompt}**")
                    builder.AddFile("generated_image.png", ms)
                    
                    Await _interactionContext.EditResponseAsync(builder).ConfigureAwait(False)
                End Using

            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage(
                    "ChatGptInteractionHandler",
                    NameOf(DisplaySlashImageInteractionResponse),
                    Nothing,
                    $"User: {_interactionContext?.User?.Username}, Prompt: {prompt}",
                    ex)
            End Try
        End Function

        ''' <summary>
        ''' Displays a response to a user interaction within a Discord context.
        ''' </summary>
        ''' <param name="question">The question or input provided by the user for which a response is generated.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        ''' <remarks>
        ''' This method is responsible for displaying a response to a user interaction within a Discord context.
        ''' It takes the interaction context, which includes information about the user and the channel where the interaction occurred,
        ''' as well as the question or input provided by the user.
        ''' The method uses the <see cref="RequestChatGptResponse"/> function to generate a response based on the user's question.
        ''' It then constructs an interaction response containing the generated response and sends it back to the user.
        ''' The response is marked as ephemeral, meaning it is visible only to the user who triggered the interaction.
        ''' </remarks>
        Friend Async Function DisplaySlashInteractionResponse(question As String) As Task
            If _interactionContext Is Nothing Then
                Exit Function
            End If

            Dim responseSegments As List(Of String) = Await RequestChatGptResponse(question).ConfigureAwait(False)

            If responseSegments Is Nothing OrElse responseSegments.Count = 0 Then
                Try
                    Await _interactionContext.CreateResponseAsync(InteractionResponseType.ChannelMessageWithSource, New DiscordInteractionResponseBuilder().WithContent("ChatGPT is currently disabled. Please try again later.").AsEphemeral(True)).ConfigureAwait(False)
                Catch ex As Exception
                    ErrorUtils.HandleExceptionMessage(
                        "ChatGptInteractionHandler",
                        NameOf(DisplaySlashInteractionResponse),
                        Nothing,
                        $"User: {_interactionContext?.User?.Username}, Question: {question}",
                        ex)
                End Try

                Exit Function
            End If

            Try
                Await _interactionContext.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource, New DiscordInteractionResponseBuilder().AsEphemeral(True)).ConfigureAwait(False)
                Await _interactionContext.EditResponseAsync(New DiscordWebhookBuilder().WithContent(responseSegments(0))).ConfigureAwait(False)

                For i = 1 To responseSegments.Count - 1
                    Await _interactionContext.FollowUpAsync(New DiscordFollowupMessageBuilder().WithContent(responseSegments(i)).AsEphemeral(True)).ConfigureAwait(False)
                    Await DelayAsync(DelayMilliseconds).ConfigureAwait(False)
                Next
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage(
                    "ChatGptInteractionHandler",
                    NameOf(DisplaySlashInteractionResponse),
                    Nothing,
                    $"User: {_interactionContext?.User?.Username}, Question: {question}",
                    ex)
            End Try

            ReportQuestionAsked(question)
        End Function

        ''' <summary>
        ''' Repeats a message in a Discord channel using responses generated by the ChatGPT model.
        ''' </summary>
        ''' <remarks>
        ''' This method repeats a given message in the specified Discord channel. Before repeating,
        ''' it checks if the author of the triggering Discord message has the necessary permissions.
        ''' If the author lacks permissions, the method exits without performing any action.
        ''' The method uses the ChatGPT model to generate responses based on the provided message,
        ''' and then sends the generated response segments to the Discord channel.
        ''' </remarks>
        Friend Async Function DisplayInteractionResponse() As Task
            Dim channel = _botInteractionContext.Channel
            Dim question = _botInteractionContext.Message
            Dim tokenLimit = GetChatGptTokens(_botInteractionContext.Member)
            Dim responseSegments As List(Of String) = Await RequestChatGptResponse(question, tokenLimit).ConfigureAwait(False)

            If responseSegments Is Nothing OrElse responseSegments.Count = 0 Then
                Await channel.SendMessageAsync("ChatGPT is currently disabled. Please try again later.").ConfigureAwait(false)
                Return
            End If

            Dim isTooLong As Boolean = responseSegments.Count > 1

            Try
                If isTooLong Then
                    Dim sendToDm As Boolean = Await PromptForLongResponseRoutingAsync(channel, _botInteractionContext.Member, responseSegments.Count).ConfigureAwait(False)

                    If sendToDm Then
                        Dim dmSuccessful As Boolean = Await TryDeliverToDMsAsync(_botInteractionContext.Member, responseSegments).ConfigureAwait(False)

                        If Not dmSuccessful Then
                            Await channel.SendMessageAsync($"{_botInteractionContext.Member.Mention} ⚠️ I tried to DM your response, but your privacy settings blocked me. Posting it here instead:").ConfigureAwait(False)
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
                    "ChatGptInteractionHandler",
                    NameOf(DisplayInteractionResponse),
                    _botInteractionContext.Channel,
                    question,
                    ex)
            End Try
        End Function

        ''' <summary>
        ''' Attempts to deliver the response segments to the member's DMs.
        ''' Returns True if successful; False if blocked by privacy settings.
        ''' </summary>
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
        ''' Returns True if the response should be routed to DMs; False if it should be posted publicly.
        ''' </summary>
        Private Shared Async Function PromptForLongResponseRoutingAsync(channel As DiscordChannel, member As DiscordMember, segmentCount As Integer) As Task(Of Boolean)
            Dim interactivity = BotInstance.MClient.GetInteractivity()

            Dim dmButton As New DiscordButtonComponent(ButtonStyle.Success, "btn_send_dm", "Yes, Send to DMs")
            Dim channelButton As New DiscordButtonComponent(ButtonStyle.Danger, "btn_send_channel", "No, Post Here anyway")

            Dim promptText As String = $"{member.Mention}, that response is quite long ({segmentCount} parts). Would you prefer me to send it to your DMs to keep the channel clean?"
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
                ' Silently absorb if already missing or deleted
            End Try

            Return routeToDm
        End Function

        ''' <summary>
        ''' Gets the chatGPT tokens for a given Discord member.
        ''' </summary>
        ''' <param name="discordMember">The Discord member to get the chatGPT tokens for.</param>
        ''' <returns>The number of chatGPT tokens for the given Discord member.</returns>
        Private Function GetChatGptTokens(discordMember As DiscordMember) As Integer
            Dim message = _botInteractionContext.Message.Trim()
            Dim hasMaxTokenPermissions = CheckMaxTokenPermissions(discordMember)
            If IsMaxTokenMessage(message) AndAlso hasMaxTokenPermissions Then
                Return MaxTokenLimit
            End If
            Return GetRoleLimitOrDefault(discordMember)
        End Function

        ''' <summary>
        ''' Checks if the given Discord member has maximum token permissions.
        ''' </summary>
        ''' <param name="discordMember">The Discord member to check.</param>
        ''' <returns>True if the Discord member has maximum token permissions, false otherwise.</returns>
        Private Function CheckMaxTokenPermissions(discordMember As DiscordMember) As Boolean
            Return _roleTokenLimits.Any(Function(kvp) kvp.Key(discordMember) AndAlso (discordMember.IsLimitedPowerMember() OrElse discordMember.IsBotCreatorOrGuildOwner()))
        End Function

        ''' <summary>
        ''' Checks if the given message is a maximum token message.
        ''' </summary>
        ''' <param name="message">The message to check.</param>
        ''' <returns>True if the message is a maximum token message, false otherwise.</returns>
        Private Shared Function IsMaxTokenMessage(message As String) As Boolean
            Return message.StartsWith(MaxTokenPrefix, StringComparison.OrdinalIgnoreCase)
        End Function

        ''' <summary>
        ''' Gets the role limit for the given Discord member, or the default token limit if no role limit is set.
        ''' </summary>
        ''' <param name="discordMember">The Discord member to get the role limit for.</param>
        ''' <returns>The role limit for the given Discord member, or the default token limit if no role limit is set.</returns>
        Private Function GetRoleLimitOrDefault(discordMember As DiscordMember) As Integer
            Dim roleLimit = _roleTokenLimits.FirstOrDefault(Function(kvp) kvp.Key(discordMember))
            Return If(roleLimit.Key IsNot Nothing, roleLimit.Value, DefaultTokenLimit)
        End Function

        ''' <summary>
        ''' Sends a message to the OpenAI ChatGPT model and retrieves the response.
        ''' </summary>
        ''' <param name="message">The message to be sent to the ChatGPT model.</param>
        ''' <param name="tokenLimit">Optional. The maximum number of tokens to be used in the response. Defaults to 300 if not provided.</param>
        ''' <returns>
        ''' A task representing the asynchronous operation. The task result contains a list of response segments,
        ''' each as a string, from the ChatGPT model. Each segment is within Discord's character limit.
        ''' </returns>
        ''' <remarks>
        ''' This method sends a message to the OpenAI ChatGPT model for generating responses to user inputs.
        ''' It handles cooldown periods and spam protection before making the API request.
        ''' If successful, it returns the generated response split into segments to comply with Discord's character limit.
        ''' If unsuccessful, it returns an error message. Additionally, it splits responses longer than 2000 characters into
        ''' manageable segments for sending as multiple messages on Discord.
        ''' </remarks>
        Private Async Function RequestChatGptResponse(message As String, Optional tokenLimit As Integer = DefaultTokenLimit) As Task(Of List(Of String))
            If Not IsChatGptEnabled Then
                Return Nothing
            End If

            If Not ChatGptLockManager.TryAcquireLock() Then
                Return Await HandleSpamViolationAsync(_botInteractionContext.Member).ConfigureAwait(False)
            End If

            Dim response As String = SpamControlUtils.GetCooldownMessage(_spamProtection)
            If response IsNot Nothing Then
                ChatGptLockManager.ReleaseLock()
                Return Await HandleSpamViolationAsync(_botInteractionContext.Member).ConfigureAwait(False)
            End If

            Try
                response = Await GetChatResponse(message, tokenLimit).ConfigureAwait(False)
                Return SplitMessageIntoSegments(response)
            Finally
                If _spamProtection IsNot Nothing Then
                    _spamProtection.Dispose()
                    _spamProtection = Nothing
                End If

                ChatGptLockManager.ReleaseLock()
            End Try
        End Function

        ''' <summary>
        ''' Sends a prompt to the OpenAI DALL-E model and retrieves the generated image response.
        ''' </summary>
        ''' <param name="prompt">The prompt provided for generating the image with the DALL-E model.</param>
        ''' <returns>
        ''' A task representing the asynchronous operation. The task result contains the response
        ''' from the DALL-E model, which is the URL of the generated image.
        ''' </returns>
        ''' <remarks>
        ''' This method sends a prompt to the OpenAI DALL-E model for generating images based on the provided prompt.
        ''' It handles cooldown periods and spam protection before making the API request.
        ''' If successful, it returns the URL of the generated image. If unsuccessful, it returns an error message.
        ''' </remarks>
        Private Shared Async Function RequestChatGptImageResponse(prompt As String) As Task(Of String)
            Dim response = SpamControlUtils.GetCooldownMessage(_spamProtection)
            If response Is Nothing Then
                StartSpamProtection()
                response = Await GetImageResponse(prompt).ConfigureAwait(False)
            End If
            Return response
        End Function

        ''' <summary>
        ''' Asynchronously retrieves a chat response based on the provided question and token limit.
        ''' </summary>
        ''' <param name="question">The user's question or input to the chat system.</param>
        ''' <param name="tokenLimit">The maximum token limit for the chat response.</param>
        ''' <returns>
        ''' A task that represents the asynchronous operation. The task result contains the chat response as a string.
        ''' </returns>
        ''' <remarks>
        ''' This function handles user input, checks for moderation, and interacts with the ChatGPT service to generate a response.
        ''' If the input is flagged for moderation, a predefined response is returned instead.
        ''' </remarks>
        Private Async Function GetChatResponse(question As String, tokenLimit As Integer) As Task(Of String)
            Dim debugChannel = BotInstance.GetDebugTextChannel()

            LoggingUtils.LogWithTimestamp($"[GET CHAT RESPONSE] START User={_botInteractionContext.Member.Username} | TokenLimit={tokenLimit}")

            Dim userId = GetUserId()
            Dim userConversation = ConversationHistoryManager.GetOrCreateConversationHistory(userId)

            Dim chatGptService = InitializeChatGptService()
            Dim isFlagged As Boolean? = Await CheckModerationStatusAsync(chatGptService, question, debugChannel).ConfigureAwait(False)

            If isFlagged Is Nothing Then
                Return Nothing
            End If

            If isFlagged.Value Then
                Return SnarkyModerationResponse
            End If

            userConversation.AddMessage(ChatMessage.FromUser(question))
            Dim selectedModel As String = AiModelHelper.GetActiveChatGptModel()
            Dim completionResult = Await ExecuteChatCompletionAsync(chatGptService, userConversation, tokenLimit, selectedModel, question, debugChannel).ConfigureAwait(False)

            If completionResult Is Nothing Then
                Return HandleChatResponseError(CType(Nothing, Exception), question)
            End If

            Dim responseText = ProcessChatResponse(completionResult)

            userConversation.AddMessage(ChatMessage.FromAssistant(responseText))

            LoggingUtils.LogWithTimestamp($"[GET CHAT RESPONSE] SUCCESS User={_botInteractionContext.Member.Username} | ResponseLength={responseText.Length}")

            Await SendTelemetryMessageAsync(
                debugChannel,
                "OPENAI TRANSACTION COMPLETED",
                question,
                "Flagged: False",
                selectedModel,
                $"SUCCESS ({responseText.Length} chars)").ConfigureAwait(False)

            Return responseText
        End Function

        ''' <summary>
        ''' Evaluates the user's message against moderation filters, dispatches security telemetry if flagged, and propagates circuit breaker status on failure.
        ''' </summary>
        ''' <param name="chatGptService">The initialized OpenAI service instance.</param>
        ''' <param name="question">The message content to evaluate.</param>
        ''' <param name="debugChannel">The target Discord channel for telemetry logging.</param>
        ''' <returns>
        ''' Returns <c>Nothing</c> if the moderation service fails, <c>True</c> if the message is flagged, or <c>False</c> if clean.
        ''' </returns>
        Private Async Function CheckModerationStatusAsync(chatGptService As OpenAIService, question As String, debugChannel As DiscordChannel) As Task(Of Boolean?)
            Dim result As Boolean? = Await ShouldModerateMessage(_botInteractionContext.Member, chatGptService, question).ConfigureAwait(False)

            If result Is Nothing Then
                Return Nothing
            End If

            If result.Value Then
                LoggingUtils.LogWithTimestamp($"[MODERATION BLOCK] User={_botInteractionContext.Member.Username} | Returning snarky response")
        
                Await SendTelemetryMessageAsync(
                    debugChannel, 
                    "SECURITY / MODERATION BLOCK", 
                    question, 
                    "Flagged: True", 
                    "gpt-none", 
                    "BLOCKED - Snarky Sent").ConfigureAwait(False)

                Return True
            End If

            Return False
        End Function

        ''' <summary>
        ''' Executes the API call to OpenAI, handling timeout and general network exceptions safely.
        ''' </summary>
        ''' <param name="chatGptService">The initialized OpenAI service instance.</param>
        ''' <param name="userConversation">The target user's conversation history object containing the message context.</param>
        ''' <param name="tokenLimit">The maximum token threshold for the request.</param>
        ''' <param name="selectedModel">The currently active ChatGPT model identifier.</param>
        ''' <param name="question">The raw user prompt being evaluated.</param>
        ''' <param name="debugChannel">The target Discord channel for telemetry logging.</param>
        ''' <returns>
        ''' Returns the <see cref="ChatCompletionCreateResponse"/> object if successful; otherwise, returns <c>Nothing</c> if an exception occurred.
        ''' </returns>
        Private Async Function ExecuteChatCompletionAsync(chatGptService As OpenAIService, userConversation As UserConversation, tokenLimit As Integer, selectedModel As String, question As String, debugChannel As DiscordChannel) As Task(Of ChatCompletionCreateResponse)
            Dim caughtException As Exception

            Try
                Dim request = CreateChatRequest(userConversation.Messages, tokenLimit)

                LoggingUtils.LogWithTimestamp($"[OPENAI REQUEST] Sending request for User={_botInteractionContext.Member.Username} | Model={selectedModel}")

                Dim completionResult = Await chatGptService.ChatCompletion.CreateCompletion(request).ConfigureAwait(False)

                LoggingUtils.LogWithTimestamp($"[OPENAI RESPONSE RECEIVED] User={_botInteractionContext.Member.Username}")

                Return completionResult

            Catch ex As TaskCanceledException
                ErrorUtils.HandleExceptionMessage(
                    "ChatGptInteractionHandler",
                    NameOf(GetChatResponse),
                    _botInteractionContext.Channel,
                    $"HTTP timeout while calling OpenAI. Question: {question}",
                    ex)

                caughtException = ex

            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage(
                    "ChatGptInteractionHandler",
                    NameOf(GetChatResponse),
                    _botInteractionContext.Channel,
                    question,
                    ex)

                caughtException = ex
            End Try

            If caughtException IsNot Nothing Then
                QueueLogError($"[OPENAI ERROR] User={_botInteractionContext.Member.Username} | Error={caughtException.GetType().Name}: {caughtException.Message}")

                Await SendTelemetryMessageAsync(
                    debugChannel,
                    "OPENAI REQUEST EXCEPTION",
                    question,
                    "Flagged: False",
                    selectedModel,
                    $"CRASHED: {caughtException.GetType().Name}: {caughtException.Message}").ConfigureAwait(False)

                Return Nothing
            End If

            Return Nothing
        End Function

        ''' <summary>
        ''' Handles spam violations by tracking strike counts per user and applying the BotBlackList role on the third strike.
        ''' Bot creators and guild owners are exempt from strike tracking.
        ''' </summary>
        ''' <param name="discordMember">The Discord member who triggered the spam violation.</param>
        ''' <returns>A list of response strings containing warnings or blacklist notifications.</returns>
        Private Async Function HandleSpamViolationAsync(discordMember As DiscordMember) As Task(Of List(Of String))
            If discordMember.IsBotCreatorOrGuildOwner() Then
                Return New List(Of String) From {"⚠️ I'm currently processing a request or cooldown is active. Please wait a moment!"}
            End If

            Dim userId = discordMember.Id.ToString()
            Dim now = DateTime.UtcNow
            Dim strikeWindow = TimeSpan.FromMinutes(10)

            Dim currentStrikeInfo = UserSpamStrikes.AddOrUpdate(
                userId,
                Function(key) (Count:=1, FirstStrikeTime:=now),
                Function(key, existing)
                    If (now - existing.FirstStrikeTime) > strikeWindow Then
                        Return (Count:=1, FirstStrikeTime:=now)
                    Else
                        Return (Count:=existing.Count + 1, existing.FirstStrikeTime)
                    End If
                End Function
            )

            Dim strikeCount = currentStrikeInfo.Count

            If strikeCount >= 3 Then
                Try
                    Dim blackListRole = discordMember.Guild.Roles.Values.
                        FirstOrDefault(Function(r) r.Name.Equals("BotBlackList", StringComparison.OrdinalIgnoreCase))

                    If blackListRole IsNot Nothing Then
                        Await discordMember.GrantRoleAsync(blackListRole, "Spam threshold reached (3 strikes)").ConfigureAwait(False)

                        Dim memberRef = discordMember
                        Dim roleRef = blackListRole
                        Dim targetUserId = userId

                        ThreadPool.QueueUserWorkItem(
                            Async Sub(state)
                                Await Task.Delay(TimeSpan.FromHours(2)).ConfigureAwait(False)
                                Try
                                    Await memberRef.RevokeRoleAsync(roleRef, "2-hour spam blacklist expired").ConfigureAwait(False)

                                    Dim dummy As (Count As Integer, FirstStrikeTime As DateTime)
                                    UserSpamStrikes.TryRemove(targetUserId, dummy)
                                Catch ex As Exception
                                    QueueLogError($"[SPAM BLACKLIST] Failed to automatically remove BotBlackList role for {targetUserId}: {ex.Message}")
                                End Try
                            End Sub)
                    End If

                    QueueLogError($"[SPAM BLACKLIST] User {discordMember.Username} ({userId}) reached Strike 3 and was assigned BotBlackList role for 2 hours.")

                    Return New List(Of String) From {
                        $"⛔ **Access Denied:** {discordMember.Mention}, you have reached 3 spam strikes. " &
                        $"You have been placed on the **BotBlackList** for 2 hours."
                    }
                Catch ex As Exception
                    ErrorUtils.HandleExceptionMessage("ChatGptInteractionHandler", NameOf(HandleSpamViolationAsync), _botInteractionContext.Channel, "Error assigning blacklist role", ex)
                    Return New List(Of String) From {"❌ You have reached 3 spam strikes and have been placed on the BotBlackList for 2 hours."}
                End Try
            End If

            Return New List(Of String) From {
                "⚠️ I'm currently processing a request or cooldown is active. Please wait a moment!"
            }
        End Function

        ''' <summary>
        ''' Formats and transmits an operational telemetry log report directly to the debug channel.
        ''' </summary>
        ''' <param name="debugChannel">The Discord channel where the telemetry report will be sent.</param>
        ''' <param name="statusTitle">The status title of the telemetry report.</param>
        ''' <param name="question">The question or prompt that triggered the telemetry report.</param>
        ''' <param name="moderationState">The moderation state of the operation.</param>
        ''' <param name="modelName">The name of the model used in the operation.</param>
        ''' <param name="resultMessage">The result message of the operation.</param>
        Private Async Function SendTelemetryMessageAsync(debugChannel As DiscordChannel, statusTitle As String, question As String, moderationState As String, modelName As String, resultMessage As String) As Task
            If debugChannel Is Nothing Then
                Exit Function
            End If

            Dim validationErrorDetails As String = String.Empty

            statusTitle = ValidateInput(statusTitle, "[MISSING STATUS]", "statusTitle", validationErrorDetails)
            question = ValidateInput(question, "[MISSING PROMPT]", "question", validationErrorDetails)
            moderationState = ValidateInput(moderationState, "[MISSING SAFETY]", "moderationState", validationErrorDetails)
            modelName = ValidateInput(modelName, "[MISSING MODEL]", "modelName", validationErrorDetails)
            resultMessage = ValidateInput(resultMessage, "[MISSING RESULT]", "resultMessage", validationErrorDetails)

            If Not String.IsNullOrEmpty(validationErrorDetails) Then
                statusTitle = $"⚠️ METRIC ERROR: Missing ({validationErrorDetails.TrimEnd(";"c, " "c)})"
            End If

            Dim telemetryReport As New StringBuilder()
            With telemetryReport
                .AppendLine("ℹ️ **ENGINE TELEMETRY REPORT**")
                .AppendLine("```yaml")
                .AppendLine("╔══════════════════════════════════════════════════════════════╗")
                .AppendLine($"  Status: {statusTitle}")
                .AppendLine($"  User:   {_botInteractionContext.Member.Username} ({_botInteractionContext.Member.Id})")
                .AppendLine("╚══════════════════════════════════════════════════════════════╝")
                .AppendLine("```")
                .AppendLine()
                .AppendLine("⚙️ **METRICS & ENVIRONMENT**")
                .AppendLine($"▪ **Channel:** `{_botInteractionContext.Channel.Name}`")
                .AppendLine($"▪ **Model:** `{modelName}`")
                .AppendLine($"▪ **Safety:** `{moderationState}`")
                .AppendLine($"▪ **Status:** `{resultMessage}`")
                .AppendLine()
                .AppendLine("💬 **TRIGGER PROMPT**")
                .AppendLine($"> *{ControlChars.Quote}{question}{ControlChars.Quote}*")
            End With

            LastTelemetryReport = telemetryReport.ToString()

            Try
                Await LogWithTimestampAsync(debugChannel, LastTelemetryReport).ConfigureAwait(False)
            Catch ex As Exception
                ' Pure network layer emergency fallback
            End Try
        End Function

        ''' <summary>
        ''' Validates a string input and appends details of missing fields to the error details.
        ''' </summary>
        ''' <param name="input">The input string to validate.</param>
        ''' <param name="defaultValue">The default value to assign if the input is invalid.</param>
        ''' <param name="fieldName">The name of the field being validated.</param>
        ''' <param name="validationErrorDetails">A reference to the error details string to append missing field information.</param>
        ''' <returns>The validated string value.</returns>
        Private Shared Function ValidateInput(input As String, defaultValue As String, fieldName As String, ByRef validationErrorDetails As String) As String
            If String.IsNullOrWhiteSpace(input) Then
                validationErrorDetails &= $"{fieldName}; "
                Return defaultValue
            End If
            Return input
        End Function

        ''' <summary>
        ''' Logs a message with a timestamp.
        ''' </summary>
        ''' <param name="message">The message to log.</param>
        Private Shared Sub QueueLogError(message As String)
            LoggingUtils.LogWithTimestamp(message)
        End Sub

        ''' <summary>
        ''' Determines whether a message should be moderated based on the member's status and the content of the message.
        ''' </summary>
        ''' <param name="member">A DiscordMember object representing the member who sent the message.</param>
        ''' <param name="chatGptService">An instance of the ChatGPT service.</param>
        ''' <param name="question">The content of the message sent by the member.</param>
        ''' <returns>A task representing the asynchronous operation. The task result is a boolean value indicating whether the message should be moderated.</returns>
        Private Shared Async Function ShouldModerateMessage(member As DiscordMember, chatGptService As OpenAIService, question As String) As Task(Of Boolean?)
            If IsNotEligibleForModeration(member) OrElse Not IsModerationEnabled Then
                Return False
            End If
            Return Await IsQuestionFlagged(chatGptService, question).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Determines whether a member is not eligible for moderation based on their status.
        ''' </summary>
        ''' <param name="member">A DiscordMember object representing the member to check.</param>
        ''' <returns>A boolean value indicating whether the member is not eligible for moderation. Returns true if the member is a bot creator or guild owner, or if the member is a limited power member. Otherwise, returns false.</returns>
        Private Shared Function IsNotEligibleForModeration(member As DiscordMember) As Boolean
            Return member.IsBotCreatorOrGuildOwner() OrElse member.IsLimitedPowerMember()
        End Function

        ''' <summary>
        ''' Checks if a given question is flagged by the moderation service.
        ''' </summary>
        ''' <param name="chatGptService">The instance of the ChatGPT service.</param>
        ''' <param name="question">The question or input provided by the user.</param>
        ''' <returns>A task representing the asynchronous operation. The task result is a boolean indicating whether the question is flagged.</returns>
        Private Shared Async Function IsQuestionFlagged(chatGptService As OpenAIService, question As String) As Task(Of Boolean?)
            If String.IsNullOrWhiteSpace(question) OrElse chatGptService Is Nothing Then
                Return False
            End If

            Try
                Dim moderationResponse = Await chatGptService.Moderation.CreateModeration(New CreateModerationRequest() With {.Input = question}).ConfigureAwait(False)

                If moderationResponse Is Nothing OrElse moderationResponse.Results Is Nothing OrElse moderationResponse.Results.Count = 0 Then
                    Return Nothing
                End If

                Return moderationResponse.Results.First().Flagged
            Catch ex As Exception
                Return Nothing
            End Try
        End Function

        ''' <summary>
        ''' Handles the error that occurred while getting a chat response.
        ''' </summary>
        ''' <param name="ex">The exception that occurred.</param>
        ''' <param name="question">The question or input provided by the user.</param>
        ''' <returns>
        ''' A snarky error message.
        ''' </returns>
        Private Function HandleChatResponseError(ex As Exception, question As String) As String
            ErrorUtils.HandleExceptionMessage("ChatGptInteractionHandler", NameOf(HandleChatResponseError), _botInteractionContext.Channel, question, ex)
            Return "Oh, look at that! The bot hit a snag while trying to process your request. Maybe it's on a coffee break? Give it a moment and try again. Or, you know, don't spam it like it's your personal genie."
        End Function


        ''' <summary>
        ''' Processes the chat response.
        ''' </summary>
        ''' <param name="completionResult">The completion result from the ChatGPT model.</param>
        ''' <returns>
        ''' The processed chat response.
        ''' </returns>
        Private Shared Function ProcessChatResponse(completionResult As ChatCompletionCreateResponse) As String
            If completionResult.Successful Then
                Return completionResult.Choices.Aggregate("", Function(current, choice) current + (choice.Message.Content & Environment.NewLine))
            Else
                Return $"{completionResult.Error.Code}: {completionResult.Error.Message}"
            End If
        End Function

        ''' <summary>
        ''' Creates an image based on the provided prompt.
        ''' </summary>
        ''' <param name="prompt">The prompt for generating the image.</param>
        ''' <returns>The URL(s) of the generated image(s), if successful; otherwise, an empty string.</returns>
        Private Shared Async Function GetImageResponse(prompt As String) As Task(Of String)
            Dim chatGptService = InitializeChatGptService()
            Dim completionResult = Await chatGptService.Image.CreateImage(CreateImageRequest(prompt)).ConfigureAwait(False)

            If completionResult.Successful Then
                Return completionResult.Results.FirstOrDefault()
            Else
                Return $"Error: {completionResult.Error?.Code} - {completionResult.Error?.Message}"
            End If
        End Function

        ''' <summary>
        ''' Initializes and returns an instance of the OpenAI service for the ChatGPT model.
        ''' </summary>
        ''' <returns>An instance of the OpenAI service for the ChatGPT model.</returns>
        Private Shared Function InitializeChatGptService() As OpenAIService
            Dim apiKey = AppConfig.BotConfiguration.ChatGptApiKey
            Dim chatGptService = New OpenAIService(New OpenAIOptions() With {.ApiKey = apiKey})
            Return chatGptService
        End Function

        ''' <summary>
        ''' Creates a request object for sending to the ChatGPT model.
        ''' </summary>
        ''' <param name="messages">The list of chat messages for the conversation context.</param>
        ''' <param name="tokenLimit">The maximum number of tokens to be used in the response.</param>
        ''' <returns>The request object for ChatGPT model completion.</returns>
        ''' <remarks>
        ''' This method constructs a ChatCompletionCreateRequest with model-specific parameters.
        ''' </remarks>
Private Shared Function CreateChatRequest(messages As List(Of ChatMessage), tokenLimit As Integer) As ChatCompletionCreateRequest
            Dim request As New ChatCompletionCreateRequest With {
                .Messages = messages,
                    .N = 1,
                .Model = AiModelHelper.GetActiveChatGptModel()
            }

            If IsLegacyAiEnabled Then
        request.MaxTokens = tokenLimit
        request.Temperature = ModernAiTemperature
        request.MaxCompletionTokens = Nothing
    Else
        request.MaxCompletionTokens = Math.Max(tokenLimit, 4000)
        request.MaxTokens = Nothing
        request.ReasoningEffort = "medium"
    End If

    Console.WriteLine($"[CREATE CHAT REQUEST] Built request | Model: '{request.Model}' | MessageCount: {messages.Count} | Legacy: {IsLegacyAiEnabled}")

    Return request
End Function

        ''' <summary>
        ''' Retrieves the user ID from either the interaction context or the Discord interaction data.
        ''' </summary>
        ''' <returns>The user ID as a string.</returns>
        ''' <exception cref="Exception">Thrown when the user ID is not available in both contexts.</exception>
        Private Function GetUserId() As String
            If _interactionContext IsNot Nothing AndAlso _interactionContext.User IsNot Nothing Then
                Return _interactionContext.User.Id.ToString()
            ElseIf _botInteractionContext IsNot Nothing AndAlso _botInteractionContext.Member IsNot Nothing Then
                Return _botInteractionContext.Member.Id.ToString()
            Else
                Throw New Exception("User ID is not available in both contexts.")
            End If
        End Function

        ''' <summary>
        ''' Creates a request object for sending to the DALL-E model to generate images.
        ''' </summary>
        ''' <param name="prompt">The prompt or input provided by the user to generate the image.</param>
        ''' <param name="hdQuality">A boolean value indicating whether to use HD quality for image generation.</param>
        ''' <returns>The request object for generating images with the DALL-E model.</returns>
        Private Shared Function CreateImageRequest(prompt As String, Optional hdQuality As Boolean = False) As CreateImageRequest
            ' Map 'hdQuality' flag to the new accepted engine enum string "high", otherwise default to "auto"
            Dim quality As String = If(hdQuality, "high", DefaultQuality)

            Return New CreateImageRequest With {
                .Prompt = prompt,
                .N = 1,
                .User = DefaultUser,
                .Model = DalleModelName,
                .Quality = quality
                }
        End Function


        ''' <summary>
        ''' Splits a message into segments of up to <see cref="MaxCharactersPerSegment"/> characters,
        ''' ensuring words are not split in the middle and lines remain intact.
        ''' </summary>
        ''' <param name="message">The message to split.</param>
        ''' <returns>An array of strings representing message segments.</returns>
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
        ''' Initializes <see cref="SpamProtection" /> mechanism with a specified interval.
        ''' </summary>
        Private Shared Sub StartSpamProtection()
            SpamControlUtils.InitializeSpamProtection(_spamProtection, 100, AddressOf ConnectedTimeStamp)
        End Sub

        ''' <summary>
        ''' Disposes of <see cref="SpamProtection" /> resources when the connection is established.
        ''' </summary>
        ''' <param name="sender">The control/object that raised the event.</param>
        ''' <param name="e">The event arguments.</param>
        Private Shared Sub ConnectedTimeStamp(sender As Object, e As EventArgs)
            If _spamProtection IsNot Nothing Then
                RemoveHandler _spamProtection.TimeStamp, AddressOf ConnectedTimeStamp
                _spamProtection.Dispose()
                _spamProtection = Nothing
            End If
        End Sub

        ''' <summary>
        ''' Reports the question asked by a user in the debug channel.
        ''' </summary>
        ''' <param name="question">The question asked by the user.</param>
        Private Sub ReportQuestionAsked(question As String)
            Dim member = _interactionContext.User.Username
            BotInstance.SendDebugMessage($"{member} just used DisplaySlashInteractionResponse() and asked: ```{question}```")
        End Sub

        ''' <summary>
        ''' Sends a collection of text segments directly to a specified Discord channel with a delay between them.
        ''' </summary>
        Private Shared Async Function SendSegmentsToChannelAsync(channel As DiscordChannel, segments As IEnumerable(Of String)) As Task
            For Each segment In From s In segments Where Not String.IsNullOrWhiteSpace(s)
                Await channel.SendMessageAsync(segment).ConfigureAwait(False)
                Await DelayAsync(DelayMilliseconds).ConfigureAwait(False)
            Next
        End Function

        ''' <summary>
        ''' Logs a message with a timestamp and sends it asynchronously to the specified debug channel.
        ''' </summary>
        ''' <param name="debugChannel">The Discord channel where the message will be sent.</param>
        ''' <param name="message">The message to log and send.</param>
        ''' <returns>A task that represents the asynchronous operation.</returns>
        Private Shared Async Function LogWithTimestampAsync(debugChannel As DiscordChannel, message As String) As Task
            LoggingUtils.LogWithTimestamp(message)

            If debugChannel IsNot Nothing Then
                Await MessageSender.SendMessageToChannelAsync("ChatGptInteractionHandler", debugChannel, message).ConfigureAwait(False)
            End If
        End Function
    End Class
End Namespace


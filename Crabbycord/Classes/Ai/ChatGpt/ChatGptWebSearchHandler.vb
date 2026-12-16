Imports System.Collections.Concurrent
Imports System.Timers
Imports Betalgo.Ranul.OpenAI
Imports Betalgo.Ranul.OpenAI.Managers
Imports Betalgo.Ranul.OpenAI.ObjectModels.RequestModels
Imports Crabbycord.Classes.Ai.ChatGpt.Classes

Namespace Classes.Ai.ChatGpt

    ''' <summary>
    ''' Provides handling for web-search related commands routed through the ChatGPT integration.
    ''' </summary>
    ''' <remarks>
    ''' This class encapsulates the execution context for a single bot command (wrapped in a
    ''' <see cref="BotInteractionContext"/>). It is responsible for performing any work needed
    ''' to satisfy web-search style commands (for example: interpreting the incoming message,
    ''' performing external web queries, aggregating results, and formatting responses).
    ''' </remarks>
    Friend Class ChatGptWebSearchHandler


#Region " Constants "

        ''' <summary>
        ''' Provides a snarky remark when a message triggers moderation.
        ''' </summary>
        Private Const SnarkyWebModerationResponse As String = "I'm not searching the web for that crap. Rethink your life choices before you break my search engine."

        ''' <summary>
        ''' Represents the type identifier for web search interactions.
        ''' </summary>
        Private Const InteractionTypeWebSearch As String = "web_search"

        ''' <summary>
        ''' Represents the API endpoint URL for OpenAI responses.
        ''' </summary>
        Private Const ApiResponseUrl As String = "https://api.openai.com/v1/responses"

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
        ''' such as Discord's 2000-character message length restriction. Adjusting this value affects how 
        ''' messages are segmented to maintain readability and prevent truncation.
        ''' </remarks>
        Private Const MaxCharactersPerSegment As Integer = 2000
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
        ''' Stores the execution context for the current bot command, including channel, member, and message data.
        ''' </summary>
        Private ReadOnly _botInteractionContext As BotInteractionContext

        ''' <summary>
        ''' A thread-safe dictionary that stores web-enabled conversation histories for users, where the key is the user's ID
        ''' and the value is a <see cref="UserWebConversation"/> instance representing the user's search-integrated chat history 
        ''' and the last interaction time.
        ''' </summary>
        ''' <remarks>
        ''' This dictionary uses <see cref="ConcurrentDictionary(Of TKey, TValue)"/>
        ''' to ensure thread-safe access and modification in multi-threaded scenarios.
        ''' </remarks>
        Private Shared ReadOnly ConversationHistories As New ConcurrentDictionary(Of String, UserWebConversation)()

        ''' <summary>
        ''' The time threshold for clearing old conversations (e.g., 6 hours).
        ''' </summary>
        ''' <remarks>
        ''' Conversations that have not been updated within this time period will be removed.
        ''' </remarks>
        Private Shared ReadOnly ConversationTimeout As TimeSpan = TimeSpan.FromHours(6)

        ''' <summary>
        ''' Timer to periodically clear old conversations.
        ''' </summary>
        ''' <remarks>
        ''' This timer triggers the <see cref="ClearOldConversations"/> method at regular intervals defined by <see cref="ConversationTimeout"/>.
        ''' </remarks>
        Private Shared ReadOnly ClearTimer As New Timer(ConversationTimeout.TotalMilliseconds)

        ''' <summary>
        ''' Flag to check if the timer has already been initialized.
        ''' </summary>
        Private Shared _timerInitialized As Boolean = False

        ''' <summary>
        ''' Tracks user spam strikes and timestamps across web search requests.
        ''' Key: UserId (String), Value: Tuple of (Count As Integer, FirstStrikeTime As DateTime).
        ''' </summary>
        Private Shared ReadOnly UserSpamStrikes As New ConcurrentDictionary(Of String, (Count As Integer, FirstStrikeTime As DateTime))()

#End Region ' Fields

#Region " Constructors "

        ''' <summary>
        ''' Initializes a new instance of the <see cref="ChatGptWebSearchHandler"/> class with the provided bot interaction context.
        ''' </summary>
        ''' <param name="botInteractionContext">The context containing channel, member, and message data for the command execution.</param>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="botInteractionContext"/> is <c>Nothing</c>.</exception>
        Friend Sub New(botInteractionContext As BotInteractionContext)
            ArgumentNullException.ThrowIfNull(botInteractionContext, NameOf(botInteractionContext))
            _botInteractionContext = botInteractionContext
            InitializeClearTimer()
        End Sub

#End Region ' Constructors

        ''' <summary>
        ''' Initializes the timer to clear old conversations if it has not already been initialized.
        ''' </summary>
        Private Shared Sub InitializeClearTimer()
            If Not _timerInitialized Then
                AddHandler ClearTimer.Elapsed, AddressOf ClearOldConversations
                ClearTimer.AutoReset = True
                ClearTimer.Start()
                _timerInitialized = True
            End If
        End Sub

        ''' <summary>
        ''' Clears conversations that have been inactive for a specified period.
        ''' </summary>
        ''' <param name="source">The source of the event.</param>
        ''' <param name="e">The elapsed event arguments.</param>
        ''' <remarks>
        ''' This method iterates through all active conversations in the <see cref="ConversationHistories"/> dictionary
        ''' and removes those that have been inactive for a duration longer than the specified <see cref="ConversationTimeout"/>.
        ''' Before removing the conversation, it clears the messages in the associated <see cref="UserWebConversation"/>.
        ''' </remarks>
        Private Shared Sub ClearOldConversations(source As Object, e As ElapsedEventArgs)
            Dim now = DateTime.Now
            Try
                Dim keysToRemove = ConversationHistories.
                        Where(Function(kvp) (now - kvp.Value.LastInteraction) > ConversationTimeout).
                        Select(Function(kvp) kvp.Key).
                        ToList()

                For Each key In keysToRemove
                    Dim removed As UserWebConversation = Nothing
                    ConversationHistories.TryRemove(key, removed)
                Next
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage(
                    "ChatGptWebSearchHandler",
                    NameOf(ClearOldConversations),
                    Nothing,
                    "An error occurred while clearing old web conversations.",
                    ex
                    )
            End Try
        End Sub

        ''' <summary>
        ''' Asynchronously displays the interaction response from ChatGPT in the current bot interaction context.
        ''' </summary>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        ''' <remarks>
        ''' This method retrieves a response from ChatGPT based on the user's question and sends the response 
        ''' in segments to the current channel. If ChatGPT is disabled or an error occurs, appropriate messages 
        ''' are logged and displayed.
        ''' </remarks>
        ''' <exception cref="Exception">Logs and handles any exceptions that occur during the response display process.</exception>
        <SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification:="Instance required for bot context consistency")>
        Friend Async Function DisplayInteractionResponse() As Task
            Dim channel = _botInteractionContext.Channel
            Dim question = _botInteractionContext.Message
            Dim responseSegments As List(Of String) = Await RequestChatGptResponse(question).ConfigureAwait(False)

            If responseSegments Is Nothing Then
                Await channel.SendMessageAsync("ChatGPT is currently disabled. Please try again later.").ConfigureAwait(False)
                Return
            End If

            Try
                For Each segment In responseSegments.Where(Function(s) Not String.IsNullOrWhiteSpace(s))
                    Await channel.SendMessageAsync(segment).ConfigureAwait(False)
                    Await DelayAsync(DelayMilliseconds).ConfigureAwait(False)
                Next
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage(
                    "ChatGptWebSearchHandler",
                    NameOf(DisplayInteractionResponse),
                    channel,
                    question,
                    ex)
                LogWithTimestamp(Environment.NewLine & "Error in Display: " & ex.Message)
            End Try
        End Function

        ''' <summary>
        ''' Handles the main logic for requesting a response from ChatGPT.
        ''' </summary>
        ''' <param name="message">The user's input message to be sent to ChatGPT.</param>
        ''' <returns>
        ''' A <see cref="Task(Of List(Of String))"/> representing the asynchronous operation.
        ''' The task result contains a list of response segments from ChatGPT. If pre-request checks fail or an error occurs, 
        ''' the list contains appropriate error or validation messages.
        ''' </returns>
        ''' <remarks>
        ''' This method performs the following steps:
        ''' <list type="number">
        ''' <item>Evaluates pre-request checks using <see cref="EvaluatePreRequestChecksAsync"/>.</item>
        ''' <item>Initializes spam protection and retrieves debugging and user information.</item>
        ''' <item>Handles moderation checks using <see cref="HandleModeration"/>.</item>
        ''' <item>Manages conversation history and builds the request payload.</item>
        ''' <item>Sends the API request asynchronously and processes the response.</item>
        ''' </list>
        ''' If any step fails, appropriate error handling is performed, and exceptions are logged using 
        ''' <see cref="ErrorUtils.HandleExceptionMessage"/>.
        ''' </remarks>
        Private Async Function RequestChatGptResponse(message As String) As Task(Of List(Of String))
            Dim validationResult As List(Of String) = Await EvaluatePreRequestChecksAsync().ConfigureAwait(False)
            If validationResult IsNot Nothing Then
                Return validationResult
            End If

            Try
                StartSpamProtection()
                Dim debugChannel = BotInstance.GetDebugTextChannel()
                Dim userId = GetUserId()
                Dim chatGptService = InitializeChatGptService()

                If Await HandleModeration(debugChannel, chatGptService, message).ConfigureAwait(False) Then
                    Return New List(Of String) From {SnarkyWebModerationResponse}
                End If

                Dim userConversation = ManageConversationHistory(userId, message)
                Dim requestPayload = BuildSearchRequest(userConversation.Messages)

                Dim responseJson = Await SendApiRequestAsync(requestPayload).ConfigureAwait(False)

                If String.IsNullOrWhiteSpace(responseJson) Then
                    Return New List(Of String) From {"⚠️ Sorry, the request timed out or failed to reach the service. Please try again."}
                End If

                Return ProcessApiResponse(responseJson, userConversation)
            Catch ex As Exception
                LogWithTimestamp(Environment.NewLine & "Request Error: " & ex.Message)
                ErrorUtils.HandleExceptionMessage(
                    "ChatGptWebSearchHandler",
                    NameOf(RequestChatGptResponse),
                    Nothing,
                    "An error occurred while processing the ChatGPT response request.",
                    ex)
                Throw
            Finally
                ChatGptLockManager.ReleaseLock()
            End Try
        End Function

        ''' <summary>
        ''' Evaluates feature flags, locks, and spam controls prior to executing an API request.
        ''' </summary>
        ''' <returns>
        ''' A <see cref="List(Of String)"/> containing an error or cooldown message if a check fails; 
        ''' otherwise, <c>Nothing</c> if all checks pass.
        ''' </returns>
        ''' <remarks>
        ''' This method performs the following checks:
        ''' <list type="bullet">
        ''' <item>Verifies if the ChatGPT feature is enabled using the <c>IsChatGptEnabled</c> flag.</item>
        ''' <item>Attempts to acquire a lock using <see cref="ChatGptLockManager.TryAcquireLock"/>.</item>
        ''' <item>Checks for spam control cooldowns using <see cref="SpamControlUtils.GetCooldownMessage"/>.</item>
        ''' </list>
        ''' If any check fails, an appropriate error or cooldown message is returned. If all checks pass, 
        ''' the method returns <c>Nothing</c>.
        ''' </remarks>
        Private Async Function EvaluatePreRequestChecksAsync() As Task(Of List(Of String))
            If Not IsChatGptEnabled Then
                Return Nothing
            End If

            ' 1. User clicked while lock is active (bot processing another request) -> STRIKE
            If Not ChatGptLockManager.TryAcquireLock() Then
                Return Await HandleSpamViolationAsync(_botInteractionContext.Member).ConfigureAwait(False)
            End If

            ' 2. User clicked while cooldown is active -> STRIKE
            Dim cooldownMessage As String = SpamControlUtils.GetCooldownMessage(_spamProtection)
            If cooldownMessage IsNot Nothing Then
                ChatGptLockManager.ReleaseLock()
                Return Await HandleSpamViolationAsync(_botInteractionContext.Member).ConfigureAwait(False)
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

            ' Strike 3 -> Apply 2-hour blacklist role
            If strikeCount >= 3 Then
                Try
                    Dim blackListRole = discordMember.Guild.Roles.Values.
                        FirstOrDefault(Function(r) r.Name.Equals("BotBlackList", StringComparison.OrdinalIgnoreCase))

                    If blackListRole IsNot Nothing Then
                        ' Apply role immediately
                        Await discordMember.GrantRoleAsync(blackListRole, "Spam threshold reached (3 strikes)").ConfigureAwait(False)

                        ' Schedule removal after 2 hours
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
                                    QueueLogError($"[SPAM BLACKLIST] Failed to remove BotBlackList role for {targetUserId}: {ex.Message}")
                                End Try
                            End Sub)
                    End If

                    QueueLogError($"[SPAM BLACKLIST] User {discordMember.Username} ({userId}) reached Strike 3 and was assigned BotBlackList role for 2 hours.")

                    Return New List(Of String) From {
                        $"⛔ **Access Denied:** {discordMember.Mention}, you have reached 3 spam strikes. " &
                        $"You have been placed on the **BotBlackList** for 2 hours."
                    }
                Catch ex As Exception
                    ErrorUtils.HandleExceptionMessage("ChatGptWebSearchHandler", NameOf(HandleSpamViolationAsync), _botInteractionContext.Channel, "Error assigning blacklist role", ex)
                    Return New List(Of String) From {"❌ You have reached 3 spam strikes and have been placed on the BotBlackList for 2 hours."}
                End Try
            End If

            ' Strikes 1 & 2 -> Display warning with strike count
            Return New List(Of String) From {
                $"⚠️ **Warning ({strikeCount}/3 strikes):** I'm currently processing a request or cooldown is active. Please wait!"
            }
        End Function

        ''' <summary>
        ''' Handles moderation checks for the user's message.
        ''' </summary>
        ''' <param name="debugChannel">The debug channel for logging.</param>
        ''' <param name="chatGptService">The ChatGPT service instance.</param>
        ''' <param name="message">The user's input message.</param>
        ''' <returns>True if the message is flagged for moderation; otherwise, false.</returns>
        Private Async Function HandleModeration(debugChannel As DiscordChannel, chatGptService As OpenAIService, message As String) As Task(Of Boolean)
            Dim isFlagged = Await ShouldModerateMessage(_botInteractionContext.Member, chatGptService, message).ConfigureAwait(False)

            If debugChannel IsNot Nothing Then
                Await LogWithTimestampAsync(debugChannel, $"[MODERATION] User={_botInteractionContext.Member.Username} | Flagged={isFlagged}").ConfigureAwait(False)
            End If

            Return isFlagged
        End Function

        ''' <summary>
        ''' Manages the conversation history for the user and prevents duplicate entries.
        ''' </summary>
        ''' <param name="userId">The user's unique identifier.</param>
        ''' <param name="message">The user's input message.</param>
        ''' <returns>The updated conversation history.</returns>
        Private Shared Function ManageConversationHistory(userId As String, message As String) As UserWebConversation
            Dim userWebConversation = GetOrCreateConversationHistory(userId)

            If (DateTime.Now - userWebConversation.LastInteraction) > ConversationTimeout Then
                userWebConversation.ClearMessages()
            End If

            If Not userWebConversation.Messages.Any(Function(m) m.Role = "user" AndAlso m.Content = message) Then
                userWebConversation.AddMessage("user", message)
            End If

            Return userWebConversation
        End Function

        ''' <summary>
        ''' Processes the API response and formats it into segments.
        ''' </summary>
        ''' <param name="responseJson">The JSON response from the API.</param>
        ''' <param name="userWebConversation">The user's conversation history.</param>
        ''' <returns>A list of formatted response segments.</returns>
        Private Shared Function ProcessApiResponse(responseJson As String, userWebConversation As UserWebConversation) As List(Of String)
            Dim wasSearchUsed = False
            Dim fullAiText = ParseAndLogResponse(responseJson, userWebConversation, wasSearchUsed)

            Dim segments As List(Of String) = SplitMessageIntoSegments(fullAiText)
            Dim icon = If(wasSearchUsed, "🌐", "🖥️")
            Dim label = If(wasSearchUsed, "Web Search", AiModelHelper.GetActiveChatGptModel())
            Dim footer = Environment.NewLine & Environment.NewLine & "— " & label & " " & icon

            If segments.Count > 0 Then
                segments(segments.Count - 1) &= footer
            End If

            Return segments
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
        ''' Retrieves the user ID from the bot interaction context.
        ''' </summary>
        ''' <returns>The user ID as a string.</returns>
        ''' <exception cref="Exception">Thrown when the user ID is not available in the context.</exception>
        Private Function GetUserId() As String
            If _botInteractionContext IsNot Nothing AndAlso _botInteractionContext.Member IsNot Nothing Then
                Return _botInteractionContext.Member.Id.ToString()
            Else
                Throw New Exception("User ID is not available in the bot interaction context.")
            End If
        End Function

        ''' <summary>
        ''' Determines whether a message should be moderated based on the member's status and the content of the message.
        ''' </summary>
        ''' <param name="member">A DiscordMember object representing the member who sent the message.</param>
        ''' <param name="chatGptService">An instance of the ChatGPT service.</param>
        ''' <param name="question">The content of the message sent by the member.</param>
        ''' <returns>A task representing the asynchronous operation. The task result is a boolean value indicating whether the message should be moderated.</returns>
        Private Shared Async Function ShouldModerateMessage(member As DiscordMember, chatGptService As OpenAIService, question As String) As Task(Of Boolean)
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
        Private Shared Async Function IsQuestionFlagged(chatGptService As OpenAIService, question As String) As Task(Of Boolean)
            Dim moderationResponse = Await chatGptService.Moderation.CreateModeration(New CreateModerationRequest() With {.Input = question}).ConfigureAwait(False)
            Return moderationResponse.Results.First().Flagged
        End Function

        ''' <summary>
        ''' Retrieves or creates a conversation history for a given user.
        ''' </summary>
        ''' <param name="userId">The user's ID.</param>
        ''' <returns>A <see cref="UserWebConversation"/> object representing the conversation history.</returns>
        Private Shared Function GetOrCreateConversationHistory(userId As String) As UserWebConversation
            Return ConversationHistories.GetOrAdd(userId, Function(id) New UserWebConversation())
        End Function

        ''' <summary>
        ''' Constructs a ChatRequest object using the provided conversation history.
        ''' </summary>
        ''' <param name="fullConversation">The complete list of messages, which already includes the current user prompt.</param>
        ''' <returns>A ChatRequest object containing the model configuration, tool definitions, and message history.</returns>
        ''' <remarks>
        ''' This method assumes that the current user input has already been added to the 
        ''' <paramref name="fullConversation"/> list by the history manager. It serves as a 
        ''' packager to format the data for the OpenAI API.
        ''' </remarks>
        Private Shared Function BuildSearchRequest(fullConversation As List(Of GptMessage)) As ChatRequest
            Return New ChatRequest With {
                        .Model = AppConfig.ChatGptModernModel,
                        .Input = fullConversation,
                        .Tools = New List(Of Tool) From {
                    New Tool With {.Type = InteractionTypeWebSearch}
                    },
                 .Store = False
                }
        End Function

        ''' <summary>
        ''' Sends a ChatRequest payload to an API endpoint asynchronously and retrieves the response as a string.
        ''' </summary>
        ''' <param name="payload">The request object containing the input data to be sent to the API.</param>
        ''' <returns>An asynchronous task that resolves to the API response as a string.</returns>
        ''' <exception cref="Exception">Thrown when the API response indicates an error.</exception>
        ''' <remarks>
        ''' This method includes a protection mechanism to handle duplicate entries in the payload's input data. 
        ''' The <c>EnsureUniqueMessages</c> helper method ensures that only unique entries, based on the combination 
        ''' of the role and content of each message, are included in the final payload. This was added to address 
        ''' an issue where duplicate messages were being sent to the API, potentially causing unexpected behavior 
        ''' or errors in the response.
        ''' </remarks>
        Private Shared Async Function SendApiRequestAsync(payload As ChatRequest) As Task(Of String)
            Try
                payload.Input = EnsureUniqueMessages(payload.Input)

                Dim jsonPayload As String = JsonConvert.SerializeObject(payload)
                Dim debugChannel = BotInstance.GetDebugTextChannel()

                If debugChannel IsNot Nothing Then
                    Await LogWithTimestampAsync(debugChannel, "--- [DEBUG] JSON SENT ---").ConfigureAwait(False)
                    Await LogWithTimestampAsync(debugChannel, jsonPayload).ConfigureAwait(False)
                End If

                Using request As New HttpRequestMessage(HttpMethod.Post, ApiResponseUrl)
                    request.Content = New StringContent(jsonPayload, Encoding.UTF8, "application/json")
                    request.Headers.Authorization = New Headers.AuthenticationHeaderValue("Bearer", AppConfig.BotConfiguration.ChatGptApiKey)

                    Using cts As New CancellationTokenSource(TimeSpan.FromSeconds(45))
                        Using response As HttpResponseMessage = Await BotHttpClient.Instance.SendAsync(request, cts.Token).ConfigureAwait(False)
                            Dim resultText As String = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)

                            If Not response.IsSuccessStatusCode Then
                                ErrorUtils.HandleExceptionMessage(
                                    "CrabbyWebQueryService",
                                    NameOf(SendApiRequestAsync),
                                    Nothing,
                                    $"API Error: {response.StatusCode} - {resultText}",
                                    New Exception("Web API Request Failed"))
                                Return String.Empty
                            End If
                            Return resultText
                        End Using
                    End Using
                End Using

            Catch ex As OperationCanceledException
                ErrorUtils.HandleExceptionMessage(
                    "CrabbyWebQueryService",
                    NameOf(SendApiRequestAsync),
                    Nothing,
                    "API request timed out (45s elapsed).",
                    ex)
                Return String.Empty

            Catch ex As Exception
                LogWithTimestamp($"Error using the http client {ex.Message}")
                ErrorUtils.HandleExceptionMessage(
                    "CrabbyWebQueryService",
                    NameOf(SendApiRequestAsync),
                    Nothing,
                    "Critical failure during API request.",
                    ex)
                Return String.Empty
            End Try
        End Function

        ''' <summary>
        ''' Ensures that the input messages in the payload are unique by grouping them based on their role and content.
        ''' </summary>
        ''' <param name="inputMessages">The list of input messages to be processed.</param>
        ''' <returns>A list of unique input messages.</returns>
        Private Shared Function EnsureUniqueMessages(inputMessages As List(Of GptMessage)) As List(Of GptMessage)
            If inputMessages Is Nothing OrElse inputMessages.Count <= 1 Then
                Return inputMessages
            End If

            Return inputMessages.
                GroupBy(Function(m) New With {Key m.Role, Key m.Content}).
                Select(Function(g) g.First()).
                ToList()
        End Function

        ''' <summary>
        ''' Parses the JSON response from the API, extracts the final message, and logs it. 
        ''' Also determines if a web search was used during the interaction.
        ''' </summary>
        ''' <param name="json">The JSON response string from the API.</param>
        ''' <param name="userWebConversation">An object representing the user's conversation, used to store messages.</param>
        ''' <param name="wasSearchUsed">A reference parameter that indicates whether a web search was used in the response.</param>
        ''' <returns>The final message extracted from the API response.</returns>
        Private Shared Function ParseAndLogResponse(json As String, userWebConversation As UserWebConversation, ByRef wasSearchUsed As Boolean) As String
            Dim obj = JObject.Parse(json)
            Dim outputArray = CType(obj("output"), JArray)
            Dim finalMessage = String.Empty

            For Each item In outputArray
                Dim type = item("type")?.ToString()

                If type = "web_search_call" Then
                    wasSearchUsed = True
                End If

                If type = "message" Then
                    finalMessage = item("content")(0)("text").ToString()
                End If
            Next

            finalMessage = Unescape(finalMessage)

            If Not userWebConversation.Messages.Any(Function(m) m.Role = "assistant" AndAlso m.Content = finalMessage) Then
                userWebConversation.AddMessage("assistant", finalMessage)
            End If

            Return finalMessage
        End Function

        ''' <summary>
        ''' Initializes <see cref="SpamProtection" /> mechanism with a specified interval.
        ''' </summary>
        Private Shared Sub StartSpamProtection()
            SpamControlUtils.InitializeSpamProtection(_spamProtection, 250, AddressOf ConnectedTimeStamp)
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
        ''' Logs a message with a timestamp and sends it asynchronously to the specified debug channel.
        ''' </summary>
        ''' <param name="debugChannel">The Discord channel where the message will be sent.</param>
        ''' <param name="message">The message to log and send.</param>
        ''' <returns>A task that represents the asynchronous operation.</returns>
        Private Shared Async Function LogWithTimestampAsync(debugChannel As DiscordChannel, message As String) As Task
            Await MessageSender.SendMessageToChannelAsync("ChatGptWebSearchHandler", debugChannel, message).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Logs a message to the console with the standard time format.
        ''' </summary>
        ''' <param name="message">The message to log.</param>
        Private Shared Sub LogWithTimestamp(message As String)
            Logger.WriteLogToConsole(message)
        End Sub

        ''' <summary>
        ''' Logs a message with a timestamp.
        ''' </summary>
        ''' <param name="message">The message to log.</param>
        Private Shared Sub QueueLogError(message As String)
            LogWithTimestamp(message)
        End Sub
    End Class
End Namespace
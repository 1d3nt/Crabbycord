Imports Betalgo.Ranul.OpenAI
Imports System.Timers
Imports Crabbycord.Classes.ChatGpt.Classes
Imports Betalgo.Ranul.OpenAI.Managers
Imports Betalgo.Ranul.OpenAI.ObjectModels
Imports Betalgo.Ranul.OpenAI.ObjectModels.RequestModels


Namespace Classes.ChatGpt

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
        Private Const SnarkyModerationResponse As String = "Yeh fuck off, but I'm not posting that. Maybe rethink your life choices?"

        ''' <summary>
        ''' Represents the DALL-E model used for generating images.
        ''' </summary>
        ''' <remarks>
        ''' The default DALL-E model is used for generating images unless specified otherwise.
        ''' </remarks>
        Private Const DalleModelName As String = "dall-e-3"

        ''' <summary>
        ''' Represents the default quality setting for image generation.
        ''' </summary>
        ''' <remarks>
        ''' The standard quality setting is used for generating images unless specified otherwise.
        ''' </remarks>
        Private Const DefaultQuality As String = "standard"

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
        ''' The maximum limit for tokens that can be used in a single ChatGPT interaction.
        ''' </summary>
        ''' <remarks>
        ''' This constant defines the upper boundary for the number of tokens that can be sent
        ''' in a single interaction with the ChatGPT model via Discord. It ensures that messages
        ''' sent do not exceed this specified limit.
        ''' </remarks>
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
        ''' such as Discord's 2000-character message length restriction. Adjusting this value affects how 
        ''' messages are segmented to maintain readability and prevent truncation.
        ''' </remarks>
        Private Const MaxCharactersPerSegment As Integer = 2000
#End Region ' Constants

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
        Private ReadOnly _discordInteractionData As DiscordInteractionData

        ''' <summary>
        ''' The interaction context of the command. Passed to the constructor during initialization.
        ''' </summary>
        Private ReadOnly _interactionContext As InteractionContext

        ''' <summary>
        ''' A dictionary that stores conversation histories for users, where the key is the user's ID
        ''' and the value is a <see cref="Classes.UserConversation"/> instance representing the user's chat history 
        ''' and the last interaction time.
        ''' </summary>
        Private Shared ReadOnly ConversationHistories As New Dictionary(Of String, UserConversation)()

        ''' <summary>
        ''' The time threshold for clearing old conversations (e.g., 6 hours).
        ''' </summary>
        ''' <remarks>
        ''' Conversations that have not been updated within this time period will be removed.
        ''' </remarks>
        Private Shared ReadOnly ConversationTimeout As TimeSpan = TimeSpan.FromMinutes(60 * 6)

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
                {Function(member) member.IsBotCreatorOrGuildOwner(), 700},
                {Function(member) member.IsLimitedPowerMember(), 500}
            }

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
        ''' This method iterates through all active conversations and removes those that have been inactive for a duration longer than the specified <see cref="ConversationTimeout"/>.
        ''' Before removing the conversation from the <see cref="ConversationHistories"/> dictionary, it clears the messages in the associated <see cref="UserConversation"/>.
        ''' </remarks>
        Private Shared Sub ClearOldConversations(source As Object, e As ElapsedEventArgs)
            Dim now = DateTime.Now
            SyncLock ConversationHistories
                Dim keysToRemove As List(Of String) = (From kvp In ConversationHistories
                                                       Where (now - kvp.Value.LastInteraction) > ConversationTimeout
                                                       Select kvp.Key).ToList()

                For Each key In keysToRemove
                    ConversationHistories(key).ClearMessages()
                    ConversationHistories.Remove(key)
                Next
            End SyncLock
        End Sub

        ''' <summary>
        ''' Instantiate a new instance of the <see cref="ChatGptInteractionHandler"/> class.
        ''' </summary>
        ''' <param name="discordInteractionData">Represents the interaction data related to a Discord interaction.</param>
        ''' <remarks>
        ''' This constructor initializes a new instance of the ChatGPTInteractionHandler class with the provided Discord interaction data.
        ''' The interaction data includes information such as the Discord member involved, the channel where the interaction occurred, and the associated message.
        ''' </remarks>
        Friend Sub New(discordInteractionData As DiscordInteractionData)
            _discordInteractionData = discordInteractionData
            InitializeClearTimer()
        End Sub

        ''' <summary>
        ''' Instantiate a new instance of the <see cref="ChatGptInteractionHandler"/> class.
        ''' </summary>
        ''' <param name="interactionContext">Represents the context in which the slash command is executed.</param>
        ''' <remarks>
        ''' This constructor is used when an interaction context is provided.
        ''' Due to the requirements of the <see cref="ShouldModerateMessage"/> method, we unfortunately have to create a new 
        ''' instance of <see cref="DiscordInteractionData"/> within this constructor's scope for this slash command instance.
        ''' </remarks>
        Friend Sub New(interactionContext As InteractionContext)
            _discordInteractionData = CreateDiscordInteractionData(interactionContext)
            _interactionContext = interactionContext
        End Sub

        ''' <summary>
        ''' Creates a new instance of DiscordInteractionData with properties set from the provided interaction context.
        ''' </summary>
        ''' <param name="interactionContext">The interaction context from which to set the properties.</param>
        ''' <returns>A new instance of DiscordInteractionData.</returns>
        Private Shared Function CreateDiscordInteractionData(interactionContext As InteractionContext) As DiscordInteractionData
            Return New DiscordInteractionData() With {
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
        Friend Async Sub DisplaySlashImageInteractionResponse(prompt As String)
            Try
                Await _interactionContext.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource)
                Await _interactionContext.EditResponseAsync(New DiscordWebhookBuilder().WithContent(RequestChatGptImageResponse(prompt).Result))
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("ChatGptInteractionHandler", "DisplaySlashImageInteractionResponse", Nothing, $"User: {_interactionContext.User.Username}, Prompt: {prompt}", ex)
            End Try
        End Sub

        ''' <summary>
        ''' Displays a response to a user interaction within a Discord context.
        ''' </summary>
        ''' <param name="question">The question or input provided by the user for which a response is generated.</param>
        ''' <remarks>
        ''' This method is responsible for displaying a response to a user interaction within a Discord context.
        ''' It takes the interaction context, which includes information about the user and the channel where the interaction occurred,
        ''' as well as the question or input provided by the user.
        ''' The method uses the RequestChatGPTResponse function to generate a response based on the user's question.
        ''' It then constructs an interaction response containing the generated response and sends it back to the user.
        ''' The response is marked as ephemeral, meaning it is visible only to the user who triggered the interaction.
        ''' </remarks>
        Friend Async Sub DisplaySlashInteractionResponse(question As String)
            Dim responseSegments As List(Of String) = Await RequestChatGptResponse(question)

            If responseSegments Is Nothing OrElse responseSegments.Count = 0 Then
                Await _interactionContext.CreateResponseAsync(InteractionResponseType.ChannelMessageWithSource, New DiscordInteractionResponseBuilder().WithContent("ChatGPT is currently disabled. Please try again later.").AsEphemeral(True))
                Exit Sub
            End If

            Try
                Await _interactionContext.CreateResponseAsync(InteractionResponseType.DeferredChannelMessageWithSource, New DiscordInteractionResponseBuilder().AsEphemeral(True))
                Await _interactionContext.EditResponseAsync(New DiscordWebhookBuilder().WithContent(responseSegments(0)))

                For i = 1 To responseSegments.Count - 1
                    Await _interactionContext.FollowUpAsync(New DiscordFollowupMessageBuilder().WithContent(responseSegments(i)).AsEphemeral(True))
                    Await DelayAsync()
                Next
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("ChatGptInteractionHandler", "DisplaySlashInteractionResponse", Nothing, $"User: {_interactionContext.User.Username}, Question: {question}", ex)
            End Try

            ReportQuestionAsked(question)
        End Sub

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
        Friend Async Function DisplayInteractionResponseAsync() As Task
            Dim channel = _discordInteractionData.Channel
            Dim question = _discordInteractionData.Message
            Dim tokenLimit = GetChatGptTokens(_discordInteractionData.Member)
            Dim responseSegments As List(Of String) = Await RequestChatGptResponse(question, tokenLimit)
            If responseSegments Is Nothing OrElse responseSegments.Count = 0 Then
                Await channel.SendMessageAsync("ChatGPT is currently disabled. Please try again later.")
                Exit Function
            End If
            Try
                For Each segment As String In responseSegments
                    Await channel.SendMessageAsync(segment)
                    Await DelayAsync()
                Next
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("ChatGptInteractionHandler", "DisplayInteractionResponse", _discordInteractionData.Channel, question, ex)
            End Try
        End Function


        ''' <summary>
        ''' Gets the chatGPT tokens for a given Discord member.
        ''' </summary>
        ''' <param name="discordMember">The Discord member to get the chatGPT tokens for.</param>
        ''' <returns>The number of chatGPT tokens for the given Discord member.</returns>
        Private Function GetChatGptTokens(discordMember As DiscordMember) As Integer
            Dim message = _discordInteractionData.Message.Trim()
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
                Return Await Task.FromResult(Of List(Of String))(Nothing)
            End If

            Dim response As String = GetCooldownMessage()
            If response Is Nothing Then
                StartSpamProtection()
                response = Await GetChatResponse(message, tokenLimit)
            End If
            Return SplitMessageIntoSegments(response)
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
            Dim response = GetCooldownMessage()
            If response Is Nothing Then
                StartSpamProtection()
                response = Await GetImageResponse(prompt)
            End If
            Return response
        End Function

        ''' <summary>
        ''' Retrieves a response from the ChatGPT model based on the given question.
        ''' </summary>
        ''' <param name="question">The question or input provided by the user.</param>
        ''' <param name="tokenLimit">The maximum number of tokens to be used in the response.</param>
        ''' <returns>A task representing the asynchronous operation. The task result contains the response from the ChatGPT model as a string.</returns>
        Private Async Function GetChatResponse(question As String, tokenLimit As Integer) As Task(Of String)
            Dim userId = GetUserId()
            Dim userConversation = GetOrCreateConversationHistory(userId)
            Dim chatGptService = InitializeChatGptService()
            Dim isFlagged = Await ShouldModerateMessage(_discordInteractionData.Member, chatGptService, question)

            If isFlagged Then
                Return SnarkyModerationResponse
            End If

            userConversation.AddMessage(New ChatMessage("user", question))

            Dim completionResult As ResponseModels.ChatCompletionCreateResponse
            Try
                Dim request = CreateChatRequest(userConversation.Messages, tokenLimit)
                completionResult = Await chatGptService.ChatCompletion.CreateCompletion(request)
            Catch ex As Exception
                Return HandleChatResponseError(ex, question)
            End Try

            Dim responseText = ProcessChatResponse(completionResult)
            userConversation.AddMessage(New ChatMessage("assistant", responseText))

            Return responseText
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
            Return Await IsQuestionFlagged(chatGptService, question)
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
            Dim moderationResponse = Await chatGptService.Moderation.CreateModeration(New CreateModerationRequest() With {.Input = question})
            Return moderationResponse.Results.First().Flagged
        End Function

        ''' <summary>
        ''' Retrieves or creates a conversation history for a given user.
        ''' </summary>
        ''' <param name="userId">The user's ID.</param>
        ''' <returns>A <see cref="UserConversation"/> object representing the conversation history.</returns>
        Private Shared Function GetOrCreateConversationHistory(userId As String) As UserConversation
            Dim userConversation As UserConversation = Nothing
            If Not ConversationHistories.TryGetValue(userId, userConversation) OrElse userConversation Is Nothing Then
                userConversation = New UserConversation()
                ConversationHistories(userId) = userConversation
            End If

            userConversation.LastInteraction = DateTime.Now

            Return userConversation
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
            ErrorUtils.HandleExceptionMessage("ChatGptInteractionHandler", "HandleChatResponseError", _discordInteractionData.Channel, question, ex)
            Return "Well, isn't that just fantastic? Another failure to add to the pile. Guess what? I'm not your personal assistant, and I sure as hell don't care about your problems. Figure it out on your own."
        End Function

        ''' <summary>
        ''' Processes the chat response.
        ''' </summary>
        ''' <param name="completionResult">The completion result from the ChatGPT model.</param>
        ''' <returns>
        ''' The processed chat response.
        ''' </returns>
        Private Shared Function ProcessChatResponse(completionResult As ResponseModels.ChatCompletionCreateResponse) As String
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
        ''' <remarks>
        ''' This method sends a request to the OpenAI Image service to generate an image based on the provided prompt.
        ''' If the request is successful, it returns the URL(s) of the generated image(s); otherwise, it returns an empty string.
        ''' </remarks>
        Private Shared Async Function GetImageResponse(prompt As String) As Task(Of String)
            Dim chatGptService = InitializeChatGptService()
            Dim completionResult = Await chatGptService.Image.CreateImage(CreateImageRequest(prompt))

            If completionResult.Successful Then
                Return String.Join(Environment.NewLine, completionResult.Results.[Select](Function(r) r.Url))
            Else
                Return $"{completionResult.Error.Code}: {completionResult.Error.Message}"
            End If
        End Function

        ''' <summary>
        ''' Initializes and returns an instance of the OpenAI service for the ChatGPT model.
        ''' </summary>
        ''' <returns>An instance of the OpenAI service for the ChatGPT model.</returns>
        Private Shared Function InitializeChatGptService() As OpenAIService
            Dim apiKey = AppConfig.BotConfiguration.ChatGptApiKey
            Dim chatGptService = New OpenAIService(New OpenAiOptions() With {.ApiKey = apiKey})
            Return chatGptService
        End Function

        ''' <summary>
        ''' Creates a request object for sending to the ChatGPT model.
        ''' </summary>
        ''' <param name="messages">The list of chat messages for the conversation context.</param>
        ''' <param name="tokenLimit">The maximum number of tokens to be used in the response.</param>
        ''' <returns>The request object for ChatGPT model completion.</returns>
        ''' <remarks>
        ''' This method creates a request object for sending to the OpenAI ChatGPT model.
        ''' It constructs a ChatCompletionCreateRequest object with the provided messages, model settings, and completion parameters.
        ''' </remarks>
        Private Shared Function CreateChatRequest(messages As IList(Of ChatMessage), tokenLimit As Integer) As ChatCompletionCreateRequest
            Return New ChatCompletionCreateRequest() With {
                    .Messages = messages,
                    .Model = Models.Gpt_4o_mini_2024_07_18,
                    .Temperature = 0.5F,
                    .MaxTokens = tokenLimit,
                    .N = 1
                }
        End Function

        ''' <summary>
        ''' Retrieves the user ID from either the interaction context or the Discord interaction data.
        ''' </summary>
        ''' <returns>The user ID as a string.</returns>
        ''' <exception cref="Exception">Thrown when the user ID is not available in both contexts.</exception>
        Private Function GetUserId() As String
            If _interactionContext IsNot Nothing AndAlso _interactionContext.User IsNot Nothing Then
                Return _interactionContext.User.Id.ToString()
            ElseIf _discordInteractionData IsNot Nothing AndAlso _discordInteractionData.Member IsNot Nothing Then
                Return _discordInteractionData.Member.Id.ToString()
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
        ''' <remarks>
        ''' This method constructs a request object for sending to the OpenAI DALL-E model to generate images.
        ''' It creates an ImageCreateRequest object with the provided prompt, model settings, and image generation parameters.
        ''' </remarks>
        Private Shared Function CreateImageRequest(prompt As String, Optional hdQuality As Boolean = False) As ImageCreateRequest
            Dim quality As String = If(hdQuality, "hd", DefaultQuality)
            Return New ImageCreateRequest With {
                    .Prompt = prompt,
                    .N = 1,
                    .Size = StaticValues.ImageStatics.Size.Size1024,
                    .ResponseFormat = StaticValues.ImageStatics.ResponseFormat.Url,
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
        ''' Asynchronously delays the current task by <see cref="DelayMilliseconds"/> milliseconds.
        ''' </summary>
        ''' <returns>A task that represents the asynchronous delay operation.</returns>
        Private Shared Async Function DelayAsync() As Task
            Await Task.Delay(DelayMilliseconds)
        End Function

        ''' <summary>
        ''' Initializes <see cref="SpamProtection" /> mechanism with a specified interval.
        ''' </summary>
        Private Shared Sub StartSpamProtection()
            _spamProtection = New SpamProtection(100)
            _spamProtection.StartProtection()
        End Sub

        ''' <summary>
        ''' Disposes of <see cref="SpamProtection" /> resources when the connection is established.
        ''' </summary>
        ''' <param name="sender">The control/object that raised the event.</param>
        ''' <param name="e">The event arguments.</param>
        Private Shared Sub ConnectedTimeStamp(sender As Object, e As EventArgs) Handles _spamProtection.TimeStamp
            _spamProtection.Dispose()
            _spamProtection = Nothing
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
        ''' Checks if the system is on cooldown, preventing too frequent requests.
        ''' </summary>
        ''' <returns>A message indicating whether the system is on cooldown.</returns>
        Private Shared Function GetCooldownMessage() As String
            Dim message As String = Nothing

            If _spamProtection IsNot Nothing Then
                message = "My AI intelligence is having a break for now."
            End If

            Return message
        End Function
    End Class
End Namespace

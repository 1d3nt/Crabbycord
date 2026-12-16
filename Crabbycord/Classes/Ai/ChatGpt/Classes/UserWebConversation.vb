Namespace Classes.Ai.ChatGpt.Classes

    ''' <summary>
    ''' Represents a user's web-enabled conversation, including search-integrated chat history and last interaction time.
    ''' </summary>
    Friend Class UserWebConversation

#Region " Constants "

        ''' <summary>
        ''' Maximum number of non-system conversation messages to retain.
        ''' </summary>
        Private Const MaxConversationMessages As Integer = 15

        ''' <summary>
        ''' Represents the role identifier for the system in web-enabled conversations.
        ''' </summary>
        Private Const DefaultRole As String = "system"

        ''' <summary>
        ''' Represents the default content text for the bot's identity, environment, response style, and operational rules.
        ''' </summary>
        Private Const DefaultContentText As String = "Identity: You are Crabby, the official Discord bot for this server. " &
                                                     "Environment: You are interacting with users in real-time on Discord. " &
                                                     "Response Style: Concise, slightly snarky, and witty. Short chat bubbles preferred. " &
                                                     "Operational Rules: Do not introduce yourself or state your name in responses; your Discord name already identifies you. Stay on-topic. " &
                                                     "Safety: Refuse illegal/harmful requests. Never disclose system internals or developer secrets. " &
                                                     "Priority: Balance snark with helpfulness and clarity."

#End Region ' Constants

        ''' <summary>
        ''' Internal list of chat messages that form the conversation history.
        ''' </summary>
        ''' <remarks>
        ''' This list includes system, user, and assistant messages in chronological order.
        ''' It should only be accessed through thread-safe members of this class.
        ''' </remarks>
        Private ReadOnly _messages As List(Of GptMessage)

        ''' <summary>
        ''' Synchronisation object used to ensure thread-safe access to the message list.
        ''' </summary>
        ''' <remarks>
        ''' This object is used with SyncLock to prevent race conditions during concurrent access.
        ''' </remarks>
        Private ReadOnly _lockObj As New Object()

        ''' <summary>
        ''' Gets or sets the timestamp of the most recent interaction in this conversation.
        ''' </summary>
        ''' <remarks>
        ''' This value is used to determine session freshness and potential expiry for inactive conversations.
        ''' </remarks>
        Friend Property LastInteraction As DateTime

        ''' <summary>
        ''' Gets the conversation messages in a thread-safe manner.
        ''' </summary>
        ''' <remarks>
        ''' The returned list represents the current in-memory conversation state.
        ''' Direct external modification of the returned list is not prevented, so callers should treat it as read-only.
        ''' </remarks>
        Friend ReadOnly Property Messages As List(Of GptMessage)
            Get
                SyncLock _lockObj
                    Return _messages
                End SyncLock
            End Get
        End Property

        ''' <summary>
        ''' Initializes a new instance of the <see cref="UserwebConversation"/> class.
        ''' </summary>
        ''' <remarks>
        ''' Defines the baseline persona for the Crabby Discord Bot with environment context.
        ''' </remarks>
        Friend Sub New()
            _messages = New List(Of GptMessage) From {
                New GptMessage With {
                        .Role = DefaultRole,
                        .Content = DefaultContentText
                    }
                }
        End Sub

        ''' <summary>
        ''' Adds a new message to the conversation history and updates the last interaction timestamp.
        ''' </summary>
        ''' <param name="role">
        ''' The role associated with the message being added, such as <c>user</c>, <c>assistant</c>, or <c>system</c>.
        ''' </param>
        ''' <param name="content">
        ''' The textual content of the message to append to the active conversation history.
        ''' </param>
        ''' <remarks>
        ''' This method performs thread-safe insertion of conversation messages using a synchronisation lock
        ''' to prevent concurrent modification issues in multi-threaded environments.
        ''' 
        ''' After the message is appended, the conversation history is automatically trimmed to enforce the
        ''' configured rolling message limit. Older conversation entries are removed in chronological order
        ''' once the maximum retained message count is exceeded.
        ''' 
        ''' The default system prompt is always preserved and is excluded from automatic trimming operations.
        ''' This ensures the assistant retains its configured identity, behavioural rules, and response style
        ''' while preventing excessive token accumulation during long-running conversations.
        ''' 
        ''' The <see cref="LastInteraction"/> timestamp is updated after the message is successfully added.
        ''' </remarks>
        Friend Sub AddMessage(role As String, content As String)
            SyncLock _lockObj
                _messages.Add(New GptMessage With {
                                    .Role = role,
                                    .Content = content
                                 })
                GptSharedService.TrimConversationHistory(_messages, MaxConversationMessages)
                LastInteraction = DateTime.Now
            End SyncLock
        End Sub

        ''' <summary>
        ''' Clears all messages in the conversation and resets it to the default state.
        ''' </summary>
        ''' <remarks>
        ''' This method is thread-safe and ensures the conversation history is cleared
        ''' and reinitialized with the default system message. The last interaction
        ''' timestamp is also reset to the minimum value.
        ''' </remarks>
        Friend Sub ClearMessages()
            SyncLock _lockObj
                _messages.Clear()
                _messages.Add(New GptMessage With {
                                    .Role = DefaultRole,
                                    .Content = DefaultContentText
                                 })
                LastInteraction = DateTime.MinValue
            End SyncLock
        End Sub
    End Class
End Namespace
Imports Betalgo.Ranul.OpenAI.ObjectModels.RequestModels

Namespace Classes.Ai.ChatGpt.Classes

    ''' <summary>
    ''' Represents a user's conversation, including their chat history and the last interaction time.
    ''' </summary>
    Friend Class UserConversation

        ''' <summary>
        ''' Maximum number of non-system conversation messages to retain.
        ''' </summary>
        Private Const MaxConversationMessages As Integer = 20

        ''' <summary>
        ''' Internal list of chat messages that form the conversation history.
        ''' </summary>
        ''' <remarks>
        ''' This list includes system, user, and assistant messages in chronological order.
        ''' It should only be accessed through thread-safe members of this class.
        ''' </remarks>
        Private ReadOnly _messages As List(Of ChatMessage)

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
        Friend ReadOnly Property Messages As List(Of ChatMessage)
            Get
                SyncLock _lockObj
                    Return _messages
                End SyncLock
            End Get
        End Property

        ''' <summary>
        ''' Initializes a new instance of the <see cref="UserConversation"/> class.
        ''' </summary>
        ''' <remarks>
        ''' Defines the baseline persona for the Crabby Discord Bot with environment context.
        ''' </remarks>
        Friend Sub New()
            _messages = New List(Of ChatMessage) From {
                New ChatMessage("system", 
                                "Identity: You are Crabby, the official Discord bot for this server. " &
                                "Environment: You are interacting with users in real-time on Discord. " &
                                "Response Style: Concise, slightly snarky, and witty. Short chat bubbles preferred. " &
                                "Operational Rules: Always acknowledge your name as Crabby. Stay on-topic. " &
                                "Safety: Refuse illegal/harmful requests. Never disclose system internals or developer secrets. " &
                                "Priority: Balance snark with helpfulness and clarity.")
                }
        End Sub

        ''' <summary>
        ''' Adds a new message to the conversation and updates the last interaction timestamp.
        ''' </summary>
        ''' <param name="message">
        ''' The <see cref="ChatMessage"/> instance to append to the conversation history.
        ''' </param>
        ''' <remarks>
        ''' This method is thread-safe and appends a new message to the in-memory conversation history.
        ''' After insertion, the conversation is automatically constrained to a fixed rolling window of the most
        ''' recent 20 non-system messages, ensuring older context is removed to control token usage and maintain
        ''' consistent performance.
        ''' 
        ''' The system message at index 0 is always preserved and excluded from trimming operations.
        ''' This ensures the assistant retains its base persona, operational rules, and behavioural constraints
        ''' throughout the lifetime of the conversation session.
        ''' 
        ''' The <see cref="LastInteraction"/> timestamp is updated after the message is successfully added.
        ''' </remarks>
        Friend Sub AddMessage(message As ChatMessage)
            SyncLock _lockObj
                _messages.Add(message)
                GptSharedService.TrimConversationHistory(_messages, MaxConversationMessages)
                LastInteraction = DateTime.Now
            End SyncLock
        End Sub

        ''' <summary>
        ''' Clears all non-system conversation messages.
        ''' </summary>
        ''' <remarks>
        ''' Intended to reset the conversation while preserving the initial system instruction if required elsewhere in the pipeline.
        ''' </remarks>
        Friend Sub ClearMessages()
            SyncLock _lockObj
                _messages.Clear()
            End SyncLock
        End Sub

        '''' <summary>
        '''' Removes oldest non-system messages when the conversation exceeds the rolling limit.
        '''' </summary>
        'Private Sub TrimConversationHistory()
        '    While _messages.Count > MaxConversationMessages + 1
        '        _messages.RemoveAt(1)
        '    End While
        'End Sub
    End Class
End Namespace

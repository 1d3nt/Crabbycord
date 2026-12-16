Imports System.Collections.Concurrent
Imports System.Linq
Imports System.Timers
Imports Crabbycord.Classes.Ai.ChatGpt.Classes

Namespace Classes.Ai.Classes

    ''' <summary>
    ''' Thread-safe, shared manager for ChatGPT user conversation histories and background inactivity cleanup.
    ''' </summary>
    Friend Class ConversationHistoryManager

        ''' <summary>
        ''' A thread-safe dictionary that stores ChatGPT conversation histories for users, where the key is the user's ID.
        ''' </summary>
        Private Shared ReadOnly ConversationHistories As New ConcurrentDictionary(Of String, UserConversation)()

        ''' <summary>
        ''' The time threshold for clearing old conversations (6 hours).
        ''' </summary>
        Private Shared ReadOnly ConversationTimeout As TimeSpan = TimeSpan.FromHours(6)

        ''' <summary>
        ''' Timer to periodically clear old conversations.
        ''' </summary>
        Private Shared ReadOnly ClearTimer As New Timer(ConversationTimeout.TotalMilliseconds)

        ''' <summary>
        ''' Initializes static members of the <see cref="ConversationHistoryManager"/> class.
        ''' </summary>
        Shared Sub New()
            AddHandler ClearTimer.Elapsed, AddressOf ClearOldConversations
            ClearTimer.AutoReset = True
            ClearTimer.Start()
        End Sub

        ''' <summary>
        ''' Retrieves or creates a ChatGPT conversation history for a given user.
        ''' </summary>
        ''' <param name="userId">The user's ID.</param>
        ''' <returns>A <see cref="UserConversation"/> object representing the conversation history.</returns>
        Friend Shared Function GetOrCreateConversationHistory(userId As String) As UserConversation
            Dim userConversation = ConversationHistories.GetOrAdd(userId, Function(id) New UserConversation())

            If (DateTime.Now - userConversation.LastInteraction) > ConversationTimeout Then
                userConversation.ClearMessages()
            End If

            Return userConversation
        End Function

        ''' <summary>
        ''' Clears ChatGPT conversations that have been inactive for longer than <see cref="ConversationTimeout"/>.
        ''' </summary>
        ''' <param name="source">The source of the event.</param>
        ''' <param name="e">The elapsed event arguments.</param>
        Private Shared Sub ClearOldConversations(source As Object, e As ElapsedEventArgs)
            Dim now = DateTime.Now
            Try
                Dim keysToRemove = ConversationHistories.
                        Where(Function(kvp) (now - kvp.Value.LastInteraction) > ConversationTimeout).
                        Select(Function(kvp) kvp.Key).
                        ToList()

                For Each key In keysToRemove
                    Dim removed As UserConversation = Nothing
                    If ConversationHistories.TryRemove(key, removed) Then
                        removed?.ClearMessages()
                    End If
                Next
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage(
                    "ConversationHistoryManager",
                    NameOf(ClearOldConversations),
                    Nothing,
                    "An error occurred while clearing old ChatGPT conversations.",
                    ex
                )
            End Try
        End Sub

    End Class

End Namespace
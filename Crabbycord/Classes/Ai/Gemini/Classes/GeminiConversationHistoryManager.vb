Imports System.Collections.Concurrent
Imports System.Timers

Namespace Classes.Ai.Gemini.Classes

    ''' <summary>
    ''' Thread-safe, shared manager for Gemini user conversation histories and background inactivity cleanup.
    ''' </summary>
    Friend Class GeminiConversationHistoryManager

        ''' <summary>
        ''' A thread-safe dictionary that stores Gemini conversation histories for users, where the key is the user's ID.
        ''' </summary>
        Private Shared ReadOnly GeminiUserConversations As New ConcurrentDictionary(Of String, GeminiUserConversation)()

        ''' <summary>
        ''' The time threshold for clearing old conversations (6 hours).
        ''' </summary>
        Private Shared ReadOnly ConversationTimeout As TimeSpan = TimeSpan.FromHours(6)

        ''' <summary>
        ''' Timer to periodically clear old conversations.
        ''' </summary>
        Private Shared ReadOnly ClearTimer As New Timer(ConversationTimeout.TotalMilliseconds)

        ''' <summary>
        ''' Initializes static members of the <see cref="GeminiConversationHistoryManager"/> class.
        ''' </summary>
        Shared Sub New()
            AddHandler ClearTimer.Elapsed, AddressOf ClearOldConversations
            ClearTimer.AutoReset = True
            ClearTimer.Start()
        End Sub

        ''' <summary>
        ''' Retrieves or creates a Gemini conversation history for a given user.
        ''' </summary>
        ''' <param name="userId">The user's ID.</param>
        ''' <returns>A <see cref="GeminiUserConversation"/> object representing the user's Gemini conversation history.</returns>
        Friend Shared Function GetOrCreateConversationHistory(userId As String) As GeminiUserConversation
            Dim userConversation = GeminiUserConversations.GetOrAdd(userId, Function(id) New GeminiUserConversation())

            If (DateTime.Now - userConversation.LastInteraction) > ConversationTimeout Then
                userConversation.ClearMessages()
            End If

            Return userConversation
        End Function

        ''' <summary>
        ''' Clears Gemini conversations that have been inactive for longer than <see cref="ConversationTimeout"/>.
        ''' </summary>
        ''' <param name="source">The source of the event.</param>
        ''' <param name="e">The elapsed event arguments.</param>
        Private Shared Sub ClearOldConversations(source As Object, e As ElapsedEventArgs)
            Dim now = DateTime.Now
            Try
                Dim keysToRemove = GeminiUserConversations.
                        Where(Function(kvp) (now - kvp.Value.LastInteraction) > ConversationTimeout).
                        Select(Function(kvp) kvp.Key).
                        ToList()

                For Each key In keysToRemove
                    Dim removed As GeminiUserConversation = Nothing
                    If GeminiUserConversations.TryRemove(key, removed) Then
                        removed?.ClearMessages()
                    End If
                Next
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage(
                    "GeminiConversationHistoryManager",
                    NameOf(ClearOldConversations),
                    Nothing,
                    "An error occurred while clearing old Gemini conversations.",
                    ex
                )
            End Try
        End Sub

    End Class

End Namespace
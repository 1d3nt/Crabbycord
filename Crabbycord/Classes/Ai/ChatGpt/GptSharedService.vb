Namespace Classes.Ai.ChatGpt

    ''' <summary>
    ''' Provides shared utilities for managing ChatGPT conversation history.
    ''' </summary>
    ''' <remarks>
    ''' This service contains only structural helpers that operate on message lists.
    ''' It does not depend on message implementations such as ChatMessage or GptMessage.
    ''' </remarks>
    Friend MustInherit Class GptSharedService

        ''' <summary>
        ''' Trims a conversation history to a fixed rolling window while preserving the system message at index 0.
        ''' </summary>
        ''' <typeparam name="T">
        ''' The message type contained in the conversation list.
        ''' No assumptions are made about the structure of this type.
        ''' </typeparam>
        ''' <param name="messages">
        ''' The conversation message list to trim.
        ''' Index 0 is assumed to be the system message and is never removed.
        ''' </param>
        ''' <param name="maxMessages">
        ''' The maximum number of non-system messages to retain.
        ''' </param>
        ''' <remarks>
        ''' This method enforces a rolling window strategy by removing the oldest messages
        ''' starting from index 1 when the total number of messages exceeds the configured limit.
        ''' 
        ''' The system message at index 0 is always preserved.
        ''' This method does not inspect or depend on message content or structure.
        ''' </remarks>
        Friend Shared Sub TrimConversationHistory(Of T)(
                                                        messages As List(Of T),
                                                        maxMessages As Integer)

            If messages Is Nothing OrElse messages.Count <= 1 Then
                Return
            End If

            While messages.Count > maxMessages + 1
                messages.RemoveAt(1)
            End While
        End Sub
    End Class
End Namespace
Imports System.Collections.Generic

Namespace Classes.Ai.Gemini.Classes

    ''' <summary>
    ''' Manages the conversation message history for a Gemini user session.
    ''' </summary>
    Friend Class GeminiUserConversation

        ''' <summary>
        ''' Gets the list of Gemini chat messages in the current conversation.
        ''' </summary>
        Friend ReadOnly Property Messages As New List(Of GeminiChatMessage)()

        ''' <summary>
        ''' Gets the timestamp of the last interaction in this conversation.
        ''' </summary>
        Friend Property LastInteraction As DateTime = DateTime.Now

        ''' <summary>
        ''' Adds a new <see cref="GeminiChatMessage"/> to the conversation history.
        ''' </summary>
        ''' <param name="message">The message to append.</param>
        Friend Sub AddMessage(message As GeminiChatMessage)
            Messages.Add(message)
            LastInteraction = DateTime.Now
        End Sub

        ''' <summary>
        ''' Clears all messages from the conversation history and resets the timestamp.
        ''' </summary>
        Friend Sub ClearMessages()
            Messages.Clear()
            LastInteraction = DateTime.Now
        End Sub

    End Class

End Namespace
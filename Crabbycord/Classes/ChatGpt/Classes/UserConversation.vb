Imports Betalgo.Ranul.OpenAI.ObjectModels.RequestModels

Namespace Classes.ChatGpt.Classes

    ''' <summary>
    ''' Represents a user's conversation, including their chat history and the last interaction time.
    ''' </summary>
    Friend Class UserConversation

        ''' <summary>
        ''' Gets or sets the list of chat messages for the user.
        ''' </summary>
        Friend Property Messages As List(Of ChatMessage)

        ''' <summary>
        ''' Gets or sets the last time the user interacted.
        ''' </summary>
        Friend Property LastInteraction As DateTime

        ''' <summary>
        ''' Initializes a new instance of the <see cref="UserConversation"/> class.
        ''' </summary>
        Friend Sub New()
            Messages = New List(Of ChatMessage) From {
                    New ChatMessage("system", "You are a helpful assistant.")
                }
            LastInteraction = DateTime.Now
        End Sub

        ''' <summary>
        ''' Adds a new message to the conversation and updates the last interaction time.
        ''' </summary>
        ''' <param name="message">The message to add to the conversation.</param>
        Friend Sub AddMessage(message As ChatMessage)
            Messages.Add(message)
            UpdateLastInteraction()
        End Sub

        ''' <summary>
        ''' Updates the last interaction time to the current time.
        ''' </summary>
        Private Sub UpdateLastInteraction()
            LastInteraction = DateTime.Now
        End Sub

        ''' <summary>
        ''' Clears the conversation history.
        ''' </summary>
        Friend Sub ClearMessages()
            Messages.Clear()
        End Sub
    End Class
End Namespace

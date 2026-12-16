Namespace Classes.BotResponses.Messages

    ''' <summary>
    ''' Provides responses used by the bot when a message is deleted.
    ''' </summary>
    ''' <remarks>
    ''' This class contains predefined responses that the bot will use to acknowledge the deletion of a message.
    ''' These responses add a touch of humor and personalization by including the user's name or identifier.
    ''' </remarks>
    Friend MustInherit Class DeletedMessages

        ''' <summary>
        ''' Gets the array of responses the bot will use when a message is deleted.
        ''' </summary>
        ''' <remarks>
        ''' The responses include placeholders for inserting the user's name or identifier, making the bot's interactions more engaging and personalized.
        ''' </remarks>
        Friend Shared ReadOnly Property MessageDeletedMessagesValues As String() =
            {
                "Deleting line 97 **{0}**?",
                "I see **{0}** is creating their own social media experience",
                "**{0}** messing up the search again!",
                "Caught you there **{0}**"
            }
    End Class
End Namespace

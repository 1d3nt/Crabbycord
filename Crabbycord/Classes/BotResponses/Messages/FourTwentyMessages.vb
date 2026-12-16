Namespace Classes.BotResponses.Messages

    ''' <summary>
    ''' Contains predefined messages for the 4:20 announcements.
    ''' </summary>
    ''' <remarks>
    ''' This class provides a collection of messages that the bot can use to make 4:20 announcements. 
    ''' These messages are intended to add a humorous and engaging element to the bot's interactions with users.
    ''' </remarks>
    Friend MustInherit Class FourTwentyMessages

        ''' <summary>
        ''' Gets an array of messages for the 4:20 announcements.
        ''' </summary>
        ''' <remarks>
        ''' The messages in this array are used by the bot to announce 4:20. 
        ''' They include humorous and lighthearted content to enhance user engagement.
        ''' </remarks>
        Friend Shared ReadOnly Property FourTwentyMessagesValues As String() =
            {
                "Don't know about you guys but it's probably not **4:20** but crabby is about to blaze this to high heaven <:spliff:452226208239976449>"
            }
    End Class
End Namespace

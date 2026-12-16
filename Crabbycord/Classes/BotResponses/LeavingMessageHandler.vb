Namespace Classes.BotResponses

    ''' <summary>
    ''' The LeavingMessageHandler class is responsible for managing the bot's responses when specific keywords 
    ''' related to leaving, sleeping, or nighttime are detected in a Discord message.
    ''' It creates a random response based on these keywords and sends it to the channel.
    ''' </summary>
    ''' <remarks>
    ''' This class includes methods to handle detecting specific keywords (e.g., "leaves", "sleeps", "night"), 
    ''' create a random response relevant to those keywords, and send the response to the Discord channel.
    ''' It is crucial for managing the bot's interactions with users in the Discord server based on the content of their messages.
    ''' </remarks>
    Friend MustInherit Class LeavingMessageHandler

        ''' <summary>
        ''' Creates a random response and relays that to the channel mentioned in.
        ''' </summary>
        ''' <param name="discordChannel">Represents a discord channel.</param>
        ''' <param name="member">The member who is leaving.</param>
        Friend Shared Async Sub MentionedAsync(discordChannel As DiscordChannel, member As String)
            Dim channel = discordChannel
            Dim message = CreateRandomMessage(member)
            Await SimulateDelayedResponse()
            Await MessageSender.SendMessageToChannelAsync("LeavingMessageHandler", channel, message)
        End Sub

        ''' <summary>
        ''' Creates a random message mentioning the specified member.
        ''' </summary>
        ''' <param name="member">The member who is leaving.</param>
        ''' <returns>Returns a string representing the message.</returns>
        Private Shared Function CreateRandomMessage(member As String) As String
            Dim leavingMessageTemplate = Messages.LeavingMessages.LeavingMessagesValues.ChooseRandom()
            Dim leavingMessage = String.Format(leavingMessageTemplate, member)
            Return leavingMessage
        End Function
    End Class
End Namespace

Namespace Classes.BotResponses

    ''' <summary>
    ''' The RageMentionHandler class is responsible for managing the bot's responses when a member is mentioned in a rage context in a Discord channel.
    ''' It creates a random response mentioning the member and sends it to the channel.
    ''' </summary>
    ''' <remarks>
    ''' This class includes methods to handle rage mentions, create a random rage message, 
    ''' and send the message to the Discord channel. 
    ''' It is crucial for managing the bot's interactions with users in the Discord server.
    ''' </remarks>
    Friend MustInherit Class RageMentionHandler

        ''' <summary>
        ''' Creates a random response and relays that to the channel mentioned in.
        ''' </summary>
        ''' <param name="discordChannel">Represents a discord channel.</param>
        ''' <param name="member">Represents a discord member</param>
        Friend Shared Async Sub Mentioned(discordChannel As DiscordChannel, member As String)
            Await SimulateDelayedResponse()
            Dim channel = discordChannel
            Dim message = CreateRandomMessage(member)
            Await MessageSender.SendMessageToChannelAsync("RageMentionHandler", channel,message)
        End Sub

        ''' <summary>
        ''' Creates a random message mentioning the specified member.
        ''' </summary>
        ''' <param name="member">The member who is mentioned.</param>
        ''' <returns>Returns a string representing the message.</returns>
        Private Shared Function CreateRandomMessage(member As String) As String
            Dim rageMessageTemplate = Messages.RageMessages.RageMessagesValues.ChooseRandom()
            Dim rageMessage = String.Format(rageMessageTemplate, member)
            Return rageMessage
        End Function
    End Class
End Namespace

Namespace Classes.BotResponses

    ''' <summary>
    ''' The BotMentionedHandler class is responsible for managing the bot's responses when it is mentioned in a Discord channel.
    ''' It checks the message and if it does not start with "crabby", a random response is sent to the channel.
    ''' </summary>
    ''' <remarks>
    ''' This class includes methods to handle bot mentions, check if the message is intended for the bot, 
    ''' create a random message, and send the message to the Discord channel. 
    ''' It is crucial for managing the bot's interactions with users in the Discord server.
    ''' </remarks>
    Friend MustInherit Class BotMentionedHandler

        ''' <summary>
        ''' Sends a random response to a specified Discord channel if the message does not start with "crabby".
        ''' </summary>
        ''' <param name="discordChannel">The Discord channel to send the message to.</param>
        ''' <param name="discordMessage">The message to check.</param>
        Friend Async Shared Sub RespondToBotMentionAsync(discordChannel As DiscordChannel, discordMessage As String)
            If IsNotMessageForBot(discordMessage) Then
                Await SimulateDelayedResponse()
                Await SendRandomMessageAsync(discordChannel)
            End If
        End Sub
        ''' <summary>
        ''' Checks if the message is not intended for the bot.
        ''' </summary>
        ''' <param name="message">The message to check.</param>
        Private Shared Function IsNotMessageForBot(message As String) As Boolean
            Return Not message.StartsWith("crabby", StringComparison.CurrentCultureIgnoreCase)
        End Function

        ''' <summary>
        ''' Sends a random message to the specified Discord channel.
        ''' </summary>
        ''' <param name="discordChannel">The Discord channel to send the message to.</param>
        Private Async Shared Function SendRandomMessageAsync(discordChannel As DiscordChannel) As Task
            Dim message = CreateRandomMessage()
            Await MessageSender.SendMessageToChannelAsync("BotMentionedHandler",discordChannel, message)
        End Function

        ''' <summary>
        ''' Creates a random message mentioning the specified member.
        ''' </summary>
        ''' <returns>Returns a string representing the message.</returns>
        Private Shared Function CreateRandomMessage() As String
            Dim botMentionedMessage = Messages.BotMentionedMessages.BotMentionedMessagesValues.ChooseRandom
            Return botMentionedMessage
        End Function
    End Class
End Namespace
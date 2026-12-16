Namespace Classes.BotResponses

    ''' <summary>
    ''' Handles greetings messages when the bot is mentioned.
    ''' </summary>
    Friend MustInherit Class BotGreetingsMessagesHandler

        ''' <summary>
        ''' Sends a random greeting message to the specified Discord channel.
        ''' </summary>
        ''' <param name="discordChannel">The Discord channel to send the greeting message to.</param>
        Friend Shared Async Sub GreetingsMentionedAsync(discordChannel As DiscordChannel)
            Await SimulateDelayedResponse()

            Dim message = CreateRandomMessage()
            Await MessageSender.SendMessageToChannelAsync("BotGreetingsMessagesHandler", discordChannel, message)
        End Sub

        ''' <summary>
        ''' Creates a random message mentioning the specified member.
        ''' </summary>
        ''' <returns>Returns a string representing the message.</returns>
        Private Shared Function CreateRandomMessage() As String
            Dim greetingsMessage = Messages.BotGreetingsMessages.HelloMessagesValues.ChooseRandom()
            Return greetingsMessage
        End Function
    End Class
End Namespace

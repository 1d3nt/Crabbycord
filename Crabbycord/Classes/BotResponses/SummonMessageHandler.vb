Namespace Classes.BotResponses

    ''' <summary>
    ''' The SummonMessageHandler class is responsible for managing the bot's responses when a summon command is issued in a Discord channel.
    ''' It creates a summon message with the specified string and sends it to the channel.
    ''' </summary>
    ''' <remarks>
    ''' This class includes methods to handle summon commands, create a summon message, 
    ''' and send the message to the Discord channel. 
    ''' It is crucial for managing the bot's interactions with users in the Discord server.
    ''' </remarks>
    Friend Class SummonMessageHandler

        ''' <summary>
        ''' Sends a message to the channel with an uppercase equivalent of the current string.
        ''' </summary>
        ''' <param name="discordChannel">Represents a discord channel.</param>
        ''' <param name="message">The message to be sent.</param>
        Friend Shared Async Sub Summoned(discordChannel As DiscordChannel, message As String)
            Dim channel = discordChannel
            Dim summonMessage = CreateSummonMessage(message)
            Await MessageSender.SendMessageToChannelAsync("SummonMessageHandler", channel, summonMessage)
        End Sub

        ''' <summary>
        ''' Creates a summon message with the specified string.
        ''' </summary>
        ''' <param name="message">The message to be included in the summon message.</param>
        ''' <returns>Returns a string representing the summon message.</returns>
        Private Shared Function CreateSummonMessage(message As String) As String
            Return $"{message} {message} {message} {message} {message} {message} COME TO ME"
        End Function
    End Class
End Namespace

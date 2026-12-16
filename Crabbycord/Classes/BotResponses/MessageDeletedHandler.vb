Namespace Classes.BotResponses

    ''' <summary>
    ''' The MessageDeletedHandler class is responsible for managing the bot's responses when a message is deleted in a Discord channel.
    ''' It creates a random response mentioning the member and sends it to the channel.
    ''' </summary>
    ''' <remarks>
    ''' This class includes methods to handle message deletion, create a random message mentioning the member, 
    ''' and send the message to the Discord channel. 
    ''' It is crucial for managing the bot's interactions with users in the Discord server.
    ''' </remarks>
    Friend MustInherit Class MessageDeletedHandler

        ''' <summary>
        ''' Asynchronously creates a random response based on predefined messages and sends it to the specified Discord channel, mentioning a specific member.
        ''' </summary>
        ''' <param name="discordChannel">The Discord channel where the message will be sent.</param>
        ''' <param name="member">The Discord member to be mentioned in the message.</param>
        ''' <returns>Returns a Task representing the asynchronous operation of sending a message.</returns>
        ''' <remarks>
        ''' This method is marked with the JetBrains' <b>UsedImplicitly</b> attribute to suppress 
        ''' the warning from ReSharper. The warning suggests using DiscordUser instead of DiscordMember, 
        ''' but DiscordMember is explicitly required for the functionality of this method.
        ''' </remarks>
        Friend Shared Async Function MentionedAsync(discordChannel As DiscordChannel, member As DiscordMember) As Task
            Dim message = CreateRandomMessage(member)
            Await SimulateDelayedResponse()
            Await MessageSender.SendMessageToChannelAsync("MessageDeletedHandler", discordChannel, message)
        End Function

        ''' <summary>
        ''' Creates a random message mentioning the specified member.
        ''' </summary>
        ''' <param name="member">The Discord member to be mentioned in the message.</param>
        ''' <returns>Returns a string representing the message.</returns>
        ''' <remarks>
        ''' This method is marked with the JetBrains' <b>UsedImplicitly</b> attribute to suppress 
        ''' the warning from ReSharper. The warning suggests using DiscordUser instead of DiscordMember, 
        ''' but DiscordMember is explicitly required for the functionality of this method.
        ''' </remarks>
        Private Shared Function CreateRandomMessage(member As DiscordMember) As String
            Dim deletedMessage = Messages.DeletedMessages.MessageDeletedMessagesValues.ChooseRandom()
            Return String.Format(deletedMessage, member.Mention)
        End Function
    End Class
End Namespace

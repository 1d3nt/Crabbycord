Namespace Classes.BotOutput.UserLastMessageHandler.Classes

    ''' <summary>
    ''' Represents a message sent by a user in a Discord channel.
    ''' </summary>
    Friend Class LastMessageData

        ''' <summary>
        ''' Gets or sets the username of the user who sent the message.
        ''' </summary>
        ''' <value>The username of the user who sent the message.</value>
        Friend Property UserName As String

        ''' <summary>
        ''' Gets or sets the name of the Discord channel where the message was sent.
        ''' </summary>
        ''' <value>The name of the Discord channel where the message was sent.</value>
        Friend Property ChannelName As String

        ''' <summary>
        ''' Gets or sets the content of the message.
        ''' </summary>
        ''' <value>The content of the message.</value>
        Friend Property MessageContent As String

        ''' <summary>
        ''' Gets or sets the date and time when the message was sent.
        ''' </summary>
        ''' <value>The date and time when the message was sent.</value>
        Friend Property DateTime As DateTime

        ''' <summary>
        ''' Gets or sets the URL to the previous message sent by the user in Discord.
        ''' </summary>
        ''' <value>The URL to the previous message sent by the user in Discord.</value>
        Friend Property PreviousDiscordMessageUrl As String
    End Class
End Namespace

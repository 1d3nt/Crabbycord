Namespace Classes.Messaging

    ''' <summary>
    ''' Provides utility methods for sending messages to Discord channels.
    ''' </summary>
    Friend NotInheritable Class MessageSender

        ''' <summary>
        ''' Asynchronously sends a message to the specified Discord channel, with class name specified.
        ''' </summary>
        ''' <param name="className">The name of the class where the error occurred.</param>
        ''' <param name="discordChannel">The Discord channel where the message will be sent.</param>
        ''' <param name="message">The message to be sent.</param>
        ''' <returns>Returns a Task representing the asynchronous operation of sending a message.</returns>
        Friend Shared Async Function SendMessageToChannelAsync(className As String, discordChannel As DiscordChannel, message As String) As Task
            Try
                Await discordChannel.SendMessageAsync(message)
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage(className, "SendMessageToChannelAsync", discordChannel, message, ex)
            End Try
        End Function

        ''' <summary>
        ''' Asynchronously sends a list of messages to the specified Discord channel.
        ''' </summary>
        ''' <param name="className">The name of the class where the error occurred.</param>
        ''' <param name="discordChannel">The Discord channel where the messages will be sent.</param>
        ''' <param name="messages">The list of messages to be sent.</param>
        ''' <returns>Returns a Task representing the asynchronous operation of sending messages.</returns>
        Friend Shared Async Function SendMessagesToChannelAsync(className As String, discordChannel As DiscordChannel, messages As IEnumerable(Of String)) As Task
            For Each message In messages
                Try
                    Await discordChannel.SendMessageAsync(message)
                Catch ex As Exception
                    ErrorUtils.HandleExceptionMessage(className, "SendMessagesToChannelAsync", discordChannel, message, ex)
                End Try
            Next
        End Function

        ''' <summary>
        ''' Asynchronously sends an embed to the specified Discord channel, with class name specified.
        ''' </summary>
        ''' <param name="className">The name of the class where the error occurred.</param>
        ''' <param name="discordChannel">The Discord channel where the embed will be sent.</param>
        ''' <param name="embed">The embed to be sent.</param>
        ''' <returns>Returns a Task representing the asynchronous operation of sending an embed.</returns>
        Friend Shared Async Function SendEmbedToChannelAsync(className As String, discordChannel As DiscordChannel, embed As DiscordEmbed) As Task
            Try
                Await discordChannel.SendMessageAsync(embed:=embed)
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage(className, "", discordChannel, embed.ToString(), ex)
            End Try
        End Function
    End Class
End Namespace

Imports System.Threading

Namespace Classes.BotResponses

    ''' <summary>
    ''' Handles emoji user commands.
    ''' </summary>
    Friend Class EmojiUser

        ''' <summary>
        ''' The pattern for the emoji user command message.
        ''' </summary>
        Private Const EmojiUserMessagePattern As String = "([0-9]+) (.*)"

        ''' <summary>
        ''' The Regex instance to match the emoji user command message.
        ''' </summary>
        Private Shared ReadOnly EmojiUserMessageMatch As New Regex(EmojiUserMessagePattern, RegexOptions.IgnoreCase Or RegexOptions.Compiled)

        ''' <summary>
        ''' A lock used to manage access to a resource, allowing multiple threads for reading or exclusive access for writing.
        ''' </summary>
        Private Shared ReadOnly ReadWriteLock As New ReaderWriterLockSlim()

        ''' <summary>
        ''' Creates and logs an emoji user message.
        ''' </summary>
        ''' <param name="discordChannel">The Discord channel where the message is sent.</param>
        ''' <param name="discordMessageAuthor">The author of the Discord message.</param>
        ''' <param name="message">The message content.</param>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        Friend Shared Async Function CreateEmojiUserMessage(discordChannel As DiscordChannel, discordMessageAuthor As DiscordMember, message As String) As Task
            Dim userMessage = EmojiUserMessageMatch.Match(message)
            Dim memberId = userMessage.Groups(1).Value
            Dim content = FormatContent(memberId, discordMessageAuthor, userMessage.Groups(2).Value)
            WriteToFile(content)
            Await SendConfirmationMessageAsync(discordChannel, discordMessageAuthor)
        End Function

        ''' <summary>
        ''' Formats the content to be written to the file.
        ''' </summary>
        ''' <param name="memberId">The ID of the member.</param>
        ''' <param name="author">The author of the message.</param>
        ''' <param name="message">The message content.</param>
        ''' <returns>The formatted content.</returns>
        Private Shared Function FormatContent(memberId As String, author As DiscordMember, message As String) As String
            Return $"{memberId}|{author.DisplayName}|<@{author.Id}>|{message}|{Date.Now:dd MMM yyyy HH:mm}"
        End Function

        ''' <summary>
        ''' Writes the formatted content to the file.
        ''' </summary>
        ''' <param name="content">The content to be written to the file.</param>
        Private Shared Sub WriteToFile(content As String)
            Dim lines As New List(Of String)(File.ReadAllLines(GetEmojiUserMessageData())) From {
                    content
                    }
            ReadWriteLock.EnterWriteLock()
            Try
                File.WriteAllLines(GetEmojiUserMessageData(), lines)
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("EmojiUser", "WriteToFile", Nothing, $"Failed to write content to file: {GetEmojiUserMessageData()}", ex)
            Finally
                ReadWriteLock.ExitWriteLock()
            End Try
        End Sub

        ''' <summary>
        ''' Sends a confirmation message to the user.
        ''' </summary>
        ''' <param name="discordChannel">The Discord channel where the message is sent.</param>
        ''' <param name="discordMember">The author of the message.</param>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        Private Shared Async Function SendConfirmationMessageAsync(discordChannel As DiscordChannel, discordMember As DiscordMember) As Task
            Dim message = $"Ok {discordMember.DisplayName}..."
            Await MessageSender.SendMessageToChannelAsync("EmojiUser", discordChannel, message)
        End Function
    End Class
End Namespace

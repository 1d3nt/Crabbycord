Imports System.Threading

Namespace Classes.BotResponses

    ''' <summary>
    ''' Manages user messages, including retrieval, deletion, and formatting for display.
    ''' </summary>
    Friend Class UserMessageManager

        ''' <summary>
        ''' Semaphore to control access to the tell.txt file.
        ''' </summary>
        ''' <remarks>
        ''' This semaphore ensures that only one thread can access the file at a time.
        ''' </remarks>
        Private Shared ReadOnly FileAccessSemaphore As New SemaphoreSlim(1)

        ''' <summary>
        ''' Checks to see if there is a saved message for the user.
        ''' </summary>
        ''' <param name="e">Represents arguments for MessageCreateEventArgs event.</param>
        ''' <param name="discordChannel">The Discord channel where the message will be sent.</param>
        Friend Shared Async Function CheckUserMessagesAsync(e As MessageCreateEventArgs, discordChannel As DiscordChannel) As Task
            Await SimulateDelayedResponse()
            Dim authorId = e.Author.Id
            Dim member = Await BotInstance.GetDiscordMemberAsync(authorId)
            Dim filePath = GetTellMessageData()
            Dim allLines As String()

            Await FileAccessSemaphore.WaitAsync()
            Try
                allLines = File.ReadAllLines(filePath)
            Finally
                FileAccessSemaphore.Release()
            End Try

            Dim partitionedMessages = PartitionMessagesByUser(allLines, member.Username)

            Await FileAccessSemaphore.WaitAsync()
            Try
                File.WriteAllLines(filePath, partitionedMessages.remainingMessages)
            Finally
                FileAccessSemaphore.Release()
            End Try

            Await SendUserMessages(discordChannel, partitionedMessages.userMessages)
        End Function

        ''' <summary>
        ''' Partitions the messages by user.
        ''' </summary>
        ''' <param name="allLines">All lines of messages.</param>
        ''' <param name="username">The username to partition by.</param>
        ''' <returns>A structure of user messages and remaining messages.</returns>
        Private Shared Function PartitionMessagesByUser(allLines As String(), username As String) As (userMessages As IEnumerable(Of String), remainingMessages As IEnumerable(Of String))
            Dim userMessages = allLines.Where(Function(line) line.StartsWith(username))
            Dim remainingMessages = allLines.Where(Function(line) Not line.StartsWith(username))
            Return (userMessages, remainingMessages)
        End Function

        ''' <summary>
        ''' Sends the user messages to the Discord channel.
        ''' </summary>
        ''' <param name="discordChannel">The Discord channel to send messages to.</param>
        ''' <param name="userMessages">The user messages to send.</param>
        Private Shared Async Function SendUserMessages(discordChannel As DiscordChannel, userMessages As IEnumerable(Of String)) As Task
            For Each message In userMessages
                Dim messageParts = message.Split(SeparatorValue, StringSplitOptions.RemoveEmptyEntries)
                Dim response = $"{messageParts(3)} wants you to know: **{messageParts(4)}**"
                Await discordChannel.SendMessageAsync(response)
            Next
        End Function
    End Class
End Namespace

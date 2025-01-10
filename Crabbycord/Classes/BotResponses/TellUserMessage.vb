Imports System.Threading


Namespace Classes.BotResponses

    ''' <summary>
    '''     <copyright file="TellUserMessage.vb" company="SimpleCoders">
    '''          Copyright (c) Simple Coders. All rights reserved.  
    '''     </copyright>                                                                
    ''' </summary>
    Friend Class TellUserMessage

        ''' <summary>
        ''' Semaphore to control access to the tell.txt file.
        ''' </summary>
        ''' <remarks>
        ''' This semaphore ensures that only one thread can access the file at a time.
        ''' </remarks>
        Private Shared ReadOnly FileAccessSemaphore As New SemaphoreSlim(1)

        ''' <summary>
        ''' The tell user command message pattern.
        ''' </summary>
        Private Const TellUserMessagePattern As String = "([0-9]{18})\> ?(.*)"

        ''' <summary>
        ''' The tell user command message instance.
        ''' </summary>
        Private Shared ReadOnly TellUserMessageMatch As New Regex(TellUserMessagePattern, RegexOptions.IgnoreCase Or RegexOptions.Compiled)

        ''' <summary>
        ''' Sends a message to the channel with an uppercase equivalent of the current string.
        ''' </summary>
        ''' <param name="discordChannel">Represents a discord channel.</param>
        ''' <param name="discordMessageAuthor">Represents a discord member.</param>
        ''' <param name="message">The message that needs to be repeated.</param>
        Friend async Shared Sub CreateUserTellMessage(discordChannel As DiscordChannel, discordMessageAuthor As DiscordMember, message As String)
            Dim channel = discordChannel
            Dim author = discordMessageAuthor
            Dim userMessage = TellUserMessageMatch.Match(message)
            Dim memberIdString = userMessage.Groups(1).Value
            Dim memberId As ULong

            If Not String.IsNullOrEmpty(memberIdString) AndAlso ULong.TryParse(memberIdString, memberId) Then
                Dim member = Await BotInstance.GetDiscordMemberAsync(memberId)
                Dim content = $"{member.Username}|<@{member.Id}>|{author.DisplayName}|<@{author.Id}>|{GetMessageContent(userMessage.Groups(2).Value)}|{Date.Now:dd MMM yyyy HH:mm}"
                Dim q As String()

                FileAccessSemaphore.Wait()
                Try
                    q = File.ReadAllLines(GetTellMessageData())
                Finally
                    FileAccessSemaphore.Release()
                End Try

                Dim lines As New List(Of String)(q) From {content}

                FileAccessSemaphore.Wait()
                Try
                    File.WriteAllLines(GetTellMessageData(), lines)
                Catch ex As Exception
                    LogException(ex, "Tell()")
                Finally
                    FileAccessSemaphore.Release()
                End Try

               Await  channel.SendMessageAsync($"Ok {author.DisplayName}...")
            Else
                Dim errorInfo As New BotMessageErrorInfo("An error occurred while processing the TellUserMessage:", message, discordChannel.Name, author.Username,String.Empty)
                ReportErrorMessageToDebugChannel(errorInfo)
            End If
        End Sub

        ''' <summary>
        ''' Checks the message content and returns a formatted message or a friendly note.
        ''' </summary>
        ''' <param name="messageContent">The content of the user message.</param>
        ''' <returns>A formatted message or a note indicating attachments are not supported.</returns>
        Private shared Function GetMessageContent(messageContent As String) As String
            If String.IsNullOrEmpty(messageContent) Then
                Return "It seems like this was likely an attachment, and attachments are not supported."
            Else
                Return messageContent
            End If
        End Function
    End Class
End Namespace

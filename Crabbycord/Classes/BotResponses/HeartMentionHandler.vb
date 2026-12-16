Namespace Classes.BotResponses

    ''' <summary>
    ''' The HeartMentionHandler class is responsible for handling mentions in a Discord channel.
    ''' It creates a random response and sends it to the channel where the mention occurred.
    ''' </summary>
    ''' <remarks>
    ''' This class includes methods to build the message based on the content and member, 
    ''' choose a random heart message, check if the provided message matches a specific pattern, 
    ''' append a part of the content to the provided message, and send the message to the Discord channel.
    ''' </remarks>
    Friend MustInherit Class HeartMentionHandler

        ''' <summary>
        ''' Creates a random response and relays that to the channel mentioned in.
        ''' </summary>
        ''' <param name="discordChannel">Represents a discord channel.</param>
        ''' <param name="content">Gets the discord member's nickname from the message that was created.</param>
        ''' <param name="member">The member to be mentioned in the message.</param>
        Friend Shared Async Sub RespondToMentionAsync(discordChannel As DiscordChannel, content As String, member As String)
            Await SimulateDelayedResponse().ConfigureAwait(False)
            Dim message = BuildMessage(content, member)
            Await MessageSender.SendMessageToChannelAsync("HeartMentionHandler", discordChannel, message).ConfigureAwait(False)
        End Sub

        ''' <summary>
        ''' Builds a message based on the provided content and member.
        ''' </summary>
        ''' <param name="content">The content of the message.</param>
        ''' <param name="member">The member to be mentioned in the message.</param>
        ''' <returns>A string representing the built message.</returns>
        Private Shared Function BuildMessage(content As String, member As String) As String
            Dim message = ChooseRandomHeartMessage()
            If IsMatch("^ram it in my$", message) Then
                message = AppendLovePart(message, content)
            End If
            Return String.Format(message, member)
        End Function

        ''' <summary>
        ''' Chooses a random heart message.
        ''' </summary>
        ''' <returns>A string representing a random heart message.</returns>
        Private Shared Function ChooseRandomHeartMessage() As String
            Return Messages.HeartMessages.HeartMessagesValues.ChooseRandom()
        End Function

        ''' <summary>
        ''' Checks if the provided message matches the provided pattern.
        ''' </summary>
        ''' <param name="pattern">The pattern to match.</param>
        ''' <param name="message">The message to check.</param>
        ''' <returns>A boolean indicating whether the message matches the pattern.</returns>
        Private Shared Function IsMatch(pattern As String, message As String) As Boolean
            Return Instance.GetRegex(pattern, RegexOptions.None).IsMatch(message)
        End Function

        ''' <summary>
        ''' Appends the part of the content that comes after "love" to the provided message.
        ''' </summary>
        ''' <param name="message">The message to append to.</param>
        ''' <param name="content">The content to extract the part from.</param>
        ''' <returns>A string representing the message with the appended part.</returns>
        Private Shared Function AppendLovePart(message As String, content As String) As String
            Dim lovePhrase = Instance.GetRegex("\blove\b\s+(?<subject>[^\r\n]+)", RegexOptions.IgnoreCase).Match(content)
            Dim subject = lovePhrase.Groups("subject").Value.Trim()
            subject = Instance.GetRegex("^(?:a|an|the)(?:\s+|$)", RegexOptions.IgnoreCase).Replace(subject, String.Empty)

            If subject.Length = 0 Then
                Return message
            End If

            Return $"{message} {subject}"
        End Function
    End Class
End Namespace

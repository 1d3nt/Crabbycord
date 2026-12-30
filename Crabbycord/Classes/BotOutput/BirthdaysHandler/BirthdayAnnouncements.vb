Namespace Classes.BotOutput.BirthdaysHandler

    ''' <summary>
    ''' Sends birthday greetings to the configured Discord channel.
    ''' </summary>
    Friend MustInherit Class BirthdayAnnouncements

        ''' <summary>
        ''' Sends birthday greetings with member mentions.
        ''' </summary>
        ''' <param name="channel">The channel receiving the greetings.</param>
        ''' <param name="members">The members celebrating a birthday.</param>
        ''' <returns>A task representing delivery of the greetings.</returns>
        ''' <exception cref="UnauthorizedException">Discord denied access to the channel.</exception>
        Friend Shared Async Function AnnounceBirthdaysAsync(channel As DiscordChannel, members As List(Of DiscordMember)) As Task
            Dim announceToEveryone = True

            For Each group In members.Chunk(50)
                Dim mentions As New List(Of IMention)
                Dim prefix = If(announceToEveryone, "@everyone ", String.Empty)

                If announceToEveryone Then
                    mentions.Add(EveryoneMention.All)
                End If

                mentions.AddRange(group.Select(Function(member) CType(New UserMention(member.Id), IMention)))
                Dim birthdayMentions = String.Join(", ", group.Select(Function(member) member.Mention))
                Dim message = New DiscordMessageBuilder().
                    WithContent(prefix & "🎂 Happy birthday to " & birthdayMentions & "!").
                    WithAllowedMentions(mentions)

                Await channel.SendMessageAsync(message).ConfigureAwait(False)

                announceToEveryone = False
            Next
        End Function
    End Class
End Namespace

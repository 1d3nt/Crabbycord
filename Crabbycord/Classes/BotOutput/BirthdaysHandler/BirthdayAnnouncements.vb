Imports DSharpPlus.Net.Models

Namespace Classes.BotOutput.BirthdaysHandler

    ''' <summary>
    ''' Updates the birthday topic at midnight and announces birthdays at 8 a.m. UK time.
    ''' </summary>
    Friend MustInherit Class BirthdayAnnouncements

        Private Const AnnouncementHour As Integer = 8
        Private Const BirthdayTopicPrefix As String = "🎂 Happy birthday, "
        Private Const LegacyBirthdayTopicPrefix As String = "🎂 Birthdays today: "
        Private Shared ReadOnly UkTimeZone As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("GMT Standard Time")
        Private Shared ReadOnly StartLock As New Object
        Private Shared _schedule As Task

        Friend Shared Sub Start()
            SyncLock StartLock
                If _schedule Is Nothing Then
                    _schedule = RunScheduleAsync()
                End If
            End SyncLock
        End Sub

        ''' <summary>
        ''' Refreshes the birthday topic on startup and runs the scheduled birthday updates.
        ''' </summary>
        ''' <returns>A task representing the birthday schedule.</returns>
        Private Shared Async Function RunScheduleAsync() As Task
            Try
                Dim channel = BotInstance.GetDefaultTextChannel()

                If channel Is Nothing Then
                    Logger.WriteErrorToConsole("The default text channel is unavailable for the startup birthday topic update.")
                Else
                    Dim today = TimeZoneInfo.ConvertTimeFromUtc(Date.UtcNow, UkTimeZone).Date
                    Dim members = Await GetBirthdayMembersAsync(channel.Guild, today).ConfigureAwait(False)
                    Await UpdateBirthdayTopicAsync(channel, members).ConfigureAwait(False)
                End If
            Catch ex As Exception
                Logger.WriteErrorToConsole("Failed to refresh the birthday topic on startup.", ex)
            End Try

            Do
                Dim utcNow = Date.UtcNow
                Dim localNow = TimeZoneInfo.ConvertTimeFromUtc(utcNow, UkTimeZone)
                Dim nextRun = localNow.Date.AddHours(AnnouncementHour)

                If localNow >= nextRun Then
                    nextRun = localNow.Date.AddDays(1)
                End If

                Dim dueUtc = TimeZoneInfo.ConvertTimeToUtc(nextRun, UkTimeZone)
                Await Task.Delay(dueUtc - utcNow + TimeSpan.FromMilliseconds(50)).ConfigureAwait(False)

                Try
                    Dim channel = BotInstance.GetDefaultTextChannel()
                    If channel Is Nothing Then
                        Logger.WriteErrorToConsole("The default text channel is unavailable for birthdays.")
                        Continue Do
                    End If

                    Dim members = Await GetBirthdayMembersAsync(channel.Guild, nextRun.Date).ConfigureAwait(False)

                    If nextRun.Hour = AnnouncementHour Then
                        Await AnnounceBirthdaysAsync(channel, members).ConfigureAwait(False)
                    Else
                        Await UpdateBirthdayTopicAsync(channel, members).ConfigureAwait(False)
                    End If
                Catch ex As Exception
                    Logger.WriteErrorToConsole("Failed to process the scheduled birthday update.", ex)
                End Try
            Loop
        End Function

        ''' <summary>
        ''' Retrieves the guild members with a birthday on the supplied date.
        ''' </summary>
        ''' <param name="guild">The guild where birthdays are announced.</param>
        ''' <param name="birthdayDate">The date to check for birthdays.</param>
        ''' <returns>The current members whose birthdays match the date.</returns>
        Private Shared Async Function GetBirthdayMembersAsync(guild As DiscordGuild, birthdayDate As Date) As Task(Of List(Of DiscordMember))
            Dim userIds = Await BirthdayRecords.GetBirthdayUserIdsAsync(birthdayDate).ConfigureAwait(False)
            Dim members As New List(Of DiscordMember)

            For Each userId In userIds
                Try
                    Dim member = Await guild.GetMemberAsync(userId, updateCache:=True).ConfigureAwait(False)
                    members.Add(member)
                Catch ex As NotFoundException
                    ' The saved user is no longer a member of this guild.
                End Try
            Next

            Return members
        End Function

        ''' <summary>
        ''' Sends birthday greetings with member mentions.
        ''' </summary>
        ''' <param name="channel">The channel receiving the greetings.</param>
        ''' <param name="members">The members celebrating a birthday.</param>
        ''' <returns>A task representing delivery of the greetings.</returns>
        Private Shared Async Function AnnounceBirthdaysAsync(channel As DiscordChannel, members As List(Of DiscordMember)) As Task
            Dim announceToEveryone As Boolean = True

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

        Private Shared Async Function UpdateBirthdayTopicAsync(channel As DiscordChannel, members As List(Of DiscordMember)) As Task
            Dim currentTopic = If(channel.Topic, String.Empty)
            Dim lines = currentTopic.Split(ChrW(10)).ToList()

            If lines.Last().StartsWith(BirthdayTopicPrefix, StringComparison.Ordinal) OrElse
               lines.Last().StartsWith(LegacyBirthdayTopicPrefix, StringComparison.Ordinal) Then
                lines.RemoveAt(lines.Count - 1)
            End If

            Dim newTopic = String.Join(vbLf, lines)

            If members.Count > 0 Then
                Const suffix As String = "! Crabby demands cake."
                Dim separator = If(newTopic.Length = 0, String.Empty, vbLf)
                Dim availableLength = 1024 - newTopic.Length - separator.Length
                Dim birthdayLine As New StringBuilder(BirthdayTopicPrefix)

                For Each member In members
                    Dim mention = member.Mention
                    Dim delimiter = If(birthdayLine.Length = BirthdayTopicPrefix.Length, String.Empty, ", ")

                    If birthdayLine.Length + delimiter.Length + mention.Length + suffix.Length > availableLength Then
                        Exit For
                    End If

                    birthdayLine.Append(delimiter).Append(mention)
                Next

                If birthdayLine.Length > BirthdayTopicPrefix.Length Then
                    newTopic &= separator & birthdayLine.Append(suffix).ToString()
                End If
            End If

            If newTopic <> currentTopic Then
                Dim edit As Action(Of ChannelEditModel) = Sub(model) model.Topic = newTopic
                Await channel.ModifyAsync(edit).ConfigureAwait(False)
                Logger.WriteLogToConsole($"Birthday topic updated in #{channel.Name} ({channel.Id}) for {members.Count} member(s).")
            End If
        End Function

    End Class
End Namespace

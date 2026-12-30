Imports Crabbycord.Classes.BotOutput.ChristmasHandler

Namespace Classes.BotOutput.BirthdaysHandler

    ''' <summary>
    ''' Schedules birthday and seasonal events using UK local time.
    ''' </summary>
    Friend MustInherit Class BirthdaySchedule

        ''' <summary>
        ''' Specifies the hour for UK birthday greetings.
        ''' </summary>
        Private Const AnnouncementHour As Integer = 8

        ''' <summary>
        ''' Prevents duplicate scheduling when Discord reconnects.
        ''' </summary>
        Private Shared ReadOnly StartLock As New Object()

        ''' <summary>
        ''' Retains the running schedule across guild availability events.
        ''' </summary>
        Private Shared _schedule As Task

        ''' <summary>
        ''' Starts the schedule once the guild is available.
        ''' </summary>
        Friend Shared Sub Start()
            SyncLock StartLock
                If _schedule Is Nothing OrElse _schedule.IsCompleted Then
                    _schedule = RunScheduleAsync()
                End If
            End SyncLock
        End Sub

        ''' <summary>
        ''' Refreshes the birthday topic on startup and runs the scheduled birthday updates.
        ''' </summary>
        ''' <returns>A task representing the birthday schedule.</returns>
        Private Shared Async Function RunScheduleAsync() As Task
            Await RefreshOnStartupAsync().ConfigureAwait(False)

            Do
                Dim utcNow = Date.UtcNow
                Dim localNow = TimeZoneInfo.ConvertTimeFromUtc(utcNow, BirthdayDateCalculator.UkTimeZone)
                Dim nextRun = localNow.Date.AddHours(AnnouncementHour)

                If localNow >= nextRun Then
                    nextRun = localNow.Date.AddDays(1)
                End If

                nextRun = ChristmasSchedule.NextEvent(localNow, nextRun)
                Dim dueUtc = TimeZoneInfo.ConvertTimeToUtc(nextRun, BirthdayDateCalculator.UkTimeZone)
                Await Task.Delay(dueUtc - utcNow + TimeSpan.FromMilliseconds(50)).ConfigureAwait(False)

                Await DispatchAsync(nextRun).ConfigureAwait(False)
            Loop
        End Function

        ''' <summary>
        ''' Refreshes the current topic without sending a birthday greeting.
        ''' </summary>
        ''' <returns>A task representing the startup refresh.</returns>
        Private Shared Async Function RefreshOnStartupAsync() As Task
            Try
                Dim channel = BotInstance.GetDefaultTextChannel()

                If channel Is Nothing Then
                    Logger.WriteErrorToConsole("The default text channel is unavailable for the startup birthday topic update.")
                Else
                    Dim today = TimeZoneInfo.ConvertTimeFromUtc(Date.UtcNow, BirthdayDateCalculator.UkTimeZone).Date
                    Dim members = Await BirthdayMemberResolver.GetBirthdayMembersAsync(channel.Guild, today).ConfigureAwait(False)
                    Await BirthdayTopicUpdater.UpdateBirthdayTopicAsync(channel, members).ConfigureAwait(False)
                End If
            Catch ex As Exception
                Logger.WriteErrorToConsole("Failed to refresh the birthday topic on startup.", ex)
            End Try
        End Function

        ''' <summary>
        ''' Dispatches a scheduled greeting or topic refresh.
        ''' </summary>
        ''' <param name="nextRun">The due event in UK local time.</param>
        ''' <returns>A task representing completion of the scheduled event.</returns>
        Private Shared Async Function DispatchAsync(nextRun As Date) As Task
            Try
                Dim channel = BotInstance.GetDefaultTextChannel()
                If channel Is Nothing Then
                    Logger.WriteErrorToConsole("The default text channel is unavailable for birthdays.")
                    Return
                End If

                If nextRun = ChristmasSchedule.ChristmasDay.AddHours(9) Then
                    Await ChristmasAnnouncements.AnnounceAsync(channel).ConfigureAwait(False)
                    Return
                End If

                Dim members = Await BirthdayMemberResolver.GetBirthdayMembersAsync(channel.Guild, nextRun.Date).ConfigureAwait(False)

                If nextRun.Hour = AnnouncementHour Then
                    Await BirthdayAnnouncements.AnnounceBirthdaysAsync(channel, members).ConfigureAwait(False)
                Else
                    Await BirthdayTopicUpdater.UpdateBirthdayTopicAsync(channel, members, refresh:=(nextRun.Hour = ChristmasSchedule.CountdownHour)).ConfigureAwait(False)
                End If
            Catch ex As Exception
                Logger.WriteErrorToConsole("Failed to process the scheduled birthday update.", ex)
            End Try
        End Function
    End Class
End Namespace

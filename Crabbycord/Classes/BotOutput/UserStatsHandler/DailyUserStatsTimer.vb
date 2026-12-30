Imports System.Threading
Imports Crabbycord.Classes.Utilities

Namespace Classes.BotOutput.UserStatsHandler

    ''' <summary>
    ''' Represents a timer-based mechanism for sending daily user interaction statistic updates.
    ''' </summary>
    ''' <remarks>
    ''' Delegates leaderboard rendering and delivery to <see cref="UserStatsImageSender"/>.
    ''' </remarks>
    Friend MustInherit Class DailyUserStatsTimer

        ''' <summary>
        ''' Represents the hour at which the stats update is scheduled (8 PM).
        ''' </summary>
        Private Const AnnouncementHour As Integer = 20

        ''' <summary>
        ''' Represents the minute at which the stats update is scheduled.
        ''' </summary>
        Private Const AnnouncementMinute As Integer = 0

        ''' <summary>
        ''' Represents the second at which the stats update is scheduled.
        ''' </summary>
        Private Const AnnouncementSecond As Integer = 0

        ''' <summary>
        ''' Represents the method that handles calls from a Timer.
        ''' </summary>
        Private Shared _announcementTimerCallback As TimerCallback

        ''' <summary>
        ''' Represents an instant in time, currently expressed at the 20:00 schedule.
        ''' </summary>
        Private Shared _announcementDate As New Date(Date.Now.Year, Date.Now.Month, Date.Now.Day, AnnouncementHour, AnnouncementMinute, AnnouncementSecond)

        ''' <summary>
        ''' Provides a mechanism for executing a method on a thread pool thread at specified intervals.
        ''' </summary>
#Disable Warning IDE0052
        Private Shared _dailyStatsAnnouncement As Timer
#Enable Warning IDE0052

        ''' <summary>
        ''' Starts the daily background timer if it hasn't been initialized yet.
        ''' </summary>
        Friend Shared Sub Start()
            If _dailyStatsAnnouncement IsNot Nothing Then
                Exit Sub
            End If

            _announcementTimerCallback = New TimerCallback(AddressOf ProcessTimerEvent)

            Dim dueTime As TimeSpan
            If Date.Now < _announcementDate Then
                dueTime = _announcementDate - Date.Now
            Else
                _announcementDate = _announcementDate.AddDays(1)
                dueTime = _announcementDate - Date.Now
            End If

            _dailyStatsAnnouncement = New Timer(_announcementTimerCallback, Nothing, dueTime, TimeSpan.FromHours(24))
        End Sub

        ''' <summary>
        ''' Handles the callback delegate for the daily statistics tracking event.
        ''' </summary>
        ''' <param name="obj">An object representing the timer event.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        ''' <remarks>
        ''' Empty reports are skipped. Retrieval, rendering and delivery failures are logged.
        ''' </remarks>
        Private Shared Async Function ProcessTimerEvent(obj As Object) As Task
            Try
                Dim channel = GetDefaultTextChannel()
                Using typing As New UserStatsTyping(channel)
                    Dim statsResult = Await UserStatsRetrievalService.GetAllUserStatsAsync().ConfigureAwait(False)

                    If statsResult?.Rows Is Nothing OrElse statsResult.Rows.Count = 0 Then
                        Exit Function
                    End If

                    Await UserStatsImageSender.SendAsync(channel, statsResult.Rows, isWeekly:=False).ConfigureAwait(False)
                End Using
            Catch ex As Exception
                Logger.WriteErrorToConsole("Error executing DailyUserStatsTimer loop", ex)
            End Try
        End Function

        ''' <summary>
        ''' Retrieves the default text channel.
        ''' </summary>
        ''' <returns>The default text channel.</returns>
        Private Shared Function GetDefaultTextChannel() As DiscordChannel
            Return BotInstance.GetDefaultTextChannel()
        End Function
    End Class
End Namespace

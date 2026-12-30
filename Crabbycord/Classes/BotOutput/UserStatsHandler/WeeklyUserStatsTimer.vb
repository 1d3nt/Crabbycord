Imports System.Threading
Imports Crabbycord.Classes.Utilities

Namespace Classes.BotOutput.UserStatsHandler

    ''' <summary>
    ''' Represents a timer-based mechanism for sending the final weekly user activity results every Saturday night at 8:30 PM.
    ''' </summary>
    ''' <remarks>
    ''' Delegates leaderboard rendering and delivery to <see cref="UserStatsImageSender"/>.
    ''' </remarks>
    Friend MustInherit Class WeeklyUserStatsTimer

        ''' <summary>
        ''' Represents the hour at which the weekly finale announcement is scheduled (8:30 PM).
        ''' </summary>
        Private Const AnnouncementHour As Integer = 20

        ''' <summary>
        ''' Represents the minute at which the weekly finale announcement is scheduled.
        ''' </summary>
        Private Const AnnouncementMinute As Integer = 30

        ''' <summary>
        ''' Represents the second at which the weekly finale announcement is scheduled.
        ''' </summary>
        Private Const AnnouncementSecond As Integer = 0

        ''' <summary>
        ''' Represents the method that handles calls from a Timer.
        ''' </summary>
        Private Shared _announcementTimerCallback As TimerCallback

        ''' <summary>
        ''' Provides a mechanism for executing a method on a thread pool thread at 7-day intervals.
        ''' </summary>
#Disable Warning IDE0052
        Private Shared _weeklyStatsAnnouncement As Timer
#Enable Warning IDE0052

        ''' <summary>
        ''' Starts the weekly background timer, calculating the exact time until the next Saturday at 8:30 PM.
        ''' </summary>
        Friend Shared Sub Start()
            If _weeklyStatsAnnouncement IsNot Nothing Then
                Exit Sub
            End If

            _announcementTimerCallback = New TimerCallback(AddressOf ProcessTimerEvent)

            Dim dueTime As TimeSpan = CalculateNextSaturdayExecutionTime()
            _weeklyStatsAnnouncement = New Timer(_announcementTimerCallback, Nothing, dueTime, TimeSpan.FromDays(7))
        End Sub

        ''' <summary>
        ''' Handles the callback delegate for the grand finale Saturday tracking announcement.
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
                    Dim statsResult = Await UserStatsRetrievalService.GetWeeklyUserStatsAsync().ConfigureAwait(False)
                    If statsResult?.Rows Is Nothing OrElse statsResult.Rows.Count = 0 Then
                        Exit Function
                    End If

                    Await UserStatsImageSender.SendAsync(channel, statsResult.Rows, isWeekly:=True).ConfigureAwait(False)
                End Using
            Catch ex As Exception
                Logger.WriteErrorToConsole("Error executing WeeklyUserStatsTimer loop", ex)
            End Try
        End Function

        ''' <summary>
        ''' Calculates the precise TimeSpan duration remaining until the upcoming Saturday at 8:30 PM.
        ''' </summary>
        ''' <returns>The delay until the next scheduled weekly report.</returns>
        Private Shared Function CalculateNextSaturdayExecutionTime() As TimeSpan
            Dim currentTime As Date = Date.Now
            Dim targetTime As New Date(currentTime.Year, currentTime.Month, currentTime.Day, AnnouncementHour, AnnouncementMinute, AnnouncementSecond)

            Dim daysUntilSaturday As Integer = (DayOfWeek.Saturday - currentTime.DayOfWeek + 7) Mod 7

            If daysUntilSaturday = 0 AndAlso currentTime >= targetTime Then
                daysUntilSaturday = 7
            End If

            Dim nextSaturdayDate As Date = targetTime.AddDays(daysUntilSaturday)
            Return nextSaturdayDate - currentTime
        End Function

        ''' <summary>
        ''' Retrieves the default text channel.
        ''' </summary>
        ''' <returns>The bot's configured text channel.</returns>
        Private Shared Function GetDefaultTextChannel() As DiscordChannel
            Return BotInstance.GetDefaultTextChannel()
        End Function

    End Class
End Namespace

Imports System.Threading
Imports Crabbycord.Classes.BotOutput.UserStatsHandler.Classes
Imports Crabbycord.Classes.Utilities

Namespace Classes.BotOutput.UserStatsHandler

    ''' <summary>
    ''' Represents a timer-based mechanism for sending daily user interaction statistic updates.
    ''' </summary>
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
        Private Shared Async Function ProcessTimerEvent(obj As Object) As Task
            Try
                Dim statsResult = Await UserStatsRetrievalService.GetAllUserStatsAsync()

                If statsResult?.Rows Is Nothing OrElse statsResult.Rows.Count = 0 Then
                    Exit Function
                End If

                Dim embedBuilder = DiscordEmbedHelper.BuildEmbed(
                    title:="📊 Daily User Activity Standings",
                    footerText:="Tracking resets dynamically. Final showdown updates every Saturday night!"
                )

                AddUserRankingsToEmbed(embedBuilder, statsResult.Rows)

                Dim channel = GetDefaultTextChannel()
                Await channel.SendMessageAsync(embedBuilder)

            Catch ex As Exception
                Logger.WriteErrorToConsole("Error executing DailyUserStatsTimer loop", ex)
            End Try
        End Function

        ''' <summary>
        ''' Loops through the daily database results to map and build structured ranking entries with full metrics.
        ''' </summary>
        Private Shared Sub AddUserRankingsToEmbed(embedBuilder As DiscordEmbedBuilder, userStatsList As List(Of UserStatsData))
            Dim rankCounter As Integer = 1

            For Each stats As UserStatsData In userStatsList
                Dim userName As String = If(Not String.IsNullOrEmpty(stats.Username), stats.Username, "Unknown User")

                Dim words As String = stats.WordCount.ToString("N0")
                Dim messages As String = stats.MessageCount.ToString("N0")
                Dim chars As String = stats.CharacterCount.ToString("N0")

                Dim rankPrefix As String = $"{rankCounter}. "
                If rankCounter = 1 Then rankPrefix = "🥇 "
                If rankCounter = 2 Then rankPrefix = "🥈 "
                If rankCounter = 3 Then rankPrefix = "🥉 "

                Dim valueText As String = $"📝 Words: {words}  |  💬 Messages: {messages}  |  🔤 Chars: {chars}"

                DiscordEmbedHelper.AddFieldToEmbed(embedBuilder, $"{rankPrefix}{userName}", valueText, False)
                rankCounter += 1

                If rankCounter > 10 Then Exit For
            Next
        End Sub

        ''' <summary>
        ''' Retrieves the default text channel.
        ''' </summary>
        ''' <returns>The default text channel.</returns>
        Private Shared Function GetDefaultTextChannel() As DiscordChannel
            Return BotInstance.GetDefaultTextChannel()
        End Function
    End Class
End Namespace
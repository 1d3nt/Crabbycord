Imports System.Threading
Imports Crabbycord.Classes.Utilities
Imports Crabbycord.Classes.BotOutput.UserStatsHandler.Classes

Namespace Classes.BotOutput.UserStatsHandler

    ''' <summary>
    ''' Represents a timer-based mechanism for sending the final weekly user activity results every Saturday night at 8 PM.
    ''' </summary>
    Friend MustInherit Class WeeklyUserStatsTimer

        ''' <summary>
        ''' Represents the hour at which the weekly finale announcement is scheduled (8 PM).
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
        ''' Starts the weekly background timer, calculating the exact time until the next Saturday at 8 PM.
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
        Private Shared Async Function ProcessTimerEvent(obj As Object) As Task
            Try
                Dim statsResult = Await UserStatsRetrievalService.GetWeeklyUserStatsAsync().ConfigureAwait(false)
                If statsResult?.Rows Is Nothing OrElse statsResult.Rows.Count = 0 Then
                    Exit Function
                End If

                Dim embedBuilder = DiscordEmbedHelper.BuildEmbed(
                    title:="🏆 OFFICIAL WEEKLY USER ACTIVITY FINALE",
                    footerText:="Congratulations to this week's top contributors!"
                    )

                Dim winner = statsResult.Rows(0)
                embedBuilder.Description = $"👑 **Weekly Champion:** {winner.Username} with an impressive **{winner.WordCount:N0}** words typed!"

                AddWeeklyUserRankingsToEmbed(embedBuilder, statsResult.Rows)

                Dim channel = GetDefaultTextChannel()
                Await channel.SendMessageAsync(embedBuilder).ConfigureAwait(false)

            Catch ex As Exception
                Logger.WriteErrorToConsole("Error executing WeeklyUserStatsTimer loop", ex)
            End Try
        End Function

        ''' <summary>
        ''' Calculates the precise TimeSpan duration remaining until the upcoming Saturday at 8:00 PM.
        ''' </summary>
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
        ''' Loops through the weekly database results to map and build structured ranking entries with full metrics.
        ''' </summary>
        Private Shared Sub AddWeeklyUserRankingsToEmbed(embedBuilder As DiscordEmbedBuilder, userStatsList As List(Of UserStatsData))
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
        Private Shared Function GetDefaultTextChannel() As DiscordChannel
            Return BotInstance.GetDefaultTextChannel()
        End Function

    End Class
End Namespace
Namespace Classes.Analytics

    ''' <summary>
    ''' Represents a timer-based mechanism for rendering and sending the weekly HTML activity dashboard every Sunday at 4 PM.
    ''' </summary>
    Friend MustInherit Class WeeklyDashboardTimer

        ''' <summary>
        ''' Represents the hour at which the weekly dashboard announcement is scheduled (4 PM).
        ''' </summary>
        Private Const AnnouncementHour As Integer = 16

        ''' <summary>
        ''' Represents the minute at which the weekly dashboard announcement is scheduled.
        ''' </summary>
        Private Const AnnouncementMinute As Integer = 0

        ''' <summary>
        ''' Represents the second at which the weekly dashboard announcement is scheduled.
        ''' </summary>
        Private Const AnnouncementSecond As Integer = 0

        ''' <summary>
        ''' Stores the reference to the Discord client passed during initialization.
        ''' </summary>
        Private Shared _client As DiscordClient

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
        ''' Starts the weekly background timer, calculating the exact time until the next Sunday at 4 PM.
        ''' </summary>
        ''' <param name="client">The active Discord client instance.</param>
        Friend Shared Sub Start(client As DiscordClient)
            If _weeklyStatsAnnouncement IsNot Nothing Then
                Exit Sub
            End If

            _client = client
            _announcementTimerCallback = New TimerCallback(AddressOf ProcessTimerEvent)

            Dim dueTime As TimeSpan = CalculateNextSundayExecutionTime()
            _weeklyStatsAnnouncement = New Timer(_announcementTimerCallback, Nothing, dueTime, TimeSpan.FromDays(7))
        End Sub

        ''' <summary>
        ''' Handles the callback delegate for generating and uploading the weekly dashboard image.
        ''' </summary>
        ''' <param name="obj">An object representing the timer event.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        Private Shared Async Function ProcessTimerEvent(obj As Object) As Task
            Try
                Dim summary = Await AnalyticsRepository.GetAnalyticsSummaryAsync(days:=7).ConfigureAwait(False)
                If summary Is Nothing Then
                    Exit Function
                End If

                Dim channel = GetDefaultTextChannel()
                If channel Is Nothing OrElse _client Is Nothing Then
                    Exit Function
                End If

                Using imageStream = Await AnalyticsImageBuilder.BuildAnalyticsImageStream(summary, _client).ConfigureAwait(False)
                    If imageStream Is Nothing OrElse imageStream.Length = 0 Then
                        Exit Function
                    End If

                    imageStream.Position = 0

                    Dim messageBuilder As New DiscordMessageBuilder()
                    messageBuilder.WithContent("📊 **Weekly Server Activity Dashboard (Last 7 Days)**")
                    messageBuilder.AddFile("analytics_dashboard.png", imageStream)

                    Await channel.SendMessageAsync(messageBuilder).ConfigureAwait(False)
                End Using

            Catch ex As Exception
                Logger.WriteErrorToConsole("Error executing WeeklyDashboardTimer loop", ex)
            End Try
        End Function

        ''' <summary>
        ''' Calculates the precise TimeSpan duration remaining until the upcoming Sunday at 4:00 PM.
        ''' </summary>
        Private Shared Function CalculateNextSundayExecutionTime() As TimeSpan
            Dim currentTime As Date = Date.Now
            Dim targetTime As New Date(currentTime.Year, currentTime.Month, currentTime.Day, AnnouncementHour, AnnouncementMinute, AnnouncementSecond)

            Dim daysUntilSunday As Integer = (DayOfWeek.Sunday - currentTime.DayOfWeek + 7) Mod 7

            If daysUntilSunday = 0 AndAlso currentTime >= targetTime Then
                daysUntilSunday = 7
            End If

            Dim nextSundayDate As Date = targetTime.AddDays(daysUntilSunday)
            Return nextSundayDate - currentTime
        End Function

        ''' <summary>
        ''' Retrieves the default text channel.
        ''' </summary>
        Private Shared Function GetDefaultTextChannel() As DiscordChannel
            Return BotInstance.GetDefaultTextChannel()
        End Function

    End Class
End Namespace
Imports System.Threading

Namespace Classes.BotOutput

    ''' <summary>
    ''' The <see cref="WineFriday"/> class represents a timer-based mechanism for sending weekly wine-themed announcements every Friday at 5 PM.
    ''' </summary>
    Friend MustInherit Class WineFriday

        ''' <summary>
        ''' Represents the hour at which the wine announcement is scheduled.
        ''' </summary>
        Private Const AnnouncementHour As Integer = 17

        ''' <summary>
        ''' Represents the minute at which the wine announcement is scheduled.
        ''' </summary>
        Private Const AnnouncementMinute As Integer = 0

        ''' <summary>
        ''' Represents the second at which the wine announcement is scheduled.
        ''' </summary>
        Private Const AnnouncementSecond As Integer = 0

        ''' <summary>
        ''' Represents the method that handles calls from a Timer.
        ''' </summary>
        Private Shared _announcementTimerCallback As TimerCallback

        ''' <summary>
        ''' Provides a mechanism for executing a method on a thread pool thread at specified intervals.
        ''' </summary>
        Private Shared _wineAnnouncementTimer As Timer

        ''' <summary>
        ''' Starts the wine announcement scheduler.
        ''' </summary>
        Friend Shared Sub Start()
            If _wineAnnouncementTimer IsNot Nothing Then
                Exit Sub
            End If

            _announcementTimerCallback = New TimerCallback(AddressOf ProcessTimerEvent)

            Dim nextFriday = GetNextFriday()
            Dim announcementTime = New Date(nextFriday.Year, nextFriday.Month, nextFriday.Day, AnnouncementHour, AnnouncementMinute, AnnouncementSecond)
            Dim dueTime As TimeSpan
            If Date.Now <= announcementTime Then
                dueTime = announcementTime - Date.Now
            Else
                announcementTime = announcementTime.AddDays(7)
                dueTime = announcementTime - Date.Now
            End If

            _wineAnnouncementTimer = New Timer(_announcementTimerCallback, Nothing, dueTime, TimeSpan.FromDays(7))
        End Sub


        ''' <summary>
        ''' Handles the callback delegate for the wine announcement.
        ''' </summary>
        ''' <param name="state">An object representing the timer event.</param>
        Private Shared Async Sub ProcessTimerEvent(state As Object)
            Dim channel = GetDefaultTextChannel
            Const message = "Hey <@981311835057848380>, it's Friday 5pm! You work hard all week, will you join me for a glass of wine? :wine_glass:"
            Await SendMessageAsync(channel, $"{message}")
        End Sub

        ''' <summary>
        ''' Retrieves the default text channel.
        ''' </summary>
        ''' <returns>The default text channel.</returns>
        Private Shared Function GetDefaultTextChannel() As DiscordChannel
            Return BotInstance.GetDefaultTextChannel()
        End Function

        ''' <summary>
        ''' Sends a message to the specified channel asynchronously.
        ''' </summary>
        ''' <param name="channel">The channel to send the message to.</param>
        ''' <param name="message">The message to send.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        Private Shared Async Function SendMessageAsync(channel As DiscordChannel, message As String) As Task
            Await channel.SendMessageAsync(message)
        End Function

        ''' <summary>
        ''' Calculates the next Friday date.
        ''' </summary>
        ''' <returns>The next Friday date.</returns>
        Private Shared Function GetNextFriday() As Date
            Dim today = Date.Now
            Dim daysUntilFriday = (DayOfWeek.Friday - today.DayOfWeek + 7) Mod 7
            Return today.AddDays(daysUntilFriday)
        End Function
    End Class
End Namespace

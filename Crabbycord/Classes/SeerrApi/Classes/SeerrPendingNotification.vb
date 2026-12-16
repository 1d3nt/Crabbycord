Namespace Classes.SeerrApi.Classes

    ''' <summary>
    ''' Represents a Seerr request whose completion notification must survive a bot restart.
    ''' </summary>
    Friend Class SeerrPendingNotification

        ''' <summary>
        ''' Gets or sets the Seerr request identifier.
        ''' </summary>
        ''' <value>
        ''' The identifier of the accepted request to monitor.
        ''' </value>
        Friend Property RequestId As Integer

        ''' <summary>
        ''' Gets or sets the Discord identifier of the requesting user.
        ''' </summary>
        ''' <value>
        ''' The user to mention when the requested media becomes available.
        ''' </value>
        Friend Property DiscordUserId As ULong

        ''' <summary>
        ''' Gets or sets the Discord server identifier.
        ''' </summary>
        ''' <value>
        ''' The server containing the request channel.
        ''' </value>
        Friend Property GuildId As ULong

        ''' <summary>
        ''' Gets or sets the Discord channel identifier.
        ''' </summary>
        ''' <value>
        ''' The channel in which the completion notification should be sent.
        ''' </value>
        Friend Property ChannelId As ULong

        ''' <summary>
        ''' Gets or sets the acknowledgement message identifier.
        ''' </summary>
        ''' <value>
        ''' The existing Discord status message associated with the request.
        ''' </value>
        Friend Property StatusMessageId As ULong

        ''' <summary>
        ''' Gets or sets the TMDB media identifier.
        ''' </summary>
        ''' <value>
        ''' The identifier of the requested film or TV series.
        ''' </value>
        Friend Property MediaId As Integer

        ''' <summary>
        ''' Gets or sets the requested media type.
        ''' </summary>
        ''' <value>
        ''' The Seerr media type, either movie or tv.
        ''' </value>
        Friend Property MediaType As String

        ''' <summary>
        ''' Gets or sets the requested film or TV series title.
        ''' </summary>
        ''' <value>
        ''' The title to include in the completion notification.
        ''' </value>
        Friend Property Title As String

        ''' <summary>
        ''' Gets or sets the selected TV season number.
        ''' </summary>
        ''' <value>
        ''' The requested season number, or Nothing for a film.
        ''' </value>
        Friend Property Season As Integer?

        ''' <summary>
        ''' Gets or sets the selected download destination identifier.
        ''' </summary>
        ''' <value>
        ''' The Radarr or Sonarr server identifier, including valid identifier zero.
        ''' </value>
        Friend Property ServerId As Integer?

        ''' <summary>
        ''' Gets or sets the selected download destination name.
        ''' </summary>
        ''' <value>
        ''' The configured Radarr or Sonarr destination display name.
        ''' </value>
        Friend Property DestinationName As String

        ''' <summary>
        ''' Gets or sets whether the request targets the Kids library.
        ''' </summary>
        ''' <value>
        ''' True for the Kids destination; otherwise, false for Adults.
        ''' </value>
        Friend Property IsKids As Boolean

        ''' <summary>
        ''' Gets or sets the time the pending notification was recorded.
        ''' </summary>
        ''' <value>
        ''' The creation timestamp expressed in UTC.
        ''' </value>
        Friend Property CreatedAtUtc As DateTimeOffset

        ''' <summary>
        ''' Gets or sets the time of the last successful availability check.
        ''' </summary>
        ''' <value>
        ''' The latest successful check timestamp in UTC, or Nothing before the first check.
        ''' </value>
        Friend Property LastCheckedAtUtc As DateTimeOffset?

        ''' <summary>
        ''' Gets or sets the time of the next scheduled availability check.
        ''' </summary>
        ''' <value>
        ''' The next check timestamp in UTC, or Nothing when no check has been scheduled.
        ''' </value>
        Friend Property NextCheckAtUtc As DateTimeOffset?

        ''' <summary>
        ''' Gets or sets the latest redacted monitoring error.
        ''' </summary>
        ''' <value>
        ''' An error description without credentials, or Nothing when no error is recorded.
        ''' </value>
        Friend Property LastError As String

        ''' <summary>
        ''' Gets or sets the time library availability was first confirmed.
        ''' </summary>
        ''' <value>
        ''' The observed availability timestamp in UTC, or Nothing until availability is confirmed.
        ''' </value>
        Friend Property AvailableAtUtc As DateTimeOffset?

        ''' <summary>
        ''' Gets or sets the time the completion notification was successfully sent.
        ''' </summary>
        ''' <value>
        ''' The notification timestamp in UTC, or Nothing while notification remains pending.
        ''' </value>
        Friend Property NotifiedAtUtc As DateTimeOffset?

        ''' <summary>
        ''' Gets or sets the completion notification message identifier.
        ''' </summary>
        ''' <value>
        ''' The Discord message identifier returned after sending, or Nothing before notification.
        ''' </value>
        Friend Property NotificationMessageId As ULong?
    End Class
End Namespace

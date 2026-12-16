Namespace Classes.SeerrApi.Classes

    ''' <summary>
    ''' Holds the request details and latest progress for a tracked film or TV season.
    ''' </summary>
    Friend Class RequestTrackingState

        ''' <summary>
        ''' Gets or sets the identifier assigned to the request by Seerr.
        ''' </summary>
        ''' <value>
        ''' The Seerr request identifier, or zero when no request has been associated.
        ''' </value>
        Friend Property RequestId As Integer
        ''' <summary>
        ''' Gets or sets the selected destination server identifier.
        ''' </summary>
        ''' <value>The verified server ID, including valid ID zero for Kids.</value>
        Friend Property ServerId As Integer?

        ''' <summary>
        ''' Gets or sets the selected destination display name.
        ''' </summary>
        ''' <value>The Radarr or Sonarr destination name.</value>
        Friend Property DestinationName As String

        ''' <summary>
        ''' Gets or sets whether the request targets the Kids library.
        ''' </summary>
        ''' <value>True for Kids; false for Adults.</value>
        Friend Property IsKids As Boolean

        ''' <summary>
        ''' Gets or sets the TMDB identifier of the tracked film or TV series.
        ''' </summary>
        ''' <value>
        ''' The TMDB media identifier.
        ''' </value>
        Friend Property MediaId As Integer

        ''' <summary>
        ''' Gets or sets the type of media being tracked.
        ''' </summary>
        ''' <value>
        ''' The Seerr media type, either "movie" or "tv".
        ''' </value>
        Friend Property MediaType As String

        ''' <summary>
        ''' Gets or sets the title of the tracked film or TV series.
        ''' </summary>
        ''' <value>
        ''' The display title of the media.
        ''' </value>
        Friend Property Title As String

        ''' <summary>
        ''' Gets or sets the TV season number being tracked.
        ''' </summary>
        ''' <value>
        ''' The selected season number, or Nothing when tracking a film.
        ''' </value>
        Friend Property Season As Integer?

        ''' <summary>
        ''' Gets or sets the latest request status reported by Seerr.
        ''' </summary>
        ''' <value>
        ''' The numeric request status, or zero when it has not been retrieved.
        ''' </value>
        Friend Property RequestStatus As Integer

        ''' <summary>
        ''' Gets or sets the latest media availability status reported by Seerr.
        ''' </summary>
        ''' <value>
        ''' The numeric media status, or zero when it has not been retrieved.
        ''' </value>
        Friend Property MediaStatus As Integer

        ''' <summary>
        ''' Gets or sets the date and time when local tracking began.
        ''' </summary>
        ''' <value>
        ''' The tracking start time, initially set to the current local time.
        ''' This does not indicate when the download started.
        ''' </value>
        Friend Property StartedAt As DateTimeOffset = DateTimeOffset.Now

        ''' <summary>
        ''' Gets or sets the date and time of the latest successful progress check.
        ''' </summary>
        ''' <value>
        ''' The latest check time, or Nothing when no check has completed.
        ''' </value>
        Friend Property LastCheckedAt As DateTimeOffset?

        ''' <summary>
        ''' Gets or sets the date and time when the tracked media was observed
        ''' to be available in the library.
        ''' </summary>
        ''' <value>
        ''' The observed completion time, or Nothing until availability is confirmed.
        ''' </value>
        Friend Property CompletedAt As DateTimeOffset?

        ''' <summary>
        ''' Gets or sets the download progress items returned by the latest check.
        ''' </summary>
        ''' <value>
        ''' The available download progress items, initially an empty list.
        ''' </value>
        Friend Property Downloads As New List(Of DownloadProgressItem)

        ''' <summary>
        ''' Gets the reported time remaining for each download that supplies it.
        ''' </summary>
        ''' <value>
        ''' A comma-separated list of reported times, or an explanatory message
        ''' when no download supplies a time remaining.
        ''' </value>
        Friend ReadOnly Property TimeRemaining As String
            Get
                Dim values = Downloads.Where(Function(d) Not String.IsNullOrWhiteSpace(d.TimeLeft)).
                                       Select(Function(d) d.TimeLeft).
                                       ToArray()

                Return If(values.Length = 0, "Unknown (not supplied by Seerr)", String.Join(", ", values))
            End Get
        End Property
    End Class
End Namespace

Namespace Classes.SeerrApi.Classes

    ''' <summary>
    ''' Represents download progress reported by Seerr for a film or TV episode.
    ''' </summary>
    Friend Class DownloadProgressItem

        ''' <summary>
        ''' Gets or sets the title of the release being downloaded.
        ''' </summary>
        ''' <value>
        ''' The release title supplied by Seerr.
        ''' </value>
        Friend Property Title As String

        ''' <summary>
        ''' Gets or sets the total download size in bytes.
        ''' </summary>
        ''' <value>
        ''' The total size in bytes, or Nothing when unavailable.
        ''' </value>
        Friend Property Size As Long?

        ''' <summary>
        ''' Gets or sets the number of bytes remaining to download.
        ''' </summary>
        ''' <value>
        ''' The remaining size in bytes, or Nothing when unavailable.
        ''' </value>
        Friend Property SizeLeft As Long?

        ''' <summary>
        ''' Gets or sets the download status reported by Seerr.
        ''' </summary>
        ''' <value>
        ''' The status supplied by the underlying download service.
        ''' </value>
        Friend Property Status As String

        ''' <summary>
        ''' Gets or sets the estimated time remaining as reported by Seerr.
        ''' </summary>
        ''' <value>
        ''' The time remaining as a string, or Nothing when unavailable.
        ''' </value>
        Friend Property TimeLeft As String

        ''' <summary>
        ''' Gets or sets the estimated date and time of download completion.
        ''' </summary>
        ''' <value>
        ''' The estimated completion time, or Nothing when unavailable.
        ''' </value>
        Friend Property EstimatedCompletionTime As DateTimeOffset?

        ''' <summary>
        ''' Gets or sets the episode information associated with the download.
        ''' </summary>
        ''' <value>
        ''' The episode information supplied by Seerr, or Nothing for a film
        ''' or when episode information is unavailable.
        ''' </value>
        Friend Property Episode As JObject

        ''' <summary>
        ''' Gets the download completion percentage calculated from the total
        ''' size and remaining bytes.
        ''' </summary>
        ''' <value>
        ''' A percentage between zero and one hundred, or Nothing when
        ''' either size is unavailable or the total size is not positive.
        ''' </value>
        Friend ReadOnly Property PercentComplete As Double?
            Get
                If Not Size.HasValue OrElse Size.Value <= 0 OrElse Not SizeLeft.HasValue Then
                    Return Nothing
                End If

                Return Math.Clamp(100.0 * (Size.Value - SizeLeft.Value) / Size.Value, 0, 100)
            End Get
        End Property
    End Class
End Namespace

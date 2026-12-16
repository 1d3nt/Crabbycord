Namespace Classes.SeerrApi.EventArgs

    ''' <summary>
    ''' Contains tracking information for a film or TV season that has
    ''' become available in the media library.
    ''' </summary>
    Friend Class DownloadFinishedEventArgs
        Inherits System.EventArgs

        ''' <summary>
        ''' Gets the tracking information associated with the completed request.
        ''' </summary>
        ''' <value>
        ''' The request details and progress recorded when availability
        ''' was confirmed.
        ''' </value>
        Friend ReadOnly Property TrackingState As RequestTrackingState

        ''' <summary>
        ''' Creates a new instance of the <see cref="DownloadFinishedEventArgs"/> class.
        ''' </summary>
        ''' <param name="trackingState">
        ''' The tracking information for the film or TV season that is now available.
        ''' </param>
        ''' <exception cref="ArgumentNullException">
        ''' Thrown when <paramref name="trackingState"/> is Nothing.
        ''' </exception>
        Friend Sub New(trackingState As RequestTrackingState)
            ArgumentNullException.ThrowIfNull(trackingState)
            Me.TrackingState = trackingState
        End Sub
    End Class
End Namespace

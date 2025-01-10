Imports Crabbycord.Classes.GoogleAPIs.YouTube.VideoAnnouncements.Models

Namespace Classes.GoogleAPIs.YouTube.VideoAnnouncements.CustomEventArgs

    ''' <summary>
    ''' Provides data for video-related events in the YouTube video announcement system.
    ''' </summary>
    ''' <remarks>
    ''' This class is used to encapsulate details of a video event, specifically the video 
    ''' information that triggered the event. It inherits from <see cref="EventArgs"/> 
    ''' to provide additional context for the video event.
    ''' </remarks>
    Public Class VideoEventArgs
        Inherits EventArgs

        ''' <summary>
        ''' Gets or sets the video associated with the event.
        ''' </summary>
        ''' <value>
        ''' A <see cref="YouTubeVideo"/> instance representing the video information.
        ''' </value>
        ''' <remarks>
        ''' This property holds the video details that are relevant to the event. 
        ''' The <see cref="YouTubeVideo"/> class encapsulates various attributes of the video, 
        ''' such as its ID, title, and other metadata.
        ''' </remarks>
        Public Property Video As YouTubeVideo 

        ''' <summary>
        ''' Initializes a new instance of the <see cref="VideoEventArgs"/> class.
        ''' </summary>
        ''' <param name="video">
        ''' The video information associated with the event.
        ''' </param>
        ''' <remarks>
        ''' The constructor initializes a new instance of the <see cref="VideoEventArgs"/> class
        ''' with the provided <see cref="YouTubeVideo"/> instance, setting the <see cref="Video"/> property 
        ''' to the supplied value.
        ''' </remarks>
        Public Sub New(video As YouTubeVideo)
            Me.Video = video
        End Sub
    End Class
End Namespace

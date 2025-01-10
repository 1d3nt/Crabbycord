Namespace Classes.GoogleAPIs.YouTube.VideoAnnouncements.CustomEventArgs

    ''' <summary>
    ''' Provides event data for requests in the video announcements process.
    ''' </summary>
    ''' <remarks>
    ''' This class is used to encapsulate the details of a request event, specifically the body of the request.
    ''' It inherits from <see cref="EventArgs"/> to be used in event handling scenarios where additional data needs to be passed.
    ''' </remarks>
    Public Class RequestEventArgs
        Inherits EventArgs

        ''' <summary>
        ''' Gets or sets the body of the request.
        ''' </summary>
        ''' <value>
        ''' A <see cref="String"/> representing the body of the request.
        ''' </value>
        ''' <remarks>
        ''' This property contains the payload or message that is part of the request event.
        ''' It is initialized through the constructor and can be accessed or modified as needed.
        ''' </remarks>
        Public Property Body As String

        ''' <summary>
        ''' Initializes a new instance of the <see cref="RequestEventArgs"/> class.
        ''' </summary>
        ''' <param name="body">
        ''' The body of the request. 
        ''' </param>
        ''' <remarks>
        ''' This constructor sets the <see cref="Body"/> property to the provided value.
        ''' </remarks>
        Public Sub New(body As String)
            Me.Body = body
        End Sub
    End Class
End Namespace

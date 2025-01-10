Namespace Classes.GoogleAPIs.YouTube.VideoAnnouncements.Subscriptions

    ''' <summary>
    ''' Represents a subscription to a YouTube channel for video announcements.
    ''' </summary>
    Public Class ListenerSubscription
        ''' <summary>
        ''' Gets or sets the unique identifier for the YouTube channel associated with this subscription.
        ''' </summary>
        ''' <value>
        ''' A <see cref="String"/> representing the channel ID.
        ''' </value>
        <JsonProperty>
        Public Property ChannelId As String

        ''' <summary>
        ''' Gets or sets the collection of video IDs that are being monitored for this subscription.
        ''' </summary>
        ''' <value>
        ''' An <see cref="ICollection(Of String)"/> containing the video IDs.
        ''' </value>
        <JsonProperty>
        Public Property Videos As ICollection(Of String)

        ''' <summary>
        ''' Gets or sets the date and time when the subscription was started.
        ''' </summary>
        ''' <value>
        ''' A <see cref="System.DateTime"/> representing the start time of the subscription, or <b>Nothing</b> if not set.
        ''' </value>
        <JsonProperty>
        Public Property StartedAt As DateTime?

#Disable Warning BC42309 ' XML comment has a tag with a 'cref' attribute that could not be resolved
        ''' <summary>
        ''' Gets or sets the date and time when the subscription expires.
        ''' </summary>
        ''' <value>
        ''' A <see cref="DateTime?"/> representing the expiration time of the subscription, or <b>Nothing</b> if not set.
        ''' </value>
        <JsonProperty>
        Public Property ExpiresAt As DateTime?
#Enable Warning BC42309 ' XML comment has a tag with a 'cref' attribute that could not be resolved

        ''' <summary>
        ''' Gets or sets the token used to verify the subscription.
        ''' </summary>
        ''' <value>
        ''' A <see cref="String"/> representing the verification token.
        ''' </value>
        <JsonProperty>
        Public Property VerifyToken As String

        ''' <summary>
        ''' Gets or sets a value indicating whether the subscription has been verified.
        ''' </summary>
        ''' <value>
        ''' <b>True</b> if the subscription is verified; otherwise, <b>False</b>.
        ''' </value>
        <JsonProperty>
        Public Property IsVerified As Boolean

        ''' <summary>
        ''' Initializes a new instance of the <see cref="ListenerSubscription"/> class.
        ''' </summary>
        ''' <remarks>
        ''' The constructor initializes the <see cref="Videos"/> property to an empty list.
        ''' </remarks>
        Public Sub New()
            Videos = New List(Of String)()
        End Sub
    End Class
End Namespace

Imports Crabbycord.Classes.GoogleAPIs.YouTube.VideoAnnouncements.Subscriptions

Namespace Classes.GoogleAPIs.YouTube.VideoAnnouncements.Session

    ''' <summary>
    ''' Represents a session for managing YouTube video announcements.
    ''' </summary>
    Public Class ListenerSession
        ''' <summary>
        ''' Gets or sets the host address for the session.
        ''' </summary>
        ''' <value>
        ''' A <see cref="String"/> representing the host address.
        ''' </value>
        <JsonProperty>
        Public Property Host As String

        ''' <summary>
        ''' Gets or sets the port number for the session.
        ''' </summary>
        ''' <value>
        ''' An <see cref="System.Int32"/> representing the port number.
        ''' </value>
        <JsonProperty>
        Public Property Port As Integer

        ''' <summary>
        ''' Gets or sets the callback URL for the session.
        ''' </summary>
        ''' <value>
        ''' A <see cref="String"/> representing the callback URL.
        ''' </value>
        <JsonProperty>
        Public Property CallbackUrl As String

        ''' <summary>
        ''' Gets or sets the collection of subscriptions associated with this session.
        ''' </summary>
        ''' <value>
        ''' An <see cref="IEnumerable(Of ListenerSubscription)"/> representing the list of subscriptions.
        ''' </value>
        <JsonProperty>
        Public Property Subscriptions As IEnumerable(Of ListenerSubscription)

        ''' <summary>
        ''' Initializes a new instance of the <see cref="ListenerSession"/> class.
        ''' </summary>
        ''' <remarks>
        ''' The constructor initializes the <see cref="Subscriptions"/> property to an empty list.
        ''' </remarks>
        Friend Sub New()
            Subscriptions = New List(Of ListenerSubscription)()
        End Sub

        ''' <summary>
        ''' Converts the current <see cref="ListenerSession"/> instance to its JSON representation.
        ''' This method is currently not in use but is kept for possible future use and for completeness.
        ''' The method is marked with UsedImplicitly to indicate that it is expected to be used
        ''' implicitly, even though it is not actively called at the moment.
        ''' </summary>
        ''' <returns>
        ''' A <see cref="String"/> containing the JSON representation of the current instance.
        ''' </returns>
        <UsedImplicitly>
        Public Function ToJson() As String
            Return JsonConvert.SerializeObject(Me)
        End Function

        ''' <summary>
        ''' Creates a <see cref="ListenerSession"/> instance from its JSON representation.
        ''' </summary>
        ''' <param name="json">
        ''' A <see cref="String"/> containing the JSON representation of a <see cref="ListenerSession"/>.
        ''' </param>
        ''' <returns>
        ''' A <see cref="ListenerSession"/> instance created from the provided JSON string.
        ''' </returns>
        Public Shared Function FromJson(json As String) As ListenerSession
            Return JsonConvert.DeserializeObject(Of ListenerSession)(json)
        End Function
    End Class
End Namespace

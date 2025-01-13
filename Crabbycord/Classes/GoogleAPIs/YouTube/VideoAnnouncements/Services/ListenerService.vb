Imports System.Timers
Imports Crabbycord.Classes.GoogleAPIs.YouTube.VideoAnnouncements.CustomEventArgs
Imports Crabbycord.Classes.GoogleAPIs.YouTube.VideoAnnouncements.Models
Imports Crabbycord.Classes.GoogleAPIs.YouTube.VideoAnnouncements.PubSub
Imports Crabbycord.Classes.GoogleAPIs.YouTube.VideoAnnouncements.Session
Imports Crabbycord.Classes.GoogleAPIs.YouTube.VideoAnnouncements.Subscriptions
Imports Crabbycord.Classes.GoogleAPIs.YouTube.VideoAnnouncements.WebService

Namespace Classes.GoogleAPIs.YouTube.VideoAnnouncements.Services

    ''' <summary>
    ''' A service that listens for YouTube video announcements through PubSub notifications. 
    ''' It manages subscriptions, processes video data, and raises events when new videos are published.
    ''' </summary>
    ''' <remarks>
    ''' This class implements <see cref="IDisposable"/> to manage resources like the HTTP server and PubSub client.
    ''' It allows subscribing, unsubscribing, and handling subscription verification for YouTube channels.
    ''' </remarks>
    Public NotInheritable Class ListenerService
        Implements IDisposable

        ''' <summary>
        ''' Indicates whether the object has been disposed.
        ''' </summary>
        Private _isDisposed As Boolean

        ''' <summary>
        ''' The HTTP server instance used to handle incoming requests.
        ''' </summary>
        Private _httpServer As HttpServer

        ''' <summary>
        ''' The PubSub client used to manage subscriptions with the YouTube PubSub service.
        ''' </summary>
        Private _pubSubClient As PubSubClient

        ''' <summary>
        ''' The timer used for periodically checking subscription expiration.
        ''' </summary>
        Private _timer As Timer

        ''' <summary>
        ''' The host address for the HTTP server.
        ''' </summary>
        Private ReadOnly _host As String

        ''' <summary>
        ''' The port number for the HTTP server.
        ''' </summary>
        Private ReadOnly _port As Integer

        ''' <summary>
        ''' The callback URL used for YouTube PubSub subscriptions.
        ''' </summary>
        Private ReadOnly _callbackUrl As String

        ''' <summary>
        ''' The list of subscriptions managed by the listener service.
        ''' </summary>
        Private ReadOnly _subscriptions As List(Of ListenerSubscription)

        ''' <summary>
        ''' Event triggered when a new video is published on a subscribed channel.
        ''' </summary>
        Public Event NewVideoPublished As EventHandler(Of VideoEventArgs)

        ''' <summary>
        ''' Event triggered when a channel subscription is verified.
        ''' </summary>
        Public Event ChannelVerified As EventHandler

        ''' <summary>
        ''' Raises the <see cref="NewVideoPublished"/> event.
        ''' </summary>
        ''' <param name="e">
        ''' Contains the data for the event.
        ''' </param>
        Private Sub OnNewVideoPublished(e As VideoEventArgs)
            RaiseEvent NewVideoPublished(Me, e)
        End Sub

        ''' <summary>
        ''' Raises the <see cref="ChannelVerified"/> event.
        ''' </summary>
        ''' <param name="e">
        ''' Contains the data for the event.
        ''' </param>
        Private Sub OnChannelVerified(e As EventArgs)
            RaiseEvent ChannelVerified(Me, e)
        End Sub

        ''' <summary>
        ''' Gets the current session information for the listener service.
        ''' </summary>
        ''' <value>
        ''' A <see cref="ListenerSession"/> object containing the current host, port, callback URL, and subscriptions.
        ''' </value>
        Public ReadOnly Property Session As ListenerSession
            Get
                Return New ListenerSession With {
                        .Host = _host,
                        .Port = _port,
                        .CallbackUrl = _callbackUrl,
                        .Subscriptions = _subscriptions
                    }
            End Get
        End Property

        ''' <summary>
        ''' Initializes a new instance of the <see cref="ListenerService"/> class with the specified host address, port, and callback URL.
        ''' </summary>
        ''' <param name="host">
        ''' The host address for the HTTP server.
        ''' </param>
        ''' <param name="port">
        ''' The port number for the HTTP server.
        ''' </param>
        ''' <param name="callbackUrl">
        ''' The callback URL used for YouTube PubSub subscriptions.
        ''' </param>
        Public Sub New(host As String, port As Integer, callbackUrl As String)
            _host = host
            _port = port
            _callbackUrl = callbackUrl
            _subscriptions = New List(Of ListenerSubscription)()

            InitializeListener()
        End Sub

        ''' <summary>
        ''' Initializes a new instance of the <see cref="ListenerService"/> class using an existing <see cref="ListenerSession"/> object.
        ''' </summary>
        ''' <param name="session">
        ''' The <see cref="ListenerSession"/> object containing the host address, port, callback URL, and subscriptions.
        ''' </param>
        Public Sub New(session As ListenerSession)
            _host = session.Host
            _port = session.Port
            _callbackUrl = session.CallbackUrl
            _subscriptions = session.Subscriptions.ToList()

            InitializeListener()
        End Sub

        ''' <summary>
        ''' Calls the initialization methods for the HTTP server, PubSub client, and timer.
        ''' </summary>
        Private Sub InitializeListener()
            InitializeHttpServer()
            InitializePubSubClient()
            InitializeTimer()
        End Sub

        ''' <summary>
        ''' Initializes the HTTP server.
        ''' </summary>
        Private Sub InitializeHttpServer()
            _httpServer = New HttpServer(_host, _port)
            AddHandler _httpServer.SubscriptionVerified, AddressOf OnSubscriptionVerified
            AddHandler _httpServer.Request, AddressOf OnRequest
        End Sub

        ''' <summary>
        ''' Initializes the PubSub client.
        ''' </summary>
        Private Sub InitializePubSubClient()
            _pubSubClient = New PubSubClient()
        End Sub

        ''' <summary>
        ''' Initializes and starts the timer.
        ''' </summary>
        Private Sub InitializeTimer()
            _timer = New Timer With {.Interval = 1000}
            AddHandler _timer.Elapsed, AddressOf OnTimerElapsed
            _timer.Start()
        End Sub

        ''' <summary>
        ''' Starts the HTTP server and subscribes to all channels in the subscription list asynchronously.
        ''' </summary>
        ''' <remarks>
        ''' This method initializes the HTTP server and processes each subscription in the list by calling 
        ''' the <see cref="SubscribeAsync"/> method for each subscription.
        ''' </remarks>
        Public Async Function StartAsync() As Task
            _httpServer.Start()

            For Each subscription In _subscriptions
                Await SubscribeAsync(subscription)
            Next
        End Function

        ''' <summary>
        ''' Stops the HTTP server and disposes of the timer.
        ''' </summary>
        ''' <remarks>
        ''' This method stops the HTTP server and disposes of the timer to clean up resources.
        ''' </remarks>
        Public Sub [Stop]()
            _httpServer.Stop()
            _timer.Stop()
            _timer.Dispose()
        End Sub

        ''' <summary>
        ''' Subscribes to a channel with the specified channel ID asynchronously.
        ''' </summary>
        ''' <param name="channelId">
        ''' The ID of the channel to subscribe to.
        ''' </param>
        ''' <remarks>
        ''' If the channel is not already subscribed, this method creates a new subscription with a generated 
        ''' verification token and adds it to the subscription list. It then calls the <see cref="SubscribeAsync"/>
        ''' method to perform the actual subscription process.
        ''' </remarks>
        Public Async Function SubscribeAsync(channelId As String) As Task
            If HasChannel(channelId) Then
                Exit Function
            End If

            Dim subscription As New ListenerSubscription With {
                .ChannelId = channelId,
                .VerifyToken = GenerateVerifyToken(),
                .StartedAt = DateTime.UtcNow
            }

            _subscriptions.Add(subscription)

            Await SubscribeAsync(subscription)
        End Function

        ''' <summary>
        ''' Subscribes to a channel using the provided subscription object asynchronously.
        ''' </summary>
        ''' <param name="subscription">
        ''' The <see cref="ListenerSubscription"/> object containing details for the subscription.
        ''' </param>
        ''' <remarks>
        ''' This method performs the actual subscription process by calling the <see cref="PubSubClient.SubscribeAsync"/> 
        ''' method with the details from the provided subscription object. It also throws an exception if the subscription fails.
        ''' </remarks>
        Private Async Function SubscribeAsync(subscription As ListenerSubscription) As Task
            If _httpServer.IsRunning Then
                Dim result = Await _pubSubClient.SubscribeAsync(subscription.ChannelId, subscription.VerifyToken, _callbackUrl)

                If Not result Then
                    Throw New Exception($"Unable to subscribe to '{subscription.ChannelId}' channel")
                End If
            End If
        End Function

        ''' <summary>
        ''' Unsubscribes from the specified channel.
        ''' </summary>
        ''' <param name="channelId">The ID of the channel to unsubscribe from.</param>
        ''' <remarks>
        ''' This method removes the subscription for the given channel ID from the internal list and performs the unsubscribe operation
        ''' with the PubSub client if the HTTP server is running. If the specified channel ID is not found in the list of subscriptions,
        ''' no action is taken.
        ''' </remarks>
        Public Async Function UnsubscribeAsync(channelId As String) As Task
            Dim subscription = _subscriptions.FirstOrDefault(Function(s) s.ChannelId = channelId)

            If subscription Is Nothing Then
                Exit Function
            End If

            _subscriptions.Remove(subscription)
            UpdateSession()

            If _httpServer.IsRunning Then
                Await _pubSubClient.UnsubscribeAsync(channelId, subscription.VerifyToken, _callbackUrl)
            End If
        End Function

        ''' <summary>
        ''' Updates the session with the current subscriptions and saves it to the session file.
        ''' </summary>
        ''' <remarks>
        ''' This method is introduced to fix the issue where previous subscriptions were not being properly removed
        ''' from the session file. It updates the session with the current subscription list and then saves it to the session file.
        ''' This method might be removed in future versions if the subscription removal issue is fully resolved.
        ''' </remarks>
        Private Sub UpdateSession()
            Dim updatedSession = Session
            updatedSession.Subscriptions = _subscriptions
            SubscriptionManager.SaveSession(updatedSession) 
        End Sub

        ''' <summary>
        ''' Checks if a subscription for the specified channel ID exists.
        ''' </summary>
        ''' <param name="channelId">The ID of the channel to check for.</param>
        ''' <returns><c>True</c> if a subscription for the specified channel ID exists; otherwise, <c>False</c>.</returns>
        ''' <remarks>
        ''' This method queries the internal list of subscriptions to determine if there is a subscription associated with the given channel ID.
        ''' </remarks>
        Private Function HasChannel(channelId As String) As Boolean
            Return _subscriptions.Any(Function(s) s.ChannelId = channelId)
        End Function

        ''' <summary>
        ''' Generates a new verification token.
        ''' </summary>
        ''' <returns>A string representing the generated verification token.</returns>
        ''' <remarks>
        ''' This method creates a new verification token using a GUID, encoded as a Base64 string, and removes characters that are not suitable for use in URLs.
        ''' </remarks>
        Private Shared Function GenerateVerifyToken() As String
            Return Convert.ToBase64String(Guid.NewGuid().ToByteArray()).Replace("=", "").Replace("+", "")
        End Function

        ''' <summary>
        ''' Handles the event when a subscription is verified.
        ''' </summary>
        ''' <param name="sender">The sender of the event.</param>
        ''' <param name="e">The event data.</param>
        ''' <remarks>
        ''' This method updates the subscription status and raises the <see cref="ChannelVerified"/> event.
        ''' </remarks>
        Private Sub OnSubscriptionVerified(sender As Object, e As SubscriptionEventArgs)
            Dim subscription = _subscriptions.FirstOrDefault(Function(s) s.VerifyToken = e.VerifyToken)

            If subscription IsNot Nothing Then
                subscription.IsVerified = True
                subscription.ExpiresAt = DateTime.UtcNow.AddSeconds(e.LeaseSeconds)
            End If

            OnChannelVerified()
        End Sub

        ''' <summary>
        ''' Handles the event when a channel is verified.
        ''' </summary>
        ''' <remarks>
        ''' This method raises the <see cref="ChannelVerified"/> event.
        ''' </remarks>
        Private Sub OnChannelVerified()
            OnChannelVerified(EventArgs.Empty)
        End Sub

        ''' <summary>
        ''' Handles incoming requests and processes video data from the request body.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">Event data containing the request information.</param>
        ''' <remarks>
        ''' This method parses the video data from the request body, checks if it matches any of the current subscriptions, and if so, processes it.
        ''' </remarks>
        Private Sub OnRequest(sender As Object, e As RequestEventArgs)
            Try
                Dim video = ParseVideoFromRequest(e.Body)
                Dim subscription = If(video.ChannelId IsNot Nothing, 
                                      _subscriptions.FirstOrDefault(Function(s) s.ChannelId = video.ChannelId), 
                                      Nothing)


                If video IsNot Nothing AndAlso IsVideoValidForSubscription(video) Then
                    ProcessVideo(subscription, video)
                End If
            Catch ex As Exception
                Console.WriteLine($"Why is this happening now ..... {ex.Message}")
            End Try
        End Sub

        ''' <summary>
        ''' Checks if the video is valid for any of the current subscriptions.
        ''' </summary>
        ''' <param name="video">The video to check.</param>
        ''' <returns>True if the video is valid for a subscription, False otherwise.</returns>
        Private Function IsVideoValidForSubscription(video As YouTubeVideo) As Boolean
            Dim subscription = _subscriptions.FirstOrDefault(Function(s) s.ChannelId = video.ChannelId)
            If subscription Is Nothing OrElse video.Published < subscription.StartedAt OrElse subscription.Videos.Contains(video.Id) Then
                Return False
            End If

            Return True
        End Function

        ''' <summary>
        ''' Parses the video data from the request body.
        ''' </summary>
        ''' <param name="requestBody">The body of the request.</param>
        ''' <returns>The parsed video, or Nothing if the video could not be parsed.</returns>
        Private Shared Function ParseVideoFromRequest(requestBody As String) As YouTubeVideo
            Return YouTubeVideo.FromXml(requestBody)
        End Function

        ''' <summary>
        ''' Processes the video and adds it to the subscription.
        ''' </summary>
        ''' <param name="subscription">The subscription to which the video belongs.</param>
        ''' <param name="video">The video to process.</param>
        Private Sub ProcessVideo(subscription As ListenerSubscription, video As YouTubeVideo)
            subscription.Videos.Add(video.Id)
            OnNewVideoPublished(New VideoEventArgs(video))
        End Sub

        ''' <summary>
        ''' Periodically checks and renews subscriptions that are close to expiring.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">Event data containing the elapsed time information.</param>
        ''' <remarks>Return
        ''' This method is called at regular intervals to check for subscriptions that are close to expiring (less than 60 minutes) and renew them if necessary.
        ''' </remarks>
        Private Async Sub OnTimerElapsed(sender As Object, e As ElapsedEventArgs)
            If Not _httpServer.IsRunning Then
                Exit Sub
            End If

            For Each subscription In From subscription1 In _subscriptions Where subscription1.ExpiresAt.HasValue Where (subscription1.ExpiresAt.Value - Date.UtcNow).TotalMinutes < 60
                Await SubscribeAsync(subscription)
            Next
        End Sub

#Region " IDisposable "

        ''' <summary>
        ''' Releases all resources used by the <see cref="HttpServer"/> object.
        ''' </summary>
        Public Sub Dispose() Implements IDisposable.Dispose
            Dispose(True)
        End Sub

        ''' <summary>
        ''' Disposes the managed resources.
        ''' </summary>
        ''' <param name="disposing">A boolean value indicating whether to dispose managed resources.</param>
        Private Sub Dispose(disposing As Boolean)
            If disposing AndAlso Not _isDisposed Then
                _isDisposed = True
                _httpServer.Dispose()
            End If
        End Sub
    End Class
#End Region ' IDisposable

End Namespace
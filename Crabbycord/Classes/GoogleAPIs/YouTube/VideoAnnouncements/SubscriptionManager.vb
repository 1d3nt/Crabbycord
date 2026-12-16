Imports Crabbycord.Classes.GoogleAPIs.YouTube.Classes
Imports Crabbycord.Classes.GoogleAPIs.YouTube.VideoAnnouncements.CustomEventArgs
Imports Crabbycord.Classes.GoogleAPIs.YouTube.VideoAnnouncements.Services
Imports Crabbycord.Classes.GoogleAPIs.YouTube.VideoAnnouncements.Session

Namespace Classes.GoogleAPIs.YouTube.VideoAnnouncements

    ''' <summary>
    ''' Manages YouTube video subscriptions, handling subscription and unsubscription processes.
    ''' </summary>
    ''' <remarks>
    ''' This class is responsible for subscribing to and unsubscribing from YouTube channels,
    ''' and for managing the listener that handles video events. It maintains a dictionary
    ''' of channel names and their corresponding IDs, allowing dynamic subscription management.
    ''' </remarks>
    Friend Class SubscriptionManager

        ''' <summary>
        ''' The callback URL used for ngrok forwarding.
        ''' </summary>
        ''' <remarks>
        ''' - On production server, use the URL or public IP.
        ''' - Examples:
        '''     - https://mydomain.com
        '''     - http://ip-address:port
        ''' </remarks>
        Private Const CallbackUrl As String = "https://legal-viper-bold.ngrok-free.app"

        ''' <summary>
        ''' The host used for the listener service. This is always "localhost".
        ''' </summary>
        Private Const Host As String = "localhost"

        ''' <summary>
        ''' The port used for the listener service. 
        ''' If forwarding is enabled: The same port that was used in ngrok.
        ''' If forwarding is disabled: 80 in https://mydomain.com case or port from http://ip-address:port.
        ''' </summary>
        Private Const Port As Integer = 8065

        ''' <summary>
        ''' The service that listens for YouTube video announcements.
        ''' </summary>
        Private _listener As ListenerService

        ''' <summary>
        ''' Dictionary to store channel names and their corresponding IDs for subscription.
        ''' </summary>
        Private ReadOnly _channelSubscriptions As New Dictionary(Of String, String) From {
                {"ChannelNameDrGreer", "UCC6B4Y0oFACv9QBlf0ebBcg"},
                {"ChannelNameOwner", "UCoez3A1Y_r3lfij12md9IRQ"}
            }

        ''' <summary>
        ''' Starts the subscription process for the channels specified in the channelSubscriptions dictionary.
        ''' </summary>
        Public Async Function StartSubscriptionAsync() As Task
            _listener = CreateListener()

            AddHandler _listener.NewVideoPublished, AddressOf OnNewVideoPublished
            AddHandler _listener.ChannelVerified, AddressOf OnChannelVerified

            For Each channelId In _channelSubscriptions.Values
                Await _listener.SubscribeAsync(channelId).ConfigureAwait(False)
            Next

            Await _listener.StartAsync().ConfigureAwait(False)

            SaveSession(_listener.Session)
            Logger.WriteLogToConsole("Monitoring and listening for YouTube subscriptions.")
        End Function

        ''' <summary>
        ''' Unsubscribes from all channels listed in the channelSubscriptions dictionary.
        ''' </summary>
        Public Async Function UnsubscribeFromAllChannelsAsync() As Task
            If _listener IsNot Nothing Then
                For Each channelId In _channelSubscriptions.Values
                    Await _listener.UnsubscribeAsync(channelId).ConfigureAwait(False)
                Next
                _listener.Stop()
            End If
        End Function

        ''' <summary>
        ''' Unsubscribes from a single YouTube channel based on the provided channel ID.
        ''' </summary>
        ''' <param name="channelId">The ID of the YouTube channel to unsubscribe from.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Public Async Function UnsubscribeFromChannelAsync(channelId As String) As Task
            If _listener IsNot Nothing Then
                If _channelSubscriptions.ContainsValue(channelId) Then
                    Await _listener.UnsubscribeAsync(channelId).ConfigureAwait(False)
                End If
            End If
        End Function

        ''' <summary>
        ''' Creates a new instance of the ListenerService.
        ''' </summary>
        ''' <returns>
        ''' A new instance of the ListenerService. If a session exists and its CallbackUrl matches the current CallbackUrl, 
        ''' the ListenerService is created with the existing session. Otherwise, a new ListenerService is created with the specified Host, Port, and CallbackUrl.
        ''' </returns>
        Private Shared Function CreateListener() As ListenerService
            Dim session = LoadSession()

            If session IsNot Nothing AndAlso Not String.Equals(session.CallbackUrl, CallbackUrl, StringComparison.OrdinalIgnoreCase) Then
                BotInstance.SendDebugMessage($"Stored WebSub CallbackUrl ('{session.CallbackUrl}') does not match current CallbackUrl ('{CallbackUrl}'). Resetting session.")
                session = Nothing
            End If

            If session Is Nothing Then
                Return New ListenerService(Host, Port, CallbackUrl)
            Else
                Return New ListenerService(session)
            End If
        End Function

        ''' <summary>
        ''' Loads the listener session from the session file.
        ''' </summary>
        ''' <returns>
        ''' The <see cref="ListenerSession"/> object if the session file exists and is successfully read;
        ''' otherwise, returns <c>Nothing</c>.
        ''' </returns>
        Private Shared Function LoadSession() As ListenerSession
            Dim sessionPath As String = GetSessionFilePath
            If File.Exists(sessionPath) Then
                Dim json As String = File.ReadAllText(sessionPath)
                Return ListenerSession.FromJson(json)
            Else
                Return Nothing
            End If
        End Function

        ''' <summary>
        ''' Saves the listener session to the session file.
        ''' </summary>
        ''' <param name="session">The <see cref="ListenerSession"/> object to be saved.</param>
        Friend Shared Sub SaveSession(session As ListenerSession)
            Dim sessionPath As String = GetSessionFilePath()
            Dim json As String = JsonConvert.SerializeObject(session)

            File.WriteAllText(sessionPath, json)
        End Sub

        ''' <summary>
        ''' Handles the event when a new video is published.
        ''' </summary>
        ''' <param name="sender">
        ''' The source of the event, typically an instance of <see cref="ListenerService"/>.
        ''' </param>
        ''' <param name="e">
        ''' Contains event data, including the details of the published video.
        ''' </param>
        ''' <remarks>
        ''' This method handles the publication of new YouTube video notifications.
        ''' 
        ''' We use the <see cref="GetChannelIdFromVideoId"/> method to retrieve the channel ID associated with the
        ''' published video, as there have been issues with unsubscribing from PubSubHubbub directly.
        ''' By verifying the channel ID with the current list of subscribed channels (_channelSubscriptions),
        ''' we ensure that the video announcement comes from a subscribed channel before sending a message.
        ''' </remarks>
        Private Async Sub OnNewVideoPublished(sender As Object, e As VideoEventArgs)
            Dim listener = CType(sender, ListenerService)
            Dim channel = BotInstance.GetDefaultTextChannel()
            Dim videoId = e.Video?.Id

            If String.IsNullOrWhiteSpace(videoId) Then
                BotInstance.SendDebugMessage("Received a YouTube notification, but the Video ID was missing or empty.")
                Exit Sub
            End If

            ' Try to verify channel ID via API, but fall back to posting if the video ID is valid
            Dim channelId = Await GetChannelIdFromVideoId(videoId).ConfigureAwait(False)

            If channelId IsNot Nothing Then
                If _channelSubscriptions.ContainsValue(channelId) Then
                    Await channel.SendMessageAsync($"https://www.youtube.com/watch?v={videoId}").ConfigureAwait(False)
                    SaveSession(listener.Session)
                Else
                    BotInstance.SendDebugMessage($"Ignored YouTube video ({videoId}) because channel ID ({channelId}) is not in _channelSubscriptions.")
                End If
            Else
                ' API verification lookup failed or timed out, but WebSub pushed a valid video ID — post it anyway
                BotInstance.SendDebugMessage($"API verification lookup failed for video ({videoId}), but WebSub pushed it. Posting directly.")
                Await channel.SendMessageAsync($"https://www.youtube.com/watch?v={videoId}").ConfigureAwait(False)
                SaveSession(listener.Session)
            End If
        End Sub

        ''' <summary>
        ''' Retrieves the channel ID associated with a YouTube video ID.
        ''' </summary>
        ''' <param name="videoId">The ID of the YouTube video.</param>
        ''' <returns>The channel ID as a string, or <c>Nothing</c> if an error occurs.</returns>
        Private Shared Async Function GetChannelIdFromVideoId(videoId As String) As Task(Of String)
            If String.IsNullOrWhiteSpace(videoId) Then
                Return Nothing
            End If

            Try
                Dim videoDetails = Await BotGoogleServices.Instance.GetVideoDetailsAsync(videoId).ConfigureAwait(False)
                If videoDetails?.Snippet?.ChannelId IsNot Nothing Then
                    Return videoDetails.Snippet.ChannelId
                End If
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("SubscriptionManager", "GetChannelIdFromVideoId", Nothing, $"Failed to get channel ID for video ID: {videoId}", ex)
            End Try

            Return Nothing
        End Function

        ''' <summary>
        ''' Handles the event when a channel is verified.
        ''' </summary>
        ''' <param name="sender">
        ''' The source of the event, typically an instance of <see cref="ListenerService"/>.
        ''' </param>
        ''' <param name="e">
        ''' Event arguments containing data about the channel verification.
        ''' </param>
        Private Shared Sub OnChannelVerified(sender As Object, e As EventArgs)
            Dim service = CType(sender, ListenerService)
            SaveSession(service.Session)
        End Sub
    End Class
End Namespace

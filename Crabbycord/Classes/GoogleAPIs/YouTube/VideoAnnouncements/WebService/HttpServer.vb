Imports Crabbycord.Classes.GoogleAPIs.YouTube.VideoAnnouncements.CustomEventArgs

Namespace Classes.GoogleAPIs.YouTube.VideoAnnouncements.WebService

    ''' <summary>
    ''' Represents an HTTP server that handles incoming HTTP requests and manages subscriptions.
    ''' </summary>
    ''' <remarks>
    ''' This class listens for HTTP requests, processes subscription verification, and handles other types of requests.
    ''' It raises events when a subscription is verified or a request is received.
    ''' </remarks>
    Public NotInheritable Class HttpServer
        Implements IDisposable

        ''' <summary>
        ''' The format string used to construct the URI for the HTTP server.
        ''' </summary>
        ''' <remarks>
        ''' This format string is used to create the URI prefix for the <see cref="HttpListener"/>. 
        ''' The format is "http://{0}:{1}/", where {0} is replaced with the host and {1} with the port.
        ''' Example: "http://localhost:8080/"
        ''' </remarks>
        Private Const UriFormat As String = "http://{0}:{1}/"

        ''' <summary>
        ''' Indicates whether the object has been disposed.
        ''' </summary>
        Private _isDisposed As Boolean

        ''' <summary>
        ''' Gets or sets a value indicating whether the server is currently running.
        ''' </summary>
        ''' <value>
        ''' <b>True</b> if the server is running; otherwise, <b>False</b>.
        ''' </value>
        Public Property IsRunning As Boolean

        ''' <summary>
        ''' Occurs when a subscription is verified.
        ''' </summary>
        ''' <remarks>
        ''' The event is raised with a <see cref="SubscriptionEventArgs"/> containing the verification token and lease duration.
        ''' </remarks>
        Public Event SubscriptionVerified As EventHandler(Of SubscriptionEventArgs)

        ''' <summary>
        ''' Occurs when a request is received.
        ''' </summary>
        ''' <remarks>
        ''' The event is raised with a <see cref="RequestEventArgs"/> containing the request body.
        ''' </remarks>
        Public Event Request As EventHandler(Of RequestEventArgs)

        ''' <summary>
        ''' Raises the <see cref="SubscriptionVerified"/> event.
        ''' </summary>
        ''' <param name="verifyToken">The verification token provided by the subscription request.</param>
        ''' <param name="leaseSeconds">The lease duration in seconds provided by the subscription request.</param>
        Private Sub OnSubscriptionVerified(verifyToken As String, leaseSeconds As Integer)
            RaiseEvent SubscriptionVerified(Me, New SubscriptionEventArgs(verifyToken, leaseSeconds))
        End Sub

        ''' <summary>
        ''' Raises the <see cref="Request"/> event.
        ''' </summary>
        ''' <param name="body">The body of the HTTP request.</param>
        Private Sub OnRequest(body As String)
            RaiseEvent Request(Me, New RequestEventArgs(body))
        End Sub

        ''' <summary>
        ''' The internal HTTP listener used to handle incoming HTTP requests.
        ''' </summary>
        Private ReadOnly _listener As HttpListener

        ''' <summary>
        ''' Initializes a new instance of the <see cref="HttpServer"/> class with the specified host and port.
        ''' </summary>
        ''' <param name="host">The host name or IP address for the server.</param>
        ''' <param name="port">The port number for the server.</param>
        Public Sub New(host As String, port As Integer)
            _listener = New HttpListener()
            _listener.Prefixes.Add(String.Format(UriFormat, host, port))
        End Sub

        ''' <summary>
        ''' Starts the HTTP server.
        ''' </summary>
        ''' <remarks>
        ''' The server starts listening for incoming HTTP requests. If the server is already running, an exception is thrown.
        ''' </remarks>
        Public Sub Start()
            If IsRunning Then
                Throw New Exception("Server is already running")
            End If
            IsRunning = True
            Task.Run(Sub() ListenToRequests())
        End Sub

        ''' <summary>
        ''' Listens to incoming HTTP requests.
        ''' </summary>
        Private Sub ListenToRequests()
            Try
                _listener.Start()
                While _listener.IsListening
                    Try
                        HandleRequest()
                    Catch ex As HttpListenerException
                        Logger.WriteErrorToConsole("HttpListener active session failure", ex)
                        Exit While 
                    Catch ex As Exception
                        Logger.WriteErrorToConsole("Unexpected request handling failure", ex)
                    End Try
                End While
            Catch ex As HttpListenerException
                Logger.WriteErrorToConsole("Failed to start HttpListener", ex)
            Catch ex As Exception
                Logger.WriteErrorToConsole("Unexpected HttpListener startup failure", ex)
            Finally
                If _listener IsNot Nothing AndAlso _listener.IsListening Then
                    _listener.Stop()
                    _listener.Close()
                End If
            End Try
        End Sub

        ''' <summary>
        ''' Handles an incoming HTTP request.
        ''' </summary>
        Private Sub HandleRequest()
            Dim context = _listener.GetContext()
            Dim request = context.Request
            Dim response = context.Response

            If IsHubChallengeRequest(request) Then
                HandleHubChallengeRequest(request, response)
            Else
                HandleNormalRequest(request, response)
            End If
        End Sub

        ''' <summary>
        ''' Checks if the incoming request is a hub challenge request.
        ''' </summary>
        ''' <param name="request">The incoming HTTP request.</param>
        ''' <returns>True if the request is a hub challenge request, false otherwise.</returns>
        Private Shared Function IsHubChallengeRequest(request As HttpListenerRequest) As Boolean
            Return request.QueryString.AllKeys.Any(Function(c) c = "hub.challenge")
        End Function

        ''' <summary>
        ''' Handles a hub challenge request.
        ''' </summary>
        ''' <param name="request">The incoming HTTP request.</param>
        ''' <param name="response">The HTTP response to be sent.</param>
        Private Sub HandleHubChallengeRequest(request As HttpListenerRequest, response As HttpListenerResponse)
            Dim mode = request.QueryString("hub.mode")
            Dim challenge = request.QueryString("hub.challenge")
            WriteResponseBody(response, challenge)

            If mode = "subscribe" Then
                Dim leaseSeconds = Integer.Parse(request.QueryString("hub.lease_seconds"))
                Dim verifyToken = request.QueryString("hub.verify_token")
                OnSubscriptionVerified(verifyToken, leaseSeconds)
            End If
        End Sub

        ''' <summary>
        ''' Handles a normal (non-hub challenge) request.
        ''' </summary>
        ''' <param name="request">The incoming HTTP request.</param>
        ''' <param name="response">The HTTP response to be sent.</param>
        Private Sub HandleNormalRequest(request As HttpListenerRequest, response As HttpListenerResponse)
            Dim body = ReadResponseBody(request)
            OnRequest(body)
            WriteResponseBody(response, "ok")
        End Sub

        ''' <summary>
        ''' Stops the HTTP server.
        ''' </summary>
        ''' <remarks>
        ''' The server stops listening for incoming requests and releases the associated resources.
        ''' </remarks>
        Public Sub [Stop]()
            If Not IsRunning Then
                Exit Sub
            End If

            IsRunning = False
            _listener.Stop()
        End Sub

        ''' <summary>
        ''' Reads the body of the HTTP request.
        ''' </summary>
        ''' <param name="request">The <see cref="HttpListenerRequest"/> from which to read the body.</param>
        ''' <returns>The body of the HTTP request as a string.</returns>
        Private Shared Function ReadResponseBody(request As HttpListenerRequest) As String
            Using reader = New StreamReader(request.InputStream, request.ContentEncoding)
                Return reader.ReadToEnd()
            End Using
        End Function

        ''' <summary>
        ''' Writes a response body to the HTTP response.
        ''' </summary>
        ''' <param name="response">The <see cref="HttpListenerResponse"/> to which the body will be written.</param>
        ''' <param name="text">The text to write to the response body.</param>
        Private Shared Sub WriteResponseBody(response As HttpListenerResponse, text As String)
            Dim buffer = Encoding.UTF8.GetBytes(text)
            response.ContentLength64 = buffer.Length
            response.ContentType = "text/plain"
            response.OutputStream.Write(buffer, 0, buffer.Length)
            response.Close()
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
                [Stop]()
                _listener.Close()
            End If
        End Sub
    End Class
#End Region ' IDisposable

End Namespace

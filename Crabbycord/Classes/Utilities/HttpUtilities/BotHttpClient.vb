Imports System.Net.Http
Imports System.Net.Http.Headers

Namespace Classes.Utilities.HttpUtilities

    ''' <summary>
    ''' Provides a single, centralized, project-wide <see cref="HttpClient"/> instance 
    ''' to maximize socket reuse and prevent resource exhaustion.
    ''' This class is implemented as a thread-safe singleton.
    ''' </summary>
    Public NotInheritable Class BotHttpClient

        ''' <summary>
        ''' Firefox desktop user agent for Windows 10/11 x64.
        ''' Updated to Firefox 152.0.4, the latest stable Firefox release listed by Mozilla on 2 July 2026.
        ''' </summary>
        Private Const UserAgent As String = "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:152.0) Gecko/20100101 Firefox/152.0"

        ''' <summary>
        ''' The thread-safe, lazy-initialized backing field for the shared <see cref="HttpClient"/> instance.
        ''' This naturally handles the double-check locking pattern with proper memory barriers under the hood.
        ''' </summary>
        Private Shared ReadOnly LazyInstance As New Lazy(Of HttpClient)(
            Function()
                Dim handler As New SocketsHttpHandler() With {
                    .PooledConnectionLifetime = TimeSpan.FromMinutes(10)
                }
                
                Dim client As New HttpClient(handler) With {
                    .Timeout = TimeSpan.FromSeconds(30)
                }
                
                client.DefaultRequestHeaders.Accept.Clear()
                client.DefaultRequestHeaders.Accept.Add(New MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"))
                client.DefaultRequestHeaders.UserAgent.Clear()
                client.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent)
                
                Return client
            End Function, 
            LazyThreadSafetyMode.ExecutionAndPublication)

        ''' <summary>
        ''' Gets the shared, thread-safe project-wide <see cref="HttpClient"/> instance.
        ''' </summary>
        ''' <value>
        ''' The shared <see cref="HttpClient"/> instance configured with a <see cref="SocketsHttpHandler"/>.
        ''' </value>
        Friend Shared ReadOnly Property Instance As HttpClient
            Get
                Return LazyInstance.Value
            End Get
        End Property

        ''' <summary>
        ''' Private constructor to prevent external instantiation of the class.
        ''' </summary>
        Private Sub New()
            ' Intentional blank constructor
        End Sub
    End Class
End Namespace
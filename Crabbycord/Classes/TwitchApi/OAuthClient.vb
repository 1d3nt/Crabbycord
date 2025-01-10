Namespace Classes.TwitchApi

    ''' <summary>
    ''' Represents a client for obtaining OAuth tokens from the Twitch API.
    ''' </summary>
    Friend Class OAuthClient

        ''' <summary>
        ''' The client ID for the Twitch application.
        ''' </summary>
        Private ReadOnly _clientId As String

        ''' <summary>
        ''' The client secret for the Twitch application.
        ''' </summary>
        Private ReadOnly _clientSecret As String

        ''' <summary>
        ''' The HTTP client used for making requests.
        ''' </summary>
        Private ReadOnly _httpClient As HttpClient

        ''' <summary>
        ''' The URI for obtaining OAuth tokens.
        ''' </summary>
        Private Const RequestUri As String = "https://id.twitch.tv/oauth2/token"

        ''' <summary>
        ''' Initializes a new instance of the <see cref="OAuthClient"/> class.
        ''' </summary>
        ''' <param name="clientId">The client ID for the Twitch application.</param>
        ''' <param name="clientSecret">The client secret for the Twitch application.</param>
        Friend Sub New(clientId As String, clientSecret As String)
            _clientId = clientId
            _clientSecret = clientSecret
            _httpClient = New HttpClient()
        End Sub

        ''' <summary>
        ''' Asynchronously obtains an OAuth token from the Twitch API.
        ''' </summary>
        ''' <returns>A task that represents the asynchronous operation. The task result contains the OAuth token.</returns>
        Friend Async Function GetTokenAsync() As Task(Of String)
            Dim content = CreateFormUrlEncodedContent()
            Dim response = Await _httpClient.PostAsync(RequestUri, content)
            response.EnsureSuccessStatusCode()
            Dim responseBody = Await response.Content.ReadAsStringAsync()
            Dim json = JObject.Parse(responseBody)
            Return json("access_token").ToString()
        End Function

        ''' <summary>
        ''' Creates the form URL encoded content for the OAuth token request.
        ''' </summary>
        ''' <returns>The form URL encoded content.</returns>
        Private Function CreateFormUrlEncodedContent() As FormUrlEncodedContent
            Return New FormUrlEncodedContent(
                New Dictionary(Of String, String) From {
                    {"client_id", _clientId},
                    {"client_secret", _clientSecret},
                    {"grant_type", "client_credentials"}
        })
        End Function
    End Class
End Namespace

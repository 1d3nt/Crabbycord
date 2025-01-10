Namespace Classes.BotCommands.UtilityCommands.ServiceStatus.DiscordServiceStatus

    ''' <summary>
    ''' Represents a service responsible for fetching data from the Discord status API.
    ''' </summary>
    ''' <remarks>
    ''' This class provides an asynchronous method to retrieve the current status of the Discord API.
    ''' It uses the <see cref="HttpClient"/> to perform an HTTP GET request to the provided API URL.
    ''' </remarks>
    Friend Class DiscordDataFetcher

        ''' <summary>
        ''' The URL of the Discord status API.
        ''' </summary>
        ''' <remarks>
        ''' This field is initialized via the constructor and used in the <see cref="FetchDataAsync"/> method
        ''' to retrieve the API data.
        ''' </remarks>
        Private ReadOnly _apiUrl As String

        ''' <summary>
        ''' Initializes a new instance of the <see cref="DiscordDataFetcher"/> class.
        ''' </summary>
        ''' <param name="apiUrl">The URL of the Discord status API.</param>
        ''' <remarks>
        ''' The constructor sets the <see cref="_apiUrl"/> field, which is used to fetch data from the Discord status API.
        ''' </remarks>
        Friend Sub New(apiUrl As String)
            _apiUrl = apiUrl
        End Sub

        ''' <summary>
        ''' Fetches the data from the Discord status API asynchronously.
        ''' </summary>
        ''' <returns>
        ''' A task that represents the asynchronous operation. The task result contains the JSON response as a string.
        ''' </returns>
        ''' <remarks>
        ''' This method performs an asynchronous HTTP GET request to the URL specified in <see cref="_apiUrl"/>.
        ''' The JSON response is returned as a string.
        ''' </remarks>
        ''' <example>
        ''' Example usage:
        ''' <code>
        ''' Dim fetcher As New DiscordDataFetcher("https://status.discord.com/api/v2/status.json")
        ''' Dim jsonData As String = Await fetcher.FetchDataAsync()
        ''' </code>
        ''' </example>
        Friend Async Function FetchDataAsync() As Task(Of String)
            Using client As New HttpClient()
                Return Await client.GetStringAsync(_apiUrl)
            End Using
        End Function
    End Class
End Namespace

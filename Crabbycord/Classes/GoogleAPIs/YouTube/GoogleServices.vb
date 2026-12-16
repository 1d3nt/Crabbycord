Imports Crabbycord.Classes.GoogleAPIs.YouTube.Interface
Imports Google.Apis.YouTube.v3.Data

Namespace Classes.GoogleAPIs.YouTube

    ''' <summary>
    ''' Class responsible for interacting with the YouTube Data API v3.
    ''' </summary>
    ''' <remarks>
    ''' This class provides methods for initializing the YouTube service and executing search queries.
    ''' </remarks>
    Friend Class GoogleServices
        Implements IGoogleServices

        ''' <summary>
        ''' The maximum number of search results to retrieve from the YouTube API.
        ''' </summary>
        ''' <remarks>
        ''' This constant defines the maximum number of search results to be retrieved from the YouTube API. 
        ''' It is a class-level constant, making it easier to adjust the number of results returned by the API call.
        ''' Modify this value if a different number of results is required.
        ''' </remarks>
        Private Const MaxResults As Integer = 5

        ''' <summary>
        ''' Initializes the YouTube service with the provided API key and application name.
        ''' </summary>
        ''' <returns>The initialized YouTube service.</returns>
        Friend Function InitializeService() As YouTubeService Implements IGoogleServices.InitializeService
            Return New YouTubeService(New BaseClientService.Initializer() With {
                .ApiKey = AppConfig.BotConfiguration.GoogleApiKey,
                .ApplicationName = BotNameValue
            })
        End Function

        ''' <summary>
        ''' Executes a search query using the YouTube Data API v3.
        ''' </summary>
        ''' <param name="query">The search query.</param>
        ''' <returns>
        ''' A task representing the asynchronous operation that returns a <see cref="SearchListResponse"/> object containing 
        ''' a collection of search results. If an error occurs during the search operation, returns <c>Nothing</c>.
        ''' </returns>
        ''' <remarks>
        ''' This method executes a search query using the YouTube Data API v3 and returns a collection of search results.
        ''' If an error occurs during the search operation, the method returns <c>Nothing</c>.
        ''' See <a href="https://developers.google.com/youtube/v3/docs/search">YouTube Data API v3 Documentation</a> 
        ''' for more information about search queries.
        ''' </remarks>
        ''' <exception cref="HttpRequestException">
        ''' Thrown if there is an issue with the HTTP request, such as a network error or DNS resolution failure.
        ''' </exception>
        ''' <exception cref="Exception">
        ''' Thrown if any other error occurs during the execution of the search query.
        ''' </exception>
        Friend Async Function SearchVideos(query As String) As Task(Of SearchListResponse) Implements IGoogleServices.ExecuteSearch
            Const snippet = "snippet"

            Try
                Dim service = InitializeService()

                Dim request = service.Search.List(Snippet)
                request.Q = query
                request.MaxResults = MaxResults

                Return Await request.ExecuteAsync().ConfigureAwait(false)
            Catch ex As HttpRequestException
                LogError("A network error occurred while executing search query: " & query, "SearchVideos", ex)
            Catch ex As Exception
                LogError("An error occurred while executing search query: " & query, "SearchVideos", ex)
            End Try
            Return Nothing
        End Function

        ''' <summary>
        ''' Retrieves information about a YouTube video using its video ID.
        ''' </summary>
        ''' <param name="videoId">The ID of the YouTube video.</param>
        ''' <returns>
        ''' A task representing the asynchronous operation that returns a <see cref="Video"/> object containing information 
        ''' about the video. If an error occurs during the retrieval, returns <c>Nothing</c>.
        ''' </returns>
        ''' <remarks>
        ''' This method initializes the YouTube API service, creates a request to retrieve video details, and handles any 
        ''' exceptions that may occur during the API call. The error is logged and <c>Nothing</c> is returned in case of failure.
        ''' </remarks>
        ''' <exception cref="HttpRequestException">
        ''' Thrown if there is an issue with the HTTP request, such as a network error or DNS resolution failure.
        ''' </exception>
        ''' <exception cref="Exception">
        ''' Thrown if any other error occurs during the execution of the request.
        ''' </exception>
        Friend Async Function GetVideoDetailsAsync(videoId As String) As Task(Of Video)
            Const videoParts = "snippet,contentDetails"

            Dim service As YouTubeService
            Dim request As VideosResource.ListRequest
            Dim response As VideoListResponse

            Dim attempts = 0
            Const maxAttempts = 3
            Const delayMs = 1000
            Dim success = False
            Dim needsDelay As Boolean

            While attempts < maxAttempts AndAlso Not success
                attempts += CInt(1)
                needsDelay = False

                Try
                    service = InitializeService()
                    request = service.Videos.List(videoParts)
                    request.Id = videoId
                    response = Await request.ExecuteAsync().ConfigureAwait(false)
                    If response?.Items?.Count > 0 Then
                        Return response.Items(0)
                    End If
                    success = True
                Catch ex As HttpRequestException
                    LogError("An error occurred while retrieving details for video ID: " & videoId, "GetVideoDetails", ex)
                    needsDelay = True
                Catch ex As Exception
                    LogError("An unexpected error occurred while retrieving details for video ID: " & videoId, "GetVideoDetails", ex)
                    needsDelay = True
                End Try

                If needsDelay AndAlso attempts < maxAttempts Then
                    Await Task.Delay(delayMs * attempts).ConfigureAwait(false)
                End If
            End While

            Return Nothing
        End Function

        ''' <summary>
        ''' Logs the error message and exception details.
        ''' </summary>
        ''' <param name="message">The error message to log.</param>
        ''' <param name="methodName">The name of the method where the error occurred.</param>
        ''' <param name="ex">The exception to log.</param>
        ''' <remarks>
        ''' This method uses the <see cref="ErrorUtils.HandleExceptionMessage"/> method to log the error details.
        ''' </remarks>
        Private Shared Sub LogError(message As String, methodName As String, ex As Exception)
            ErrorUtils.HandleExceptionMessage("GoogleServices", methodName, Nothing, message, ex)
        End Sub
    End Class
End Namespace

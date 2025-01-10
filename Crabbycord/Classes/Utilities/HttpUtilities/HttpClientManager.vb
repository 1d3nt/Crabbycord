Namespace Classes.Utilities.HttpUtilities

    ''' <summary>
    ''' The HttpClientManager class is responsible for managing HTTP client requests.
    ''' </summary>
    Friend Class HttpClientManager

        ''' <summary>
        ''' The URL of the request.
        ''' </summary>
        Private ReadOnly _queryUrl As String

        ''' <summary>
        ''' The HTTP Status Code (ex. 200, 404) returned by the most recent server request.
        ''' </summary>
        Private _lastStatusCode As HttpStatusCode?

        ''' <summary>
        ''' Details about the last error experienced. The InnerException may contain more information as well.
        ''' </summary>
        Private _lastError As Exception

        ''' <summary>
        ''' Initializes a new instance of the HttpClientManager class.
        ''' </summary>
        ''' <param name="queryUrl">The base URL of the request.</param>
        Friend Sub New(queryUrl As String)
            _queryUrl = queryUrl
        End Sub

        ''' <summary>
        ''' Attempts to send an HTTP GET request to the specified URI and retrieves the response asynchronously.
        ''' </summary>
        ''' <returns>
        ''' If the request is successful, returns the content of the response as a string.
        ''' If the request fails, returns an error message indicating the reason for failure.
        ''' </returns>
        Friend Async Function GetAsync() As Task(Of String)
            ClearLastRequestData()
            Dim searchUri As Uri = GetAbsoluteUri()
            If searchUri Is Nothing Then
                Return "An unexpected error occurred. The error has not been logged."
            End If
            Try
                Dim response = Await HttpRequestSender.SendGetRequestAsync(searchUri.ToString())
                _lastStatusCode = HttpStatusCode.OK
                Return response
            Catch ex As Exception
                _lastError = ex
                Return _lastError.Message
            End Try
        End Function

        ''' <summary>
        ''' Clears the data from the last request.
        ''' </summary>
        Private Sub ClearLastRequestData()
            _lastStatusCode = Nothing
            _lastError = Nothing
        End Sub

        ''' <summary>
        ''' Gets an absolute URI based on the URL.
        ''' </summary>
        ''' <returns>An absolute URI, or null if the URL is invalid.</returns>
        Private Function GetAbsoluteUri() As Uri
            Dim result As Uri = Nothing
            If Not Uri.TryCreate(_queryUrl, UriKind.RelativeOrAbsolute, result) Then
                _lastError = New UriFormatException($"The URI string '{_queryUrl}' is invalid.")
                Return Nothing
            End If
            Return result
        End Function
    End Class
End Namespace

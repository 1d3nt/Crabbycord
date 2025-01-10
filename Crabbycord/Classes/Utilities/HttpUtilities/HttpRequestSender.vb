Namespace Classes.Utilities.HttpUtilities

    ''' <summary>
    ''' Sends HTTP requests and handles responses.
    ''' </summary>
    Friend Class HttpRequestSender

        ''' <summary>
        ''' The number of seconds that the HTTP request will wait for a response from the server before throwing a Timeout exception.
        ''' </summary>
        Private Const TimeoutSeconds As Integer = 30

        ''' <summary>
        ''' Sends an HTTP GET request to the specified URI and retrieves the response.
        ''' </summary>
        ''' <param name="url">The URL to send the request to.</param>
        ''' <returns>The content of the response as a string, or an error message if the request fails.</returns>
        Friend Shared Async Function SendGetRequestAsync(url As String) As Task(Of String)
            Using httpClient As New HttpClient With {.Timeout = TimeSpan.FromSeconds(TimeoutSeconds)}
                HttpClientConfiguration.Configure(httpClient)
                Try
                    Dim response As HttpResponseMessage = Await httpClient.GetAsync(url)
                    If response.IsSuccessStatusCode Then
                        Return Await response.Content.ReadAsStringAsync()
                    Else
                        Throw New HttpRequestException($"Request to '{url}' returned StatusCode '{CInt(response.StatusCode)}' ({response.StatusCode})")
                    End If
                Catch ex As Exception
                    Throw New HttpRequestException($"Failed to get response from '{url}'. See InnerException for more details.", ex)
                End Try
            End Using
        End Function
    End Class
End Namespace

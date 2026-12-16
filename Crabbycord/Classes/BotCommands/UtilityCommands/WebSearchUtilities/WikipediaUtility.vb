Namespace Classes.BotCommands.UtilityCommands.WebSearchUtilities

    ''' <summary>
    ''' Represents a class for searching Wikipedia.
    ''' </summary>
    Friend Class WikipediaUtility

        ''' <summary>
        ''' The search URL formatted for https://en.wikipedia.org/wiki/Help:Searching#Search_string
        ''' </summary>
        Private Const SearchPostData As String = "https://en.wikipedia.org/wiki/Special:Search/{0}"

        ''' <summary>
        ''' The search query for Wikipedia, passed to the constructor during initialization.
        ''' </summary>
        Private ReadOnly _mWikipediaSearchString As String

        ''' <summary>
        ''' Instantiates a new object.
        ''' </summary>
        ''' <param name="wikipediaSearchString">Represents the search query to be executed.</param>
        Public Sub New(wikipediaSearchString As String)
            _mWikipediaSearchString = wikipediaSearchString
        End Sub

        ''' <summary>
        ''' Searches the Wikipedia database for the query passed during construction.
        ''' </summary>
        ''' <returns>A task representing the asynchronous operation that returns the search URL if successful.</returns>
        Friend Async Function RequestWikipediaSearch() As Task(Of String)
            Return Await RequestWikipediaSearch(_mWikipediaSearchString).ConfigureAwait(false)
        End Function

        ''' <summary>
        ''' Searches Wikipedia with the specified query and retrieves the URL of the search result.
        ''' </summary>
        ''' <param name="query">The search string used to query Wikipedia.</param>
        ''' <returns>
        ''' A <see cref="Task(Of String)"/> representing the asynchronous operation.
        ''' The task result contains the URL of the search result if the request is successful; otherwise, an empty string.
        ''' </returns>
        ''' <remarks>
        ''' This method constructs the request URI using the provided query and sends an HTTP GET request 
        ''' using the <see cref="BotHttpClient"/> singleton instance. If the request is successful, the URL 
        ''' of the search result is returned. Any exceptions are logged using the <see cref="ErrorUtils.HandleExceptionMessage"/> method.
        ''' </remarks>
        Private Shared Async Function RequestWikipediaSearch(query As String) As Task(Of String)
            Dim responseMessage As String = String.Empty
            Dim requestUri As String = String.Format(SearchPostData, Uri.EscapeDataString(query))

            Try
                Using httpResponse As HttpResponseMessage = Await BotHttpClient.Instance.GetAsync(requestUri).ConfigureAwait(False)
                    If httpResponse.IsSuccessStatusCode Then
                        responseMessage = httpResponse.RequestMessage.RequestUri.AbsoluteUri
                    End If
                End Using
            Catch ex As HttpRequestException
                ErrorUtils.HandleExceptionMessage("WikipediaSearch", NameOf(RequestWikipediaSearch), Nothing, "An error occurred while requesting Wikipedia search.", ex)
            End Try

            Return responseMessage
        End Function
    End Class
End Namespace

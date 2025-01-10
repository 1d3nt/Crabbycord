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
            Return Await RequestWikipediaSearch(_mWikipediaSearchString)
        End Function

        ''' <summary>
        ''' Searches Wikipedia with the specified query.
        ''' </summary>
        ''' <param name="query">The page search string.</param>
        ''' <returns>The URL of the search result if successful; otherwise, an empty string.</returns>
        Private Shared Async Function RequestWikipediaSearch(query As String) As Task(Of String)
            Dim responseMessage As String = String.Empty

            Using httpClient As New HttpClient()
                Dim requestUri As String = String.Format(SearchPostData, query)

                Try
                    Dim httpResponse As HttpResponseMessage = Await httpClient.GetAsync(requestUri)

                    If httpResponse.IsSuccessStatusCode Then
                        responseMessage = httpResponse.RequestMessage.RequestUri.AbsoluteUri
                    End If
                Catch ex As HttpRequestException
                    ErrorUtils.HandleExceptionMessage("WikipediaSearch", "RequestWikipediaSearch", Nothing, "An error occurred while requesting Wikipedia search.", ex)
                End Try
            End Using

            Return responseMessage
        End Function
    End Class
End Namespace

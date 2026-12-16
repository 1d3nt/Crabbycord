Namespace Classes.SeerrApi

    ''' <summary>
    ''' Represents a client for communicating with the Seerr API.
    ''' </summary>
    Friend Class SeerrClient

        ''' <summary>
        ''' The base URL used for Seerr API requests.
        ''' </summary>
        Private ReadOnly _baseUrl As String

        ''' <summary>
        ''' The API key used to authenticate requests to Seerr.
        ''' </summary>
        Private ReadOnly _apiKey As String

        ''' <summary>
        ''' The Discord interaction data associated with the request.
        ''' </summary>
        Private ReadOnly _botInteractionContext As BotInteractionContext

        ''' <summary>
        ''' The shared HTTP client used for making requests.
        ''' </summary>
        Private ReadOnly _httpClient As HttpClient

        ''' <summary>
        ''' Initializes a new instance of the <see cref="SeerrClient"/> class
        ''' using the supplied base URL, API key, Discord interaction data
        ''' and shared HTTP client singleton.
        ''' </summary>
        ''' <param name="baseUrl">
        ''' The Seerr API base URL, including /api/v1.
        ''' </param>
        ''' <param name="apiKey">
        ''' The API key used to authenticate requests to Seerr.
        ''' </param>
        ''' <param name="botInteractionContext">
        ''' The Discord interaction data containing information about the member,
        ''' channel and requested title.
        ''' </param>
        Friend Sub New(baseUrl As String, apiKey As String, botInteractionContext As BotInteractionContext)
            _baseUrl = baseUrl
            _apiKey = apiKey
            _botInteractionContext = botInteractionContext
            _httpClient = BotHttpClient.Instance
        End Sub

        ''' <summary>
        ''' Searches Seerr for films or TV series matching the requested title
        ''' and displays the results when the member has the Seerr role.
        ''' </summary>
        ''' <param name="requestTitle">
        ''' The film or TV series title to search for.
        ''' </param>
        ''' <returns>
        ''' A task representing the asynchronous search and presentation operation.
        ''' </returns>
        Friend Async Function SearchAsync(requestTitle As String) As Task
            If Not HasSeerrRole(_botInteractionContext.Member) Then
                Dim reply As New DiscordMessageBuilder With {
                    .Content = "You need the **Seerr** role to request films or TV. Tag <@308197083037433857> to ask for access."
                }
                reply.WithAllowedMentions(Array.Empty(Of IMention)())

                Await _botInteractionContext.Channel.SendMessageAsync(reply).ConfigureAwait(False)

                Return
            End If

            Dim searchResponse As SeerrSearchResponse = Nothing
            Dim failureStatus As HttpStatusCode? = Nothing

            Try
                searchResponse = Await FetchSearchPageAsync(requestTitle, 1).ConfigureAwait(False)
            Catch ex As HttpRequestException When ex.StatusCode.HasValue
                failureStatus = ex.StatusCode
            End Try

            If failureStatus.HasValue Then
                Await _botInteractionContext.Channel.SendMessageAsync(
                    $"Seerr search failed (HTTP {CInt(failureStatus.Value)}). No download was requested. The bot console has redacted diagnostic details.").ConfigureAwait(False)
                Return
            End If

            Dim requestClient As New SeerrRequestClient(_baseUrl, _apiKey)
            Dim downloadPresenter As New SeerrDownloadPresenter(_botInteractionContext, requestClient)
            Dim presenter As New SeerrSearchPresenter(_botInteractionContext)

            Await presenter.DisplaySearchResultsAsync(
                searchResponse,
                Function(page) FetchSearchPageAsync(requestTitle, page),
                Function(result, isKids) downloadPresenter.RequestAsync(result, isKids)).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Displays the configured Seerr destinations for an authorised member.
        ''' </summary>
        ''' <returns>A task representing the destination inspection operation.</returns>
        Friend Async Function DisplayDestinationsAsync() As Task
            If Not HasSeerrRole(_botInteractionContext.Member) Then
                Return
            End If

            If Not SeerrRequestQuotaStore.IsExempt(_botInteractionContext.Member.Id) Then
                Await _botInteractionContext.Channel.SendMessageAsync("Destination inspection is restricted to Sam and Richy.").ConfigureAwait(False)
                Return
            End If

            Dim destinationClient As New SeerrDestinationClient(_baseUrl, _apiKey)
            Dim destinationPresenter As New SeerrDestinationPresenter(_botInteractionContext)
            Await destinationPresenter.DisplayAsync(destinationClient).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Retrieves and deserializes one page of film and TV search results.
        ''' </summary>
        ''' <param name="requestTitle">The film or TV series title to search for.</param>
        ''' <param name="page">The results page to retrieve, starting at one.</param>
        ''' <returns>The filtered results and original API pagination information.</returns>
        Friend Async Function FetchSearchPageAsync(requestTitle As String, page As Integer) As Task(Of SeerrSearchResponse)
            Dim requestPath As String = BuildSearchRequestPath(requestTitle, page)
            Dim responseBody As String = Await SendSearchRequestAsync(requestPath).ConfigureAwait(False)
            Dim searchResponse As SeerrSearchResponse = DeserializeSearchResponse(responseBody)

            searchResponse.Results = If(searchResponse.Results, New List(Of MediaSearchResult)()).
                Where(Function(result) result IsNot Nothing AndAlso
                    (String.Equals(result.MediaType, "movie", StringComparison.OrdinalIgnoreCase) OrElse
                     String.Equals(result.MediaType, "tv", StringComparison.OrdinalIgnoreCase))).ToList()

            Return searchResponse
        End Function

        ''' <summary>
        ''' Determines whether the specified Discord member has the Seerr role.
        ''' </summary>
        ''' <param name="member">
        ''' The Discord member whose roles are checked.
        ''' </param>
        ''' <returns>
        ''' True if the member has a role named Seerr; otherwise, false.
        ''' </returns>
        Friend Shared Function HasSeerrRole(member As DiscordMember) As Boolean
            Return member IsNot Nothing AndAlso
                   member.Roles.Any(Function(role) String.Equals(role.Name, "Seerr", StringComparison.OrdinalIgnoreCase))
        End Function

        ''' <summary>
        ''' Builds the Seerr search request URL for the requested title.
        ''' </summary>
        ''' <param name="requestTitle">
        ''' The film or TV series title to search for.
        ''' </param>
        ''' <param name="page">The results page to retrieve, starting at one.</param>
        ''' <returns>
        ''' The search URL containing the encoded title and requested page number.
        ''' </returns>
        Private Function BuildSearchRequestPath(requestTitle As String, page As Integer) As String
            Return $"{_baseUrl}/search?query={Uri.EscapeDataString(requestTitle)}&page={page}"
        End Function

        ''' <summary>
        ''' Sends an authenticated HTTP GET search request to Seerr
        ''' and reads the response.
        ''' </summary>
        ''' <param name="requestPath">
        ''' The complete URL of the Seerr search request.
        ''' </param>
        ''' <returns>
        ''' A task containing the raw response body when the request succeeds.
        ''' </returns>
        ''' <exception cref="HttpRequestException">
        ''' Thrown when the HTTP request fails or Seerr returns an unsuccessful status.
        ''' </exception>
        Private Async Function SendSearchRequestAsync(requestPath As String) As Task(Of String)
            Using request As New HttpRequestMessage(HttpMethod.Get, requestPath)
                request.Headers.Add("X-Api-Key", _apiKey)
                request.Headers.Accept.ParseAdd("application/json")

                Using response As HttpResponseMessage = Await _httpClient.SendAsync(request).ConfigureAwait(False)
                    Dim responseBody As String = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)

                    If Not response.IsSuccessStatusCode Then
                        Dim diagnostic = SeerrHttpDiagnostics.Describe(response, responseBody, _apiKey)
                        Logger.WriteLogToConsole($"{StandardTimeFormat} Seerr search failed: {diagnostic}")
                        Throw New HttpRequestException($"Seerr search failed: {diagnostic}", Nothing, response.StatusCode)
                    End If

                    Return responseBody
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Deserializes a Seerr search response into its result and pagination properties.
        ''' </summary>
        ''' <param name="responseBody">
        ''' The JSON response returned by the Seerr search endpoint.
        ''' </param>
        ''' <returns>
        ''' The search results and pagination information.
        ''' </returns>
        ''' <exception cref="JsonException">
        ''' Thrown when the response cannot be deserialized or contains no response object.
        ''' </exception>
        Private Shared Function DeserializeSearchResponse(responseBody As String) As SeerrSearchResponse
            Dim searchResponse = JsonConvert.DeserializeObject(Of SeerrSearchResponse)(responseBody)

            If searchResponse Is Nothing Then
                Throw New JsonException("Seerr returned no search response object.")
            End If

            Return searchResponse
        End Function
    End Class
End Namespace

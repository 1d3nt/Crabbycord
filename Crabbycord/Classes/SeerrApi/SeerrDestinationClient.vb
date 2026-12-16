Namespace Classes.SeerrApi

    ''' <summary>
    ''' Reads the non-sensitive Radarr and Sonarr destination lists from Seerr.
    ''' </summary>
    Friend Class SeerrDestinationClient

        ''' <summary>
        ''' The configured Seerr API base URL including /api/v1.
        ''' </summary>
        Private ReadOnly _baseUrl As String

        ''' <summary>
        ''' The authentication key attached only to individual requests.
        ''' </summary>
        Private ReadOnly _apiKey As String

        ''' <summary>
        ''' The existing shared HTTP client.
        ''' </summary>
        Private ReadOnly _httpClient As HttpClient

        ''' <summary>
        ''' Initializes the read-only destination client.
        ''' </summary>
        ''' <param name="baseUrl">The configured Seerr API base URL.</param>
        ''' <param name="apiKey">The configured Seerr API key.</param>
        Friend Sub New(baseUrl As String, apiKey As String)
            _baseUrl = baseUrl
            _apiKey = apiKey
            _httpClient = BotHttpClient.Instance
        End Sub

        ''' <summary>
        ''' Retrieves the configured movie destination identities.
        ''' </summary>
        ''' <returns>The IDs, names and optional default/4K flags of Radarr destinations.</returns>
        Friend Function GetMovieDestinationsAsync() As Task(Of List(Of SeerrDestination))
            Return GetDestinationsAsync("/service/radarr")
        End Function

        ''' <summary>
        ''' Retrieves the configured TV destination identities.
        ''' </summary>
        ''' <returns>The IDs, names and optional default/4K flags of Sonarr destinations.</returns>
        Friend Function GetTvDestinationsAsync() As Task(Of List(Of SeerrDestination))
            Return GetDestinationsAsync("/service/sonarr")
        End Function

        ''' <summary>
        ''' Resolves the selected audience to a configured non-4K destination.
        ''' </summary>
        ''' <param name="mediaType">Movie or TV.</param>
        ''' <param name="isKids">True for the Kids library; false for the default Adults library.</param>
        ''' <returns>The configured destination, without a silent fallback.</returns>
        Friend Async Function ResolveAsync(mediaType As String, isKids As Boolean) As Task(Of SeerrDestination)
            Dim destinations As List(Of SeerrDestination)
            Select Case mediaType
                Case "movie"
                    destinations = Await GetMovieDestinationsAsync().ConfigureAwait(False)
                Case "tv"
                    destinations = Await GetTvDestinationsAsync().ConfigureAwait(False)
                Case Else
                    Throw New InvalidOperationException("Unsupported destination media type.")
            End Select

            Return SelectDestination(destinations, mediaType, isKids)
        End Function

        ''' <summary>
        ''' Selects the explicitly requested destination from a verified service list.
        ''' </summary>
        ''' <param name="destinations">The available destinations for this media type.</param>
        ''' <param name="mediaType">Movie or TV.</param>
        ''' <param name="isKids">True for Kids; false for the non-Kids default.</param>
        ''' <returns>Exactly one matching non-4K server, including valid server ID zero.</returns>
        ''' <exception cref="InvalidOperationException">The media type is unsupported, or the required destination is missing or ambiguous.</exception>
        Friend Shared Function SelectDestination(destinations As List(Of SeerrDestination), mediaType As String, isKids As Boolean) As SeerrDestination
            Dim isMovie As Boolean = mediaType = "movie"

            If Not isMovie AndAlso mediaType <> "tv" Then
                Throw New InvalidOperationException("Unsupported destination media type.")
            End If

            Dim non4KDestinations = destinations.Where(
                Function(destination) destination IsNot Nothing AndAlso
                                      destination.Id >= 0 AndAlso
                                      destination.Is4k.HasValue AndAlso
                                      Not destination.Is4k.Value)

            Dim matches As List(Of SeerrDestination)

            If isKids Then
                Dim kidsName As String = If(isMovie, "Radarr Kids", "Sonarr Kids")
                matches = non4KDestinations.Where(
                    Function(destination) String.Equals(destination.Name, kidsName, StringComparison.OrdinalIgnoreCase)).ToList()
            Else
                matches = non4KDestinations.Where(
                    Function(destination) destination.IsDefault.GetValueOrDefault() AndAlso
                                          Not destination.Name.Contains("Kids", StringComparison.OrdinalIgnoreCase)).ToList()
            End If

            If matches.Count <> 1 Then
                Dim audience As String = If(isKids, "Kids", "Adults")
                Dim mediaLabel As String = If(isMovie, "films", "TV")
                Throw New InvalidOperationException($"The {audience} destination for {mediaLabel} is missing or ambiguous. No request was submitted; ask Richy to check the destinations.")
            End If

            Return matches(0)
        End Function

        ''' <summary>
        ''' Retrieves a non-sensitive server list without modifying Seerr settings.
        ''' </summary>
        ''' <param name="path">The fixed Radarr or Sonarr service-list endpoint.</param>
        ''' <returns>The typed destination list with unrelated response fields discarded.</returns>
        ''' <exception cref="HttpRequestException">The server rejects the lookup or cannot be reached.</exception>
        ''' <exception cref="JsonException">The response does not contain a valid destination array.</exception>
        Private Async Function GetDestinationsAsync(path As String) As Task(Of List(Of SeerrDestination))
            Using request As New HttpRequestMessage(HttpMethod.Get, _baseUrl & path)
                request.Headers.Add("X-Api-Key", _apiKey)
                request.Headers.Accept.ParseAdd("application/json")

                Using response = Await _httpClient.SendAsync(request).ConfigureAwait(False)
                    If Not response.IsSuccessStatusCode Then
                        Throw New HttpRequestException($"Seerr destination lookup failed (HTTP {CInt(response.StatusCode)}).", Nothing, response.StatusCode)
                    End If

                    Dim body As String = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)
                    Dim destinations = JsonConvert.DeserializeObject(Of List(Of SeerrDestination))(body)

                    If destinations Is Nothing OrElse destinations.Any(Function(d) d Is Nothing) Then
                        Throw New JsonException("Seerr returned an invalid destination list.")
                    End If

                    Return destinations
                End Using
            End Using
        End Function
    End Class
End Namespace

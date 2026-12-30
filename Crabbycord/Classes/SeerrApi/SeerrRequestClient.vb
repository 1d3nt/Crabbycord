Namespace Classes.SeerrApi

    ''' <summary>
    ''' Retrieves media details and submits confirmed requests to Seerr.
    ''' </summary>
    Friend Class SeerrRequestClient

        ''' <summary>
        ''' The configured Seerr API base URL.
        ''' </summary>
        Private ReadOnly _baseUrl As String

        ''' <summary>
        ''' The configured API authentication key.
        ''' </summary>
        Private ReadOnly _apiKey As String

        ''' <summary>
        ''' The existing shared HTTP client.
        ''' </summary>
        Private ReadOnly _httpClient As HttpClient

        ''' <summary>
        ''' The persistent Discord-user quota and request ledger.
        ''' </summary>
        Private ReadOnly _quotaStore As SeerrRequestQuotaStore

        ''' <summary>
        ''' The read-only destination resolver.
        ''' </summary>
        Private ReadOnly _destinationClient As SeerrDestinationClient

        ''' <summary>
        ''' Serializes submissions for the same media within this bot process.
        ''' </summary>
        Private Shared ReadOnly RequestLocks As New System.Collections.Concurrent.ConcurrentDictionary(Of String, SemaphoreSlim)

        ''' <summary>
        ''' Initializes the API request client.
        ''' </summary>
        ''' <param name="baseUrl">The base URL including /api/v1.</param>
        ''' <param name="apiKey">The API authentication key.</param>
        ''' <param name="quotaStore">An optional quota store for isolated tests.</param>
        Friend Sub New(baseUrl As String, apiKey As String, Optional quotaStore As SeerrRequestQuotaStore = Nothing)
            _baseUrl = baseUrl
            _apiKey = apiKey
            _httpClient = BotHttpClient.Instance
            _quotaStore = If(quotaStore, New SeerrRequestQuotaStore())
            _destinationClient = New SeerrDestinationClient(baseUrl, apiKey)
        End Sub

        ''' <summary>
        ''' Gets the Discord user's remaining allowance for the current UK day.
        ''' </summary>
        ''' <param name="discordUserId">The Discord user identifier.</param>
        ''' <returns>The remaining number of requests, or Integer.MaxValue for an exempt owner.</returns>
        Friend Function GetRemainingRequests(discordUserId As ULong) As Integer
            If SeerrRequestQuotaStore.IsExempt(discordUserId) Then
                Return Integer.MaxValue
            End If

            Return Math.Max(0, SeerrRequestQuotaStore.DailyLimit - _quotaStore.GetUsedCount(discordUserId))
        End Function

        ''' <summary>
        ''' Resolves the requested Adults or Kids library for confirmation.
        ''' </summary>
        ''' <param name="mediaType">Movie or TV.</param>
        ''' <param name="isKids">True for Kids; false for Adults.</param>
        ''' <returns>The configured non-4K destination.</returns>
        Friend Function ResolveDestinationAsync(mediaType As String, isKids As Boolean) As Task(Of SeerrDestination)
            Return _destinationClient.ResolveAsync(mediaType, isKids)
        End Function

        ''' <summary>
        ''' Retrieves the current details for a selected film or TV series.
        ''' </summary>
        ''' <param name="result">The selected search result.</param>
        ''' <returns>The current media details returned by Seerr.</returns>
        Friend Function GetDetailsAsync(result As MediaSearchResult) As Task(Of JObject)
            Return SendAsync(HttpMethod.Get, $"/{result.MediaType}/{result.Id}")
        End Function

        ''' <summary>
        ''' Reads a page of existing film requests for administrative previews.
        ''' </summary>
        ''' <param name="offset">The number of request records to skip.</param>
        ''' <returns>The request list and pagination information.</returns>
        ''' <exception cref="HttpRequestException">Seerr rejected the lookup.</exception>
        Friend Function GetFilmRequestsAsync(offset As Integer) As Task(Of JObject)
            Return SendAsync(HttpMethod.Get, $"/request?mediaType=movie&take=50&skip={offset}")
        End Function

        ''' <summary>
        ''' Reads a page of film and television requests in Seerr's default order.
        ''' </summary>
        ''' <param name="offset">The number of records to skip.</param>
        ''' <returns>The request rows and pagination information.</returns>
        ''' <exception cref="HttpRequestException">Seerr rejected the lookup.</exception>
        Friend Function GetRequestsAsync(offset As Integer) As Task(Of JObject)
            Return SendAsync(HttpMethod.Get, $"/request?take=50&skip={offset}")
        End Function

        ''' <summary>
        ''' Retrieves a submitted request's current state.
        ''' </summary>
        ''' <param name="requestId">The Seerr request identifier.</param>
        ''' <returns>The current request response.</returns>
        Friend Function GetRequestAsync(requestId As Integer) As Task(Of JObject)
            Return SendAsync(HttpMethod.Get, $"/request/{requestId}")
        End Function

        ''' <summary>
        ''' Submits a confirmed request after refreshing availability.
        ''' </summary>
        ''' <param name="result">The selected film or TV series.</param>
        ''' <param name="season">The selected TV season, or Nothing for a film.</param>
        ''' <param name="discordUserId">The Discord user whose daily allowance is charged.</param>
        ''' <param name="isKids">True to select Kids; false to select Adults.</param>
        ''' <param name="confirmedDestination">The destination shown during confirmation, if supplied.</param>
        ''' <param name="confirmedReplacement">True only after an administrator confirmed and deleted the original film request.</param>
        ''' <returns>The accepted request's tracking state.</returns>
        ''' <remarks>
        ''' Uses server defaults, non-4K, and never retries a POST automatically.
        ''' </remarks>
        Friend Async Function SubmitAsync(result As MediaSearchResult, season As Integer?, discordUserId As ULong, isKids As Boolean, Optional confirmedDestination As SeerrDestination = Nothing,
                                          Optional confirmedReplacement As Boolean = False) As Task(Of RequestTrackingState)
            Dim gate = RequestLocks.GetOrAdd($"{result.MediaType}:{result.Id}", Function(key) New SemaphoreSlim(1, 1))
            Await gate.WaitAsync().ConfigureAwait(False)
            Try
                Dim details = Await GetDetailsAsync(result).ConfigureAwait(False)
                ValidateSelection(result, details, season, confirmedReplacement)
                Dim destination = Await ResolveDestinationAsync(result.MediaType, isKids).ConfigureAwait(False)

                If confirmedDestination IsNot Nothing AndAlso
                    (destination.Id <> confirmedDestination.Id OrElse
                     Not String.Equals(destination.Name, confirmedDestination.Name, StringComparison.Ordinal)) Then
                    Throw New InvalidOperationException("The destination changed after confirmation. Search again to confirm the new destination; no request was submitted.")
                End If

                Dim payload As New JObject From {
                    {"mediaType", result.MediaType},
                    {"mediaId", result.Id},
                    {"is4k", False},
                    {"ignoreQuota", False},
                    {"serverId", destination.Id}
                }

                If season.HasValue Then
                    payload("seasons") = New JArray(season.Value)
                End If

                Dim reservationId As String = _quotaStore.TryReserve(discordUserId, result, season)
                If reservationId Is Nothing Then
                    Throw New InvalidOperationException("You have used all 5 requests for today. Your allowance resets at midnight UK time.")
                End If

                Dim response = Await SubmitReservedRequestAsync(payload, reservationId).ConfigureAwait(False)
                Dim requestId = response.Value(Of Integer?)("id")
                If Not requestId.HasValue OrElse requestId.Value <= 0 Then
                    Throw New InvalidOperationException("The response has no request ID. Check Seerr before retrying.")
                End If
                Try
                    _quotaStore.MarkAccepted(reservationId, requestId.Value)
                Catch ex As Exception
                    ' The original committed reservation still consumes the daily slot.
                    Logger.WriteLogToConsole($"{StandardTimeFormat} Seerr request #{requestId.Value} accepted; its quota reservation remains counted. Ledger update failed: {ex.GetType().Name}")
                End Try

                Return New RequestTrackingState With {
                    .RequestId = requestId.Value,
                    .MediaId = result.Id,
                    .MediaType = result.MediaType,
                    .Title = If(result.MediaType = "movie", result.Title, result.Name),
                    .Season = season,
                    .RequestStatus = response.Value(Of Integer?)("status").GetValueOrDefault(),
                    .ServerId = destination.Id,
                    .DestinationName = destination.Name,
                    .IsKids = isKids
                }
            Finally
                gate.Release()
            End Try
        End Function

        ''' <summary>
        ''' Sends the reserved request once and updates the quota ledger if submission fails.
        ''' </summary>
        ''' <param name="payload">The confirmed request body.</param>
        ''' <param name="reservationId">The committed quota reservation.</param>
        ''' <returns>The response returned by Seerr for the submitted request.</returns>
        ''' <exception cref="InvalidOperationException">Seerr rejected the request or its acceptance could not be confirmed.</exception>
        Private Async Function SubmitReservedRequestAsync(payload As JObject, reservationId As String) As Task(Of JObject)
            Try
                Return Await SendAsync(HttpMethod.Post, "/request", payload).ConfigureAwait(False)
            Catch ex As HttpRequestException When ex.StatusCode.HasValue AndAlso CInt(ex.StatusCode.Value) >= 400 AndAlso CInt(ex.StatusCode.Value) < 500
                _quotaStore.ReleaseRejected(reservationId)
                Throw New InvalidOperationException($"Seerr rejected the request (HTTP {CInt(ex.StatusCode.Value)}). It has not used a daily slot.", ex)
            Catch ex As Exception
                Try
                    _quotaStore.MarkUncertain(reservationId)
                Catch
                    ' The committed reservation stays counted if updating its state fails.
                End Try
                Throw New InvalidOperationException("Seerr did not confirm the submission. It may have been accepted; its daily slot is retained. Check Seerr before retrying.", ex)
            End Try
        End Function

        ''' <summary>
        ''' Validates the title and requested season against refreshed details.
        ''' </summary>
        ''' <param name="result">The selected search result.</param>
        ''' <param name="details">The refreshed API details.</param>
        ''' <param name="season">The TV season, or Nothing for a film.</param>
        ''' <param name="confirmedReplacement">Allows a confirmed film replacement while Seerr still reports the previous media state.</param>
        ''' <exception cref="InvalidOperationException">The selection cannot be requested.</exception>
        Friend Shared Sub ValidateSelection(result As MediaSearchResult, details As JObject, season As Integer?,
                                             Optional confirmedReplacement As Boolean = False)
            If result.MediaType <> "movie" AndAlso result.MediaType <> "tv" Then
                Throw New InvalidOperationException("Only films and TV series can be requested.")
            End If
            Dim media = TryCast(details("mediaInfo"), JObject)
            Dim status = If(media Is Nothing, 1, media.Value(Of Integer?)("status").GetValueOrDefault(1))
            If status = 6 Then
                Throw New InvalidOperationException("This title is blocked by the Seerr administrator.")
            End If

            If result.MediaType = "movie" Then
                If season.HasValue Then
                    Throw New InvalidOperationException("A film request cannot contain a TV season.")
                End If
                If Not confirmedReplacement AndAlso status >= 2 AndAlso status <= 5 Then
                    Throw New InvalidOperationException("This film is already requested, processing or available. No duplicate request was sent.")
                End If

                Return
            End If

            ValidateTvSeason(details, media, status, season)
        End Sub

        ''' <summary>
        ''' Validates that the selected season exists and can be requested.
        ''' </summary>
        ''' <param name="details">The refreshed series details.</param>
        ''' <param name="media">The current media information, if Seerr supplied it.</param>
        ''' <param name="status">The current availability status of the series.</param>
        ''' <param name="season">The selected season number.</param>
        ''' <exception cref="InvalidOperationException">The season is invalid or has already been requested.</exception>
        Private Shared Sub ValidateTvSeason(details As JObject, media As JObject, status As Integer, season As Integer?)
            If Not season.HasValue OrElse season.Value < 1 Then
                Throw New InvalidOperationException("Select a TV season first.")
            End If

            Dim seasons = TryCast(details("seasons"), JArray)

            If seasons Is Nothing OrElse Not seasons.OfType(Of JObject)().Any(
                Function(item) item.Value(Of Integer?)("seasonNumber").GetValueOrDefault(-1) = season.Value) Then
                Throw New InvalidOperationException("That season is not listed for this series.")
            End If
            If status = 5 Then
                Throw New InvalidOperationException("This series is already available.")
            End If

            Dim trackedSeasons = If(media Is Nothing, Nothing, TryCast(media("seasons"), JArray))

            If trackedSeasons IsNot Nothing AndAlso trackedSeasons.OfType(Of JObject)().Any(
                Function(item) item.Value(Of Integer?)("seasonNumber").GetValueOrDefault(-1) = season.Value AndAlso
                               item.Value(Of Integer?)("status").GetValueOrDefault(1) >= 2 AndAlso
                               item.Value(Of Integer?)("status").GetValueOrDefault(1) <= 5) Then

                Throw New InvalidOperationException("This season is already requested, processing or available.")
            End If
        End Sub

        ''' <summary>
        ''' Sends an authenticated API request and parses its JSON response.
        ''' </summary>
        ''' <param name="method">The HTTP request method.</param>
        ''' <param name="path">The API endpoint beginning with a slash.</param>
        ''' <param name="payload">The optional JSON request body.</param>
        ''' <returns>The response object returned by Seerr.</returns>
        Private Async Function SendAsync(method As HttpMethod, path As String, Optional payload As JObject = Nothing) As Task(Of JObject)
            Using request As New HttpRequestMessage(method, _baseUrl & path)
                request.Headers.Add("X-Api-Key", _apiKey)
                request.Headers.Accept.ParseAdd("application/json")

                If payload IsNot Nothing Then
                    request.Content = New StringContent(payload.ToString(Formatting.None), Encoding.UTF8, "application/json")
                End If

                Using response = Await _httpClient.SendAsync(request).ConfigureAwait(False)
                    Dim body = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)
                    If Not response.IsSuccessStatusCode Then
                        Throw New HttpRequestException($"Seerr returned HTTP {CInt(response.StatusCode)}. Check permissions and server configuration.", Nothing, response.StatusCode)
                    End If

                    Return JObject.Parse(body)
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Deletes a confirmed film request after rechecking its identity and destination.
        ''' </summary>
        ''' <param name="item">The exact film and request shown to the administrator.</param>
        ''' <returns>True only when Seerr confirms the deletion with HTTP 204.</returns>
        ''' <exception cref="InvalidOperationException">The request has changed since confirmation.</exception>
        ''' <exception cref="HttpRequestException">The request could not be retrieved or deleted.</exception>
        Friend Async Function DeleteFilmRequestAsync(item As SeerrFilmRequest) As Task(Of Boolean)
            Dim requestId = item.Request.Value(Of Integer)("id")
            If requestId <= 0 OrElse item.Film.Id <= 0 OrElse item.Film.MediaType <> "movie" Then
                Throw New InvalidOperationException("Invalid film request.")
            End If

            Dim current = Await GetRequestAsync(requestId).ConfigureAwait(False)
            If current.Value(Of String)("type") <> "movie" OrElse
               If(current.SelectToken("media.tmdbId")?.ToObject(Of Integer)(), 0) <> item.Film.Id Then
                Throw New InvalidOperationException("The film no longer matches the selection.")
            End If

            For Each field In {"id", "type", "media.tmdbId", "status", "serverId", "is4k", "createdAt", "requestedBy.id", "updatedAt"}
                If Not JToken.DeepEquals(item.Request.SelectToken(field), current.SelectToken(field)) Then
                    Throw New InvalidOperationException("The selected request changed.")
                End If
            Next

            Using request As New HttpRequestMessage(HttpMethod.Delete, $"{_baseUrl}/request/{requestId}")
                request.Headers.Add("X-Api-Key", _apiKey)
                Using response = Await _httpClient.SendAsync(request).ConfigureAwait(False)
                    response.EnsureSuccessStatusCode()

                    Return response.StatusCode = Net.HttpStatusCode.NoContent
                End Using
            End Using
        End Function
    End Class
End Namespace

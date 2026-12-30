Namespace Classes.SeerrApi

    ''' <summary>
    ''' Matches Seerr film search results to existing requests by TMDB identifier.
    ''' </summary>
    Friend Module SeerrRequestLookup

        ''' <summary>
        ''' Limits the number of catalogue pages read for a broad title.
        ''' </summary>
        Private Const SearchPageLimit As Integer = 5

        ''' <summary>
        ''' Finds existing film requests without reserving quota or starting a notification.
        ''' </summary>
        ''' <param name="title">The title entered by the administrator.</param>
        ''' <param name="search">Reads one page of Seerr search results.</param>
        ''' <param name="readRequests">Reads a page of requests starting at the supplied offset.</param>
        ''' <returns>The matching requests, catalogue films and whether the catalogue search was limited.</returns>
        ''' <exception cref="InvalidDataException">Seerr returned an invalid request page.</exception>
        Friend Async Function FindAsync(title As String,
                                        search As Func(Of String, Integer, Task(Of SeerrSearchResponse)),
                                        readRequests As Func(Of Integer, Task(Of JObject))) As Task(Of (Matches As List(Of SeerrFilmRequest), Films As List(Of MediaSearchResult), Limited As Boolean))
            Dim films As New Dictionary(Of Integer, MediaSearchResult)()
            Dim limited As Boolean = False

            For page As Integer = 1 To SearchPageLimit
                Dim response = Await search(title, page).ConfigureAwait(False)
                For Each film In response.Results
                    If film.MediaType = "movie" AndAlso film.Id > 0 Then
                        films.TryAdd(film.Id, film)
                    End If
                Next

                limited = response.TotalPages > page
                If Not limited Then
                    Exit For
                End If
            Next

            Dim matches As New List(Of SeerrFilmRequest)()
            If films.Count = 0 Then
                Return (matches, films.Values.ToList(), limited)
            End If

            Dim seen As New HashSet(Of Integer)()
            Dim offset As Integer = 0

            Do
                Dim response = Await readRequests(offset).ConfigureAwait(False)
                Dim rows = TryCast(response("results"), JArray)
                Dim total = response.SelectToken("pageInfo.results")?.ToObject(Of Integer)()

                If rows Is Nothing OrElse Not total.HasValue OrElse (rows.Count = 0 AndAlso offset < total.Value) Then
                    Throw New InvalidDataException("Incomplete Seerr request list.")
                End If

                For Each row As JObject In rows.OfType(Of JObject)()
                    Dim film As MediaSearchResult = Nothing
                    Dim tmdbId = row.SelectToken("media.tmdbId")?.ToObject(Of Integer)()
                    Dim requestId = row.Value(Of Integer)("id")

                    If row.Value(Of String)("type") = "movie" AndAlso requestId > 0 AndAlso
                       films.TryGetValue(tmdbId.GetValueOrDefault(), film) AndAlso seen.Add(requestId) Then
                        matches.Add(New SeerrFilmRequest With {.Film = film, .Request = row})
                    End If
                Next

                offset += rows.Count
                If offset >= total.Value Then
                    Exit Do
                End If
            Loop

            Return (matches, films.Values.ToList(), limited)
        End Function

        ''' <summary>
        ''' Looks up the configured Radarr destination without assuming a default library.
        ''' </summary>
        ''' <param name="request">The selected Seerr film request.</param>
        ''' <returns>The destination label or an explicit fallback if unavailable.</returns>
        Friend Async Function GetLibraryAsync(request As JObject) As Task(Of String)
            Dim serverId = request.Value(Of Integer?)("serverId")
            If Not serverId.HasValue Then
                Return "Unspecified"
            End If

            Dim config = AppConfig.BotConfiguration
            Dim client As New SeerrDestinationClient(config.SeerrBaseUrl, config.SeerrApiKey)
            Dim fallback = $"Radarr server #{serverId.Value}"

            Try
                Dim destinations = Await client.GetMovieDestinationsAsync().ConfigureAwait(False)
                Dim destination = destinations.FirstOrDefault(Function(item) item.Id = serverId.Value)
                If destination Is Nothing OrElse String.IsNullOrWhiteSpace(destination.Name) Then
                    Return fallback
                End If

                If String.Equals(destination.Name, "Radarr Kids", StringComparison.OrdinalIgnoreCase) Then
                    Return "Kids"
                End If

                If destination.IsDefault.GetValueOrDefault() AndAlso Not destination.Is4k.GetValueOrDefault() AndAlso
                   Not destination.Name.Contains("Kids", StringComparison.OrdinalIgnoreCase) Then
                    Return "Adults"
                End If

                Return destination.Name
            Catch ex As Exception When TypeOf ex Is HttpRequestException OrElse TypeOf ex Is TaskCanceledException OrElse TypeOf ex Is JsonException
                Return fallback
            End Try
        End Function
    End Module
End Namespace

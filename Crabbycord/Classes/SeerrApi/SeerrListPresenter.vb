Namespace Classes.SeerrApi

    ''' <summary>
    ''' Presents outstanding or failed Seerr requests for films and television.
    ''' </summary>
    Friend Module SeerrListPresenter

        ''' <summary>
        ''' Limits catalogue lookups and embed size for each displayed page.
        ''' </summary>
        Private Const PageSize As Integer = 6

        ''' <summary>
        ''' Reads the request catalogue and displays the matching request IDs.
        ''' </summary>
        ''' <param name="context">The member and channel requesting the list.</param>
        ''' <param name="client">The authenticated Seerr client.</param>
        ''' <param name="failedOnly">True for failures and false for outstanding requests.</param>
        ''' <returns>A task representing the paged list.</returns>
        ''' <exception cref="InvalidDataException">Seerr returned an incomplete request page.</exception>
        Friend Async Function ShowAsync(context As BotInteractionContext, client As SeerrRequestClient, failedOnly As Boolean) As Task
            Dim rows As New List(Of JObject)()
            Dim seen As New HashSet(Of Integer)()
            Dim offset = 0

            Do
                Dim response = Await client.GetRequestsAsync(offset).ConfigureAwait(False)
                Dim entries = TryCast(response("results"), JArray)
                Dim total = response.SelectToken("pageInfo.results")?.ToObject(Of Integer)()

                If entries Is Nothing OrElse Not total.HasValue OrElse (entries.Count = 0 AndAlso offset < total.Value) Then
                    Throw New InvalidDataException("Incomplete Seerr request list.")
                End If

                For Each row In entries.OfType(Of JObject)()
                    Dim requestId = row.Value(Of Integer)("id")
                    If requestId > 0 AndAlso seen.Add(requestId) AndAlso MatchesFilter(row, failedOnly) Then
                        rows.Add(row)
                    End If
                Next

                offset += entries.Count
                If offset >= total.Value Then
                    Exit Do
                End If
            Loop

            Dim heading = If(failedOnly, "Failed requests", "Outstanding requests")
            Dim pages = Math.Max(1, (rows.Count + PageSize - 1) \ PageSize)
            Dim titles As New Dictionary(Of String, String)()
            Await SeerrRequestDisplay.BrowseAsync(context, pages,
                Function(index) BuildAsync(client, heading, rows, titles, index)).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Separates failed requests from pending and unfinished approved requests.
        ''' </summary>
        ''' <param name="row">A Seerr request including media and season states.</param>
        ''' <param name="failedOnly">True to include only failed requests.</param>
        ''' <returns>True when the request belongs in the selected list.</returns>
        ''' <remarks>
        ''' A partially available series can include a fully available requested season.
        ''' </remarks>
        Private Function MatchesFilter(row As JObject, failedOnly As Boolean) As Boolean
            Dim status = row.Value(Of Integer)("status")
            If failedOnly Then
                Return status = 4
            End If

            If status <> 2 Then
                Return status = 1
            End If

            Dim field = If(row.Value(Of Boolean?)("is4k").GetValueOrDefault(), "status4k", "status")
            Dim mediaStatus = row.SelectToken("media." & field)?.ToObject(Of Integer)()
            If mediaStatus.GetValueOrDefault() = 5 Then
                Return False
            End If

            Dim requested = TryCast(row("seasons"), JArray)
            Dim available = TryCast(row.SelectToken("media.seasons"), JArray)
            If row.Value(Of String)("type") <> "tv" OrElse requested Is Nothing OrElse requested.Count = 0 OrElse available Is Nothing Then
                Return True
            End If

            Return requested.OfType(Of JObject)().Any(
                Function(season) Not available.OfType(Of JObject)().Any(
                    Function(entry) entry.Value(Of Integer)("seasonNumber") = season.Value(Of Integer)("seasonNumber") AndAlso
                                    entry.Value(Of Integer?)(field).GetValueOrDefault() = 5))
        End Function

        ''' <summary>
        ''' Formats a single page and resolves titles only for visible requests.
        ''' </summary>
        ''' <param name="client">The authenticated request client.</param>
        ''' <param name="heading">The selected list heading.</param>
        ''' <param name="rows">The filtered request snapshot.</param>
        ''' <param name="titles">Titles cached for this interaction.</param>
        ''' <param name="index">The zero-based page index.</param>
        ''' <returns>The list embed for this page.</returns>
        Private Async Function BuildAsync(client As SeerrRequestClient, heading As String, rows As List(Of JObject),
                                          titles As Dictionary(Of String, String), index As Integer) As Task(Of DiscordEmbedBuilder)
            Dim embed As New DiscordEmbedBuilder()
            embed.WithTitle($"Seerr • {heading} ({rows.Count})")
            If rows.Count = 0 Then
                embed.WithDescription("No matching requests.")
                Return embed
            End If

            For Each row In rows.Skip(index * PageSize).Take(PageSize)
                Dim kind = row.Value(Of String)("type")
                Dim mediaId = row.SelectToken("media.tmdbId")?.ToObject(Of Integer)()
                Dim key = $"{kind}/{mediaId}"
                Dim title As String = Nothing

                If Not titles.TryGetValue(key, title) Then
                    title = Await ReadTitleAsync(client, kind, mediaId.GetValueOrDefault()).ConfigureAwait(False)
                    titles.Add(key, title)
                End If

                Dim label = If(kind = "tv", "TV", "Film")
                Dim seasons = TryCast(row("seasons"), JArray)
                If seasons IsNot Nothing AndAlso seasons.Count > 0 Then
                    label &= " • Seasons " & String.Join(", ", seasons.OfType(Of JObject)().Select(Function(s) s.Value(Of Integer)("seasonNumber")))
                End If

                Dim status = SeerrRequestDisplay.StatusName(row.Value(Of Integer)("status"))
                embed.AddField($"#{row.Value(Of Integer)("id")} • {Microsoft.VisualBasic.Left(title, 220)}", $"{label} • {status}")
            Next

            Return embed
        End Function

        ''' <summary>
        ''' Resolves a catalogue title while keeping unavailable entries identifiable.
        ''' </summary>
        ''' <param name="client">The authenticated request client.</param>
        ''' <param name="kind">The Seerr movie or TV media type.</param>
        ''' <param name="mediaId">The TMDB identifier.</param>
        ''' <returns>The catalogue title or a fallback identifier.</returns>
        Private Async Function ReadTitleAsync(client As SeerrRequestClient, kind As String, mediaId As Integer) As Task(Of String)
            Dim fallback = $"TMDB #{mediaId}"
            If mediaId <= 0 OrElse (kind <> "movie" AndAlso kind <> "tv") Then
                Return fallback
            End If

            Try
                Dim details = Await client.GetDetailsAsync(New MediaSearchResult With {.MediaType = kind, .Id = mediaId}).ConfigureAwait(False)
                Return If(details.Value(Of String)(If(kind = "movie", "title", "name")), fallback)
            Catch ex As Exception When TypeOf ex Is HttpRequestException OrElse TypeOf ex Is TaskCanceledException OrElse TypeOf ex Is JsonException
                Logger.WriteLogToConsole($"Seerr title lookup failed for {kind} #{mediaId} ({ex.GetType().Name}).")
                Return fallback
            End Try
        End Function
    End Module
End Namespace

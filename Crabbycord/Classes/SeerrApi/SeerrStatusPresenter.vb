Namespace Classes.SeerrApi

    ''' <summary>
    ''' Displays film availability and any matching requests without starting a monitor.
    ''' </summary>
    Friend Module SeerrStatusPresenter

        ''' <summary>
        ''' Shows each request separately and uses catalogue availability for films without requests.
        ''' </summary>
        ''' <param name="context">The initiating member and response channel.</param>
        ''' <param name="client">The authenticated Seerr request client.</param>
        ''' <param name="title">The film title supplied by the member.</param>
        ''' <returns>A task representing the read-only status view.</returns>
        Friend Async Function ShowAsync(context As BotInteractionContext, client As SeerrRequestClient, title As String) As Task
            Dim config = AppConfig.BotConfiguration
            Dim catalogue As New SeerrClient(config.SeerrBaseUrl, config.SeerrApiKey, context)
            Dim result = Await SeerrRequestLookup.FindAsync(title, AddressOf catalogue.FetchSearchPageAsync,
                                                           AddressOf client.GetFilmRequestsAsync).ConfigureAwait(False)

            If result.Limited Then
                Await context.Channel.SendMessageAsync("Only the first five search pages were checked. Try a more specific title if needed.").ConfigureAwait(False)
            End If

            If result.Films.Count = 0 Then
                Await context.Channel.SendMessageAsync("No matching film found in Seerr.").ConfigureAwait(False)
                Return
            End If

            Dim requestsByFilm = result.Matches.ToLookup(Function(item) item.Film.Id)
            Dim pages As New List(Of Func(Of Task(Of DiscordEmbedBuilder)))()

            For Each film In result.Films
                If requestsByFilm.Contains(film.Id) Then
                    For Each request In requestsByFilm(film.Id)
                        pages.Add(Function() BuildAsync(client, request))
                    Next
                Else
                    pages.Add(Function() Task.FromResult(SeerrSearchEmbedBuilder.BuildEmbed(film, 1, 1, 1, 1)))
                End If
            Next

            Await SeerrRequestDisplay.BrowseAsync(context, pages.Count,
                Function(index) pages(index).Invoke()).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Reads the latest request state and adds available download information.
        ''' </summary>
        ''' <param name="client">The authenticated Seerr request client.</param>
        ''' <param name="item">The film and request selected for display.</param>
        ''' <returns>A status embed with no management controls.</returns>
        Private Async Function BuildAsync(client As SeerrRequestClient, item As SeerrFilmRequest) As Task(Of DiscordEmbedBuilder)
            Dim state As New RequestTrackingState With {
                .RequestId = item.Request.Value(Of Integer)("id"),
                .MediaId = item.Film.Id,
                .MediaType = "movie"
            }

            Dim tracker As New SeerrRequestTracker(client)
            Dim standard = Not item.Request.Value(Of Boolean?)("is4k").GetValueOrDefault()
            Await tracker.RefreshAsync(state, includeDownloadProgress:=standard).ConfigureAwait(False)
            item.Request("status") = state.RequestStatus

            Dim library = Await SeerrRequestLookup.GetLibraryAsync(item.Request).ConfigureAwait(False)
            Dim embed As New DiscordEmbedBuilder()
            embed.WithTitle(item.DisplayTitle)
            SeerrRequestDisplay.AddDetails(embed, item, library)

            If standard AndAlso state.RequestStatus = 2 Then
                If state.CompletedAt.HasValue Then
                    embed.AddField("Media status", "Available")
                ElseIf state.Downloads.Count > 0 Then
                    embed.AddField("Download progress", SeerrReplacementProgress.GetProgress(state))
                ElseIf state.MediaStatus = 3 Then
                    embed.AddField("Media status", "Processing")
                End If
            End If

            Return embed
        End Function
    End Module
End Namespace

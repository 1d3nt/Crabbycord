Namespace Classes.SeerrApi

    ''' <summary>
    ''' Polls a submitted request and raises completion when library availability is observed.
    ''' </summary>
    Friend Class SeerrRequestTracker

        ''' <summary>
        ''' The API client used to retrieve tracking information.
        ''' </summary>
        Private ReadOnly _client As SeerrRequestClient

        ''' <summary>
        ''' Occurs once when the requested film or season becomes available.
        ''' </summary>
        Friend Event DownloadFinished As EventHandler(Of EventArgs.DownloadFinishedEventArgs)

        ''' <summary>
        ''' Initializes the request tracker.
        ''' </summary>
        ''' <param name="client">The API client used for progress checks.</param>
        Friend Sub New(client As SeerrRequestClient)
            _client = client
        End Sub

        ''' <summary>
        ''' Raises the completion event on the polling continuation's thread.
        ''' </summary>
        ''' <param name="e">The completed request's tracking information.</param>
        Protected Overridable Sub OnDownloadFinished(e As EventArgs.DownloadFinishedEventArgs)
            RaiseEvent DownloadFinished(Me, e)
        End Sub

        ''' <summary>
        ''' Refreshes the request and media progress without submitting another request.
        ''' </summary>
        ''' <param name="state">The request state to update.</param>
        ''' <param name="includeDownloadProgress">Whether to parse the optional download progress details.</param>
        ''' <returns>A task representing the progress refresh.</returns>
        Friend Async Function RefreshAsync(state As RequestTrackingState, Optional includeDownloadProgress As Boolean = True) As Task
            Dim request = Await _client.GetRequestAsync(state.RequestId).ConfigureAwait(False)
            Dim result As New MediaSearchResult With {.Id = state.MediaId, .MediaType = state.MediaType}
            Dim details = Await _client.GetDetailsAsync(result).ConfigureAwait(False)
            Dim media = If(TryCast(details("mediaInfo"), JObject), TryCast(request("media"), JObject))

            state.RequestStatus = request.Value(Of Integer?)("status").GetValueOrDefault()
            state.Downloads.Clear()

            If media IsNot Nothing Then
                state.MediaStatus = media.Value(Of Integer?)("status").GetValueOrDefault()

                If includeDownloadProgress Then
                    Try
                        ReadDownloadProgress(media, state)
                    Catch ex As Exception When TypeOf ex Is FormatException OrElse TypeOf ex Is InvalidCastException OrElse
                                               TypeOf ex Is OverflowException OrElse TypeOf ex Is JsonException
                        state.Downloads.Clear()
                    End Try
                End If

                If IsAvailable(media, state) AndAlso Not state.CompletedAt.HasValue Then
                    state.CompletedAt = DateTimeOffset.UtcNow
                    OnDownloadFinished(New EventArgs.DownloadFinishedEventArgs(state))
                End If
            End If

            state.LastCheckedAt = DateTimeOffset.UtcNow
        End Function

        ''' <summary>
        ''' Reads optional download progress for the film or selected season.
        ''' </summary>
        ''' <param name="media">The Seerr media information.</param>
        ''' <param name="state">The request state that receives the progress items.</param>
        Private Shared Sub ReadDownloadProgress(media As JObject, state As RequestTrackingState)
            Dim downloads = TryCast(media("downloadStatus"), JArray)

            If downloads Is Nothing Then
                Return
            End If

            For Each item In downloads.OfType(Of JObject)()
                Dim episode = TryCast(item("episode"), JObject)

                If state.Season.HasValue AndAlso
                    (episode Is Nothing OrElse episode.Value(Of Integer?)("seasonNumber").GetValueOrDefault(-1) <> state.Season.Value) Then
                    Continue For
                End If

                Dim estimated As DateTimeOffset
                Dim hasEstimate = DateTimeOffset.TryParse(item.Value(Of String)("estimatedCompletionTime"), estimated)

                state.Downloads.Add(New DownloadProgressItem With {
                    .Title = item.Value(Of String)("title"),
                    .Status = item.Value(Of String)("status"),
                    .Size = item.Value(Of Long?)("size"),
                    .SizeLeft = item.Value(Of Long?)("sizeLeft"),
                    .TimeLeft = item.Value(Of String)("timeLeft"),
                    .EstimatedCompletionTime = If(hasEstimate, CType(estimated, DateTimeOffset?), Nothing),
                    .Episode = episode
                })
            Next
        End Sub

        ''' <summary>
        ''' Checks Seerr availability for the requested film or season.
        ''' </summary>
        ''' <param name="media">The Seerr media information.</param>
        ''' <param name="state">The request state containing the media status and selected season.</param>
        ''' <returns>True when Seerr reports the requested film or season as available.</returns>
        Private Shared Function IsAvailable(media As JObject, state As RequestTrackingState) As Boolean
            Const availableStatus As Integer = 5

            If Not state.Season.HasValue Then
                Return state.MediaStatus = availableStatus
            End If

            Dim seasons = TryCast(media("seasons"), JArray)

            Return seasons IsNot Nothing AndAlso seasons.OfType(Of JObject)().Any(
                Function(season) season.Value(Of Integer?)("seasonNumber").GetValueOrDefault(-1) = state.Season.Value AndAlso
                                 season.Value(Of Integer?)("status").GetValueOrDefault() = availableStatus)
        End Function
    End Class
End Namespace

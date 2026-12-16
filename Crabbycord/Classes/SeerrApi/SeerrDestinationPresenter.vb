Namespace Classes.SeerrApi

    ''' <summary>
    ''' Displays non-sensitive destination identities for administrator verification.
    ''' </summary>
    Friend Class SeerrDestinationPresenter

        ''' <summary>
        ''' The Discord context receiving the destination report.
        ''' </summary>
        Private ReadOnly _context As BotInteractionContext

        ''' <summary>
        ''' Initializes the destination report presenter.
        ''' </summary>
        ''' <param name="context">The requesting Discord member and channel.</param>
        Friend Sub New(context As BotInteractionContext)
            _context = context
        End Sub

        ''' <summary>
        ''' Retrieves and displays movie and TV destination names and IDs.
        ''' </summary>
        ''' <param name="client">The read-only destination API client.</param>
        ''' <returns>A task representing the lookup and report.</returns>
        Friend Async Function DisplayAsync(client As SeerrDestinationClient) As Task
            Dim movies As New List(Of SeerrDestination)
            Dim series As New List(Of SeerrDestination)
            Dim failure As String = Nothing
            Try
                movies = Await client.GetMovieDestinationsAsync().ConfigureAwait(False)
                series = Await client.GetTvDestinationsAsync().ConfigureAwait(False)
            Catch ex As HttpRequestException
                failure = If(ex.StatusCode.HasValue, $"Seerr destination lookup failed (HTTP {CInt(ex.StatusCode.GetValueOrDefault())}).", "Seerr destination lookup could not reach the server.")
            Catch ex As TaskCanceledException
                failure = "Seerr destination lookup timed out."
            Catch ex As JsonException
                failure = "Seerr returned an unexpected destination-list response."
            End Try
            If failure IsNot Nothing Then
                Await _context.Channel.SendMessageAsync(failure & " No request was submitted or daily allowance used.").ConfigureAwait(False)
                Return
            End If

            Await SendListAsync("Film destinations (Radarr)", movies).ConfigureAwait(False)
            Await SendListAsync("TV destinations (Sonarr)", series).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Displays a bounded list containing only non-sensitive destination fields.
        ''' </summary>
        ''' <param name="heading">The type of service being listed.</param>
        ''' <param name="destinations">The destinations returned by the API.</param>
        ''' <returns>A task representing the report messages.</returns>
        Private Async Function SendListAsync(heading As String, destinations As List(Of SeerrDestination)) As Task
            Dim text As New StringBuilder()
            text.AppendLine(heading)
            If destinations.Count = 0 Then text.AppendLine("No destinations configured.")
            For Each destination In destinations
                Dim safeName = destination.Name.Replace("`", "").Replace(ControlChars.Cr, " "c).Replace(ControlChars.Lf, " "c)
                If safeName.Length > 150 Then safeName = safeName.AsSpan(0, 150).ToString()
                Dim line = $"ID {destination.Id}: {safeName} | Default: {FlagText(destination.IsDefault)} | 4K: {FlagText(destination.Is4k)}"
                If text.Length + line.Length > 1750 Then
                    Await _context.Channel.SendMessageAsync("```text" & Environment.NewLine & text.ToString() & "```").ConfigureAwait(False)
                    text.Clear()
                    text.AppendLine(heading & " (continued)")
                End If
                text.AppendLine(line)
            Next
            Await _context.Channel.SendMessageAsync("```text" & Environment.NewLine & text.ToString() & "```").ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Formats an optional server flag without assuming a missing value means false.
        ''' </summary>
        ''' <param name="value">The optional flag supplied by Seerr.</param>
        ''' <returns>Yes, No or Not supplied.</returns>
        Private Shared Function FlagText(value As Boolean?) As String
            If Not value.HasValue Then
                Return "Not supplied"
            End If

            Return If(value.Value, "Yes", "No")
        End Function
    End Class
End Namespace

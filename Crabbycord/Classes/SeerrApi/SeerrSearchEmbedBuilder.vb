Namespace Classes.SeerrApi

    ''' <summary>
    ''' Builds Discord embeds for individual Seerr search results.
    ''' </summary>
    Friend Class SeerrSearchEmbedBuilder

        ''' <summary>
        ''' Builds an embed describing the selected search result.
        ''' </summary>
        ''' <param name="result">
        ''' The film or TV series to display.
        ''' </param>
        ''' <param name="resultNumber">
        ''' The position of the selected result, starting at one.
        ''' </param>
        ''' <param name="resultCount">
        ''' The number of film and TV results on the current page.
        ''' </param>
        ''' <param name="page">
        ''' The current API results page.
        ''' </param>
        ''' <param name="totalPages">
        ''' The total number of API results pages.
        ''' </param>
        ''' <returns>
        ''' An embed containing the title, poster, synopsis, rating and availability.
        ''' </returns>
        Friend Shared Function BuildEmbed(result As MediaSearchResult,
                                   resultNumber As Integer,
                                   resultCount As Integer,
                                   page As Integer,
                                   totalPages As Integer) As DiscordEmbedBuilder

            Dim isMovie As Boolean = String.Equals(result.MediaType, "movie", StringComparison.OrdinalIgnoreCase)
            Dim title As String = If(isMovie, result.Title, result.Name)
            Dim releaseDate As String = If(isMovie, result.ReleaseDate, result.FirstAirDate)

            If String.IsNullOrWhiteSpace(title) Then
                title = "Untitled"
            End If

            If Not String.IsNullOrWhiteSpace(releaseDate) AndAlso releaseDate.Length >= 4 Then
                title = String.Concat(title, " (", releaseDate.AsSpan(0, 4).ToString(), ")")
            End If

            If title.Length > 256 Then
                title = title.AsSpan(0, 256).ToString()
            End If

            Dim synopsis As String = If(String.IsNullOrWhiteSpace(result.Overview),
                                        "No synopsis available.",
                                        result.Overview)

            If synopsis.Length > 1500 Then
                synopsis = String.Concat(synopsis.AsSpan(0, 1497), "...".AsSpan())
            End If

            Dim rating As String = "Not rated"

            If result.VoteAverage.HasValue AndAlso result.VoteCount.GetValueOrDefault() > 0 Then
                rating = $"{result.VoteAverage.Value:0.0} / 10"
            End If

            Dim posterUrl As String = Nothing

            If Not String.IsNullOrWhiteSpace(result.PosterPath) Then
                posterUrl = $"https://image.tmdb.org/t/p/w342{result.PosterPath}"
            End If

            Dim footerText As String = $"Result {resultNumber} of {resultCount} on page {page} of {totalPages}"

            Dim embed As DiscordEmbedBuilder = DiscordEmbedHelper.BuildEmbed(
                title,
                footerText,
                color:=New DiscordColor("#E67E22"),
                thumbnailUrl:=posterUrl)

            embed.Description = synopsis

            DiscordEmbedHelper.AddFieldToEmbed(embed, "Type", If(isMovie, "Film", "TV series"))
            DiscordEmbedHelper.AddFieldToEmbed(embed, "Rating", rating)
            DiscordEmbedHelper.AddFieldToEmbed(embed, "Availability", GetAvailabilityText(result.MediaInfo), isInline:=False)

            Return embed
        End Function

        ''' <summary>
        ''' Converts the supplied availability status into readable text.
        ''' </summary>
        ''' <param name="availability">
        ''' The media availability information returned by Seerr.
        ''' </param>
        ''' <returns>
        ''' A description of the reported availability.
        ''' </returns>
        Private Shared Function GetAvailabilityText(availability As MediaAvailability) As String
            If availability Is Nothing OrElse Not availability.Status.HasValue Then
                Return "No library availability reported"
            End If

            Select Case availability.Status.Value
                Case 1
                    Return "Not requested"
                Case 2
                    Return "Awaiting approval"
                Case 3
                    Return "Processing"
                Case 4
                    Return "Partly available in the library"
                Case 5
                    Return "Already available in the library"
                Case 6
                    Return "Blocked by the administrator"
                Case 7
                    Return "Deleted from the library"
                Case Else
                    Return "Unknown"
            End Select
        End Function
    End Class
End Namespace

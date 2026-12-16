Namespace Classes.SeerrApi.Classes

    ''' <summary>
    ''' Represents a film or TV series returned by a Seerr search.
    ''' </summary>
    Friend Class MediaSearchResult

        ''' <summary>
        ''' Gets or sets the TMDB media identifier.
        ''' </summary>
        ''' <value>The TMDB identifier of the film or TV series.</value>
        <JsonProperty("id")>
        Friend Property Id As Integer

        ''' <summary>
        ''' Gets or sets the type of media returned by the search.
        ''' </summary>
        ''' <value>The media type, such as "movie", "tv" or "person".</value>
        <JsonProperty("mediaType")>
        Friend Property MediaType As String

        ''' <summary>
        ''' Gets or sets the display title of the film.
        ''' </summary>
        ''' <value>The film title, or Nothing when not supplied.</value>
        <JsonProperty("title")>
        Friend Property Title As String

        ''' <summary>
        ''' Gets or sets the display name of the TV series or person.
        ''' </summary>
        ''' <value>The display name, or Nothing when not supplied.</value>
        <JsonProperty("name")>
        Friend Property Name As String

        ''' <summary>
        ''' Gets or sets the original title of the film.
        ''' </summary>
        ''' <value>The original film title, or Nothing when not supplied.</value>
        <JsonProperty("originalTitle")>
        Friend Property OriginalTitle As String

        ''' <summary>
        ''' Gets or sets the original name of the TV series.
        ''' </summary>
        ''' <value>The original series name, or Nothing when not supplied.</value>
        <JsonProperty("originalName")>
        Friend Property OriginalName As String

        ''' <summary>
        ''' Gets or sets the original language code.
        ''' </summary>
        ''' <value>The language code, or Nothing when unavailable.</value>
        <JsonProperty("originalLanguage")>
        Friend Property OriginalLanguage As String

        ''' <summary>
        ''' Gets or sets the release date of the film.
        ''' </summary>
        ''' <value>
        ''' The date in yyyy-MM-dd format, or an empty string or Nothing when unavailable.
        ''' </value>
        <JsonProperty("releaseDate")>
        Friend Property ReleaseDate As String

        ''' <summary>
        ''' Gets or sets the first air date of the TV series.
        ''' </summary>
        ''' <value>
        ''' The date in yyyy-MM-dd format, or an empty string or Nothing when unavailable.
        ''' </value>
        <JsonProperty("firstAirDate")>
        Friend Property FirstAirDate As String

        ''' <summary>
        ''' Gets or sets the synopsis of the film or TV series.
        ''' </summary>
        ''' <value>The synopsis, or an empty string or Nothing when unavailable.</value>
        <JsonProperty("overview")>
        Friend Property Overview As String

        ''' <summary>
        ''' Gets or sets the average user rating.
        ''' </summary>
        ''' <value>The average rating out of ten, or Nothing when not supplied.</value>
        <JsonProperty("voteAverage")>
        Friend Property VoteAverage As Double?

        ''' <summary>
        ''' Gets or sets the number of votes contributing to the average rating.
        ''' </summary>
        ''' <value>The vote count, or Nothing when not supplied.</value>
        <JsonProperty("voteCount")>
        Friend Property VoteCount As Integer?

        ''' <summary>
        ''' Gets or sets the media availability information associated with the result.
        ''' </summary>
        ''' <value>The availability information, or Nothing when not supplied.</value>
        <JsonProperty("mediaInfo")>
        Friend Property MediaInfo As MediaAvailability

        ''' <summary>
        ''' Gets or sets the poster image path returned by Seerr.
        ''' </summary>
        ''' <value>
        ''' The relative TMDB poster path, or Nothing when no poster is supplied.
        ''' </value>
        <JsonProperty("posterPath")>
        Friend Property PosterPath As String
    End Class
End Namespace

Namespace Classes.PlexApiHandler

    ''' <summary>
    ''' Provides services for retrieving and formatting the top-watched movies from a Tautulli server.
    ''' </summary>
    Friend Class PlexTopMoviesService

        ''' <summary>
        ''' The base URL of the Tautulli server used for API requests.
        ''' </summary>
        Private ReadOnly _tautulliBaseUrl As String

        ''' <summary>
        ''' The API key used for authenticating with the Tautulli server.
        ''' </summary>
        Private ReadOnly _tautulliApiKey As String

        ''' <summary>
        ''' Initializes a new instance of the <see cref="PlexTopMoviesService"/> class.
        ''' </summary>
        ''' <param name="tautulliBaseUrl">The base URL of the Tautulli server.</param>
        ''' <param name="tautulliApiKey">The API key for authenticating with Tautulli.</param>
        Friend Sub New(tautulliBaseUrl As String, tautulliApiKey As String)
            _tautulliBaseUrl = tautulliBaseUrl
            _tautulliApiKey = tautulliApiKey
        End Sub

        ''' <summary>
        ''' Fetches the top 10 movies and converts them into a single Discord Embed list.
        ''' </summary>
        Friend Async Function GetTopMoviesEmbedAsync(commandContext As CommandContext) As Task(Of DiscordEmbed)
            Dim data = Await FetchTopMoviesDataAsync()
            Dim rows = ParseTopMoviesData(data)
            Return BuildTopTenEmbed(rows, commandContext)
        End Function

        ''' <summary>
        ''' Fetches top movies data from the Tautulli API.
        ''' </summary>
        Private Async Function FetchTopMoviesDataAsync() As Task(Of JObject)
            Return Await TautulliApiHelper.FetchDataAsync(_tautulliBaseUrl, _tautulliApiKey, "get_home_stats&stat_id=top_movies")
        End Function

        ''' <summary>
        ''' Parses the top movies data from the API response.
        ''' </summary>
        Private Shared Function ParseTopMoviesData(data As JObject) As JArray
            Return TautulliApiHelper.ReadRows(data, "top_movies")
        End Function

        ''' <summary>
        ''' Builds a single "Top 10" Discord embed containing a list of the most popular movies.
        ''' </summary>
        ''' <param name="rows">A <see cref="JArray"/> containing the parsed data for the top movies.</param>
        ''' <param name="commandContext">The <see cref="CommandContext"/> used to provide context for the embed, such as user and command details.</param>
        ''' <returns>
        ''' A <see cref="DiscordEmbed"/> representing the "Top 10" list of popular movies, or a message indicating no data was found.
        ''' </returns>
        ''' <remarks>
        ''' This method processes the parsed data to extract the top 10 movies based on play statistics.
        ''' It uses the <see cref="DiscordEmbedHelper"/> to construct a visually appealing embed with fields for each movie.
        ''' If no data is available, the embed will display a message indicating that no trending movie data was found.
        ''' </remarks>
        Private Shared Function BuildTopTenEmbed(rows As JArray, commandContext As CommandContext) As DiscordEmbed
            If rows Is Nothing Then Return Nothing
            Dim eb = DiscordEmbedHelper.BuildEmbed(
                    title:="🔥 Top 10 Popular Movies",
                    footerText:="Globular Plex Stats",
                    color:=GetDefaultDiscordColor,
                    thumbnailUrl:=GetPlexLogoUrl,
                    commandContext:=commandContext
                )

            If rows IsNot Nothing AndAlso rows.HasValues Then
                Dim count = Math.Min(rows.Count, 10)

                For i = 0 To count - 1
                    Dim movieName = rows(i)("title").ToString()
                    Dim plays = rows(i)("total_plays").ToString()

                    DiscordEmbedHelper.AddFieldToEmbed(eb, $"{i + 1}. {movieName}", $"Plays: {plays}")
                Next
            Else
                eb.WithDescription("No trending movie data found.")
            End If

            Return eb.Build()
        End Function
    End Class
End Namespace

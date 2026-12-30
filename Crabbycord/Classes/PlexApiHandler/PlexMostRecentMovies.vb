Namespace Classes.PlexApiHandler

    ''' <summary>
    ''' Provides services for retrieving and formatting the most recently added movies from a Tautulli server.
    ''' </summary>
    Friend Class PlexMostRecentMovies

        ''' <summary>
        ''' The base URL of the Tautulli server used for API requests.
        ''' </summary>
        Private ReadOnly _tautulliBaseUrl As String

        ''' <summary>
        ''' The API key used for authenticating with the Tautulli server.
        ''' </summary>
        Private ReadOnly _tautulliApiKey As String

        ''' <summary>
        ''' Initializes a new instance of the <see cref="PlexMostRecentMovies"/> class.
        ''' </summary>
        ''' <param name="tautulliBaseUrl">The base URL of the Tautulli server.</param>
        ''' <param name="tautulliApiKey">The API key for authenticating with Tautulli.</param>
        Friend Sub New(tautulliBaseUrl As String, tautulliApiKey As String)
            _tautulliBaseUrl = tautulliBaseUrl
            _tautulliApiKey = tautulliApiKey
        End Sub

        ''' <summary>
        ''' Fetches recently added movie data from the Tautulli API.
        ''' </summary>
        ''' <returns>
        ''' A <see cref="JObject"/> containing the raw API response with recently added movie data.
        ''' </returns>
        Friend Async Function FetchRecentMoviesDataAsync() As Task(Of JObject)
            Return Await TautulliApiHelper.FetchDataAsync(_tautulliBaseUrl, _tautulliApiKey, "get_recently_added&count=10&media_type=movie")
        End Function

        ''' <summary>
        ''' Parses the recently added movie data from the API response.
        ''' </summary>
        ''' <param name="data">The raw <see cref="JObject"/> API response containing recently added movie data.</param>
        ''' <returns>
        ''' A <see cref="JArray"/> containing the parsed list of recently added movies.
        ''' </returns>
        Friend Shared Function ParseRecentMoviesData(data As JObject) As JArray
            Return TautulliApiHelper.ReadRows(data, Nothing)
        End Function

        ''' <summary>
        ''' Builds a single Discord embed containing a list of recently added movies.
        ''' </summary>
        ''' <param name="rows">A <see cref="JArray"/> containing the recently added movie data.</param>
        ''' <param name="commandContext">The <see cref="CommandContext"/> used to provide context for the embed, such as user and command details.</param>
        ''' <returns>
        ''' A <see cref="DiscordEmbed"/> representing the list of recently added movies, or a message indicating no movies were found.
        ''' </returns>
        Friend Shared Function BuildSingleListEmbed(rows As JArray, commandContext As CommandContext) As DiscordEmbed
            If rows Is Nothing Then Return Nothing
            Dim eb = DiscordEmbedHelper.BuildEmbed(
                    title:="🆕 Recently Added Movies",
                    footerText:="Globular Plex Stats",
                    color:=GetDefaultDiscordColor(), 
                    thumbnailUrl:=GetPlexLogoUrl,
                    commandContext:=commandContext
                )

            If rows IsNot Nothing AndAlso rows.HasValues Then
                For i = 0 To rows.Count - 1
                    Dim title = rows(i)("title").ToString()
                    Dim section = If(rows(i)("library_name")?.ToString(), "Unknown")
                    
                    DiscordEmbedHelper.AddFieldToEmbed(eb, $"{i + 1}. {title}", $"Library: {section}")
                Next
            Else
                eb.WithDescription("No recently added movies found.")
            End If

            Return eb.Build()
        End Function
    End Class
End Namespace

Namespace Classes.PlexApiHandler

    ''' <summary>
    ''' Provides services for retrieving and formatting the top-watched TV shows from a Tautulli server.
    ''' </summary>
    Friend Class PlexTopTvShowsService

        ''' <summary>
        ''' The base URL of the Tautulli server used for API requests.
        ''' </summary>
        Private ReadOnly _tautulliBaseUrl As String

        ''' <summary>
        ''' The API key used for authenticating with the Tautulli server.
        ''' </summary>
        Private ReadOnly _tautulliApiKey As String

        ''' <summary>
        ''' Initializes a new instance of the <see cref="PlexTopTvShowsService"/> class.
        ''' </summary>
        ''' <param name="tautulliBaseUrl">The base URL of the Tautulli server.</param>
        ''' <param name="tautulliApiKey">The API key for authenticating with Tautulli.</param>
        Friend Sub New(tautulliBaseUrl As String, tautulliApiKey As String)
            _tautulliBaseUrl = tautulliBaseUrl
            _tautulliApiKey = tautulliApiKey
        End Sub

        ''' <summary>
        ''' Fetches the top 10 TV shows and converts them into a single Discord Embed list.
        ''' </summary>
        Friend Async Function GetTopTvEmbedAsync(commandContext As CommandContext) As Task(Of DiscordEmbed)
            Dim data = Await FetchTopTvDataAsync()
            Dim rows = ParseTopTvData(data)
            Return BuildTopTenEmbed(rows, commandContext)
        End Function

        ''' <summary>
        ''' Fetches top TV shows data from the Tautulli API.
        ''' </summary>
        Private Async Function FetchTopTvDataAsync() As Task(Of JObject)
            Return Await TautulliApiHelper.FetchDataAsync(_tautulliBaseUrl, _tautulliApiKey, "get_home_stats&stat_id=top_tv")
        End Function

        ''' <summary>
        ''' Parses the top TV shows data from the API response.
        ''' </summary>
        Private Shared Function ParseTopTvData(data As JObject) As JArray
            Return TautulliApiHelper.ReadRows(data, "top_tv")
        End Function

        ''' <summary>
        ''' Builds a single "Top 10" Discord embed containing a list of the most popular TV shows.
        ''' </summary>
        ''' <param name="rows">A <see cref="JArray"/> containing the parsed data for the top TV shows.</param>
        ''' <param name="commandContext">The <see cref="CommandContext"/> used to provide context for the embed, such as user and command details.</param>
        ''' <returns>
        ''' A <see cref="DiscordEmbed"/> representing the "Top 10" list of popular TV shows, or a message indicating no data was found.
        ''' </returns>
        Private Shared Function BuildTopTenEmbed(rows As JArray, commandContext As CommandContext) As DiscordEmbed
            If rows Is Nothing Then Return Nothing
            Dim eb = DiscordEmbedHelper.BuildEmbed(
                    title:="📺 Top 10 Popular TV Shows",
                    footerText:="Globular Plex Stats",
                    color:=GetDefaultDiscordColor,
                    thumbnailUrl:=GetPlexLogoUrl,
                    commandContext:=commandContext
                )

            If rows IsNot Nothing AndAlso rows.HasValues Then
                Dim count = Math.Min(rows.Count, 10)

                For i = 0 To count - 1
                    Dim showName = rows(i)("title").ToString()
                    Dim plays = rows(i)("total_plays").ToString()

                    DiscordEmbedHelper.AddFieldToEmbed(eb, $"{i + 1}. {showName}", $"Plays: {plays}")
                Next
            Else
                eb.WithDescription("No trending TV show data found.")
            End If

            Return eb.Build()
        End Function
    End Class
End Namespace

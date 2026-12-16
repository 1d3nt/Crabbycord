Imports Crabbycord.Classes.MovieInformation.Classes

Namespace Classes.MovieInformation

    ''' <summary>
    ''' Handles interactions with the OMDB API to retrieve movie data.
    ''' </summary>
    Friend Class OmdbApiHandler

#Region " Constants "

        ''' <summary>
        ''' Represents the maximum number of characters allowed in the plot section of a Discord embed.
        ''' </summary>
        ''' <remarks>
        ''' Discord limits the number of characters that can be displayed in each field of an embed. 
        ''' This constant defines the maximum number of characters allowed for the plot field.
        ''' </remarks>
        Private Const MaxPlotCharacters As Integer = 1024

        ''' <summary>
        ''' The base URL for accessing the OMDB API.
        ''' </summary>
        Private Const OmdbApiBaseUrl As String = "http://www.omdbapi.com/?apikey="

        ''' <summary>
        ''' The API key used for accessing the OMDB API.
        ''' </summary>
        ''' <remarks>
        ''' Ensure to replace the placeholder value with your actual OMDB API key.
        ''' </remarks>
        Private ReadOnly _apiKey As String

        ''' <summary>
        ''' The keyword search used to query movie information.
        ''' </summary>
        ''' <remarks>
        ''' This field stores the keyword or title used to search for movie information through the OMDB API.
        ''' </remarks>
        Private ReadOnly _keywordSearch As String

        ''' <summary>
        ''' The Plex API key used for accessing the Plex API.
        ''' </summary>
        Private ReadOnly _plexApiKey As String

        ''' <summary>
        ''' The server URL used to connect to the Plex server.
        ''' </summary>
        Private ReadOnly _serverUrl As String

        ''' <summary>
        ''' Regular expression pattern for parsing movie title, optional year, and additional flags from the search query.
        ''' </summary>
        Private Const MoviePattern As String = "(?:-([ya]{1,2})\s*(\d{4})?)?\s*(.+)"
#End Region ' Constants

        ''' <summary>
        ''' Initializes a new instance of the PlexService class.
        ''' </summary>
        ''' <param name="apiKey">The API key used for accessing the OMDB API.</param>
        ''' <param name="keywordSearch">The keyword search used to query movie information.</param>
        ''' <param name="plexApiKey">The Plex API key used for accessing the Plex API.</param>
        ''' <param name="serverUrl">The server URL used to connect to the Plex server.</param>
        Friend Sub New(apiKey As String, keywordSearch As String, plexApiKey As String, serverUrl As String)
            _apiKey = apiKey
            _keywordSearch = keywordSearch
            _plexApiKey = plexApiKey
            _serverUrl = serverUrl
        End Sub

        ''' <summary>
        ''' Asynchronously requests and retrieves movie data from the Open Movie Database (OMDB) API.
        ''' </summary>
        ''' <returns>
        ''' A <see cref="Task(Of DiscordEmbedBuilder)"/> representing the asynchronous operation.
        ''' The task result contains a <see cref="DiscordEmbedBuilder"/> object representing movie information.
        ''' If the OMDB API request fails or no data is returned, an error embed is returned instead.
        ''' </returns>
        ''' <remarks>
        ''' This method constructs the API request URL and sends an HTTP GET request using the <see cref="BotHttpClient"/> singleton instance.
        ''' Errors are handled by creating error embeds using the <see cref="CreateErrorEmbed"/> method.
        ''' </remarks>
        Friend Async Function RetrieveMovieDataFromApi() As Task(Of DiscordEmbedBuilder)
            Dim omdbApiUrl = BuildOmdbApiUrl()
            If String.IsNullOrEmpty(omdbApiUrl) Then
                Return CreateErrorEmbed("OMDB API URL is null or empty.")
            End If

            Dim searchData As String

            Try
                Using response = Await BotHttpClient.Instance.GetAsync(omdbApiUrl).ConfigureAwait(False)
                    If Not response.IsSuccessStatusCode Then
                        Return CreateErrorEmbed($"OMDB API request failed with status code: {response.StatusCode}")
                    End If

                    searchData = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)
                End Using
            Catch ex As Exception
                Return CreateErrorEmbed($"OMDB API communication error: {ex.Message}")
            End Try
            
            If String.IsNullOrEmpty(searchData) Then
                Return CreateErrorEmbed("No data returned from OMDB API.")
            End If

            If IsMovieNotFound(searchData) Then
                Return Nothing
            End If

            Dim parsedMovieData = JsonConvert.DeserializeObject(Of MovieData)(searchData)
            Dim includeAllDetails = Instance.GetRegex(MoviePattern, RegexOptions.None).Match(_keywordSearch).Groups(1).Value.Contains("a"c)
            Return Await BuildDiscordEmbed(parsedMovieData, includeAllDetails).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Builds a Discord embed representation for displaying movie information.
        ''' </summary>
        ''' <param name="movieData">The movie data containing movie information.</param>
        ''' <param name="includeAllDetails">A flag indicating whether to include all available details in the embed.</param>
        ''' <returns>A Task(Of DiscordEmbedBuilder) object configured with movie details, or Nothing if movieData is Nothing or invalid.</returns>
        Private Async Function BuildDiscordEmbed(movieData As MovieData, includeAllDetails As Boolean) As Task(Of DiscordEmbedBuilder)
            If movieData Is Nothing Then Return Nothing
            Dim embedBuilder = Await DiscordEmbedBuilder(movieData).ConfigureAwait(False)
            AddBasicMovieDetailsToEmbed(embedBuilder, movieData)
            If includeAllDetails Then
                AddAdditionalMovieDetailsToEmbed(embedBuilder, movieData)
            End If
            Return embedBuilder
        End Function

        ''' <summary>
        ''' Adds basic movie details to the Discord embed.
        ''' </summary>
        ''' <param name="embedBuilder">The DiscordEmbedBuilder to add details to.</param>
        ''' <param name="movieData">The movie data containing movie information.</param>
        Private Shared Sub AddBasicMovieDetailsToEmbed(embedBuilder As DiscordEmbedBuilder, movieData As MovieData)
            Dim plot = If(movieData.Plot?.Length > MaxPlotCharacters, TruncatePlot(movieData.Plot), movieData.Plot)
            Dim basicDetails = New Dictionary(Of String, String) From {
                {"Genre:", movieData.Genre},
                {"Released:", movieData.Released},
                {"Rated:", movieData.Rated},
                {"Director:", movieData.Director},
                {"Country:", movieData.Country},
                {"IMDB Rating:", movieData.ImdbRating},
                {"PLOT:", plot}
            }
            For Each detail In basicDetails
                DiscordEmbedHelper.AddFieldToEmbed(embedBuilder, detail.Key, detail.Value)
            Next
        End Sub

        ''' <summary>
        ''' Adds additional movie details to the Discord embed.
        ''' </summary>
        ''' <param name="embedBuilder">The DiscordEmbedBuilder to add details to.</param>
        ''' <param name="movieData">The movie data containing movie information.</param>
        Private Shared Sub AddAdditionalMovieDetailsToEmbed(embedBuilder As DiscordEmbedBuilder, movieData As MovieData)
            Dim additionalDetails = New Dictionary(Of String, String) From {
                {"Runtime:", movieData.Runtime},
                {"Writer:", movieData.Writer},
                {"Actors:", movieData.Actors},
                {"Language:", movieData.Language},
                {"Awards:", movieData.Awards},
                {"MetaScore:", movieData.MetaScore},
                {"IMDB Votes:", movieData.ImdbVotes},
                {"IMDB ID:", movieData.ImdbId},
                {"Type:", movieData.Type},
                {"DVD Release:", movieData.Dvd},
                {"Box Office:", movieData.BoxOffice},
                {"Production:", movieData.Production},
                {"Website:", movieData.Website},
                {"Response:", movieData.Response}
            }
            If movieData.Ratings IsNot Nothing AndAlso movieData.Ratings.Count > 0 Then
                Dim ratingsString = String.Join(vbCrLf, movieData.Ratings.Select(Function(r) $"{r.Source}: {r.Value}"))
                additionalDetails.Add("Ratings:", ratingsString)
            End If
            For Each detail In additionalDetails
                DiscordEmbedHelper.AddFieldToEmbed(embedBuilder, detail.Key, detail.Value)
            Next
        End Sub

        ''' <summary>
        ''' Truncates the plot description if it exceeds the maximum allowed characters.
        ''' Safely truncates descriptions without math boundary overflows using char arrays.
        ''' </summary>
        ''' <param name="plot">The plot description.</param>
        ''' <returns>
        ''' A truncated plot description if the original plot exceeds the maximum allowed characters; 
        ''' otherwise, returns the original plot.
        ''' </returns>
        Private Shared Function TruncatePlot(plot As String) As String
            If String.IsNullOrEmpty(plot) Then
                Return String.Empty
            End If

            If plot.Length <= MaxPlotCharacters Then
                Return plot
            End If

            Dim buffer(MaxPlotCharacters - 4) As Char
            plot.CopyTo(0, buffer, 0, MaxPlotCharacters - 3)

            Return New String(buffer) & "..."
        End Function


        ''' <summary>
        ''' Builds the OMDB API URL based on the keyword search, including the year if specified.
        ''' </summary>
        ''' <returns>A string representing the constructed OMDB API URL.</returns>
        ''' <remarks>
        ''' This method constructs the OMDB API URL using the provided keyword search. If a year is specified in the keyword search,
        ''' it includes the year in the URL; otherwise, it constructs the URL without the year.
        ''' </remarks>
        Private Function BuildOmdbApiUrl() As String
            Dim url As String = Nothing
            Dim match = Instance.GetRegex(MoviePattern, RegexOptions.None).Match(_keywordSearch)

            If match.Success Then
                Dim year = match.Groups(2).Value
                Dim movie = match.Groups(3).Value
                Dim urlBuilder As New StringBuilder($"{OmdbApiBaseUrl}{_apiKey}&t={HttpUtility.UrlEncode(movie)}&plot=full")

                If Not String.IsNullOrWhiteSpace(year) Then
                    urlBuilder.Append($"&y={year}")
                End If

                url = urlBuilder.ToString()
            End If

            Return url
        End Function

        ''' <summary>
        ''' Builds a Discord embed representation for displaying movie information.
        ''' </summary>
        ''' <param name="movieData">The movie data containing movie information.</param>
        ''' <returns>
        ''' A <see cref="DiscordEmbedBuilder"/> object configured with movie details,
        ''' or <c>Nothing</c> if <paramref name="movieData"/> is <c>Nothing</c> or invalid.
        ''' </returns>
        Private Async Function DiscordEmbedBuilder(movieData As MovieData) As Task(Of DiscordEmbedBuilder)
            If movieData Is Nothing Then
                Return Nothing
            End If
            Dim poster As String = If(movieData.Poster = "N/A", Nothing, movieData.Poster)
            Dim isOnPlex As Boolean = Await CheckIfMovieIsOnPlex(movieData.Title).ConfigureAwait(False)
            Dim embed As New DiscordEmbedBuilder() With {
                    .Color = GetDefaultDiscordColor(),
                    .Title = If(String.IsNullOrEmpty(movieData.Title), "Unknown Title", $"{movieData.Title} ({movieData.Year})"),
                        .Description = If(isOnPlex, "**It's on Plex!**", String.Empty)
                    }
            If Not String.IsNullOrWhiteSpace(poster) Then
                embed.WithThumbnail(poster)
            End If
            Return embed
        End Function

        ''' <summary>
        ''' Checks if the specified movie exists on the Plex server asynchronously.
        ''' </summary>
        ''' <param name="movieTitle">The title of the movie to check.</param>
        ''' <returns>A task representing the asynchronous operation. The task result is True if the movie exists on Plex; otherwise, False.</returns>
        Private Async Function CheckIfMovieIsOnPlex(movieTitle As String) As Task(Of Boolean)
            Return Await FilmExistsAsync(_serverUrl, _plexApiKey, movieTitle).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Searches the Plex server for a film or TV show by title.
        ''' </summary>
        ''' <param name="baseUrl">The base URL of the Plex server.</param>
        ''' <param name="token">The Plex authentication token.</param>
        ''' <param name="filmTitle">The title of the film or show to search for.</param>
        ''' <returns>Returns True if the film or show is found in the Plex library; otherwise, False.</returns>
        Private Shared Async Function FilmExistsAsync(baseUrl As String, token As String, filmTitle As String) As Task(Of Boolean)
            Dim responseContent As String = Await SendPlexSearchRequest(baseUrl, token, filmTitle).ConfigureAwait(False)
            If String.IsNullOrEmpty(responseContent) Then
                Return False
            End If
            Dim doc As XDocument = XDocument.Parse(responseContent)
            If MovieExistsInPlex(doc, filmTitle) OrElse ShowExistsInPlex(doc, filmTitle) Then
                Return True
            End If
            Return False
        End Function

        ''' <summary>
        ''' Sends a search request to the Plex server and retrieves the response content.
        ''' </summary>
        ''' <param name="baseUrl">The base URL of the Plex server.</param>
        ''' <param name="token">The Plex authentication token.</param>
        ''' <param name="filmTitle">The title of the film or show to search for.</param>
        ''' <returns>The response content as a string, or Nothing if the request fails.</returns>
        Private Shared Async Function SendPlexSearchRequest(baseUrl As String, token As String, filmTitle As String) As Task(Of String)
            Dim requestUrl As String = $"{baseUrl.TrimEnd("/"c)}/search?query={Uri.EscapeDataString(filmTitle)}&X-Plex-Token={token}"

            Try
                Dim response As HttpResponseMessage = Await BotHttpClient.Instance.GetAsync(requestUrl).ConfigureAwait(False)

                If Not response.IsSuccessStatusCode Then
                    Return Nothing
                End If

                Return Await response.Content.ReadAsStringAsync().ConfigureAwait(False)
            Catch ex As Exception
                Return Nothing
            End Try
        End Function

        ''' <summary>
        ''' Checks if a movie exists in the Plex library.
        ''' </summary>
        ''' <param name="doc">The XML document returned by the Plex API.</param>
        ''' <param name="filmTitle">The title of the movie to search for.</param>
        ''' <returns>True if the movie exists; otherwise, False.</returns>
        Private Shared Function MovieExistsInPlex(doc As XDocument, filmTitle As String) As Boolean
            Dim videoElements = doc.Descendants("Video")
            Return (From video In videoElements Select video.Attribute("title")).Any(Function(titleAttribute) titleAttribute IsNot Nothing AndAlso String.Equals(titleAttribute.Value, filmTitle, StringComparison.OrdinalIgnoreCase))
        End Function

        ''' <summary>
        ''' Checks if a TV show exists in the Plex library.
        ''' </summary>
        ''' <param name="doc">The XML document returned by the Plex API.</param>
        ''' <param name="filmTitle">The title of the TV show to search for.</param>
        ''' <returns>True if the TV show exists; otherwise, False.</returns>
        Private Shared Function ShowExistsInPlex(doc As XDocument, filmTitle As String) As Boolean
            Dim directoryElements = doc.Descendants("Directory").Where(Function(d) d.Attribute("type")?.Value = "show")
            Return (From directoryElement In directoryElements Select directoryElement.Attribute("title")).Any(Function(titleAttribute) titleAttribute IsNot Nothing AndAlso String.Equals(titleAttribute.Value, filmTitle, StringComparison.OrdinalIgnoreCase))
        End Function

        ''' <summary>
        ''' Creates a DiscordEmbedBuilder with an error title, a provided description, and the default color.
        ''' </summary>
        ''' <param name="errorMessage">The description of the error.</param>
        ''' <returns>A DiscordEmbedBuilder with an error title, the provided description, and the default color.</returns>
        Private Shared Function CreateErrorEmbed(errorMessage As String) As DiscordEmbedBuilder
            Return New DiscordEmbedBuilder().WithTitle("Error").WithDescription(errorMessage).WithColor(GetDefaultDiscordColor)
        End Function

        ''' <summary>
        ''' Checks if the response from the Open Movie Database (OMDB) API indicates that a movie was not found.
        ''' </summary>
        ''' <param name="response">The response string from the OMDB API.</param>
        ''' <returns>True if the response contains "Movie not found!", indicating that the movie was not found; otherwise, false.</returns>
        Private Shared Function IsMovieNotFound(response As String) As Boolean
            Return response.Contains("Movie not found!")
        End Function
    End Class
End Namespace

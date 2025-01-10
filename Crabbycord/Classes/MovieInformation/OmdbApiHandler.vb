Imports Crabbycord.Classes.MovieInformation.Classes

Namespace Classes.MovieInformation

    ''' <summary>
    ''' Handles interactions with the OMDB API to retrieve movie data.
    ''' </summary>
    Friend Class OmdbApiHandler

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
        ''' Regular expression pattern for parsing movie title, optional year, and additional flags from the search query.
        ''' </summary>
        Private Const MoviePattern As String = "(?:-([ya]{1,2})\s*(\d{4})?)?\s*(.+)"

        ''' <summary>
        ''' Regular expression object for matching and extracting movie title and optional year.
        ''' </summary>
        Private Shared ReadOnly MovieMatch As New Regex(MoviePattern)

        ''' <summary>
        ''' Initializes a new instance of the OmdbApiHandler class with the specified API key and keyword search.
        ''' </summary>
        ''' <param name="apiKey">The API key used for accessing the OMDB API.</param>
        ''' <param name="keywordSearch">The keyword search used to query movie information.</param>
        Friend Sub New(apiKey As String, keywordSearch As String)
            _apiKey = apiKey
            _keywordSearch = keywordSearch
        End Sub

        ''' <summary>
        ''' Asynchronously requests and retrieves movie data from the Open Movie Database (OMDB) API.
        ''' </summary>
        ''' <returns>A task that represents the asynchronous operation. The task result contains a DiscordEmbedBuilder object representing movie information.</returns>
        Friend Async Function RetrieveMovieDataFromApi() As Task(Of DiscordEmbedBuilder)
            Dim omdbApiUrl = BuildOmdbApiUrl()
            If String.IsNullOrEmpty(omdbApiUrl) Then
                Return CreateErrorEmbed("OMDB API URL is null or empty.")
            End If

            Dim omdbDataManager = New HttpClientManager(omdbApiUrl)
            Dim searchData As String = Await omdbDataManager.GetAsync()
            If String.IsNullOrEmpty(searchData) Then
                Return CreateErrorEmbed("No data returned from OMDB API.")
            End If

            If IsMovieNotFound(searchData) Then
                Return Nothing
            End If

            Dim parsedMovieData = JsonConvert.DeserializeObject(Of MovieData)(searchData)
            Dim includeAllDetails = MovieMatch.Match(_keywordSearch).Groups(1).Value.Contains("a"c)

            Return BuildDiscordEmbed(parsedMovieData, includeAllDetails)
        End Function

        ''' <summary>
        ''' Builds a Discord embed representation for displaying movie information.
        ''' </summary>
        ''' <param name="movieData">The movie data containing movie information.</param>
        ''' <param name="includeAllDetails">A flag indicating whether to include all available details in the embed.</param>
        ''' <returns>A DiscordEmbedBuilder object configured with movie details, or null if movieData is null or invalid.</returns>
        Private Shared Function BuildDiscordEmbed(movieData As MovieData, includeAllDetails As Boolean) As DiscordEmbedBuilder
            If movieData Is Nothing Then Return Nothing
            Dim embedBuilder = DiscordEmbedBuilder(movieData)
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
        ''' </summary>
        ''' <param name="plot">The plot description.</param>
        ''' <returns>A truncated plot description if the original plot exceeds the maximum allowed characters, otherwise returns the original plot.</returns>
        Private Shared Function TruncatePlot(plot As String) As String
            Dim subtract = plot.Length - MaxPlotCharacters
            Return plot.Substring(0, plot.Length - subtract - 1)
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
            Dim match = MovieMatch.Match(_keywordSearch)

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
        ''' <returns>A DiscordEmbedBuilder object configured with movie details, or null if movieData is null or invalid.</returns>
        Private Shared Function DiscordEmbedBuilder(movieData As MovieData) As DiscordEmbedBuilder
            If movieData Is Nothing Then
                Return Nothing
            End If

            Dim poster = If(movieData.Poster = "N/A", Nothing, movieData.Poster)
            Return New DiscordEmbedBuilder With
                {
                    .Color = GetDefaultDiscordColor,
                    .Title = If(String.IsNullOrEmpty(movieData.Title), "Unknown Title", $"{movieData.Title} ({movieData.Year})"),
                    .Thumbnail = New DiscordEmbedBuilder.EmbedThumbnail() With {.Url = poster},
                    .Footer = New DiscordEmbedBuilder.EmbedFooter() With {.Text = String.Empty}
                }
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

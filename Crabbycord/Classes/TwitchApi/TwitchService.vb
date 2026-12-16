Imports Crabbycord.Classes.TwitchApi.Classes
Imports System.Net.Http.Headers

Namespace Classes.TwitchApi

    ''' <summary>
    ''' Represents a service for interacting with the Twitch API.
    ''' </summary>
    Friend Class TwitchService

        ''' <summary>
        ''' The client ID for the Twitch application.
        ''' </summary>
        Private ReadOnly _clientId As String

        ''' <summary>
        ''' The client secret for the Twitch application.
        ''' </summary>
        Private ReadOnly _clientSecret As String

        ''' <summary>
        ''' The URI for the Twitch API game details endpoint.
        ''' </summary>
        Private Const RequestUri As String = "https://api.igdb.com/v4/games"

        ''' <summary>
        ''' The request body template for fetching game details.
        ''' </summary>
        Private Const RequestBodyTemplate As String = "fields name, summary, rating, genres.name, genres.slug, platforms.name, platforms.slug, first_release_date, cover.url, storyline, total_rating_count, websites.url, screenshots.url, involved_companies.company.name, age_ratings.rating, multiplayer_modes.*, game_modes.*, themes.*; where name ~ ""{0}""; limit 1;"

        ''' <summary>
        ''' Initializes a new instance of the <see cref="TwitchService"/> class.
        ''' </summary>
        ''' <param name="clientId">The client ID for the Twitch application.</param>
        ''' <param name="clientSecret">The client secret for the Twitch application.</param>
        Friend Sub New(clientId As String, clientSecret As String)
            _clientId = clientId
            _clientSecret = clientSecret
        End Sub

        ''' <summary>
        ''' Starts the process of obtaining an OAuth token and fetching game details.
        ''' </summary>
        ''' <param name="gameName">The name of the game to search for.</param>
        ''' <returns>A task that represents the asynchronous operation. The task result contains a DiscordEmbedBuilder object configured with game details.</returns>
        Friend Async Function StartAsync(gameName As String) As Task(Of DiscordEmbedBuilder)
            Try
                Dim oAuthClient As New OAuthClient(_clientId, _clientSecret)
                Dim token As String = Await oAuthClient.GetTokenAsync()
                Dim gameDetails As List(Of Game) = Await GetGameDetailsAsync(gameName, token)

                If gameDetails IsNot Nothing AndAlso gameDetails.Count > 0 Then
                    Dim game As Game = gameDetails(0)
                    Return BuildGameEmbed(game)
                End If
            Catch ex As Exception
                Return CreateErrorEmbed("An error occurred: " & ex.Message)
            End Try
            Return Nothing
        End Function

        ''' <summary>
        ''' Builds a Discord embed representation for displaying game information.
        ''' </summary>
        ''' <param name="game">The game object containing details to display in the embed.</param>
        ''' <returns>A DiscordEmbedBuilder object configured with game details, or null if game is null.</returns>
        Private Shared Function BuildGameEmbed(game As Game) As DiscordEmbedBuilder
            If game Is Nothing Then
                Return Nothing
            End If

            Dim coverUrl = If(game.Cover?.Url IsNot Nothing, 
                              "https:" & game.Cover.Url, 
                              String.Empty)

            Dim embedBuilder = New DiscordEmbedBuilder With {
                            .Color = GetDefaultDiscordColor(),
                            .Title = If(String.IsNullOrEmpty(game.Name), "Unknown Title", game.Name),
                            .Thumbnail = New DiscordEmbedBuilder.EmbedThumbnail() With {.Url = coverUrl},
                            .Footer = New DiscordEmbedBuilder.EmbedFooter() With {
                            .Text = $"Rating: {game.Rating} | Game ID: {game.Id}"
                        }
                    }

            AddGameDetailsToEmbed(embedBuilder, game)
            Return embedBuilder
        End Function

        ''' <summary>
        ''' Adds additional game details to the Discord embed.
        ''' </summary>
        ''' <param name="embedBuilder">The DiscordEmbedBuilder to add details to.</param>
        ''' <param name="game">The game object containing details.</param>
        Private Shared Sub AddGameDetailsToEmbed(embedBuilder As DiscordEmbedBuilder, game As Game)
            If game.Genres IsNot Nothing AndAlso game.Genres.Count > 0 Then
                Dim genres = String.Join(Environment.NewLine, game.Genres.Select(Function(g) g.Name))
                DiscordEmbedHelper.AddFieldToEmbed(embedBuilder, "Genres:", genres)
            End If

            If game.Platforms IsNot Nothing AndAlso game.Platforms.Count > 0 Then
                Dim platforms = String.Join(Environment.NewLine, game.Platforms.Select(Function(p) p.Name))
                DiscordEmbedHelper.AddFieldToEmbed(embedBuilder, "Platforms:", platforms)
            End If

            If Not String.IsNullOrEmpty(game.Storyline) Then
                DiscordEmbedHelper.AddFieldToEmbed(embedBuilder, "Storyline:", game.Storyline)
            End If

            If game.Websites IsNot Nothing AndAlso game.Websites.Count > 0 Then
                Dim websiteUrl = game.Websites(0).Url ' Get only the first website
                DiscordEmbedHelper.AddFieldToEmbed(embedBuilder, "Website:", websiteUrl)
            End If
        End Sub

        ''' <summary>
        ''' Retrieves game details from the Twitch API.
        ''' </summary>
        ''' <param name="gameName">The name of the game to search for.</param>
        ''' <param name="apiKey">The OAuth token for authentication.</param>
        ''' <returns>A task that represents the asynchronous operation. The task result contains a list of <see cref="Game"/> objects.</returns>
        Private Async Function GetGameDetailsAsync(gameName As String, apiKey As String) As Task(Of List(Of Game))
            Dim requestBody As String = String.Format(RequestBodyTemplate, gameName)
            
            Using requestMessage = New HttpRequestMessage(HttpMethod.Post, RequestUri)
                requestMessage.Headers.Add("Client-ID", _clientId)
                requestMessage.Headers.Authorization = New AuthenticationHeaderValue("Bearer", apiKey)
                requestMessage.Content = New StringContent(requestBody)
                requestMessage.Content.Headers.ContentType = New MediaTypeHeaderValue("application/json")
                
                Using response = Await BotHttpClient.Instance.SendAsync(requestMessage).ConfigureAwait(False)
                    response.EnsureSuccessStatusCode()
                    Dim responseBody = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)
                    Dim gameData = JsonConvert.DeserializeObject(Of List(Of Game))(responseBody)
                    Return gameData
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Creates a DiscordEmbedBuilder with an error title, a provided description, and the default color.
        ''' </summary>
        ''' <param name="errorMessage">The description of the error.</param>
        ''' <returns>A DiscordEmbedBuilder with an error title, the provided description, and the default color.</returns>
        Private Shared Function CreateErrorEmbed(errorMessage As String) As DiscordEmbedBuilder
            Return New DiscordEmbedBuilder().WithTitle("Error").WithDescription(errorMessage).WithColor(GetDefaultDiscordColor)
        End Function
    End Class
End Namespace
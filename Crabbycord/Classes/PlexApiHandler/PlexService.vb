Imports System.Net.Http
Imports System.Threading.Tasks
Imports System.Xml.Linq
Imports DSharpPlus.Entities
Imports System.Linq

Namespace Classes.PlexApiHandler

    ''' <summary>
    ''' Handles interactions with the Plex API to retrieve and manage media data.
    ''' </summary>
    Friend Class PlexService

        ''' <summary>
        ''' The API key used for accessing the Plex API.
        ''' </summary>
        Private ReadOnly _apiKey As String

        ''' <summary>
        ''' The server URL used to connect to the Plex server.
        ''' </summary>
        Private ReadOnly _serverUrl As String

        ''' <summary>
        ''' The keyword search used to query movie information.
        ''' </summary>
        Private ReadOnly _keywordSearch As String

        ''' <summary>
        ''' Initializes a new instance of the PlexService class with the specified API key, server URL, and keyword search.
        ''' </summary>
        ''' <param name="apiKey">The API key used for accessing the Plex API.</param>
        ''' <param name="serverUrl">The server URL used to connect to the Plex server.</param>
        ''' <param name="keywordSearch">The keyword search used to query media information.</param>
        Friend Sub New(apiKey As String, serverUrl As String, keywordSearch As String)
            _apiKey = apiKey
            _serverUrl = serverUrl
            _keywordSearch = keywordSearch
        End Sub

        ''' <summary>
        ''' Asynchronously retrieves a Discord embed with Plex metadata for the specified film or show.
        ''' </summary>
        ''' <returns>A task that represents the asynchronous operation. The task result contains a DiscordEmbedBuilder if found; otherwise, Nothing.</returns>
        Friend Async Function RetrieveMovieDataFromApi() As Task(Of DiscordEmbedBuilder)
            Dim mediaElement = Await GetMediaElementFromPlex()
            If mediaElement Is Nothing Then Return Nothing
            Return BuildDiscordEmbedFromPlexXml(mediaElement)
        End Function

        ''' <summary>
        ''' Sends a request to the Plex API and retrieves the matching media element.
        ''' </summary>
        ''' <returns>A task that represents the asynchronous operation. The task result contains an XElement if found; otherwise, Nothing.</returns>
        Private Async Function GetMediaElementFromPlex() As Task(Of XElement)
            Dim requestUrl = BuildPlexApiUrl()
            Dim response = Await SendHttpRequest(requestUrl)
            If response Is Nothing Then Return Nothing
            Return FindMatchingMediaElement(response)
        End Function

        ''' <summary>
        ''' Constructs the Plex API URL based on the server URL, keyword search, and API key.
        ''' </summary>
        ''' <returns>The constructed Plex API URL.</returns>
        Private Function BuildPlexApiUrl() As String
            Return $"{_serverUrl.TrimEnd("/"c)}/search?query={Uri.EscapeDataString(_keywordSearch)}&X-Plex-Token={_apiKey}"
        End Function

        ''' <summary>
        ''' Sends an HTTP GET request to the specified URL and retrieves the response content.
        ''' </summary>
        ''' <param name="url">The URL to send the request to.</param>
        ''' <returns>A task that represents the asynchronous operation. The task result contains the response content as an XDocument, or Nothing if the request fails.</returns>
        Private Shared Async Function SendHttpRequest(url As String) As Task(Of XDocument)
            Using client As New HttpClient()
                Dim response = Await client.GetAsync(url)
                If Not response.IsSuccessStatusCode Then Return Nothing
                Dim content = Await response.Content.ReadAsStringAsync()
                Return XDocument.Parse(content)
            End Using
        End Function

        ''' <summary>
        ''' Searches the XML document for a matching media element.
        ''' </summary>
        ''' <param name="doc">The XML document returned by the Plex API.</param>
        ''' <returns>An XElement representing the matching media element, or Nothing if no match is found.</returns>
        Private Function FindMatchingMediaElement(doc As XDocument) As XElement
            Dim videoElements = doc.Descendants("Video").Where(Function(x) String.Equals(x.Attribute("title")?.Value, _keywordSearch, StringComparison.OrdinalIgnoreCase))
            Dim directoryElements = doc.Descendants("Directory").Where(Function(x) x.Attribute("type")?.Value = "show" AndAlso String.Equals(x.Attribute("title")?.Value, _keywordSearch, StringComparison.OrdinalIgnoreCase))
            Dim allMatches = videoElements.Concat(directoryElements).ToList()
            Return If(allMatches.Count > 0, allMatches.First(), Nothing)
        End Function

        ''' <summary>
        ''' Builds a Discord embed with metadata extracted from a Plex XML media element.
        ''' </summary>
        ''' <param name="mediaElement">The Plex XML element representing a movie or show.</param>
        ''' <returns>A DiscordEmbedBuilder populated with metadata from the Plex media element.</returns>
        Private Function BuildDiscordEmbedFromPlexXml(mediaElement As XElement) As DiscordEmbedBuilder
            Dim embed = New DiscordEmbedBuilder()
            Dim title = mediaElement.Attribute("title")?.Value
            Dim year = mediaElement.Attribute("year")?.Value
            Dim summary = mediaElement.Attribute("summary")?.Value
            Dim rating = mediaElement.Attribute("rating")?.Value
            Dim contentRating = mediaElement.Attribute("contentRating")?.Value
            Dim thumb = mediaElement.Attribute("thumb")?.Value
            Dim art = mediaElement.Attribute("art")?.Value
            Dim durationMs = mediaElement.Attribute("duration")?.Value
            Dim durationMinutes As Integer = CalculateDurationInMinutes(durationMs)
            AddTitleAndThumbnail(embed, title, year, thumb, art)
            AddDescriptionAndColor(embed, summary)
            AddBasicFields(embed, contentRating, durationMinutes, rating)
            AddGenresAndCast(embed, mediaElement)
            Return embed
        End Function

        ''' <summary>
        ''' Calculates the duration in minutes from a duration in milliseconds.
        ''' </summary>
        ''' <param name="durationMs">The duration in milliseconds.</param>
        ''' <returns>The duration in minutes.</returns>
        Private Shared Function CalculateDurationInMinutes(durationMs As String) As Integer
            Dim durationMinutes As Integer = 0
            If Not String.IsNullOrWhiteSpace(durationMs) AndAlso Integer.TryParse(durationMs, durationMinutes) Then
                durationMinutes \= 60000
            End If
            Return durationMinutes
        End Function

        ''' <summary>
        ''' Adds the title and thumbnail or image to the embed.
        ''' </summary>
        ''' <param name="embed">The DiscordEmbedBuilder to modify.</param>
        ''' <param name="title">The title of the media.</param>
        ''' <param name="year">The year of the media.</param>
        ''' <param name="thumb">The thumbnail URL.</param>
        ''' <param name="art">The art URL.</param>
        Private Sub AddTitleAndThumbnail(embed As DiscordEmbedBuilder, title As String, year As String, thumb As String, art As String)
            embed.WithTitle(If(String.IsNullOrWhiteSpace(title), "Unknown Title", If(String.IsNullOrWhiteSpace(year), title, $"{title} ({year})")))
            If Not String.IsNullOrWhiteSpace(thumb) Then
                embed.WithThumbnail($"{_serverUrl.TrimEnd("/"c)}{thumb}?X-Plex-Token={_apiKey}")
            ElseIf Not String.IsNullOrWhiteSpace(art) Then
                embed.WithImageUrl($"{_serverUrl.TrimEnd("/"c)}{art}?X-Plex-Token={_apiKey}")
            End If
        End Sub

        ''' <summary>
        ''' Adds the description and default color to the embed.
        ''' </summary>
        ''' <param name="embed">The DiscordEmbedBuilder to modify.</param>
        ''' <param name="summary">The summary of the media.</param>
        Private Shared Sub AddDescriptionAndColor(embed As DiscordEmbedBuilder, summary As String)
            If Not String.IsNullOrWhiteSpace(summary) Then
                embed.WithDescription(summary)
            End If
            embed.WithColor(GetDefaultDiscordColor())
        End Sub

        ''' <summary>
        ''' Adds basic fields such as content rating, duration, and Plex rating to the embed.
        ''' </summary>
        ''' <param name="embed">The DiscordEmbedBuilder to modify.</param>
        ''' <param name="contentRating">The content rating of the media.</param>
        ''' <param name="durationMinutes">The duration of the media in minutes.</param>
        ''' <param name="rating">The Plex rating of the media.</param>
        Private Shared Sub AddBasicFields(embed As DiscordEmbedBuilder, contentRating As String, durationMinutes As Integer, rating As String)
            If Not String.IsNullOrWhiteSpace(contentRating) Then
                embed.AddField("Rating", contentRating, True)
            End If
            If durationMinutes > 0 Then
                embed.AddField("Duration", $"{durationMinutes} min", True)
            End If
            If Not String.IsNullOrWhiteSpace(rating) Then
                embed.AddField("Rating (Plex)", rating, True)
            End If
        End Sub

        ''' <summary>
        ''' Adds genres and cast information to the embed.
        ''' </summary>
        ''' <param name="embed">The DiscordEmbedBuilder to modify.</param>
        ''' <param name="mediaElement">The Plex XML element representing a movie or show.</param>
        Private Shared Sub AddGenresAndCast(embed As DiscordEmbedBuilder, mediaElement As XElement)
            Dim genreElements = mediaElement.Elements("Genre").Select(Function(g) g.Attribute("tag")?.Value).Where(Function(t) Not String.IsNullOrWhiteSpace(t)).ToList()
            If genreElements.Count > 0 Then
                embed.AddField("Genres", String.Join(", ", genreElements), False)
            End If
            Dim roleElements = mediaElement.Elements("Role").Select(Function(r) r.Attribute("tag")?.Value).Where(Function(t) Not String.IsNullOrWhiteSpace(t)).ToList()
            If roleElements.Count > 0 Then
                embed.AddField("Cast", String.Join(", ", roleElements), False)
            End If
        End Sub
    End Class
End Namespace

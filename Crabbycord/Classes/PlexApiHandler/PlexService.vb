Imports System.Threading.Tasks
Imports System.Linq
Imports System.Xml.Linq
Imports DSharpPlus.Entities

Namespace Classes.PlexApiHandler

    ''' <summary>
    ''' Handles interactions with the Plex API to retrieve and manage media data.
    ''' </summary>
    Friend Class PlexService

        ''' <summary>
        ''' The server URL used to connect to the Plex server.
        ''' </summary>
        Private ReadOnly _serverUrl As String

        ''' <summary>
        ''' The API key used for accessing the Plex API.
        ''' </summary>
        Private ReadOnly _apiKey As String

        ''' <summary>
        ''' The keyword search used to query movie information.
        ''' </summary>
        Private ReadOnly _keywordSearch As String

        ''' <summary>
        ''' Initializes a new instance of the PlexService class with the specified server URL, API key, and keyword search.
        ''' </summary>
        ''' <param name="serverUrl">The server URL used to connect to the Plex server.</param>
        ''' <param name="apiKey">The API key used for accessing the Plex API.</param>
        ''' <param name="keywordSearch">The keyword search used to query media information.</param>
        Friend Sub New(serverUrl As String, apiKey As String, keywordSearch As String)
            _serverUrl = serverUrl
            _apiKey = apiKey
            _keywordSearch = If(keywordSearch, String.Empty).Trim()
        End Sub

        ''' <summary>
        ''' Asynchronously retrieves a Discord embed with Plex metadata for the specified film or show.
        ''' </summary>
        ''' <returns>A task that represents the asynchronous operation. The task result contains a DiscordEmbedBuilder if found; otherwise, Nothing.</returns>
        Friend Async Function RetrieveMovieDataFromApi() As Task(Of DiscordEmbedBuilder)
            Logger.WriteLogToConsole($"[PLEX-DEBUG] Starting search for: '{_keywordSearch}'")
            
            Dim mediaElement As XElement
            Try
                mediaElement = Await GetMediaElementFromPlex().ConfigureAwait(False)
            Catch ex As InvalidDataException
                Return New DiscordEmbedBuilder().WithTitle("Plex search unavailable").WithDescription("I couldn't check the library. Please try again later.")
            End Try
            
            If mediaElement Is Nothing Then 
                Logger.WriteLogToConsole("[PLEX-DEBUG] Final result: No media element found.")
                Return Nothing 
            End If
            
            Logger.WriteLogToConsole("[PLEX-DEBUG] Match found. Building Discord Embed...")
            Return BuildDiscordEmbedFromPlexXml(mediaElement)
        End Function

        ''' <summary>
        ''' Sends a request to the Plex API and retrieves the matching media element.
        ''' </summary>
        ''' <returns>A task that represents the asynchronous operation. The task result contains an XElement if found; otherwise, Nothing.</returns>
        ''' <exception cref="InvalidDataException">
        ''' Plex could not return a valid search response.
        ''' </exception>
        Friend Async Function GetMediaElementFromPlex() As Task(Of XElement)
            Dim document As XDocument
            Try
                Dim url = $"{_serverUrl.TrimEnd("/"c)}/search?query={Uri.EscapeDataString(_keywordSearch)}&X-Plex-Token={Uri.EscapeDataString(_apiKey)}"
                Using response = Await BotHttpClient.Instance.GetAsync(url).ConfigureAwait(False)
                    If Not response.IsSuccessStatusCode Then
                        Logger.WriteLogToConsole($"[PLEX] Search failed (HTTP {CInt(response.StatusCode)}).")
                        Throw New InvalidDataException("Plex rejected the search.")
                    End If
                    Dim content = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)
                    document = XDocument.Parse(content)
                    If document.Root Is Nothing OrElse document.Root.Name.LocalName <> "MediaContainer" OrElse
                        document.Root.Attribute("error") IsNot Nothing Then
                        Throw New InvalidDataException("Unexpected Plex response.")
                    End If
                End Using
            Catch ex As InvalidDataException
                Throw
            Catch ex As Exception
                Logger.WriteLogToConsole($"[PLEX] Search failed ({ex.GetType().Name}).")
                Throw New InvalidDataException("Plex search unavailable.")
            End Try

            Return FindMatchingMediaElement(document)
        End Function

        ''' <summary>
        ''' Searches the XML document for a matching media element.
        ''' </summary>
        ''' <param name="doc">The XML document returned by the Plex API.</param>
        ''' <returns>An XElement representing the matching media element, or Nothing if no match is found.</returns>
        ''' <remarks>
        ''' Prefer exact Plex titles across films and shows before comparing complete
        ''' titles extracted from release names. A partial title cannot select a sequel.
        ''' </remarks>
        Private Function FindMatchingMediaElement(doc As XDocument) As XElement
            Dim shows = doc.Descendants("Directory").Where(Function(item) item.Attribute("type")?.Value = "show")
            Dim candidates = doc.Descendants("Video").Concat(shows).ToList()
            Dim exact = candidates.FirstOrDefault(
                Function(item) String.Equals(item.Attribute("title")?.Value, _keywordSearch, StringComparison.OrdinalIgnoreCase))

            If exact IsNot Nothing Then
                Return exact
            End If

            Dim searchTitle = NormalizePlexTitle(_keywordSearch)
            If searchTitle.Length = 0 Then
                Return Nothing
            End If

            Return candidates.FirstOrDefault(
                Function(item) String.Equals(NormalizePlexTitle(GetPlexDisplayTitle(item)), searchTitle, StringComparison.OrdinalIgnoreCase))
        End Function

        ''' <summary>
        ''' Collapses filename separators and whitespace for whole-title comparisons.
        ''' </summary>
        ''' <param name="title">The search text or Plex title.</param>
        ''' <returns>The trimmed title with spaces between words.</returns>
        Private Shared Function NormalizePlexTitle(title As String) As String
            Return Regex.Replace(If(title, String.Empty), "[._\s]+", " ").Trim()
        End Function

        ''' <summary>
        ''' Removes the release year and encoding details from filename-style Plex titles.
        ''' </summary>
        ''' <param name="item">A film or series returned by Plex.</param>
        ''' <returns>The readable title for matching and display.</returns>
        ''' <remarks>
        ''' Require a recognised release tag after the year and respect the Plex year
        ''' when present. Ordinary titles containing numbers retain their original text.
        ''' </remarks>
        Private Shared Function GetPlexDisplayTitle(item As XElement) As String
            Dim title = If(item.Attribute("title")?.Value, String.Empty)
            Const pattern As String = "^(.+)[._\s]+[\(\[]?((?:19|20)\d{2})[\)\]]?[._\s-]+(?:unrated|extended|remastered|proper|repack|director.?s.cut|(?:480|576|720|1080|2160)[pi]|4k|blu-?ray|b[dr]rip|web-?dl|webrip|hdtv|dvdrip|[xh]26[45])(?=[._\s-]|$)"
            Dim release = Regex.Match(title, pattern, RegexOptions.IgnoreCase Or RegexOptions.CultureInvariant)
            If Not release.Success Then
                Return title
            End If

            Dim year = item.Attribute("year")?.Value
            If Not String.IsNullOrWhiteSpace(year) AndAlso year <> release.Groups(2).Value Then
                Return title
            End If

            Return NormalizePlexTitle(release.Groups(1).Value)
        End Function

        ''' <summary>
        ''' Builds a Discord embed with metadata extracted from a Plex XML media element.
        ''' </summary>
        ''' <param name="mediaElement">The Plex XML element representing a movie or show.</param>
        ''' <returns>A DiscordEmbedBuilder populated with metadata from the Plex media element.</returns>
        Private Function BuildDiscordEmbedFromPlexXml(mediaElement As XElement) As DiscordEmbedBuilder
            Dim embed = New DiscordEmbedBuilder()
            
            Dim title = GetPlexDisplayTitle(mediaElement)
            Dim year = mediaElement.Attribute("year")?.Value
            Dim summary = mediaElement.Attribute("summary")?.Value
            Dim rating = mediaElement.Attribute("rating")?.Value
            Dim contentRating = mediaElement.Attribute("contentRating")?.Value
            Dim durationMs = mediaElement.Attribute("duration")?.Value
            
            Dim durationMinutes As Integer = CalculateDurationInMinutes(durationMs)
            
            AddTitle(embed, title, year)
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
            Dim durationMinutes = 0
            If Not String.IsNullOrWhiteSpace(durationMs) AndAlso Integer.TryParse(durationMs, durationMinutes) Then
                durationMinutes \= 60000
            End If
            Return durationMinutes
        End Function

        ''' <summary>
        ''' Sets the display title without exposing authenticated Plex artwork URLs.
        ''' </summary>
        ''' <param name="embed">The outgoing Discord embed.</param>
        ''' <param name="title">The display title.</param>
        ''' <param name="year">The optional release year.</param>
        Private Shared Sub AddTitle(embed As DiscordEmbedBuilder, title As String, year As String)
            embed.WithTitle(If(String.IsNullOrWhiteSpace(title), "Unknown Title", If(String.IsNullOrWhiteSpace(year), title, $"{title} ({year})")))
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
            ' Changed to Blurple to ensure it always works regardless of global helper existence
            embed.WithColor(DiscordColor.Blurple)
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

Namespace Classes.ApplicationFileSystem

    ''' <summary>
    ''' Classes within this namespace handle application data, encompassing bot configuration details such as Discord server settings and API keys.
    ''' </summary>
    <UsedImplicitly>
    Public Class BotConfiguration

        ''' <summary>
        ''' Gets or sets the Discord configuration.
        ''' </summary>
        ''' <value>The Discord configuration.</value>
        Public Property Discord As DiscordConfig

        ''' <summary>
        ''' Gets or sets the Google API key.
        ''' </summary>
        ''' <value>The Google API key.</value>
        Public Property GoogleApiKey As String

        ''' <summary>
        ''' Gets or sets the ChatGPT API key.
        ''' </summary>
        ''' <value>The ChatGPT API key.</value>
        Public Property ChatGptApiKey As String

        ''' <summary>
        ''' Gets or sets the OpenWeather API key.
        ''' </summary>
        ''' <value>The OpenWeather API key.</value>
        Public Property OpenWeatherApiKey As String

        ''' <summary>
        ''' Gets or sets the Cuttly API key.
        ''' </summary>
        ''' <value>The Cuttly API key.</value>
        Public Property CuttlyApiKey As String

        ''' <summary>
        ''' Gets or sets the OMDB API key.
        ''' </summary>
        ''' <value>The OMDB API key.</value>
        Public Property OmdbApiKey As String

        ''' <summary>
        ''' Gets or sets the Ngrok API key.
        ''' </summary>
        ''' <value>The Ngrok API key.</value>
        Public Property NgrokApiKey As String

        ''' <summary>
        ''' Gets or sets the URL of the Discord logo to be used in the embed.
        ''' </summary>
        ''' <value>The URL of the Discord logo.</value>
        Public Property DiscordLogoUrl As String

        ''' <summary>
        ''' Gets or sets the ImgFlip API key that is marked as unmaintained and soon to be deprecated.
        ''' </summary>
        ''' <value>The ImgFlip API key.</value>
        Public Property ImgFlipApiKeyUnmaintained As String

        ''' <summary>
        ''' Gets or sets the Twitch Client ID used for identifying the application making API requests.
        ''' </summary>
        ''' <value>The Client ID as a string.</value>
        Public Property TwitchClientId As String

        ''' <summary>
        ''' Gets or sets the Twitch API key used for authenticating requests to the Twitch API.
        ''' </summary>
        ''' <value>The API key as a string.</value>
        Public Property TwitchApiKey As String

        ''' <summary>
        ''' Gets or sets the Plex server base URL used to connect to the Plex Media Server instance.
        ''' </summary>
        ''' <value>The Plex server base URL as a string.</value>
        Public Property PlexServerBaseUrl As String

        ''' <summary>
        ''' Gets or sets the Plex API key used for authenticating requests to the Plex Media Server.
        ''' </summary>
        ''' <value>The Plex API key as a string.</value>
        Public Property PlexApiKey As String

        ''' <summary>
        ''' Gets or sets the Tautulli base URL used to connect to the Tautulli instance.
        ''' </summary>
        ''' <value>The Tautulli base URL as a string.</value>
        Public Property TautulliBaseUrlBaseUrl As String

        ''' <summary>
        ''' Gets or sets the Tautulli API key used for authenticating requests to the Tautulli instance.
        ''' </summary>
        ''' <value>The Tautulli API key as a string.</value>
        Public Property TautulliApiKey As String

        ''' <summary>
        ''' Gets or sets the Custom Search Engine ID (CX) that identifies the Programmable Search Engine to use.
        ''' </summary>
        ''' <value>
        ''' The search engine ID as a string.
        ''' </value>
        Public Property GoogleCustomSearchEngineId As String

        ''' <summary>
        ''' Gets or sets the Google Custom Search API key used exclusively for authenticating 
        ''' requests to the Google Custom Search JSON API.
        ''' </summary>
        ''' <value>
        ''' The Google Custom Search API key as a string.
        ''' </value>
        Public Property GoogleCustomSearchApiKey As String

        ''' <summary>
        ''' Gets or sets the Gemini API key used for authenticating 
        ''' requests to Google's Gemini models via the Google GenAI SDK.
        ''' </summary>
        ''' <value>
        ''' The Gemini API key as a string.
        ''' </value>
        Public Property GeminiApiKey As String

        ''' <summary>
        ''' Gets or sets the base URL used for Seerr API requests.
        ''' </summary>
        ''' <value>The Seerr API base URL, including /api/v1.</value>
        Public Property SeerrBaseUrl As String

        ''' <summary>
        ''' Gets or sets the Seerr API key used for authenticating
        ''' requests to the Seerr API.
        ''' </summary>
        ''' <value>
        ''' The Seerr API key as a string.
        ''' </value>
        Public Property SeerrApiKey As String

        ''' <summary>
        ''' Gets or sets the dictionary of weather poster URLs.
        ''' </summary>
        ''' <value>The dictionary of weather poster URLs, keyed by weather condition.</value>
        Public Property WeatherPosters As Dictionary(Of String, String)

        ''' <summary>
        ''' Validates that all required API keys and settings are provided.
        ''' </summary>
        ''' <returns>True if all required settings are present; otherwise, false.</returns>
        Public Function AreAllKeysLoaded() As Boolean
            Return Not String.IsNullOrEmpty(GoogleApiKey) AndAlso
                   Not String.IsNullOrEmpty(ChatGptApiKey) AndAlso
                   Not String.IsNullOrEmpty(OpenWeatherApiKey) AndAlso
                   Not String.IsNullOrEmpty(CuttlyApiKey) AndAlso
                   Not String.IsNullOrEmpty(OmdbApiKey) AndAlso
                   Not String.IsNullOrEmpty(NgrokApiKey) AndAlso
                   Not String.IsNullOrEmpty(DiscordLogoUrl) AndAlso
                   Not String.IsNullOrEmpty(ImgFlipApiKeyUnmaintained) AndAlso
                   Not String.IsNullOrEmpty(TwitchClientId) AndAlso
                   Not String.IsNullOrEmpty(TwitchApiKey) AndAlso
                   Not String.IsNullOrEmpty(PlexServerBaseUrl) AndAlso
                   Not String.IsNullOrEmpty(PlexApiKey) AndAlso
                   Not String.IsNullOrEmpty(TautulliBaseUrlBaseUrl) AndAlso
                   Not String.IsNullOrEmpty(TautulliApiKey) AndAlso
                   Not String.IsNullOrEmpty(GoogleCustomSearchEngineId) AndAlso
                   Not String.IsNullOrEmpty(GoogleCustomSearchApiKey) AndAlso
                   Not String.IsNullOrEmpty(GeminiApiKey) AndAlso
                   Not String.IsNullOrEmpty(SeerrBaseUrl) AndAlso
                   Not String.IsNullOrEmpty(SeerrApiKey) AndAlso
                   WeatherPosters IsNot Nothing AndAlso WeatherPosters.Count > 0
        End Function
    End Class

    ''' <summary>
    ''' Represents the Discord configuration object.
    ''' </summary>
    <UsedImplicitly>
    Public Class DiscordConfig

        ''' <summary>
        ''' Gets or sets the dictionary of server configurations.
        ''' </summary>
        ''' <value>The server configurations.</value>
        Public Property Servers As Dictionary(Of String, BotConfig)
    End Class

    ''' <summary>
    ''' Represents the configuration for a bot.
    ''' </summary>
    Public Class BotConfig

        ''' <summary>
        ''' Gets or sets the bot's token.
        ''' </summary>
        ''' <value>The bot's token.</value>
        <JsonProperty("token")>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names",
                                      Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        Public Property Token As String

        ''' <summary>
        ''' Gets or sets the bot's command prefix.
        ''' </summary>
        ''' <value>The bot's command prefix.</value>
        <JsonProperty("prefix")>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names",
                                      Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        Public Property Prefix As String
    End Class
End Namespace

Imports System.Reflection

Namespace Classes.ApplicationFileSystem

    ''' <summary>
    '''     Provides access to various file paths and directories used by the application.
    '''     Also includes constants representing file names and directories for configuration, logs, and data storage.
    ''' </summary>
    Friend MustInherit Class AppConfig

#Region " Constants "

        ''' ReSharper disable once VBWarnings::BC42309
        ''' <summary>
        ''' Represents the separator used for splitting strings.
        ''' </summary>
        ''' <remarks>
        ''' This field holds an array containing a single pipe character, which is used as the separator
        ''' when splitting strings using the <see cref="String.Split(String(), StringSplitOptions)"/> method with the 
        ''' <see cref="StringSplitOptions.RemoveEmptyEntries"/> option.
        ''' </remarks>
        Private Shared ReadOnly Separator As String() = New String() {"|"}

        ''' <summary>
        ''' The discord message link domain and path.
        ''' </summary>
        Private Const DiscordMessageLinkUrl As String = "https://discord.com/channels/"

        ''' <summary>
        ''' The bot name.
        ''' </summary>
        Private Const BotName As String = "Crabby"

        ''' <summary>
        ''' The name of the folder containing Ngrok.
        ''' </summary>
        Private Const NgrokFolderName As String = "Ngrok"

        ''' <summary>
        ''' The name of the Ngrok executable file, including the .exe extension.
        ''' </summary>
        Private Const NgrokExecutableName As String = "ngrok.exe"

        ''' <summary>
        ''' The configuration file name for Ngrok.
        ''' </summary>
        Private Const NgrokConfigFileName As String = "ngrok.yml"

        ''' <summary>
        ''' The name of the folder used for storing YouTube listener session files.
        ''' This folder contains the session state in JSON format.
        ''' </summary>
        Private Const YouTubeListenerSessionFolderName As String = "YouTubeListenerSessions"

        ''' <summary>
        ''' The filename used for storing the listener session information.
        ''' This file is saved in the current directory and contains the session state in JSON format.
        ''' </summary>
        Private Const SessionFileName As String = "Session.json"

        ''' <summary>
        ''' Represents the file name of the unhandled exception log.
        ''' </summary>
        Private Const UnhandledExceptionFileName As String = "err.xml"

        ''' <summary>
        ''' The name of the SQLite database file for last spoke.
        ''' </summary>
        Private Const DatabaseLastSpokeTableName As String = "last_spoke.db"

        ''' <summary>
        ''' The name of the SQLite database file for managing birthday records.
        ''' </summary>
        Private Const BirthdayDatabaseFileName As String = "birthday_records.db"

        ''' <summary>
        ''' The name of the SQLite database file for tell messages.
        ''' </summary>
        Private Const DatabaseTellMessagesTableName As String = "tell_messages.db"

        ''' <summary>
        ''' The name of the SQLite database file for storing YouTube links.
        ''' </summary>
        ''' <remarks>
        ''' This constant represents the filename for the database used to store YouTube link data.
        ''' The file is named <c>youtube_links.db</c>.
        ''' </remarks>
        Private Const YouTubeDatabaseFileName As String = "youtube_links.db"

        ''' <summary>
        ''' Specifies the filename of the SQLite database used to store AI penalties.
        ''' </summary>
        ''' <remarks>
        ''' The database stores member strikes and temporary blacklist information.
        ''' </remarks>
        Private Const PenaltyDatabaseFileName As String = "ai_penalties.db"

        ''' <summary>
        ''' The name of the SQLite database table for storing the reposted count of YouTube URLs.
        ''' </summary>
        Private Const DatabaseYouTubeUrlRepostedCountTableName As String = "youtube_url_reposted_count.db"

        ''' <summary>
        ''' The name of the PostgreSQL database table for user message activity.
        ''' </summary>
        Private Const DatabaseUserMessageActivityTableName As String = "user_message_activity.db"

        ''' <summary>
        ''' The name of the SQLite database file for user message metrics and statistics.
        ''' </summary>
        Private Const DatabaseUserStatsFileName As String = "user_stats.db"

        ''' <summary>
        ''' The name of the SQLite database file for server analytics and metric tracking.
        ''' </summary>
        Private Const DatabaseAnalyticsFileName As String = "analytics.db"

        ''' <summary>
        ''' The name of the SQLite database file for pending Seerr completion notifications.
        ''' </summary>
        Private Const DatabaseSeerrPendingNotificationsFileName As String = "seerr_pending_notifications.db"

        ''' <summary>
        ''' Represents the main configuration file used to configure the bot.
        ''' </summary>
        Private Const BotSecretsFileName As String = "secrets.json"

        ''' <summary>
        ''' Represents the name of the log file for bot activities.
        ''' </summary>
        ''' <remarks>
        ''' This constant is used to specify the filename where bot activities are logged.
        ''' </remarks>
        Private Const LogFileName As String = "bot_activity_log.log"

        ''' <summary>
        ''' The name of the watcher process.
        ''' </summary>
        ''' <remarks>This constant holds the name of the watcher process.</remarks>
        Private Const WatcherProcessName As String = "CrabbysHelper"

        ''' <summary>
        ''' Represents the meme file database.
        ''' </summary>
        Private Const MemesFileName As String = "memes.txt"

        ''' <summary>
        ''' Represents the emoji user message database file.
        ''' </summary>
        Private Const EmojiUserMessageData As String = "emojiuser.txt"

        ''' <summary>
        ''' Represents the YouTube reposted database file.
        ''' </summary>
        Private Const YouTubeRepostedDataFileName As String = "reposted.txt"

        ''' <summary>
        ''' The folder name for storing Discord-related databases.
        ''' </summary>
        Private Const DiscordDataFolder As String = "DiscordData"

        ''' <summary>
        ''' The folder name for the bots watcher.
        ''' </summary>
        Private Const CrabbysWatcherFolder As String = "CrabbysWatcher"

        ''' <summary>
        ''' The directory name of the bot secrets.
        ''' </summary>
        Private Const SecretsFolder As String = "Secrets"

        ''' <summary>
        ''' The directory name of the logs path.
        ''' </summary>
        Private Const LogsFolder As String = "Logs"

        ''' <summary>
        ''' Constant representing the color #6d37da.
        ''' </summary>
        Private Const DefaultDiscordColorHex As String = "#6d37da"

        ''' <summary>
        ''' The default legacy ChatGPT model identifier.
        ''' </summary>
        Private Const DefaultChatGptLegacyModel As String = "gpt-4o"

        ''' <summary>
        ''' The default modern ChatGPT model identifier.
        ''' </summary>
        Private Const DefaultChatGptModernModel As String = "gpt-5.6-sol"

        ''' <summary>
        ''' The Gemini AI model identifier used for fast agentic request handling.
        ''' </summary>
        Private Const GeminiModel As String = "gemini-3.6-flash"

        ''' <summary>
        ''' The default temperature value used for modern AI chat requests.
        ''' </summary>
        Private Const ModernTemperature As Single = 1.0F

        ''' <summary>
        ''' The internal constant for the 2022 Plex logo URL.
        ''' </summary>
        Private Const DefaultPlexLogoUrl As String = "https://upload.wikimedia.org/wikipedia/commons/thumb/7/7b/Plex_logo_2022.svg/250px-Plex_logo_2022.svg.png"
#End Region ' Constants

#Region " Properties "

        ''' ReSharper disable once VBWarnings::BC42309
        ''' <summary>
        ''' Represents the separator used for splitting strings.
        ''' </summary>
        ''' <remarks>
        ''' This property holds an array containing a single pipe character, which is used as the separator
        ''' when splitting strings using the <see cref="String.Split(String(), StringSplitOptions)"/> method with the 
        ''' <see cref="StringSplitOptions.RemoveEmptyEntries"/> option.
        ''' </remarks>
        Public Shared Property SeparatorValue As String() = Separator

        ''' <summary>
        ''' Gets the Discord message link domain and path.
        ''' </summary>
        ''' <value>The Discord message link domain and path.</value>
        Friend Shared ReadOnly Property MessageLinkUrl As String = DiscordMessageLinkUrl

        ''' <summary>
        ''' Retrieves the bot name.
        ''' </summary>
        ''' <returns>The bot name.</returns>
        Friend Shared Property BotNameValue As String = BotName

        ''' <summary>
        ''' Gets the current date and time formatted as a string in the standard format.
        ''' </summary>
        ''' <value>
        ''' A string representing the current date and time in the format "yyyy-MM-dd HH:mm:ss".
        ''' </value>
        Friend Shared ReadOnly Property StandardTimeFormat As String
            Get
                Return DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            End Get
        End Property

        ''' <summary>
        ''' Represents the probability of executing bot responses.
        ''' </summary>
        ''' <remarks>
        ''' This property controls the likelihood of the bot responding to messages.
        ''' The value should be an integer representing the probability, where 1 means always execute
        ''' and higher values reduce the likelihood of execution.
        ''' </remarks>
        Friend Shared Property ResponseExecutionProbability As Integer = 2

        ''' <summary>
        ''' Indicates whether the ChatGPT functionality is enabled.
        ''' </summary>
        ''' <remarks>
        ''' This property is set to True by default, indicating that the ChatGPT functionality is enabled.
        ''' </remarks>
        Friend Shared Property IsChatGptEnabled As Boolean = True

        ''' <summary>
        ''' Indicates whether the Gemini functionality is enabled.
        ''' </summary>
        ''' <remarks>
        ''' This property is set to True by default, indicating that the Gemini functionality is enabled.
        ''' </remarks>
        Friend Shared Property IsGeminiEnabled As Boolean = True

        ''' <summary>
        ''' Controls whether long URLs should be shortened in bot responses.
        ''' </summary>
        ''' <remarks>
        ''' This property determines if the bot should automatically shorten long URLs when generating responses.
        ''' Set this property to <c>True</c> to enable URL shortening, or <c>False</c> to keep URLs in their original form.
        ''' </remarks>
        Friend Shared Property ShortenLongUrls As Boolean = True

        ''' <summary>
        ''' Controls whether the bot should announce when a user deletes a message in Discord.
        ''' </summary>
        ''' <remarks>
        ''' This property determines if the bot should automatically announce when a user deletes a message.
        ''' Set this property to <c>True</c> to enable message deletion announcements, or <c>False</c> to disable them.
        ''' </remarks>
        Friend Shared Property AnnounceMessageDeletion As Boolean = False

        ''' <summary>
        ''' Indicates whether the bot process has been started by the watcher.
        ''' </summary>
        ''' <remarks>
        ''' This property is set to True when the bot process has been started by the watcher.
        ''' </remarks>
        Friend Shared Property BotStartedByWatcher As Boolean

        ''' <summary>
        ''' Indicates whether the links should be shortened.
        ''' </summary>
        ''' <remarks>
        ''' This property is set to False by default, indicating that links should not be shortened.
        ''' </remarks>
        Friend Shared Property ShouldShortenLinks As Boolean = False

        ''' <summary>
        ''' Gets or sets the bot configuration.
        ''' </summary>
        ''' <remarks>
        ''' This property holds the configuration settings for the bot, including Discord server configurations and API keys.
        ''' </remarks>
        ''' <value>
        ''' The bot configuration.
        ''' </value>
        ''' <returns>
        ''' The bot configuration.
        ''' </returns>
        Friend Shared Property BotConfiguration As BotConfiguration

        ''' <summary>
        ''' The search list for the query specified.
        ''' </summary>
        ''' <returns>Returns a collection of search results that match the query parameters specified in the API request.</returns>
        Friend Shared Property YouTubeResources As IEnumerable(Of GoogleAPIs.YouTube.Classes.YouTubeSearchResult)

        ''' <summary>
        '''     The application path root directory.
        ''' </summary>
        ''' <returns>
        '''     A path to the application root directory.
        ''' </returns>
        Private Shared ReadOnly Property GetApplicationRootPathValue As String = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)

        ''' <summary>
        ''' Builds a path to the application data directory.
        ''' </summary>
        ''' <returns>
        ''' The directory path.
        ''' </returns>
        Friend Shared ReadOnly Property GetAppDataPath As String = Path.Combine(GetApplicationRootPathValue, Assembly.GetExecutingAssembly().GetName().Name)

        ''' <summary>
        ''' Indicates if the application directory was created.
        ''' </summary>
        ''' <returns>
        ''' <b>True</b> if the directory creation was successful otherwise <b>False</b>. 
        ''' </returns>
        Friend Shared Property CreatedAppDataPath As Boolean = True

        ''' <summary>
        ''' Gets the unhandled exception file path.
        ''' </summary>
        ''' <returns>
        ''' The unhandled exceptions file path.
        ''' </returns>
        Friend Shared ReadOnly Property UnhandledExceptionFilePathValue As String = Path.Combine(GetAppDataPath, UnhandledExceptionFileName)

        ''' <summary>
        ''' Builds a path to the DiscordData directory.
        ''' </summary>
        ''' <returns>
        ''' The DiscordData directory path.
        ''' </returns>
        Friend Shared ReadOnly Property GetDiscordDataPath As String = Path.Combine(GetAppDataPath(), DiscordDataFolder)

        ''' <summary>
        ''' Builds a path to the watcher directory.
        ''' </summary>
        ''' <returns>
        ''' The watcher directory path.
        ''' </returns>
        Friend Shared ReadOnly Property GetCrabbysWatcherPath As String = Path.Combine(GetAppDataPath(), CrabbysWatcherFolder)

        ''' <summary>
        ''' Gets the full path of the SQLite database file.
        ''' </summary>
        ''' <value>The full path of the SQLite database file.</value>
        Friend Shared ReadOnly Property GetDatabaseLastSpokePath As String = Path.Combine(GetDiscordDataPath, DatabaseLastSpokeTableName)

        ''' <summary>
        ''' Gets the full path of the SQLite database file for birthday records.
        ''' </summary>
        ''' <value>The full path of the SQLite database file for birthday records.</value>
        Friend Shared ReadOnly Property GetDatabaseBirthdayPath As String = Path.Combine(GetDiscordDataPath, BirthdayDatabaseFileName)

        ''' <summary>
        ''' Gets the full path of the SQLite database file for tell messages.
        ''' </summary>
        ''' <value>The full path of the SQLite database file for tell messages.</value>
        Friend Shared ReadOnly Property GetDatabaseTellMessagesPath As String = Path.Combine(GetDiscordDataPath, DatabaseTellMessagesTableName)

        ''' <summary>
        ''' Gets the full path of the SQLite database file for storing YouTube links.
        ''' </summary>
        ''' <value>The full path of the SQLite database file.</value>
        Friend Shared ReadOnly Property GetDatabaseYouTubeLinksPath As String = Path.Combine(GetDiscordDataPath, YouTubeDatabaseFileName)

        ''' <summary>
        ''' Gets the full path of the SQLite database file for storing AI penalties.
        ''' </summary>
        ''' <value>The full path of the SQLite database file.</value>
        Friend Shared ReadOnly Property GetDatabasePenaltyPath As String = Path.Combine(GetDiscordDataPath, PenaltyDatabaseFileName)

        ''' <summary>
        ''' Gets the full path of the SQLite database file for storing the reposted count of YouTube URLs.
        ''' </summary>
        ''' <value>The full path of the SQLite database file.</value>
        Friend Shared ReadOnly Property GetDatabaseYouTubeUrlRepostedCountPath As String = Path.Combine(GetDiscordDataPath, DatabaseYouTubeUrlRepostedCountTableName)

        ''' <summary>
        ''' Gets the absolute file path to the PostgreSQL database initialization script or storage location for user message activity tracking.
        ''' </summary>
        ''' <value>A string representing the full system path to the user message activity data asset.</value>
        ''' <remarks>
        ''' This path is preserved for logging metrics on user messaging habits, such as tracking word counts, 
        ''' message frequencies, or historical message logs for analytics and database archival purposes.
        ''' </remarks>
        <UsedImplicitly>
        Friend Shared ReadOnly Property GetDatabaseUserMessageActivityPath As String = Path.Combine(GetDiscordDataPath, DatabaseUserMessageActivityTableName)

        ''' <summary>
        ''' Gets the absolute file path to the SQLite database storage location for tracking user message metrics and statistics.
        ''' </summary>
        ''' <value>A string representing the full system path to the user statistics data asset.</value>
        ''' <remarks>
        ''' This path is used for logging and analyzing daily user messaging habits, including tracking total word counts, 
        ''' character lengths, and message frequencies for leaderboard and archival analytics.
        ''' </remarks>
        Friend Shared ReadOnly Property GetDatabaseUserStatsPath As String = Path.Combine(GetDiscordDataPath, DatabaseUserStatsFileName)

        ''' <summary>
        ''' Gets the absolute file path to the SQLite database storage location for tracking server analytics and engagement metrics.
        ''' </summary>
        ''' <value>A string representing the full system path to the analytics data asset.</value>
        ''' <remarks>
        ''' This path is used for storing and querying feature counters, including quote counts, link shares, 
        ''' emoji usage, and loser counter stats for dashboard and leaderboard analytics.
        ''' </remarks>
        Friend Shared ReadOnly Property GetDatabaseAnalyticsPath As String = Path.Combine(GetDiscordDataPath, DatabaseAnalyticsFileName)

        ''' <summary>
        ''' Gets the full path of the SQLite database file for pending Seerr completion notifications.
        ''' </summary>
        ''' <value>The full path of the SQLite database file for pending Seerr completion notifications.</value>
        Friend Shared ReadOnly Property GetDatabaseSeerrPendingNotificationsPath As String = Path.Combine(GetDiscordDataPath, DatabaseSeerrPendingNotificationsFileName)

        ''' <summary>
        ''' Builds a path to the secrets directory.
        ''' </summary>
        ''' <returns>
        ''' The secrets directory path.
        ''' </returns>
        Friend Shared ReadOnly Property GetSecretsPath As String = Path.Combine(GetAppDataPath(), SecretsFolder)

        ''' <summary>
        ''' Gets the full path to the main configuration file used to configure the bot.
        ''' </summary>
        ''' <returns>
        ''' The full path to the main configuration file.
        ''' </returns>
        Friend Shared ReadOnly Property GetBotSecretsFilePath As String = Path.Combine(GetSecretsPath(), BotSecretsFileName)

        ''' <summary>
        ''' Builds the path to the logs data.
        ''' </summary>
        ''' <returns>
        ''' The logs path.
        ''' </returns>
        Friend Shared ReadOnly Property GetLogsPath As String = Path.Combine(GetAppDataPath(), LogsFolder)

        ''' <summary>
        ''' Retrieves the file name of the logs.
        ''' </summary>
        ''' <returns>
        ''' The file name of the logs.
        ''' </returns>
        Friend Shared ReadOnly Property GetLogsFileName As String = LogFileName

        ''' <summary>
        ''' Retrieves the file name of the watcher process.
        ''' </summary>
        ''' <returns>The file name of the watcher process.</returns>
        Friend Shared ReadOnly Property GetWatcherProcessNameFileName As String = WatcherProcessName

        ''' <summary>
        ''' Gets the full path of the watcher process including the file name and extension.
        ''' </summary>
        ''' <returns>The full path of the watcher process.</returns>
        Friend Shared ReadOnly Property GetWatcherProcessFullPath As String = Path.Combine(GetCrabbysWatcherPath(), $"{GetWatcherProcessNameFileName}.exe")

        ''' <summary>
        ''' Gets or sets a value indicating whether moderation is enabled.
        ''' </summary>
        ''' <value><c>True</c> if moderation is enabled; otherwise, <c>False</c>.</value>
        Friend Shared Property IsModerationEnabled As Boolean = True

        ''' <summary>
        ''' Indicates whether the legacy AI model (GPT-4o) is enabled instead of the configured modern model.
        ''' </summary>
        ''' <value>
        ''' <c>True</c> if the legacy AI model is enabled; <c>False</c> if the stable default model is active.
        ''' </value>
        ''' <remarks>
        ''' This shared property globally controls whether the system falls back to GPT-4o.
        ''' </remarks>
        Friend Shared Property IsLegacyAiEnabled As Boolean = False

        ''' <summary>
        ''' Gets or sets a value indicating whether the Ngrok server is allowed to run.
        ''' </summary>
        ''' <value>
        ''' <c>true</c> if the Ngrok server is allowed to run; otherwise, <c>false</c>.
        ''' </value>
        Friend Shared Property IsNgrokRunning As Boolean = True

        ''' <summary>
        ''' The name of the Ngrok executable file, including the .exe extension.
        ''' </summary>
        ''' <value>The Ngrok executable name.</value>
        Friend Shared ReadOnly Property GetNgrokExecutableName As String = NgrokExecutableName

        ''' <summary>
        ''' Builds the path to the Ngrok folder.
        ''' </summary>
        ''' <returns>
        ''' The Ngrok folder path.
        ''' </returns>
        Friend Shared ReadOnly Property GetNgrokPath As String = Path.Combine(GetAppDataPath(), NgrokFolderName)

        ''' <summary>
        ''' Gets the full path to the Ngrok executable.
        ''' </summary>
        ''' <returns>
        ''' The full path to the Ngrok executable.
        ''' </returns>
        Friend Shared ReadOnly Property GetNgrokExecutablePath As String = Path.Combine(GetNgrokPath(), NgrokExecutableName)

        ''' <summary>
        ''' Gets the full path to the Ngrok configuration file.
        ''' </summary>
        ''' <returns>
        ''' The full path to the Ngrok configuration file.
        ''' </returns>
        Friend Shared ReadOnly Property GetNgrokConfigFilePath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), NgrokFolderName.ToLower(), NgrokConfigFileName)

        ''' <summary>
        ''' Builds the path to the YouTube listener session folder.
        ''' </summary>
        ''' <returns>
        ''' The full path to the YouTube listener session folder.
        ''' </returns>
        Friend Shared ReadOnly Property GetYouTubeListenerSessionFolderPath As String = Path.Combine(GetAppDataPath(), YouTubeListenerSessionFolderName)

        ''' <summary>
        ''' Builds the full path to the session file within the YouTube listener session folder.
        ''' </summary>
        ''' <returns>
        ''' The full path to the session file.
        ''' </returns>
        Friend Shared ReadOnly Property GetSessionFilePath As String = Path.Combine(GetYouTubeListenerSessionFolderPath(), SessionFileName)

        ''' <summary>
        ''' Builds the path to the memes data.
        ''' </summary>
        ''' <returns>
        ''' The memes path.
        ''' </returns>
        Friend Shared ReadOnly Property GetMemesPath As String = Path.Combine(GetAppDataPath(), MemesFileName)

        ''' <summary>
        ''' Builds the path to the emoji user message data.
        ''' </summary>
        ''' <returns>
        ''' The emoji user message data.
        ''' </returns>
        Friend Shared ReadOnly Property GetEmojiUserMessageData As String = Path.Combine(GetAppDataPath(), EmojiUserMessageData)

        ''' <summary>
        ''' Builds the path to the YouTube reposted data.
        ''' </summary>
        ''' <returns>
        ''' The YouTube reposted data.
        ''' </returns>
        Friend Shared ReadOnly Property GetYouTubeRepostedData As String = Path.Combine(GetAppDataPath(), YouTubeRepostedDataFileName)

        ''' <summary>
        ''' Builds the path to the bot config file.
        ''' </summary>
        ''' <returns>
        ''' The bot config path.
        ''' </returns>
        Friend Shared ReadOnly Property GetBotSecretsFileName As String = Path.Combine(GetSecretsPath, BotSecretsFileName)

        ''' <summary>
        ''' Dictionary containing all supported AI model identifiers mapped by ModelType.
        ''' </summary>
        Friend Shared ReadOnly Property AiModels As New Dictionary(Of AiModelType, String) From {
                {AiModelType.ChatGptLegacy, ChatGptLegacyModel},
                {AiModelType.ChatGptModern, ChatGptModernModel},
                {AiModelType.Gemini, GeminiModel}
            }

        ''' <summary>
        ''' The active default AI model type used across the application.
        ''' </summary>
        Friend Shared Property ActiveModelType As AiModelType = AiModelType.ChatGptModern

        ''' <summary>
        ''' Gets the model identifier used for legacy ChatGPT API requests (e.g., GPT-4o).
        ''' </summary>
        Friend Shared ReadOnly Property ChatGptLegacyModel As String = DefaultChatGptLegacyModel

        ''' <summary>
        ''' Gets the model identifier used for modern ChatGPT API requests (e.g., GPT-5).
        ''' </summary>
        Friend Shared ReadOnly Property ChatGptModernModel As String = DefaultChatGptModernModel

        ''' <summary>
        ''' Gets the default temperature used for modern AI mode.
        ''' </summary>
        Friend Shared Property ModernAiTemperature As Single = ModernTemperature

        ''' <summary>
        ''' Gets or sets the raw markdown string of the most recently generated telemetry report.
        ''' </summary>
        Friend Shared Property LastTelemetryReport As String = "No telemetry reports have been generated yet."

        ''' <summary>
        ''' Gets or sets the default Discord color used for embeds.
        ''' </summary>
        ''' <value>The default Discord color.</value>
        ''' <remarks>This color is used for formatting embeds consistently throughout the application.</remarks>
        Friend Shared Property GetDefaultDiscordColor As New DiscordColor(DefaultDiscordColorHex)

        ''' <summary>
        ''' Gets the URL for the global Plex branding logo (2022 version).
        ''' </summary>
        Friend Shared ReadOnly Property GetPlexLogoUrl As String = DefaultPlexLogoUrl
#End Region ' Properties

    End Class

    ''' <summary>
    ''' Specifies the supported AI model providers and architectures.
    ''' </summary>
    Public Enum AiModelType

        ''' <summary>
        ''' Represents legacy ChatGPT models such as GPT-4o.
        ''' </summary>
        ChatGptLegacy

        ''' <summary>
        ''' Represents modern ChatGPT models such as GPT-5.
        ''' </summary>
        ChatGptModern

        ''' <summary>
        ''' Represents Google Gemini AI models.
        ''' </summary>
        Gemini
    End Enum
End Namespace


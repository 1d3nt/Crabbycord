Imports System.Reflection

Namespace Classes.ApplicationFileSystem

    ''' <summary>
    '''     Provides access to various file paths and directories used by the application.
    '''     Also includes constants representing file names and directories for configuration, logs, and data storage.
    ''' </summary>
    Friend Class AppConfig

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
        Private Const MBotName As String = "Crabby"

        ''' <summary>
        ''' The name of the folder containing Ngrok.
        ''' </summary>
        Private Const MNgrokFolderName As String = "Ngrok"

        ''' <summary>
        ''' The name of the Ngrok executable file, including the .exe extension.
        ''' </summary>
        Private Const MNgrokExecutableName As String = "ngrok.exe"

        ''' <summary>
        ''' The configuration file name for Ngrok.
        ''' </summary>
        Private Const MNgrokConfigFileName As String = "ngrok.yml"

        ''' <summary>
        ''' The name of the folder used for storing YouTube listener session files.
        ''' This folder contains the session state in JSON format.
        ''' </summary>
        Private Const MYouTubeListenerSessionFolderName As String = "YouTubeListenerSessions"

        ''' <summary>
        ''' The filename used for storing the listener session information.
        ''' This file is saved in the current directory and contains the session state in JSON format.
        ''' </summary>
        Private Const MSessionFileName As String = "Session.json"

        ''' <summary>
        ''' Represents the file name of the unhandled exception log.
        ''' </summary>
        Private Const MUnhandledExceptionFileName As String = "err.xml"

        ''' <summary>
        ''' The name of the SQLite database file for last spoke.
        ''' </summary>
        Private Const MDatabaseLastSpokeTableName As String = "last_spoke.db"

        ''' <summary>
        ''' The name of the SQLite database file for managing birthday records.
        ''' </summary>
        Private Const MBirthdayDatabaseFileName As String = "birthday_records.db"

        ''' <summary>
        ''' The name of the SQLite database file for tell messages.
        ''' </summary>
        Private Const MDatabaseTellMessagesTableName As String = "tell_messages.db"

        ''' <summary>
        ''' The name of the SQLite database file for storing YouTube links.
        ''' </summary>
        ''' <remarks>
        ''' This constant represents the filename for the database used to store YouTube link data.
        ''' The file is named <c>youtube_links.db</c>.
        ''' </remarks>
        Private Const MYouTubeDatabaseFileName As String = "youtube_links.db"

        ''' <summary>
        ''' The name of the SQLite database table for storing the reposted count of YouTube URLs.
        ''' </summary>
        Private Const MDatabaseYouTubeUrlRepostedCountTableName As String = "youtube_url_reposted_count.db"

        ''' <summary>
        ''' Represents the main configuration file used to configure the bot.
        ''' </summary>
        Private Const MBotSecretsFileName As String = "secrets.json"

        ''' <summary>
        ''' Represents the name of the log file for bot activities.
        ''' </summary>
        ''' <remarks>
        ''' This constant is used to specify the filename where bot activities are logged.
        ''' </remarks>
        Private Const MLogFileName As String = "bot_activity_log.log"

        ''' <summary>
        ''' The name of the watcher process.
        ''' </summary>
        ''' <remarks>This constant holds the name of the watcher process.</remarks>
        Private Const MWatcherProcessName As String = "CrabbysHelper"

        ''' <summary>
        ''' Represents the meme file database.
        ''' </summary>
        Private Const MMemesFileName As String = "memes.txt"

        ''' <summary>
        ''' Represents the emoji user message database file.
        ''' </summary>
        Private Const MEmojiUserMessageData As String = "emojiuser.txt"

        ''' <summary>
        ''' Represents the YouTube reposted database file.
        ''' </summary>
        Private Const MYouTubeRepostedDataFileName As String = "reposted.txt"

        ''' <summary>
        ''' The folder name for storing Discord-related databases.
        ''' </summary>
        Private Const MDiscordDataFolder As String = "DiscordData"

        ''' <summary>
        ''' The folder name for the bots watcher.
        ''' </summary>
        Private Const MCrabbysWatcherFolder As String = "CrabbysWatcher"

        ''' <summary>
        '''     The directory name of the bot secrets.
        ''' </summary>
        Private Const MSecretsFolder As String = "Secrets"

        ''' <summary>
        '''      The directory name of the logs path.
        ''' </summary>
        Private Const MLogsFolder As String = "Logs"

        ''' <summary>
        ''' Constant representing the color #6d37da.
        ''' </summary>
        Private Const DefaultDiscordColorHex As String = "#6d37da"
#End Region ' Constants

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
        '''    Retrieves the bot name.
        ''' </summary>
        ''' <returns>The bot name.</returns>
        Friend Shared Property BotName As String = MBotName

        ''' <summary>
        ''' Represents the standard time format used throughout the project.
        ''' The format is [{Date.UtcNow:dd MMM yyyy HH:mm} INF].
        ''' </summary>
        Friend Shared Property StandardTimeFormat As String = $"[{Date.UtcNow:dd MMM yyyy HH:mm} INF]"

        '''' <summary>
        '''' Gets the name of the main configuration file used to configure the bot.
        '''' </summary>
        '''' <value>
        '''' The name of the main configuration file.
        '''' </value>
        'Friend Shared ReadOnly Property BotSecretsFileName As String = MBotSecretsFileName

        '''' <summary>
        '''' Gets the name of the Ngrok executable file.
        '''' </summary>
        '''' <value>
        '''' The name of the Ngrok executable file.
        '''' </value>
        'Friend Shared ReadOnly Property NgrokExecutableFileName As String = MNgrokExecutableName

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
        Friend Shared ReadOnly Property UnhandledExceptionFilePathValue As String = Path.Combine(GetAppDataPath, MUnhandledExceptionFileName)

        ''' <summary>
        ''' Builds a path to the DiscordData directory.
        ''' </summary>
        ''' <returns>
        ''' The DiscordData directory path.
        ''' </returns>
        Friend Shared ReadOnly Property GetDiscordDataPath As String = Path.Combine(GetAppDataPath(), MDiscordDataFolder)

        ''' <summary>
        ''' Builds a path to the watcher directory.
        ''' </summary>
        ''' <returns>
        ''' The watcher directory path.
        ''' </returns>
        Friend Shared ReadOnly Property GetCrabbysWatcherPath As String = Path.Combine(GetAppDataPath(), MCrabbysWatcherFolder)

        ''' <summary>
        ''' Gets the full path of the SQLite database file.
        ''' </summary>
        ''' <value>The full path of the SQLite database file.</value>
        Friend Shared ReadOnly Property GetDatabaseLastSpokePath As String = Path.Combine(GetDiscordDataPath, MDatabaseLastSpokeTableName)

        ''' <summary>
        ''' Gets the full path of the SQLite database file for birthday records.
        ''' </summary>
        ''' <value>The full path of the SQLite database file for birthday records.</value>
        Friend Shared ReadOnly Property GetDatabaseBirthdayPath As String = Path.Combine(GetDiscordDataPath, MBirthdayDatabaseFileName)

        ''' <summary>
        ''' Gets the full path of the SQLite database file for tell messages.
        ''' </summary>
        ''' <value>The full path of the SQLite database file for tell messages.</value>
        Friend Shared ReadOnly Property GetDatabaseTellMessagesPath As String = Path.Combine(GetDiscordDataPath, MDatabaseTellMessagesTableName)

        ''' <summary>
        ''' Gets the full path of the SQLite database file for storing YouTube links.
        ''' </summary>
        ''' <value>The full path of the SQLite database file.</value>
        Friend Shared ReadOnly Property GetDatabaseYouTubeLinksPath As String = Path.Combine(GetDiscordDataPath, MYouTubeDatabaseFileName)

        ''' <summary>
        ''' Gets the full path of the SQLite database file for storing the reposted count of YouTube URLs.
        ''' </summary>
        ''' <value>The full path of the SQLite database file.</value>
        Friend Shared ReadOnly Property GetDatabaseYouTubeUrlRepostedCountPath As String = Path.Combine(GetDiscordDataPath, MDatabaseYouTubeUrlRepostedCountTableName)

        ''' <summary>
        ''' Builds a path to the secrets directory.
        ''' </summary>
        ''' <returns>
        ''' The secrets directory path.
        ''' </returns>
        Friend Shared ReadOnly Property GetSecretsPath As String = Path.Combine(GetAppDataPath(), MSecretsFolder)

        ''' <summary>
        ''' Gets the full path to the main configuration file used to configure the bot.
        ''' </summary>
        ''' <returns>
        ''' The full path to the main configuration file.
        ''' </returns>
        Friend Shared ReadOnly Property GetBotSecretsFilePath As String = Path.Combine(GetSecretsPath(), MBotSecretsFileName)

        ''' <summary>
        ''' Builds the path to the logs data.
        ''' </summary>
        ''' <returns>
        ''' The logs path.
        ''' </returns>
        Friend Shared ReadOnly Property GetLogsPath As String = Path.Combine(GetAppDataPath(), MLogsFolder)

        ''' <summary>
        ''' Retrieves the file name of the logs.
        ''' </summary>
        ''' <returns>
        ''' The file name of the logs.
        ''' </returns>
        Friend Shared ReadOnly Property GetLogsFileName As String = MLogFileName

        ''' <summary>
        ''' Retrieves the file name of the watcher process.
        ''' </summary>
        ''' <returns>The file name of the watcher process.</returns>
        Friend Shared ReadOnly Property GetWatcherProcessNameFileName As String = MWatcherProcessName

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
        Friend Shared ReadOnly Property GetNgrokExecutableName As String = MNgrokExecutableName

        ''' <summary>
        ''' Builds the path to the Ngrok folder.
        ''' </summary>
        ''' <returns>
        ''' The Ngrok folder path.
        ''' </returns>
        Friend Shared ReadOnly Property GetNgrokPath As String = Path.Combine(GetAppDataPath(), MNgrokFolderName)

        ''' <summary>
        ''' Gets the full path to the Ngrok executable.
        ''' </summary>
        ''' <returns>
        ''' The full path to the Ngrok executable.
        ''' </returns>
        Friend Shared ReadOnly Property GetNgrokExecutablePath As String = Path.Combine(GetNgrokPath(), MNgrokExecutableName)

        ''' <summary>
        ''' Gets the full path to the Ngrok configuration file.
        ''' </summary>
        ''' <returns>
        ''' The full path to the Ngrok configuration file.
        ''' </returns>
        Friend Shared ReadOnly Property GetNgrokConfigFilePath As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), MNgrokFolderName.ToLower(), MNgrokConfigFileName)

        ''' <summary>
        ''' Builds the path to the YouTube listener session folder.
        ''' </summary>
        ''' <returns>
        ''' The full path to the YouTube listener session folder.
        ''' </returns>
        Friend Shared ReadOnly Property GetYouTubeListenerSessionFolderPath As String = Path.Combine(GetAppDataPath(), MYouTubeListenerSessionFolderName)

        ''' <summary>
        ''' Builds the full path to the session file within the YouTube listener session folder.
        ''' </summary>
        ''' <returns>
        ''' The full path to the session file.
        ''' </returns>
        Friend Shared ReadOnly Property GetSessionFilePath As String = Path.Combine(GetYouTubeListenerSessionFolderPath(), MSessionFileName)

        ''' <summary>
        ''' Builds the path to the memes data.
        ''' </summary>
        ''' <returns>
        ''' The memes path.
        ''' </returns>
        Friend Shared ReadOnly Property GetMemesPath As String = Path.Combine(GetAppDataPath(), MMemesFileName)

        ''' <summary>
        ''' Builds the path to the emoji user message data.
        ''' </summary>
        ''' <returns>
        ''' The emoji user message data.
        ''' </returns>
        Friend Shared ReadOnly Property GetEmojiUserMessageData As String = Path.Combine(GetAppDataPath(), MEmojiUserMessageData)

        ''' <summary>
        ''' Builds the path to the YouTube reposted data.
        ''' </summary>
        ''' <returns>
        ''' The YouTube reposted data.
        ''' </returns>
        Friend Shared ReadOnly Property GetYouTubeRepostedData As String = Path.Combine(GetAppDataPath(), MYouTubeRepostedDataFileName)

        ''' <summary>
        ''' Builds the path to the bot config file.
        ''' </summary>
        ''' <returns>
        ''' The bot config path.
        ''' </returns>
        Friend Shared ReadOnly Property GetBotSecretsFileName As String = Path.Combine(GetSecretsPath, MBotSecretsFileName)

        ''' <summary>
        ''' Gets or sets the default Discord color used for embeds.
        ''' </summary>
        ''' <value>The default Discord color.</value>
        ''' <remarks>This color is used for formatting embeds consistently throughout the application.</remarks>
        Friend Shared Property GetDefaultDiscordColor As New DiscordColor(DefaultDiscordColorHex)
    End Class
End Namespace


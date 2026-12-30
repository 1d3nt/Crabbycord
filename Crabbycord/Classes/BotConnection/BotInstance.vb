Imports Crabbycord.Classes.Ai.PenaltyManagement
Imports Crabbycord.Classes.BotOutput
Imports Crabbycord.Classes.BotOutput.TellServiceHandler
Imports Crabbycord.Classes.BotOutput.UserLastMessageHandler
Imports Crabbycord.Classes.BotOutput.UserStatsHandler
Imports Crabbycord.Classes.BotResponses
Imports Crabbycord.Classes.DiscordMembers.Classes
Imports Crabbycord.Classes.DiscordMembers.GuildManager
Imports Microsoft.Extensions.Logging
Imports Serilog

Namespace Classes.BotConnection

    ''' <summary>
    ''' The <c>BotInstance</c> class serves as the heart of Crabby, functioning as its engine, orchestrating various operations and interactions within the Discord environment.
    ''' This class is pivotal in establishing and managing the connection to the Discord API, handling events, executing commands, and logging activities. 
    ''' 
    ''' Use of #Regions:
    ''' Although I generally avoid using <c>#regions</c> in my codebase, the complexity and extensive functionality of the <c>BotInstance</c>
    ''' class warranted their usage to organize and categorize related sections of code for better readability and maintainability.
    ''' 
    ''' Instance Variables:
    ''' - <c>DotStartPattern</c>: Regular expression pattern to match strings that start with a dot (.).
    ''' - <c>PrivateChannel</c>: ID of the private channel.
    ''' - <c>PrivatePlexChannel</c>: ID of the private Plex channel.
    ''' - <c>DebugChannelId</c>: ID of the debug channel.
    ''' - <c>GuildNullErrorMessage</c>: Represents the error message used when the MGuild object is null and needs to be initialized.
    ''' - <c>LogTimestampFormat</c>: Represents the format for logging timestamps.
    ''' - <c>LogOutputTemplate</c>: Represents the output template for logging messages.
    ''' - <c>NoMessageCachedTemplate</c> Represents the template for no cache messages.
    ''' - <c>LogFactory</c>: Represents the logger factory used for creating logger instances.
    ''' - <c>DiscordClientLogger</c>: Represents the logger specifically for the Discord client.
    ''' - <c>BotEventId</c>: Represents a unique identifier for the bot event.
    ''' - <c>MClient</c>: The instance for the Discord API wrapper.
    ''' - <c>MGuild</c>: Represents a Discord guild.
    ''' - <c>GuildMemberInfo</c>: Global variable holding information about a guild member.
    ''' 
    ''' Public Methods:
    ''' - GetDefaultTextChannel(): Retrieves the default text channel for sending messages.
    ''' - StartAsync(): Starts the connection to the Discord client asynchronously.
    ''' 
    ''' Private Methods:
    ''' - GetServerConfig(): Retrieves the server configuration based on the build configuration.
    ''' - CreateDiscordConfiguration(String): Creates a Discord configuration object with the provided token.
    ''' - CreateCommandsNextConfiguration(String): Creates a CommandsNext configuration object with the provided command prefix.
    ''' - GetIntents(): Helper function that returns a combination of DiscordIntents flags.
    ''' - Event handler methods for various Discord events and CommandsNext commands.
    ''' - Helper methods for retrieving Discord members, channels, and performing other utility tasks.
    ''' 
    ''' Logging:
    ''' The class utilizes Serilog for logging activities, with a predefined output template <c>[{Timestamp:dd MMM yyyy HH:mm} {Level:u3}] {Message:lj}{NewLine}{Exception}</c> for console logging and
    ''' <c>[{Timestamp:dd MMM yyyy HH:mm} {Level:u3}] {Message:lj}{NewLine}{Exception}</c> for file logging.
    ''' 
    ''' This comprehensive class ensures Crabby operates smoothly within the Discord ecosystem, handling events, executing commands, and providing logging capabilities
    ''' essential for monitoring and troubleshooting.
    '''
    ''' Note:
    ''' Due to the critical role of this class as the core of the bot, it is intentionally over-documented to provide clear insights into its functionality and operation.
    ''' </summary>
    Friend MustInherit Class BotInstance

#Region " Instance Variables "
        ''' <summary>
        ''' Regular expression pattern to match strings that start with a dot (.).
        ''' </summary>
        Private Const DotStartPattern = "^\."

        ''' <summary>
        ''' ID of the private channel.
        ''' </summary>
        Private Const PrivateChannel As Long = 568585476223533077

        ''' <summary>
        ''' ID of the private Plex channel.
        ''' </summary>
        Private Const PrivatePlexChannel As Long = 1132386438596538378

        ''' <summary>
        ''' ID of the debug channel.
        ''' </summary>
        Private Const DebugChannelId As ULong = 1116857211218575492

        ''' <summary>
        ''' Represents the unique Discord channel snowflake identifier for the word count bot channel.
        ''' Used to exclude automated word count messages from analytics reporting.
        ''' </summary>
        Private Const WordCountBotChannelId As ULong = 1548619772692926585UL

        ''' <summary>
        ''' Represents the error message when MGuild is null and needs to be initialized.
        ''' </summary>
        Private Const GuildNullErrorMessage = "A message has been sent to a channel that is not associated with a guild. If this is happening at startup or during initialization, it is expected behavior and should be resolved once the bot is fully operational."

        ''' <summary>
        ''' Format string for logging messages.
        ''' </summary>
        ''' <remarks>
        ''' This format string is used to construct log messages with placeholders for dynamic values.
        ''' Placeholders:
        '''   {0}: Action message (e.g., "Message deleted", "Message edited")
        '''   {1}: Guild name
        '''   {2}: Channel name
        '''   {3}: Username of the message author
        '''   {4}: ID of the message author
        '''   {5}: Content of the message
        ''' 
        ''' Note: The placeholders listed above may vary depending on the context in which this format string is used.
        ''' </remarks>
        Private Const LogFormat = "{0} -!- [{1} (#{2}, {3}#{4})]:{5}"

        ''' <summary>
        ''' Template for messages when no cached message context is available.
        ''' </summary>
        Private Const NoMessageCachedTemplate As String = "{0} -!- [#{1}] No message context can be displayed as the message was not cached."

        ''' <summary>
        ''' Represents the format for logging timestamps.
        ''' </summary>
        Private Const LogTimestampFormat = "dd MMM yyyy HH:mm"

        ''' <summary>
        ''' Represents the output template for logging messages.
        ''' </summary>
        Private Const LogOutputTemplate = "[{Timestamp:" & LogTimestampFormat & "} {Level:u3}] {Message:lj}{NewLine}{Exception}"

        ''' <summary>
        ''' Represents the logger factory used for creating logger instances.
        ''' </summary>
        Private Shared ReadOnly LogFactory As ILoggerFactory = LoggerFactory.Create(Sub(config)
                                                                                        config.AddSerilog()
                                                                                    End Sub)
        ''' <summary>
        ''' Represents the logger specifically for the Discord client.
        ''' </summary>
        Private Shared ReadOnly DiscordClientLogger As ILogger(Of DiscordClient) = LogFactory.CreateLogger(Of DiscordClient)()

        ''' <summary>
        ''' Represents a unique identifier for the bot event.
        ''' </summary>
        Private Shared ReadOnly BotEventId As New EventId(23, "Bot-Crabby")

        ''' <summary>
        ''' The instance for the Discord API wrapper.
        ''' </summary>
        Friend Shared Property MClient As DiscordClient

        ''' <summary>
        ''' Represents a Discord guild.
        ''' </summary>
        Friend Shared Property MGuild As DiscordGuild

        ''' <summary>
        ''' Global variable holding information about a guild member.
        ''' </summary>
        Private Shared _guildMemberInfo As IEnumerable(Of GuildMemberInfo)
#End Region ' Instance variables

        ''' <summary>
        ''' Initializes the bot client with the appropriate server configuration based on the build configuration.
        ''' </summary>
        ''' <remarks>
        ''' This method initializes the bot client with the server configuration specified in the bot secrets. Depending on the build configuration
        ''' (Debug or Release), different server configurations may be used.
        ''' </remarks>
        Friend Shared Sub InitiateBot()
            Dim serverConfig = GetServerConfig()
            Dim token = serverConfig.Token
            Dim prefix = serverConfig.Prefix
            Dim config = CreateDiscordConfiguration(token)
            Dim interactivityConfiguration As New InteractivityConfiguration() With
                    {
                        .PollBehaviour = PollBehaviour.KeepEmojis,
                        .Timeout = TimeSpan.FromSeconds(30)
                    }

            MClient = New DiscordClient(config)

            Dim commandsNext = MClient.UseCommandsNext(CreateCommandsNextConfiguration(prefix))
            Dim slashNext = MClient.UseSlashCommands
            AddHandlers(commandsNext)

            commandsNext.RegisterCommands(GetType(MainModule).Assembly)
            slashNext.RegisterCommands(Of SlashCommands)()

            MClient.UseInteractivity(interactivityConfiguration)
        End Sub

        ''' <summary>
        ''' Retrieves the server configuration based on the build configuration.
        ''' </summary>
        ''' <returns>The server configuration.</returns>
        ''' <remarks>
        ''' The suppression attribute for ReSharper warnings is intended to prevent warnings from being reported by the ReSharper analyzer.
        ''' However, in this specific case, the suppression attribute doesn't seem to be working as expected for unreachable code blocks based on build configuration.
        ''' Despite explicitly suppressing the warning, ReSharper still flags the inactive preprocessor branch.
        ''' This behavior has been reported as a bug in ReSharper, and the issue has been logged in the JetBrains YouTrack system:
        ''' <url>https://youtrack.jetbrains.com/issue/RSRP-496829</url>.
        ''' </remarks> 
        <SuppressMessage("ReSharper", "InactivePreprocessorBranch", Justification:="Suppressing warning for unreachable code block based on build configuration.")>
        Private Shared Function GetServerConfig() As BotConfig
            Dim serverConfig As BotConfig = Nothing


#If DEBUG Then
            Const debugServerName = "secondserver"
            AppConfig.BotConfiguration.Discord.Servers.TryGetValue(debugServerName, serverConfig)

            ' ReSharper disable once InactivePreprocessorBranch
#Else
            Const releaseServerName = "squatjuice"
            AppConfig.BotConfiguration.Discord.Servers.TryGetValue(releaseServerName, serverConfig)
#End If

            Return serverConfig
        End Function

        '''' <summary>
        '''' Creates a Discord configuration object with the provided token.
        '''' </summary>
        '''' <param name="token">The bot token.</param>
        '''' <returns>The Discord configuration.</returns>
        Private Shared Function CreateDiscordConfiguration(token As String) As DiscordConfiguration
            Dim logPath = Path.Combine(GetLogsPath(), GetLogsFileName())

            Log.Logger = New LoggerConfiguration().
                WriteTo.Console(theme:=Sinks.SystemConsole.Themes.AnsiConsoleTheme.Sixteen, outputTemplate:=LogOutputTemplate).
                WriteTo.File(
                    logPath,
                    outputTemplate:=LogOutputTemplate,
                    fileSizeLimitBytes:=1 * 1024 * 1024,
                    rollOnFileSizeLimit:=True,
                    retainedFileCountLimit:=10
                    ).CreateLogger()

            Return New DiscordConfiguration() With {.Token = token,
                    .TokenType = TokenType.Bot,
                    .AutoReconnect = True,
                    .ReconnectIndefinitely = True,
                    .MinimumLogLevel = LogLevel.Debug,
                    .AlwaysCacheMembers = True,
                    .Intents = GetIntents(),
                    .LogTimestampFormat = LogOutputTemplate,
                    .LoggerFactory = LogFactory
                }
        End Function

        ''' <summary>
        ''' Creates a CommandsNext configuration object with the provided command prefix.
        ''' </summary>
        ''' <param name="prefix">The command prefix.</param>
        ''' <returns>The CommandsNext configuration.</returns>
        Private Shared Function CreateCommandsNextConfiguration(prefix As String) As CommandsNextConfiguration
            Return New CommandsNextConfiguration() With {.StringPrefixes = {prefix}}
        End Function

        ''' <summary>
        ''' GetIntents is a helper function that returns a combination of DiscordIntents flags.
        ''' </summary>
        ''' <returns>
        ''' A DiscordIntents object that represents a combination of MessageContents, AllUnprivileged, and GuildMembers flags.
        ''' </returns>
        Private Shared Function GetIntents() As DiscordIntents
            Return DiscordIntents.All
        End Function

        ''' <summary>
        ''' Starts the connection to the Discord client asynchronously.
        ''' </summary>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Friend Shared Function StartAsync() As Task
            Dim activity As DiscordActivity = CreatePlayingActivity()
            Const status = UserStatus.Online

            Return ConnectToDiscordAsync(activity, status)
        End Function

        ''' <summary>
        ''' Creates a new Discord activity with the specified settings.
        ''' </summary>
        ''' <returns>A new instance of the DiscordActivity class.</returns>
        Private Shared Function CreatePlayingActivity() As DiscordActivity
            Const type = ActivityType.Playing
            Const activityDetails = "Stardew Valley"

            Return New DiscordActivity(activityDetails, type)
        End Function

        ''' <summary>
        ''' Connects to the Discord client asynchronously with the specified activity and user status.
        ''' </summary>
        ''' <param name="activity">The activity to be displayed on the Discord client.</param>
        ''' <param name="userStatus">The user status to be displayed on the Discord client.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Private Shared Function ConnectToDiscordAsync(activity As DiscordActivity, userStatus As UserStatus) As Task
            Return MClient.ConnectAsync(activity, userStatus)
        End Function

#Region " Event Handlers "

        ''' <summary>
        ''' Adds event handlers for various Discord events and CommandsNext commands.
        ''' </summary>
        ''' <param name="commandsNext">The CommandsNext extension to add event handlers for.</param>
        Private Shared Sub AddHandlers(commandsNext As CommandsNextExtension)
            AddHandler MClient.ClientErrored, AddressOf HandleClientError
            AddHandler MClient.GuildAvailable, AddressOf HandleGuildAvailable
            AddHandler MClient.GuildMemberAdded, AddressOf HandleGuildMemberAdded
            AddHandler MClient.GuildMemberRemoved, AddressOf HandleGuildMemberRemoved
            AddHandler MClient.Resumed, AddressOf HandleClientResumed
            AddHandler MClient.MessageCreated, AddressOf HandleMessageCreate
            AddHandler MClient.MessageDeleted, AddressOf HandleMessageDelete
            AddHandler MClient.MessageUpdated, AddressOf HandleMessageUpdate
            AddHandler MClient.MessageReactionAdded, AddressOf HandleMessageReactionAdd
            AddHandler MClient.MessageReactionRemoved, AddressOf HandleMessageReactionRemove
            AddHandler commandsNext.CommandExecuted, AddressOf HandleCommandsCommandExecuted
            AddHandler MClient.Ready, AddressOf HandleClientReady
            AddHandler MClient.InviteCreated, AddressOf HandleInviteCreate
            AddHandler MClient.UnknownEvent, AddressOf HandleUnknownEvent
            AddHandler MClient.PresenceUpdated, AddressOf HandlePresenceUpdated
            AddHandler MClient.Heartbeated, AddressOf HandleHeartbeat
        End Sub

        ''' <summary>
        ''' Displays information on the client error.
        ''' </summary>
        ''' <param name="e">Represents arguments for Client​Error event.</param>
        Private Shared Function HandleClientError(sender As DiscordClient, e As ClientErrorEventArgs) As Task
            Dim responseBuilderError = String.Format(LogFormat, "Error".PadRight(15), MGuild.Name, e.Exception.HResult.ToString(), e.EventName, e.Exception.ToString(), e.Exception.Message)

            SendDebugMessage(responseBuilderError)
            LogMessage(DiscordClientLogger, responseBuilderError)
            Return Task.CompletedTask
        End Function

        ''' <summary>
        ''' Guilds in Discord represent an isolated collection of users and channels, and are often referred to as "servers" in the UI.
        ''' </summary>
        ''' <param name="e">Represents arguments for Guild​Created event.</param>
        Private Shared Async Function HandleGuildAvailable(sender As DiscordClient, e As GuildCreateEventArgs) As Task
            MGuild = e.Guild
            PenaltyMonitor.Start(e.Guild)
            BirthdaysHandler.BirthdaySchedule.Start()
            _guildMemberInfo = Await CreateGuildMembersFile(e.Guild.Id).ConfigureAwait(False)
            Dim ownerDisplayName = GetOwnerDisplayName(MGuild.Owner.Id)
            Dim membersDisplayNames = GetMembersDisplayNames(MGuild.Owner.Id, ownerDisplayName)
            Dim responseBuilderGuildAvailable = $"GuildInfo: [{e.Guild.Name}] [Channels: {e.Guild.Channels.Count}] [Member: {_guildMemberInfo.Count()}]"
            HandleBotStartedByWatcher()

            LogMessage(DiscordClientLogger, responseBuilderGuildAvailable)
            LogMessage(DiscordClientLogger, membersDisplayNames)
        End Function

        ''' <summary>
        ''' Handles actions when the bot process has been started by the watcher.
        ''' </summary>
        ''' <remarks>
        ''' This subroutine checks if the bot process has been started by the watcher.
        ''' If it has, it sends a debug message indicating that we suck at staying alive and had to be saved by the watcher.
        ''' </remarks>
        Private Shared Sub HandleBotStartedByWatcher()
            If BotStartedByWatcher Then
                SendDebugMessage("🦀 Oops, looks like we suck at staying alive and had to be saved by the watcher! 🦀")
                BotStartedByWatcher = False
            End If
        End Sub

        ''' <summary>
        ''' Fired when a new user joins a guild.
        ''' </summary>
        ''' <param name="e">Represents arguments for GuildMemberAdded event.</param>
        Private Shared Function HandleGuildMemberAdded(sender As DiscordClient, e As GuildMemberAddEventArgs) As Task
            Dim responseBuilderGuildMemberAdded = String.Format(LogFormat, "Joined".PadRight(15), MGuild.Name, GetDefaultTextChannel().Name, e.Member.Username, e.Member.Id.ToString(), e.Member.DisplayName)
            Dim channel = GetDefaultTextChannel()
            channel.SendMessageAsync($"@here Oh look new fish has arrived **{e.Member.Mention}**")

            LogMessage(DiscordClientLogger, responseBuilderGuildMemberAdded)
            Return Task.CompletedTask
        End Function

        ''' <summary>
        ''' Fired when a user is removed from a guild (leave/kick/ban).
        ''' </summary>
        ''' <param name="e">Represents arguments for GuildMemberRemoved event.</param>
        Private Shared Function HandleGuildMemberRemoved(sender As DiscordClient, e As GuildMemberRemoveEventArgs) As Task
            Dim responseBuilderGuildMemberRemoved = String.Format(LogFormat, "Departed".PadRight(15), MGuild.Name, GetDefaultTextChannel().Name, e.Member.Username, e.Member.Id.ToString(), e.Member.DisplayName)
            Dim channel = GetDefaultTextChannel()
            channel.SendMessageAsync($"@here don't let the door hit you on the way out **{e.Member.Mention}**")

            LogMessage(DiscordClientLogger, responseBuilderGuildMemberRemoved)
            Return Task.CompletedTask
        End Function

        ''' <summary>
        ''' Notifies the console the client has resumed its session.
        ''' </summary>
        ''' <param name="e">Represents arguments for ReadyEventArgs event.</param>
        Private Shared Async Function HandleClientResumed(sender As DiscordClient, e As ReadyEventArgs) As Task
            Const responseBuilderClientResumed = "The bot session has successfully resumed after reconnecting to Discord."
            Await BotConnectedHandler.HandleReconnectionAsync().ConfigureAwait(False)
            sender.Logger.LogInformation(BotEventId, responseBuilderClientResumed)
        End Function

        ''' <summary>
        ''' Handles the creation of a message, including additional logic for special message processing and error handling.
        ''' </summary>
        ''' <param name="sender">The Discord client that created the message.</param>
        ''' <param name="e">The arguments for the MessageCreateEventArgs event.</param>
        ''' <returns>A completed task.</returns>
        ''' <remarks>
        ''' The following region contains additional logic specific to the creation of messages,
        ''' including processing user messages and handling any errors that may occur during message creation.
        ''' </remarks>
        Private Shared Function HandleMessageCreate(sender As DiscordClient, e As MessageCreateEventArgs) As Task
            Try
                ProcessMessageCreation(sender, e)
            Catch ex As Exception
                HandleMessageCreationError(e, ex)
            End Try
            Return Task.CompletedTask
        End Function

#Region " Message Create "

        ''' <summary>
        ''' Processes the creation of a message.
        ''' </summary>
        ''' <param name="sender">The Discord client instance triggering the event.</param>
        ''' <param name="e">The arguments for the MessageCreateEventArgs event.</param>
        Private Shared Sub ProcessMessageCreation(sender As DiscordClient, e As MessageCreateEventArgs)
            Dim responseBuilderMessageCreate = String.Format(LogFormat, "Message".PadRight(15), MGuild.Name, e.Channel.Name, e.Author.Username, e.Author.Id.ToString(), e.Message.Content)
            Dim isNotPrivateChannel As Boolean = e.Channel.Id <> PrivateChannel AndAlso e.Channel.Id <> PrivatePlexChannel AndAlso e.Channel.Id <> DebugChannelId AndAlso e.Channel.Id <> WordCountBotChannelId
            Dim isNotBot As Boolean = Not e.Author.IsBot
            If isNotPrivateChannel AndAlso isNotBot Then
                ProcessUserCreateMessages(sender, e)
            End If

            If e.Message.Attachments IsNot Nothing AndAlso e.Message.Attachments.Count > 0 Then
                Dim attachmentsInfo As String = GetAttachmentDetails(e.Message.Attachments)
                Dim attachmentBuilder = String.Format(LogFormat, "Attachment".PadRight(15), MGuild.Name, e.Channel.Name, e.Author.Username, e.Author.Id.ToString(), attachmentsInfo)
                LogMessage(DiscordClientLogger, attachmentBuilder)
            End If

            LogMessage(DiscordClientLogger, responseBuilderMessageCreate)
        End Sub

        ''' <summary>
        ''' Processes user create messages.
        ''' </summary>
        ''' <param name="e">The arguments for the MessageCreateEventArgs event.</param>
        Private Shared Async Sub ProcessUserCreateMessages(sender As DiscordClient, e As MessageCreateEventArgs)
            Await TellMessageRetrieverService.ProcessIncomingDiscordMessage(e).ConfigureAwait(False)

            OutputManager.MessageCreateManager(e)
            EmojiUserManager.CheckEmojiUser(e)

            If ShouldShortenLinks Then
                Await LongUrlDetector.AnalyzeMessageForLongUrl(e).ConfigureAwait(False)
            End If

            Await UserLastMessageTracker.InsertMessageIntoDatabase(e).ConfigureAwait(False)
            Await Analytics.AnalyticsProcessor.ProcessMessageAsync(sender, e).ConfigureAwait(False)
        End Sub

        ' ReSharper disable once VBWarnings::BC42309
        ''' <summary>
        ''' Handles any errors that occur during the creation of a message.
        ''' </summary>
        ''' <param name="e">The arguments for the <see cref="MessageCreateEventArgs"/> event.</param>
        ''' <param name="ex">The exception that was thrown.</param>
        ''' <remarks>
        ''' This method handles errors that occur during the processing of a message creation event.
        ''' It constructs an <see cref="ErrorDetails"/> object to encapsulate the error information, including the 
        ''' class name, method name, exception details, error message, and additional context about 
        ''' the message and channel involved in the event.
        ''' Unlike some other methods, this method directly calls the <see cref="ReportIssue(ErrorDetails)"/> 
        ''' method with the created <see cref="ErrorDetails"/> object and does not use the 
        ''' <see cref="ErrorUtils.HandleExceptionMessage"/> method for error reporting. This approach is chosen to 
        ''' provide detailed and specific error reporting for message creation errors.
        ''' </remarks>
        Private Shared Sub HandleMessageCreationError(e As MessageCreateEventArgs, ex As Exception)
            Dim errorDetails As New ErrorDetails() With {
                        .ClassName = "BotInstance",
                        .MethodName = "HandleMessageCreationError",
                        .Exception = ex,
                        .ErrorMessage = $"An error occurred while processing the message creation event for Message ID: {e.Message.Id}",
                        .AdditionalInfo = $"Channel ID: {e.Channel.Id}, Author ID: {e.Author.Id}"
                    }

            ReportIssue(errorDetails)
        End Sub
#End Region ' Message Create

        ''' <summary>
        ''' Handles the deletion of a message.
        ''' </summary>
        ''' <param name="sender">The Discord client sending the event.</param>
        ''' <param name="e">Represents arguments for MessageDeleteEventArgs event.</param>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        Private Shared Function HandleMessageDelete(sender As DiscordClient, e As MessageDeleteEventArgs) As Task
            Try
                ProcessMessageDelete(e)
            Catch ex As Exception
                HandleMessageDeletionError(e, ex)
            End Try
            Return Task.CompletedTask
        End Function

#Region " Message Delete "

        ''' <summary>
        ''' Processes a message deletion event.
        ''' </summary>
        ''' <param name="e">The event data for the message deletion event.</param>
        ''' <remarks>
        ''' This method checks if the message was not sent in a private channel and was not sent by a bot. 
        ''' If these conditions are met, it processes the user's deleted messages. 
        ''' Then, it constructs a response message and sends it as a debug message and logs the response message.
        ''' </remarks>
        Private Shared Sub ProcessMessageDelete(e As MessageDeleteEventArgs)
            Dim isNotPrivateChannel As Boolean = e.Channel.Id <> PrivateChannel AndAlso e.Channel.Id <> PrivatePlexChannel AndAlso e.Channel.Id <> DebugChannelId
            Dim isNotBot As Boolean = (e.Message.Author IsNot Nothing) AndAlso Not e.Message.Author.IsBot
            If isNotPrivateChannel AndAlso isNotBot Then
                ProcessUserDeleteMessages(e)
            End If

            Dim responseMessage As String = If(e.Message.Content Is Nothing,
                                               String.Format(NoMessageCachedTemplate, "Deleted".PadRight(15), e.Channel.Name),
                                               String.Format(LogFormat, "Deleted".PadRight(15), e.Guild.Name, e.Channel.Name, If(e.Message.Author IsNot Nothing, e.Message.Author.Username, "Unknown"), If(e.Message.Author IsNot Nothing, e.Message.Author.Id.ToString(), "Unknown"), e.Message.Content))

            SendDebugMessage(responseMessage)
            LogMessage(DiscordClientLogger, responseMessage)
        End Sub

        ''' <summary>
        ''' Processes user delete messages.
        ''' </summary>
        ''' <param name="e">The arguments for the MessageDeleteEventArgs event.</param>
        Private Shared Sub ProcessUserDeleteMessages(e As MessageDeleteEventArgs)
            HandleAttachments(e)
            ProcessMessageDeletion(e)
        End Sub

        ''' <summary>
        ''' Processes the deletion of a message.
        ''' </summary>
        ''' <param name="e">The arguments for the MessageDeleteEventArgs event.</param>
        Private Shared Sub ProcessMessageDeletion(e As MessageDeleteEventArgs)
            If IsMessageDeletionAnnouncementRequired(e) Then
                OutputManager.HandleMessageDeletion(e)
            End If
        End Sub

        ''' <summary>
        ''' Checks if a deletion announcement is required for a message.
        ''' </summary>
        ''' <param name="e">The arguments for the MessageDeleteEventArgs event.</param>
        ''' <returns>True if a deletion announcement is required, False otherwise.</returns>
        Private Shared Function IsMessageDeletionAnnouncementRequired(e As MessageDeleteEventArgs) As Boolean
            Return e.Message.Content IsNot Nothing AndAlso Not IsCommandMessage(e.Message.Content) AndAlso AnnounceMessageDeletion
        End Function

        ''' <summary>
        ''' Handles the attachments of a message.
        ''' </summary>
        ''' <param name="e">Represents arguments for MessageDeleteEventArgs event.</param>
        Private Shared Sub HandleAttachments(e As MessageDeleteEventArgs)
            If e.Message.Attachments IsNot Nothing AndAlso e.Message.Attachments.Count > 0 Then
                Dim attachmentsInfo As String = GetAttachmentDetails(e.Message.Attachments)
                Dim attachmentMessage = String.Format(LogFormat, "Attachment".PadRight(15), MGuild.Name, e.Channel.Name, e.Message.Author.Username, e.Message.Author.Id.ToString(), attachmentsInfo)
                SendDebugMessage("Attachments: " & attachmentsInfo)
                LogMessage(DiscordClientLogger, attachmentMessage)
            End If
        End Sub

        ''' <summary>
        ''' Constructs a string containing URLs of attachments from a collection of Discord attachments.
        ''' </summary>
        ''' <param name="attachments">A collection of Discord attachments.</param>
        ''' <returns>A string containing URLs of the attachments, separated by commas.</returns>
        Private Shared Function GetAttachmentDetails(attachments As IEnumerable(Of DiscordAttachment)) As String
            Dim attachmentUrls = attachments.Select(Function(attachment) attachment.Url).ToList()
            Return String.Join(", ", attachmentUrls)
        End Function

        ' ReSharper disable once VBWarnings::BC42309
        ''' <summary>
        ''' Handles any errors that occur during the deletion of a message.
        ''' </summary>
        ''' <param name="e">The arguments for the <see cref="MessageDeleteEventArgs"/> event.</param>
        ''' <param name="ex">The exception that was thrown.</param>
        ''' <remarks>
        ''' This method handles errors that occur during the processing of a message deletion event.
        ''' It constructs an <see cref="ErrorDetails"/> object to encapsulate the error information, including the 
        ''' class name, method name, exception details, error message, and additional context about 
        ''' the message and channel involved in the event.
        ''' Unlike some other methods, this method directly calls the <see cref="ReportIssue(ErrorDetails)"/> 
        ''' method with the created <see cref="ErrorDetails"/> object and does not use the 
        ''' <see cref="ErrorUtils.HandleExceptionMessage"/> method for error reporting. This is done to provide 
        ''' more detailed control over the error reporting specific to message deletion errors.
        ''' </remarks>
        Private Shared Sub HandleMessageDeletionError(e As MessageDeleteEventArgs, ex As Exception)
            Dim errorDetails As New ErrorDetails() With {
                        .ClassName = "BotInstance",
                        .MethodName = "HandleMessageDeletionError",
                        .Exception = ex,
                        .ErrorMessage = $"An error occurred while processing the message deletion event for Message ID: {e.Message.Id}",
                        .AdditionalInfo = $"Channel ID: {e.Channel.Id}, Author ID: N/A"
                    }

            ReportIssue(errorDetails)
        End Sub
#End Region ' Message Delete

        ''' <summary>
        ''' Handles the addition of a message reaction, including processing analytics and error handling.
        ''' </summary>
        ''' <param name="sender">The Discord client where the reaction was added.</param>
        ''' <param name="e">The arguments for the MessageReactionAddEventArgs event.</param>
        ''' <returns>A completed task.</returns>
        Private Shared Function HandleMessageReactionAdd(sender As DiscordClient, e As MessageReactionAddEventArgs) As Task
            Try
                ProcessMessageReactionAdd(e)
            Catch ex As Exception
                HandleMessageReactionAddError(e, ex)
            End Try
            Return Task.CompletedTask
        End Function

#Region " Reaction Events "

        ''' <summary>
        ''' Processes the addition of a message reaction.
        ''' </summary>
        ''' <param name="e">The arguments for the MessageReactionAddEventArgs event.</param>
        Private Shared Sub ProcessMessageReactionAdd(e As MessageReactionAddEventArgs)
            If IsPrivateChannel(e.Channel.Id) Then
                Exit Sub
            End If

            If Not e.User.IsBot Then
                ProcessUserReactionAddMessages(e)
            End If

            Dim reactionBuilder = String.Format(LogFormat, "Reaction Add".PadRight(15), MGuild.Name, e.Channel.Name, e.User.Username, e.User.Id.ToString(), e.Emoji.Name)
            LogMessage(DiscordClientLogger, reactionBuilder)
        End Sub

        ''' <summary>
        ''' Processes user reaction add messages and analytics.
        ''' </summary>
        ''' <param name="e">The arguments for the MessageReactionAddEventArgs event.</param>
        Private Shared Async Sub ProcessUserReactionAddMessages(e As MessageReactionAddEventArgs)
            Await Analytics.AnalyticsProcessor.ProcessReactionAsync(e).ConfigureAwait(False)
        End Sub

        ''' <summary>
        ''' Displays information on the removed message reaction.
        ''' </summary>
        ''' <param name="e">Represents arguments for MessageReactionRemoveEventArgs event.</param>
        Private Shared Function HandleMessageReactionRemove(sender As DiscordClient, e As MessageReactionRemoveEventArgs) As Task
            Dim responseBuilderMessageReactionRemove = If(e.Message.Content Is Nothing,
                                                          String.Format(NoMessageCachedTemplate, "Reacted".PadRight(15), e.Channel.Name),
                                                          String.Format(LogFormat, "Reacted".PadRight(15), MGuild.Name, e.Channel.Name, e.User.Username, e.User.Id.ToString(), e.Emoji.GetDiscordName()))

            LogMessage(DiscordClientLogger, responseBuilderMessageReactionRemove)
            Return Task.CompletedTask
        End Function

        ' ReSharper disable once VBWarnings::BC42309
        ''' <summary>
        ''' Handles any errors that occur during the addition of a message reaction.
        ''' </summary>
        ''' <param name="e">The arguments for the <see cref="MessageReactionAddEventArgs"/> event.</param>
        ''' <param name="ex">The exception that was thrown.</param>
        ''' <remarks>
        ''' This method handles errors that occur during the processing of a message reaction add event.
        ''' It constructs an <see cref="ErrorDetails"/> object to encapsulate the error information, including the 
        ''' class name, method name, exception details, error message, and additional context about 
        ''' the message, emoji, and channel involved in the event.
        ''' Unlike some other methods, this method directly calls the <see cref="ReportIssue(ErrorDetails)"/> 
        ''' method with the created <see cref="ErrorDetails"/> object and does not use the 
        ''' <see cref="ErrorUtils.HandleExceptionMessage"/> method for error reporting. This approach is chosen to 
        ''' provide detailed and specific error reporting for message reaction add errors.
        ''' </remarks>
        Private Shared Sub HandleMessageReactionAddError(e As MessageReactionAddEventArgs, ex As Exception)
            Dim errorDetails As New ErrorDetails() With {
                    .ClassName = "BotInstance",
                    .MethodName = "HandleMessageReactionAddError",
                    .Exception = ex,
                    .ErrorMessage = $"An error occurred while processing the message reaction add event for Message ID: {e.Message.Id}",
                    .AdditionalInfo = $"Channel ID: {e.Channel.Id}, User ID: {e.User.Id}, Emoji: {e.Emoji.Name}"
                    }

            ReportIssue(errorDetails)
        End Sub
#End Region ' Reaction events

        ''' <summary>
        ''' Displays information on the update message.
        ''' </summary>
        ''' <param name="e">Represents arguments for MessageUpdateEventArgs event.</param>
        Private Shared Function HandleMessageUpdate(sender As DiscordClient, e As MessageUpdateEventArgs) As Task
            If IsPrivateChannel(e.Channel.Id) Then
                Return Task.CompletedTask
            End If

            Dim responseBuilderMessageUpdate = If(e.Message.Content Is Nothing,
                                                  String.Format(NoMessageCachedTemplate, "Updated".PadRight(15), e.Channel.Name),
                                                  String.Format(LogFormat, "Update".PadRight(15), MGuild.Name, e.Channel.Name, e.Author.Username, e.Author.Id.ToString(), e.Message.Content))

            LogMessage(DiscordClientLogger, responseBuilderMessageUpdate)
            Return Task.CompletedTask
        End Function

        ''' <summary>
        ''' Displays information that a command was executed successfully. 
        ''' </summary>
        ''' <param name="e">Represents arguments for Command​Executed event.</param>
        Private Shared Function HandleCommandsCommandExecuted(sender As CommandsNextExtension, e As CommandExecutionEventArgs) As Task
            If sender.Client.Logger.IsEnabled(LogLevel.Information) Then
                Dim responseBuilderCommandsCommandExecuted = String.Format(LogFormat, "Executed".PadRight(15), MGuild.Name, e.Context.Channel.Name, e.Context.User.Username, e.Context.User.Id.ToString(), e.Command.Name)
                sender.Client.Logger.LogInformation(BotEventId, "{responseBuilder}", responseBuilderCommandsCommandExecuted)
            End If

            Return Task.CompletedTask
        End Function

        ''' <summary>
        ''' Displays information that the client is ready.
        ''' Disabled WineFriday initialization.
        ''' </summary>
        ''' <param name="sender">The Discord client instance that raised the event.</param>
        ''' <param name="e">Represents arguments for the Ready event.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Private Shared Function HandleClientReady(sender As DiscordClient, e As ReadyEventArgs) As Task
            Const responseBuilderClientReady = "Connection handshake completed successfully. The client is now fully operational and ready to process requests."

            FourTwenty.Start()
            ' WineFriday.Start()
            DailyUserStatsTimer.Start()
            UserStatsHandler.WeeklyUserStatsTimer.Start()
            Analytics.WeeklyDashboardTimer.Start(sender)
            SeerrApi.SeerrNotificationMonitor.StartRecovery(sender)

            LogMessage(DiscordClientLogger, responseBuilderClientReady)

            Return Task.CompletedTask
        End Function

        ''' <summary>
        ''' Handles the creation of an invitation to a guild.
        ''' </summary>
        ''' <param name="sender">The Discord client instance that raised the event.</param>
        ''' <param name="e">An object containing information about the invite creation event.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>m>
        Private Shared Function HandleInviteCreate(sender As DiscordClient, e As InviteCreateEventArgs) As Task
            Dim responseBuilderInviteCreate = String.Format(LogFormat, "Invite".PadRight(15), MGuild.Name, e.Channel.Name, e.Guild.CurrentMember.Username, e.Guild.CurrentMember.Id.ToString(), $"https://discord.gg/{e.Invite.Code}")
            InviteCreatedHandler.HandleInviteCreated(e)

            LogMessage(DiscordClientLogger, responseBuilderInviteCreate)
            Return Task.CompletedTask
        End Function

        ''' <summary>
        ''' Handles an unknown event received from the Discord client.
        ''' </summary>
        ''' <param name="sender">The Discord client that triggered the event.</param>
        ''' <param name="e">The arguments containing information about the unknown event.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Private Shared Function HandleUnknownEvent(sender As DiscordClient, e As UnknownEventArgs) As Task
            Try
                Dim eventData = JObject.Parse(e.Json)
                Dim guildName As String = If(MGuild?.Name, "Unknown Guild")
                Dim channelName As String = If(GetDefaultTextChannel()?.Name, "Unknown Channel")
                Dim formattedJson = eventData.ToString()
                Dim responseBuilderUnknownEvent = String.Format(LogFormat, "Undocumented".PadRight(15), guildName, channelName, e.EventName, e.Json.Length.ToString(), $"```{formattedJson}```")

                Select Case e.EventName
                    Case "GUILD_AUDIT_LOG_ENTRY_CREATE"
                        HandleGuildAuditLogEntryCreate(eventData)
                    Case Else
                        SendDebugMessage(responseBuilderUnknownEvent)
                        LogMessage(DiscordClientLogger, responseBuilderUnknownEvent, LogLevel.Warning)
                End Select
            Catch ex As Exception
                LogMessage(DiscordClientLogger, $"Error in HandleUnknownEvent: {ex.Message}", LogLevel.Error)
            End Try

            Return Task.CompletedTask
        End Function

        ''' <summary>
        ''' Handles the creation of a guild audit log entry.
        ''' </summary>
        ''' <param name="eventData">The event data containing information about the audit log entry.</param>
        Private Shared Sub HandleGuildAuditLogEntryCreate(eventData As JToken)
            Try
                Dim userId = If(eventData.SelectToken("user_id")?.ToString(), "Unknown User")
                Dim targetId = If(eventData.SelectToken("target_id")?.ToString(), "No Target")
                Dim actionTypeToken = eventData.SelectToken("action_type")

                If actionTypeToken Is Nothing Then Exit Sub
                Dim actionType = Convert.ToInt32(actionTypeToken)

                Dim responseBuilderGuildAuditLogEntryCreate As String
                Dim guildName = If(MGuild?.Name, "Unknown Guild")
                Dim channelName = If(GetDefaultTextChannel()?.Name, "Unknown Channel")

                Select Case actionType
                    Case 11
                        Dim oldTopic = If(eventData.SelectToken("changes[0].old_value")?.ToString(), "None")
                        Dim newTopic = If(eventData.SelectToken("changes[0].new_value")?.ToString(), "None")
                        Dim actionDescription = $"Topic changed from '{oldTopic}' to '{newTopic}'"
                        responseBuilderGuildAuditLogEntryCreate = String.Format(LogFormat, "Audit".PadRight(15), guildName, channelName, userId, targetId, actionDescription)
                    Case Else
                        responseBuilderGuildAuditLogEntryCreate = String.Format(LogFormat, "Audit".PadRight(15), guildName, channelName, userId, targetId, $"Action Type {actionType}")
                End Select

                LogMessage(DiscordClientLogger, responseBuilderGuildAuditLogEntryCreate, LogLevel.Warning)
            Catch ex As Exception
                LogMessage(DiscordClientLogger, $"Error in HandleGuildAuditLogEntryCreate: {ex.Message}", LogLevel.Error)
            End Try
        End Sub

        ''' <summary>
        ''' Handles the event when a user's presence is updated in the Discord server.
        ''' </summary>
        ''' <param name="sender">The Discord client that raised the event.</param>
        ''' <param name="e">The event arguments containing information about the presence update.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Private Shared Function HandlePresenceUpdated(sender As DiscordClient, e As PresenceUpdateEventArgs) As Task
            Dim presence = $"{GetPresenceStatus(e.PresenceBefore)} -> {GetPresenceStatus(e.PresenceAfter)}"
            Dim responseBuilderPresenceUpdated = String.Format(LogFormat, "Presence".PadRight(15), MGuild.Name, GetDefaultTextChannel().Name, e.User.Username, e.User.Id.ToString(), presence)

            LogMessage(DiscordClientLogger, responseBuilderPresenceUpdated)
            Return Task.CompletedTask
        End Function

        ''' <summary>
        ''' Handles the event when a heartbeat is received from the Discord server.
        ''' </summary>
        ''' <param name="sender">The Discord client that raised the event.</param>
        ''' <param name="e">The event arguments containing information about the heartbeat.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Private Shared Function HandleHeartbeat(sender As DiscordClient, e As HeartbeatEventArgs) As Task
            Dim timeStamp As DateTimeOffset = If(e.Timestamp = DateTimeOffset.MinValue, DateTimeOffset.MinValue, e.Timestamp)
            Dim guildName = If(MGuild IsNot Nothing AndAlso MGuild.Name IsNot Nothing, MGuild.Name, String.Empty)
            Dim channelName = If(MGuild IsNot Nothing AndAlso GetDefaultTextChannel().Name IsNot Nothing, GetDefaultTextChannel().Name, String.Empty)
            Dim responseBuilderHeartbeat = String.Format(LogFormat, "Heartbeat".PadRight(15), guildName, channelName, e.Ping.ToString(), timeStamp.ToString(), "Heart's still thumping!")

            LogMessage(DiscordClientLogger, responseBuilderHeartbeat)
            Return Task.CompletedTask
        End Function
#End Region ' Event Handlers

#Region " Helpers "

        ''' <summary>
        ''' Try's to get a <see cref="DiscordMember">DiscordMember</see> of the parsed event instance.
        ''' </summary>
        ''' <param name="id">Represents arguments for DiscordMember id.</param>
        ''' <returns>A <b>DiscordMember</b> if successful, otherwise <b>nothing</b>.</returns>
        Friend Shared Async Function GetDiscordMemberAsync(id As ULong) As Task(Of DiscordMember)
            Dim member As DiscordMember = Await MGuild.GetMemberAsync(id).ConfigureAwait(False)
            Return member
        End Function

        ''' <summary>
        ''' Gets the first <see cref="DiscordChannel">DiscordChannel</see> returned by the <see cref="MClient">MClient</see> dictionary of guilds that this client is in. 
        ''' </summary>
        ''' <returns>A <b>DiscordChannel</b> if successful, otherwise <b>nothing</b>.</returns>
        Friend Shared Function GetDefaultTextChannel() As DiscordChannel
            If MGuild Is Nothing Then
                Dim formattedMessage = $"{StandardTimeFormat} {GuildNullErrorMessage}"
                LogMessage(DiscordClientLogger, formattedMessage)
                Return Nothing
            End If
            Return MGuild.GetDefaultChannel()
        End Function

        ''' <summary>
        ''' Gets the debug text channel from the Discord guild.
        ''' </summary>
        ''' <returns>The debug text channel if successful, otherwise <see langword="Nothing"/>.</returns>
        Friend Shared Function GetDebugTextChannel() As DiscordChannel
            If MGuild Is Nothing Then
                Dim formattedMessage = $"{StandardTimeFormat} {GuildNullErrorMessage}"
                LogMessage(DiscordClientLogger, formattedMessage)
                Return Nothing
            End If
            Return MGuild.GetChannel(DebugChannelId)
        End Function

        ''' <summary>
        ''' Checks if a channel is a private channel.
        ''' </summary>
        ''' <param name="channelId">The ID of the channel to check.</param>
        ''' <returns>True if the channel is a private channel, otherwise false.</returns>
        Private Shared Function IsPrivateChannel(channelId As ULong) As Boolean
            Return channelId = PrivateChannel
        End Function

        ''' <summary>
        ''' Checks if a message is a command message.
        ''' </summary>
        ''' <param name="messageContent">The content of the message to check.</param>
        ''' <returns>True if the message is a command message (starts with '.'), otherwise false.</returns>
        Private Shared Function IsCommandMessage(messageContent As String) As Boolean
            Return IsMatch(messageContent, DotStartPattern)
        End Function

        ''' <summary>
        ''' Gets the display name of the owner.
        ''' </summary>
        ''' <param name="ownerId">The owner's ID.</param>
        Private Shared Function GetOwnerDisplayName(ownerId As ULong) As String
            Dim ownerName = _guildMemberInfo.FirstOrDefault(Function(m) m.Id = ownerId).DisplayName
            If ownerName IsNot Nothing Then
                Return "@" & ownerName
            End If
            Return Nothing
        End Function

        ''' <summary>
        ''' Gets the display names of the members.
        ''' </summary>
        ''' <param name="ownerId">The owner's ID.</param>
        ''' <param name="ownerDisplayName">The owner's display name.</param>
        Private Shared Function GetMembersDisplayNames(ownerId As ULong, ownerDisplayName As String) As String
            Return String.Join(",", _guildMemberInfo.Select(Function(m) If(m.Id = ownerId, ownerDisplayName, m.DisplayName)))
        End Function

        ''' <summary>
        ''' Gets the formatted presence status of a Discord member.
        ''' </summary>
        ''' <param name="presence">The DiscordPresence object representing the member's presence.</param>
        ''' <returns>A string representing the presence status with associated activities, if any.</returns>
        Private Shared Function GetPresenceStatus(presence As DiscordPresence) As String
            If presence Is Nothing Then
                Return "None"
            End If

            Dim status = presence.Status.ToString()
            Dim activities = String.Join(", ", presence.Activities.Select(Function(a) a.Name))
            Return $"{status} ({If(activities, "no activities")})"
        End Function

        ''' <summary>
        ''' Sends a debug message to a specific channel. If the message exceeds 2000 characters, 
        ''' it prepends a notice about truncation and adjusts the message to fit within 2000 characters before sending.
        ''' </summary>
        ''' <param name="message">The message to send.</param>
        ''' <param name="className">Optional. The name of the class to prepend to the message.</param>
        Friend Shared Async Sub SendDebugMessage(message As String, Optional className As String = Nothing)
            If String.IsNullOrWhiteSpace(message) OrElse IsJsonPayload(message) Then Return

            Const maxMessageLength = 2000
            Const notice = "**Notice: Message truncated due to length.** "

            Dim debugChannel = GetDebugTextChannel()
            If debugChannel IsNot Nothing Then
                Dim fullMessage As String = GetFullMessage(message, className)
                Dim messageToSend As String = GetTruncatedMessageIfNeeded(fullMessage, maxMessageLength, notice)
                Await MessageSender.SendMessageToChannelAsync("BotInstance", debugChannel, messageToSend).ConfigureAwait(False)
            End If
        End Sub

        ''' <summary>
        ''' Determines whether the given message is a JSON payload.
        ''' </summary>
        ''' <param name="message">The input string to check.</param>
        ''' <returns>
        ''' <c>True</c> if the message starts with '{' or '[' indicating a JSON object or array; otherwise, <c>False</c>.
        ''' </returns>
        Private Shared Function IsJsonPayload(message As String) As Boolean
            Dim trimmed = message.Trim()
            Return trimmed.StartsWith("{"c) OrElse trimmed.StartsWith("["c)
        End Function

        ''' <summary>
        ''' Appends the class name to the message if it is not null or empty.
        ''' </summary>
        ''' <param name="message">The message to send.</param>
        ''' <param name="className">Optional. The name of the class to prepend to the message.</param>
        ''' <returns>The full message with the class name prepended if it is not null or empty.</returns>
        Private Shared Function GetFullMessage(message As String, Optional className As String = Nothing) As String
            If String.IsNullOrEmpty(className) Then
                Return message
            Else
                Return $"**{className}**{Environment.NewLine}{message}"
            End If
        End Function

        ''' <summary>
        ''' Truncates the message if it exceeds the maximum length and prepends a notice.
        ''' </summary>
        ''' <param name="message">The original message.</param>
        ''' <param name="maxMessageLength">The maximum allowed length of the message.</param>
        ''' <param name="notice">The notice to prepend if the message is truncated.</param>
        ''' <returns>The original or truncated message.</returns>
        Private Shared Function GetTruncatedMessageIfNeeded(message As String, maxMessageLength As Integer, notice As String) As String
            If message.Length > maxMessageLength Then
                Dim maxLength As Integer = maxMessageLength - notice.Length
                Dim messageFragment As String = message.Substring(0, maxLength)
                Return String.Concat(notice, messageFragment)
            Else
                Return message
            End If
        End Function

        ''' <summary>
        ''' Logs information about the message deletion event.
        ''' </summary>
        ''' <param name="logger">The logger instance.</param>
        ''' <param name="responseMessage">The response message.</param>
        ''' <param name="level">The severity of the message to log.</param>
        Private Shared Sub LogMessage(Of T)(logger As ILogger(Of T), responseMessage As String, Optional level As LogLevel = LogLevel.Information)
            Select Case level
                Case LogLevel.Information, LogLevel.Debug, LogLevel.Warning, LogLevel.Error, LogLevel.Critical
                    If logger.IsEnabled(level) Then
                        logger.Log(level, BotEventId, "{responseMessage}", responseMessage)
                    End If
                Case Else
                    If logger.IsEnabled(LogLevel.Error) Then
                        logger.LogError(BotEventId, "Invalid log level: {level}", level)
                    End If
            End Select
        End Sub
#End Region ' Helper functions

    End Class
End Namespace


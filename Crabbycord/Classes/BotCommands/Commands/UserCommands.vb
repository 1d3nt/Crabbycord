Imports System.Globalization
Imports Crabbycord.Classes.BotOutput.BirthdaysHandler
Imports Crabbycord.Classes.Analytics
Imports Crabbycord.Classes.BotCommands.UtilityCommands.DiscordChannelTopics
Imports Crabbycord.Classes.BotCommands.UtilityCommands.LegacyMemes
Imports Crabbycord.Classes.BotCommands.UtilityCommands.MemberUtilities
Imports Crabbycord.Classes.BotCommands.UtilityCommands.ServiceStatus.DiscordServiceStatus
Imports Crabbycord.Classes.BotCommands.UtilityCommands.WebSearchUtilities
Imports Crabbycord.Classes.BotOutput
Imports Crabbycord.Classes.BotOutput.RepostedLinksService
Imports Crabbycord.Classes.BotOutput.RepostedLinksService.Classes
Imports Crabbycord.Classes.BotOutput.UserLastMessageHandler
Imports Crabbycord.Classes.BotOutput.UserStatsHandler
Imports Crabbycord.Classes.CheapShark
Imports Crabbycord.Classes.MovieInformation
Imports Crabbycord.Classes.PlexApiHandler
Imports Crabbycord.Classes.TwitchApi
Imports DSharpPlus.CommandsNext.Attributes

Namespace Classes.BotCommands.Commands

    ''' <summary>
    ''' Represents a collection of user commands for the Discord bot.
    ''' </summary>
    ''' <remarks>
    ''' This class is responsible for handling various commands that can be triggered by users within the Discord server.
    ''' It extends the functionality of the DSharpPlus <see cref="BaseCommandModule"/>, allowing the bot to respond to specific commands.
    ''' </remarks>
    ''' <example>
    ''' Example usage:
    ''' <code>
    ''' .ping   ' Displays the bot's latency to the Discord API server.
    ''' .whois  ' Displays information about a specified user.
    ''' </code>
    ''' </example>
    ''' <seealso cref="AdminCommands"/>
    ''' <seealso cref="SlashCommands"/>
    Public Class UserCommands
        Inherits BaseCommandModule

        ''' <summary>
        ''' The last meme trigger used.
        ''' </summary>
        Friend Shared LastMeme As String = String.Empty

        ''' <summary>
        ''' The instance of <see cref="UtilityCommands.LegacyMemes.CreateDiscordMeme"/>
        ''' </summary>
        Private Shared _createDiscordMeme As CreateDiscordMeme

        ''' <summary>
        ''' A shared read-only property that represents a collection of buttons.
        ''' Each button is identified by a GUID and associated with a Date.
        ''' </summary>
        ''' <returns>
        ''' Returns a Dictionary where the key is a Guid representing the button's unique identifier 
        ''' and the value is a Date associated with the button.
        ''' </returns>
        Private Shared ReadOnly Property DiscordButtons As New Dictionary(Of Guid, Date)

        ''' <summary>
        ''' Represents a button that can be pressed. Adds a button component to a Discord message and sends it as a response to a command context.
        ''' </summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("button"), Description("Represents a button that can be pressed.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function SomeButton(commandContext As CommandContext) As Task
            Dim buttonId = Guid.NewGuid()
            DiscordButtons.Add(buttonId, Date.UtcNow)

            Dim discordButton = New DiscordButtonComponent(ButtonStyle.Primary, buttonId.ToString(), "PRESS ME!!")
            Dim messageBuilder = New DiscordMessageBuilder With {
                        .Content = "I'm not really sure how we can make use of this yet?"
                    }

            messageBuilder.AddComponents(discordButton)
            Await commandContext.RespondAsync(messageBuilder).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Searches YouTube using its API and creates a playlist of URLs and information. The number of items returned is based on the 'number' parameter.
        ''' </summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <param name="number">Represents the number of items to retrieve for the playlist.</param>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("playlist"), Description("Searches YouTube using its API and creates a playlist of URLs and information. The number of items returned is based on the 'number' parameter.")>
        <Aliases("pl", "play")>
        <Cooldown(2, 60, CooldownBucketType.User)>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function YouTubePlayList(commandContext As CommandContext, <Description("The number of videos to include in the playlist.")> number As Integer) As Task
            Dim resource = number
            Dim message = "I guess you are just plain stupid?"

            If Not resource > YouTubeResources.Count() Then
                message = YouTubeResources(resource - 1).ResourceUrl
            End If

            Await commandContext.RespondAsync(message).ConfigureAwait(False)
        End Function

        ''' <summary>This message is used to query information about particular user.</summary>
        ''' <param name="CommandContext">Represents a context in which a command is executed.</param>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("whois"), Description("To display information about a user, type: .whois @user")>
        <Aliases("w")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function DiscordMemberWhois(commandContext As CommandContext, Optional discordMember As DiscordMember = Nothing) As Task
            If Not commandContext.IsBotBlackList() Then
                Dim memberQuery = New DiscordMemberQuery(commandContext, discordMember)
                Dim response = Await memberQuery.RequestMemberData().ConfigureAwait(False)

                Await commandContext.RespondAsync(embed:=response).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Retrieves information using the OMDb API to obtain movie details.
        ''' </summary>
        ''' <param name="commandContext">Represents the context in which a command is executed.</param>
        ''' <param name="remainingText">Movie title or search query.</param>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("movie"), Description("Uses the OMDb API to retrieve movie information.")>
        <Aliases("m", "film", "f")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function RetrieveMovieInformation(commandContext As CommandContext, <RemainingText, Description("Specifies that the command argument takes the rest of the input without parsing.")> remainingText As String) As Task
            If Not commandContext.IsBotBlackList() Then
                Dim omdbApiKey = AppConfig.BotConfiguration.OmdbApiKey
                Dim plexApiKey = AppConfig.BotConfiguration.PlexApiKey
                Dim plexServerUrl = AppConfig.BotConfiguration.PlexServerBaseUrl
                Dim omdbApiHandler = New OmdbApiHandler(omdbApiKey, remainingText, plexApiKey, plexServerUrl)
                Dim movieDataEmbed As DiscordEmbedBuilder = Await omdbApiHandler.RetrieveMovieDataFromApi().ConfigureAwait(False)

                If movieDataEmbed Is Nothing Then
                    Await commandContext.RespondAsync("The requested movie could not be found in the Open Movie Database.").ConfigureAwait(False)
                Else
                    Await commandContext.RespondAsync(embed:=movieDataEmbed).ConfigureAwait(False)
                End If
            End If
        End Function

#Region " Plex Media "

        ''' <summary>
        ''' Retrieves information using the Plex API to obtain media details.
        ''' </summary>
        ''' <param name="commandContext">Represents the context in which a command is executed.</param>
        ''' <param name="remainingText">Media title or search query.</param>
        ''' 
        ''' <returns>A Task representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("plex"), Description("Uses the Plex API to retrieve media information.")>
        <Aliases("pm", "media", "library", "plexinfo", "plexsearch", "plexmedia")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function RetrievePlexMediaInformation(commandContext As CommandContext, <RemainingText, Description("Specifies that the command argument takes the rest of the input without parsing.")> remainingText As String) As Task
            If Not commandContext.IsBotBlackList() Then
                Dim plexServerUrl = AppConfig.BotConfiguration.PlexServerBaseUrl
                Dim plexApiKey = AppConfig.BotConfiguration.PlexApiKey
                Dim plexApiHandler = New PlexService(plexServerUrl, plexApiKey, remainingText)
                Dim mediaEmbed As DiscordEmbedBuilder = Await plexApiHandler.RetrieveMovieDataFromApi().ConfigureAwait(False)
                If mediaEmbed Is Nothing Then
                    Await commandContext.RespondAsync("No matching title was found in Plex.").ConfigureAwait(False)
                Else
                    Await commandContext.RespondAsync(embed:=mediaEmbed).ConfigureAwait(False)
                End If
            End If
        End Function

        ''' <summary>
        ''' Displays the top movies from the Plex library based on play statistics.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed, providing access to the user, channel, and other details.</param>
        ''' <returns>
        ''' A <see cref="Task"/> representing the asynchronous operation. Responds with a Discord embed containing the top movies or a message if no stats are found.
        ''' </returns>
        ''' <remarks>
        ''' This command interacts with the Tautulli API to fetch and display the most-played movies in the Plex library.
        ''' </remarks>
        <UsedImplicitly>
        <Command("topmovies"), Description("Displays the top movies from the Plex library based on play statistics.")>
        <Aliases("tm")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ShowTopMovies(commandContext As CommandContext) As Task
            If Not commandContext.IsBotBlackList() Then
                Dim tautulliBaseUrl = AppConfig.BotConfiguration.TautulliBaseUrlBaseUrl
                Dim tautulliApiKey = AppConfig.BotConfiguration.TautulliApiKey

                Dim service As New PlexTopMoviesService(tautulliBaseUrl, tautulliApiKey)
                Dim embed = Await service.GetTopMoviesEmbedAsync(commandContext).ConfigureAwait(False)

                If embed Is Nothing Then
                    Await commandContext.RespondAsync("Tautulli could not provide movie stats. Please try again later.").ConfigureAwait(False)
                    Return
                End If

                Await commandContext.RespondAsync(embed:=embed).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Displays the top TV shows from the Plex library based on play statistics.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed, providing access to the user, channel, and other details.</param>
        ''' <returns>
        ''' A <see cref="Task"/> representing the asynchronous operation. Responds with a Discord embed containing the top TV shows or a message if no stats are found.
        ''' </returns>
        ''' <remarks>
        ''' This command interacts with the Tautulli API to fetch and display the most-played TV shows in the Plex library.
        ''' </remarks>
        <UsedImplicitly>
        <Command("toptv"), Description("Displays the top TV shows from the Plex library based on play statistics.")>
        <Aliases("ttv")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ShowTopTvShows(commandContext As CommandContext) As Task
            If Not commandContext.IsBotBlackList() Then
                Dim tautulliBaseUrl = AppConfig.BotConfiguration.TautulliBaseUrlBaseUrl
                Dim tautulliApiKey = AppConfig.BotConfiguration.TautulliApiKey

                Dim service As New PlexTopTvShowsService(tautulliBaseUrl, tautulliApiKey)
                Dim embed = Await service.GetTopTvEmbedAsync(commandContext).ConfigureAwait(False)

                If embed Is Nothing Then
                    Await commandContext.RespondAsync("Tautulli could not provide TV stats. Please try again later.").ConfigureAwait(False)
                    Return
                End If

                Await commandContext.RespondAsync(embed:=embed).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Displays a list of recently added movies from the Plex library.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed, providing access to the user, channel, and other details.</param>
        ''' <returns>
        ''' A <see cref="Task"/> representing the asynchronous operation. Responds with a Discord embed containing the recently added movies.
        ''' </returns>
        ''' <remarks>
        ''' This command interacts with the Tautulli API to fetch and display the most recently added movies in the Plex library.
        ''' </remarks>
        <UsedImplicitly>
        <Command("recentlyadded"), Description("Displays a list of recently added movies from the Plex library.")>
        <Aliases("ra", "recent")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ShowRecentlyAdded(commandContext As CommandContext) As Task
            If Not commandContext.IsBotBlackList() Then
                Dim tautulliBaseUrl = AppConfig.BotConfiguration.TautulliBaseUrlBaseUrl
                Dim tautulliApiKey = AppConfig.BotConfiguration.TautulliApiKey

                Dim service As New PlexMostRecentMovies(tautulliBaseUrl, tautulliApiKey)

                Dim data = Await service.FetchRecentMoviesDataAsync().ConfigureAwait(False)
                Dim rows = PlexMostRecentMovies.ParseRecentMoviesData(data)
                Dim embed = PlexMostRecentMovies.BuildSingleListEmbed(rows, commandContext)
                If embed Is Nothing Then
                    Await commandContext.RespondAsync("Tautulli could not provide recent movies. Please try again later.").ConfigureAwait(False)
                    Return
                End If

                Await commandContext.RespondAsync(embed:=embed).ConfigureAwait(False)
            End If
        End Function
#End Region ' Plex Media

        ''' <summary>
        ''' Retrieves information using the Twitch API to obtain game details.
        ''' </summary>
        ''' <param name="commandContext">Represents the context in which a command is executed.</param>
        ''' <param name="remainingText">Game title or search query.</param>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("game"), Description("Uses the Twitch API to retrieve game information.")>
        <Aliases("g", "videogame", "vg")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function RetrieveGameInformation(commandContext As CommandContext, <RemainingText, Description("Specifies that the command argument takes the rest of the input without parsing.")> remainingText As String) As Task
            If Not commandContext.IsBotBlackList() Then
                Dim twitchClientId = AppConfig.BotConfiguration.TwitchClientId
                Dim twitchApiKey = AppConfig.BotConfiguration.TwitchApiKey
                Dim twitchService = New TwitchService(twitchClientId, twitchApiKey)
                Dim gameDataEmbed As DiscordEmbedBuilder = Await twitchService.StartAsync(remainingText).ConfigureAwait(False)
                If gameDataEmbed Is Nothing Then
                    Await commandContext.RespondAsync("The requested game could not be found in the library.").ConfigureAwait(False)
                Else
                    Await commandContext.RespondAsync(embed:=gameDataEmbed).ConfigureAwait(False)
                End If
            End If
        End Function

        ''' <summary>
        ''' Retrieves and displays the latency between the bot and the Discord API servers.
        ''' </summary>
        ''' <param name="commandContext">The context of the command message.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("ping"), Description("Displays the bot's latency to the Discord API server.")>
        <Aliases("p")>
        <Cooldown(3, 60, CooldownBucketType.User)>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function PingAsync(commandContext As CommandContext) As Task
            Dim statusDataEmbed = Await DiscordStatus.GetDiscordStatusAsync.ConfigureAwait(False)

            If statusDataEmbed IsNot Nothing Then
                Await commandContext.RespondAsync(embed:=statusDataEmbed).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Retrieves and displays the current top Steam deal.
        ''' </summary>
        ''' <param name="commandContext">The context of the command message.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("deal"), Description("Displays the current top Steam deal.")>
        <Aliases("d")>
        <Cooldown(3, 60, CooldownBucketType.User)>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ShowDeal(commandContext As CommandContext) As Task
            Dim embed = Await SteamApiHandler.RetrieveTopDeal().ConfigureAwait(False)

            If embed Is Nothing Then
                Await commandContext.RespondAsync("No deals found right now.").ConfigureAwait(False)
            Else
                Await commandContext.RespondAsync(embed:=embed).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Posts the current daily activity standings as a PNG in the invoking channel.
        ''' </summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("dailystats"), Description("Displays the current, live user activity standings for today.")>
        <Aliases("ds")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function DisplayLiveDailyStats(commandContext As CommandContext) As Task
            Dim commandFailed = False
            Dim errorMessage As String = String.Empty

            Try
                If Not Await UserStatsCooldown.TryBeginAsync(commandContext, isWeekly:=False).ConfigureAwait(False) Then Return
                Using typing As New UserStatsTyping(commandContext.Channel)
                    Dim statsResult = Await UserStatsRetrievalService.GetAllUserStatsAsync().ConfigureAwait(False)
                    If statsResult?.Rows Is Nothing OrElse statsResult.Rows.Count = 0 Then
                        Await commandContext.RespondAsync("No activity has been logged for today yet! Start chatting to claim the top spot.").ConfigureAwait(False)
                        Exit Function
                    End If

                    Await UserStatsImageSender.SendAsync(commandContext.Channel, statsResult.Rows, isWeekly:=False, isLive:=True).ConfigureAwait(False)
                End Using
            Catch ex As Exception
                commandFailed = True
                errorMessage = ex.Message
            End Try

            If commandFailed Then
                Logger.WriteErrorToConsole($"Error executing dailystats command: {errorMessage}")
                Await commandContext.RespondAsync("⚠️ Unable to fetch live stats right now. Please try again shortly.").ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Posts the current weekly standings as a PNG without declaring a final winner.
        ''' </summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("weeklystats"), Description("Displays the cumulative user activity leaderboard for the current week.")>
        <Aliases("ws")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function DisplayWeeklyStatsAsync(commandContext As CommandContext) As Task
            Dim processFailed As Boolean = False

            Try

                If Not Await UserStatsCooldown.TryBeginAsync(commandContext, isWeekly:=True).ConfigureAwait(False) Then Return
                Using typing As New UserStatsTyping(commandContext.Channel)
                    Dim statsResult = Await UserStatsRetrievalService.GetWeeklyUserStatsAsync().ConfigureAwait(False)

                    If statsResult?.Rows Is Nothing OrElse statsResult.Rows.Count = 0 Then
                        Await commandContext.RespondAsync("❌ No user activity data recorded for this week yet!").ConfigureAwait(False)
                        Exit Function
                    End If

                    Await UserStatsImageSender.SendAsync(commandContext.Channel, statsResult.Rows, isWeekly:=True, isLive:=True).ConfigureAwait(False)
                End Using
            Catch ex As Exception
                Logger.WriteErrorToConsole("Error executing weeklystats command", ex)
                processFailed = True
            End Try

            If processFailed Then
                Await commandContext.RespondAsync("⚠️ An error occurred while generating the weekly leaderboard.").ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Sets the channel's topic in which the execution was triggered.
        ''' </summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <param name="newTopic">The channel's new topic.</param>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("topic"), Description("To change the channel's topic type: .topic <message>")>
        <Aliases("t")>
        <Cooldown(2, 180, CooldownBucketType.Guild)>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function SetChannelTopic(commandContext As CommandContext, <RemainingText, Description("Indicates that the command argument takes the rest of the input without parsing.")> newTopic As String) As Task
            If Not commandContext.IsBotBlackList() Then
                Dim topicChanger = New TopicChanger(commandContext)
                topicChanger.ChangeChannelTopic(newTopic)
                Await Task.CompletedTask.ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Uses wikis in built search engine to search for a related page.
        ''' </summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <param name="search">The search query.</param>
        ''' <returns>A basic search string is simply the topic you are interested in reading about.</returns>
        <UsedImplicitly>
        <Command("wiki"), Description("A basic search string is simply the topic you are interested in reading about.")>
        <Cooldown(2, 30, CooldownBucketType.User)>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function Wikipedia(commandContext As CommandContext, <RemainingText, Description("Indicates that the command argument takes the rest of the input without parsing.")> search As String) As Task
            If Not commandContext.IsBotBlackList() Then
                Dim wikipediaSearch As New WikipediaUtility(search)
                Dim result = Await wikipediaSearch.RequestWikipediaSearch().ConfigureAwait(False)

                If Not String.IsNullOrWhiteSpace(result) Then
                    Await commandContext.RespondAsync(result).ConfigureAwait(False)
                End If
            End If
        End Function

        ''' <summary>Summons a user from the channel.</summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <param name="member">Represents a Discord guild member.</param>
        <UsedImplicitly>
        <Command("summon"), Description("The magistrate summoned Richy to attend narcotics anonymous")>
        <Aliases("s")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function SummonDiscordMember(commandContext As CommandContext, <Description("Represents a Discord member.")> member As DiscordMember) As Task
            If Not commandContext.IsBotBlackList() Then
                Dim message = $"**{member.Mention} {member.Mention} {member.Mention} {member.Mention} {member.Mention} {member.Mention} COME TO ME**"
                Await commandContext.RespondAsync(message).ConfigureAwait(False)
                Await commandContext.Member.SendMessageAsync("").ConfigureAwait(false)
            End If
        End Function

        ''' <summary>Sends a message to the default channel.</summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <param name="remainingText">Indicates that the command argument takes the rest of the input without parsing.</param>
        <UsedImplicitly>
        <Command("speak"), Description("Sends a message to the default channel. This command needs to be used in direct messages."), Hidden()>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function PrivateBotSpeak(commandContext As CommandContext, <RemainingText, Description("Indicates that the command argument takes the rest of the input without parsing.")> remainingText As String) As Task
            Dim channel = BotInstance.GetDefaultTextChannel()

            If channel IsNot Nothing Then
                If Not commandContext.User.IsBot Then
                    Dim query = remainingText
                    Await channel.SendMessageAsync(query).ConfigureAwait(False)
                End If
            End If
        End Function

        ''' <summary>
        ''' Grants or revokes a role for a specified member in the guild.
        ''' </summary>
        ''' <param name="commandContext">The command context containing information about the command invocation.</param>
        ''' <param name="action">Specifies the action to perform on the role. Use "grant" to grant the role and "revoke" to revoke it.</param>
        ''' <param name="targetMember">The member to add or remove the role for.</param>
        ''' <param name="targetRole">The role to grant or revoke.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("role"), Description("Gives someone the test role")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ChangeRole(commandContext As CommandContext, action As String, targetMember As DiscordMember, targetRole As DiscordRole) As Task
            If commandContext.IsBotCreatorOrGuildOwner() Then
                Dim actionToLower = action.ToLower()

                Select Case actionToLower
                    Case "grant"
                        Await targetMember.GrantRoleAsync(targetRole, $"Added by {commandContext.User.Username} ({commandContext.User.Id})").ConfigureAwait(False)
                        Await commandContext.RespondAsync($"{targetMember.DisplayName} has been granted the role {targetRole.Name}").ConfigureAwait(False)
                    Case "revoke"
                        Await targetMember.RevokeRoleAsync(targetRole, $"Revoked by {commandContext.User.Username} ({commandContext.User.Id})").ConfigureAwait(False)
                        Await commandContext.RespondAsync($"The role {targetRole.Name} has been revoked from {targetMember.DisplayName}").ConfigureAwait(False)
                    Case Else
                        Await commandContext.RespondAsync("Invalid action. Please specify.ConfigureAwait(False) 'grant' or 'revoke'.").ConfigureAwait(False)
                End Select
            End If
        End Function

        ''' <summary>
        ''' Gets the last message a Discord member spoke.
        ''' </summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <param name="member">Represents a Discord guild member.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("lastspoke"), Description("Allows the last message that a user spoke to be recalled.")>
        <Aliases("ls")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function UserLastSpoke(commandContext As CommandContext, <Description("Represents a Discord member.")> member As DiscordMember) As Task
            If Not commandContext.IsBotBlackList() Then
                Dim message As String
                Dim success = Await UserLastMessageTracker.CheckDatabaseExistenceAsync().ConfigureAwait(False)

                If success Then
                    Dim lastMessage = Await UserLastMessageTracker.GetLastMessageForMember(member.Username).ConfigureAwait(False)

                    If lastMessage IsNot Nothing Then
                        message = $"{member.Mention} was last seen in {MessageLinkUrl}{lastMessage.PreviousDiscordMessageUrl} on {lastMessage.DateTime} saying: {lastMessage.MessageContent}"
                    Else
                        message = $"No record has been recorded for **{member.DisplayName}**"
                    End If
                Else
                    message = "Failed to create the database."
                End If

                Await commandContext.RespondAsync(message).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Saves or removes the invoking Discord member's birthday, or lists upcoming birthdays for the current guild.
        ''' </summary>
        ''' <param name="commandContext">Represents the context in which the birthday command is executed.</param>
        ''' <param name="action">The birthday action to perform. Use <c>add</c>, <c>del</c>, or <c>list</c>. Omit it to display usage instructions.</param>
        ''' <param name="birthday">The date of birth in <c>dd/MM/yyyy</c> format when adding a birthday. Omit it for <c>del</c> and <c>list</c>.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("birthday"), Description("Save, remove, or list birthdays with .birthday add, .birthday del, or .birthday list.")>
        <RequireGuild>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ManageBirthdayAsync(commandContext As CommandContext, Optional action As String = "", Optional birthday As String = "") As Task
            If commandContext.IsBotBlackList() Then
                Return
            End If

            Dim response As String
            Dim member = commandContext.Member

            Try
                Select Case action.ToLowerInvariant()
                    Case "add"
                        Dim birthDate As Date
                        If Not Date.TryParseExact(birthday, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, birthDate) OrElse birthDate > Date.Today Then
                            response = "Enter your date of birth as dd/MM/yyyy."
                        ElseIf Await BirthdayDatabaseHandler.AddBirthdayAsync(member.Id, member.DisplayName, birthDate).ConfigureAwait(False) Then
                            response = "Your birthday has been saved."
                        Else
                            response = "You already have a birthday saved. Use .birthday del before adding another."
                        End If
                    Case "del"
                        If birthday.Length <> 0 Then
                            response = "Use .birthday del."
                        ElseIf Await BirthdayDatabaseHandler.DeleteBirthdayAsync(member.Id).ConfigureAwait(False) Then
                            response = "Your birthday has been removed."
                        Else
                            response = "You don't have a birthday saved."
                        End If
                    Case "list"
                        If birthday.Length <> 0 Then
                            response = "Use .birthday list."
                        Else
                            Await BirthdayListPresenter.DisplayAsync(commandContext).ConfigureAwait(False)
                            Return
                        End If
                    Case Else
                        response = "Use .birthday add dd/MM/yyyy, .birthday del, or .birthday list."
                End Select
            Catch ex As Exception
                Logger.WriteErrorToConsole("Failed to process a birthday command.", ex)
                response = "I couldn't complete that birthday command. Try again later."
            End Try

            Await commandContext.RespondAsync(response).ConfigureAwait(False)
        End Function

        ''' <summary>Saves a link to an image that can be associated with a user saved meme.</summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <param name="command">The command identifier to be associated with the saved image.</param>
        ''' <param name="remainingText">The link the image is hosted from.</param>
        <UsedImplicitly>
        <Command("meme"), Description("Saves a link to a image that can be associated with a user saved meme.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function MemeOptions(commandContext As CommandContext, command As String,
                                   <RemainingText,
                                   Description("Indicates that the command argument takes the rest of the input without parsing.")> remainingText As String) As Task

            If commandContext.IsBotBlackList() Then
                Exit Function
            End If

            Select Case command
                Case "add"
                    Dim message = commandContext.Message
                    Dim output = AddDiscordMeme.AddMeme(commandContext, remainingText)

                    Await commandContext.Channel.DeleteMessageAsync(message).ConfigureAwait(False)
                    Await commandContext.RespondAsync(output).ConfigureAwait(False)
                    Exit Function

                Case "explain"
                    Await commandContext.RespondAsync(ExplainDiscordMeme.GetLastMemeUsed()).ConfigureAwait(False)
                    Exit Function

                Case "create"
                    If _createDiscordMeme Is Nothing Then
                        _createDiscordMeme = New CreateDiscordMeme
                    End If

                    Dim image = Await CreateDiscordMeme.RequestImage(commandContext, remainingText).ConfigureAwait(False)
                    Dim channel = commandContext.Channel

                    Await channel.DeleteMessageAsync(commandContext.Message).ConfigureAwait(False)
                    Await commandContext.RespondAsync(image).ConfigureAwait(False)
                    Await commandContext.RespondAsync(commandContext.Member.Mention).ConfigureAwait(False)
            End Select
        End Function

        ''' <summary>
        ''' Retrieves and displays the count of reposted YouTube links by users.
        ''' </summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <returns>Asynchronous task.</returns>
        <UsedImplicitly>
        <Command("reposted"), Description("Displays the count of reposted YouTube links by users.")>
        <Aliases("repost", "r")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function DisplayRepostedLinksCount(commandContext As CommandContext) As Task
            Dim service As New YouTubeRepostedLinksService()
            Dim repostedLinks As IEnumerable(Of RepostedLinkInfo) = service.PopulateRepostedLinks()
            Dim repostedLinksText = String.Join(Environment.NewLine, repostedLinks.Select(Function(link) link.ToString()).ToArray())

            Await commandContext.RespondAsync(repostedLinksText).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Generates and posts the current analytics dashboard image to the channel.
        ''' </summary>
        ''' <param name="CommandContext">The DSharpPlus command context for the executing command.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("analytics"), Description("Generates and renders the current server analytics dashboard.")>
        <Aliases("dashboard", "stats", "db")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ShowAnalyticsAsync(commandContext As CommandContext) As Task
            Await CommandContext.TriggerTypingAsync().ConfigureAwait(False)

            Dim errorMessage As String = Nothing

            Try
                Dim summary As AnalyticsSummaryDto = Await AnalyticsRepository.GetAnalyticsSummaryAsync().ConfigureAwait(False)

                Using imageStream As Stream = Await AnalyticsImageBuilder.BuildAnalyticsImageStream(summary, commandContext.Client).ConfigureAwait(False)
                    imageStream.Position = 0

                    Await New DiscordMessageBuilder().
                        WithContent("📊 **Current Analytics Overview**").
                        AddFile("analytics_dashboard.png", imageStream).
                        SendAsync(CommandContext.Channel).
                        ConfigureAwait(False)
                End Using

            Catch ex As Exception
                Logger.WriteErrorToConsole("Failed to execute analytics command", ex)
                errorMessage = "❌ An error occurred while generating the analytics dashboard image."
            End Try

            If errorMessage IsNot Nothing Then
                Await CommandContext.RespondAsync(errorMessage).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Command to display YouTube repost leaderboard.
        ''' </summary>
        ''' <param name="commandContext">The context of the command.</param>
        ''' <param name="topN">Optional argument as a string to specify the number of top results to return. Default is "3". Pass "-1" to return all results.</param>
        ''' <returns>Task representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("leaderboard"), Description("Displays the leaderboard based on YouTube reposts.")>
        <Aliases("l", "lb")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function DisplayLeaderboardAsync(commandContext As CommandContext, Optional topN As String = "3", <RemainingText, Description("")> Optional remainingText As String = "") As Task
            Dim numTopN As Integer
            If Not IsValidInput(topN, remainingText, numTopN) Then
                Await commandContext.RespondAsync("Please provide a valid number between 1 and 1000 for the number of top results to return, or.ConfigureAwait(False) '-1' to return all results.").ConfigureAwait(False)
                Return
            End If

            Dim embed = Await LeaderboardLogic.GenerateLeaderboardAsync(numTopN).ConfigureAwait(False)
            If embed IsNot Nothing Then
                Await commandContext.RespondAsync(embed:=embed).ConfigureAwait(False)
            Else
                Await commandContext.RespondAsync("The leaderboard could not be generated. The data file might be missing.").ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Validates the input for the DisplayLeaderboardAsync function.
        ''' </summary>
        ''' <param name="topN">The number of top results to return.</param>
        ''' <param name="remainingText">The remaining text after the command.</param>
        ''' <param name="numTopN">The parsed number of top results.</param>
        ''' <returns>True if the input is valid, false otherwise.</returns>
        Private Shared Function IsValidInput(topN As String, remainingText As String, ByRef numTopN As Integer) As Boolean
            If topN = "-1" Then
                numTopN = -1
                Return True
            End If
            If Integer.TryParse(topN, numTopN) AndAlso numTopN >= 1 AndAlso numTopN <= 1000 AndAlso remainingText.Trim() = String.Empty Then
                Return True
            End If
            Return False
        End Function
    End Class
End Namespace

Imports Crabbycord.Classes.BotOutput
Imports DSharpPlus.CommandsNext.Attributes
Imports Crabbycord.Classes.MovieInformation
Imports Crabbycord.Classes.BotCommands.UtilityCommands.DiscordChannelTopics
Imports Crabbycord.Classes.BotCommands.UtilityCommands.LegacyMemes
Imports Crabbycord.Classes.BotCommands.UtilityCommands.MemberUtilities
Imports Crabbycord.Classes.BotOutput.RepostedLinksService
Imports Crabbycord.Classes.BotOutput.RepostedLinksService.Classes
Imports Crabbycord.Classes.BotCommands.UtilityCommands.ServiceStatus.DiscordServiceStatus
Imports Crabbycord.Classes.BotCommands.UtilityCommands.WebSearchUtilities
Imports Crabbycord.Classes.PlexApiHandler
Imports Crabbycord.Classes.TwitchApi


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
            Await commandContext.RespondAsync(messageBuilder)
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
        Public Async Function YouTubePlayList(commandContext As CommandContext, <Description("")> number As Integer) As Task
            Dim resource = number
            Dim message = "I guess you are just plain stupid?"

            If Not resource > YouTubeResources.Count() Then
                message = YouTubeResources(resource - 1).ResourceUrl
            End If

            Await commandContext.RespondAsync(message)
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
                Dim response = Await memberQuery.RequestMemberData()

                Await commandContext.RespondAsync(embed:=response)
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
                Dim omdbApiHandler = New OmdbApiHandler(omdbApiKey, remainingText, plexApiKey, plexServerUrl )
                Dim movieDataEmbed As DiscordEmbedBuilder = Await omdbApiHandler.RetrieveMovieDataFromApi()

                If movieDataEmbed Is Nothing Then
                    Await commandContext.RespondAsync("The requested movie could not be found in the Open Movie Database.")
                Else
                    Await commandContext.RespondAsync(embed:=movieDataEmbed)
                End If
            End If
        End Function

        ''' <summary>
        ''' Retrieves information using the Plex API to obtain media details.
        ''' </summary>
        ''' <param name="commandContext">Represents the context in which a command is executed.</param>
        ''' <param name="remainingText">Media title or search query.</param>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <Command("plex"), Description("Uses the Plex API to retrieve media information.")>
        <Aliases("pm", "media", "library", "plexinfo", "plexsearch", "plexmedia")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function RetrievePlexMediaInformation(commandContext As CommandContext, <RemainingText, Description("Specifies that the command argument takes the rest of the input without parsing.")> remainingText As String) As Task
            If Not commandContext.IsBotBlackList() Then
                Dim plexApiKey = AppConfig.BotConfiguration.PlexApiKey
                Dim plexServerUrl = AppConfig.BotConfiguration.PlexServerBaseUrl
                Dim plexApiHandler = New PlexService(plexApiKey, plexServerUrl, remainingText)
                Dim mediaEmbed As DiscordEmbedBuilder = Await plexApiHandler.RetrieveMovieDataFromApi()
                If mediaEmbed Is Nothing Then
                    Await commandContext.RespondAsync("The requested movie is not available in the Plex library.")
                Else
                    Await commandContext.RespondAsync(embed:=mediaEmbed)
                End If
            End If
        End Function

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
                Dim gameDataEmbed As DiscordEmbedBuilder = Await twitchService.StartAsync(remainingText)
                If gameDataEmbed Is Nothing Then
                    Await commandContext.RespondAsync("The requested game could not be found in the library.")
                Else
                    Await commandContext.RespondAsync(embed:=gameDataEmbed)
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
        Public Async Function PingAsync(ByVal commandContext As CommandContext) As Task
            Dim statusDataEmbed = Await DiscordStatus.GetDiscordStatusAsync

            If statusDataEmbed IsNot Nothing Then
                Await commandContext.RespondAsync(embed:=statusDataEmbed)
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
                Await Task.CompletedTask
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
                Dim result = Await wikipediaSearch.RequestWikipediaSearch()

                Await commandContext.RespondAsync(result)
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
                Await commandContext.RespondAsync(message)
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
                    Await channel.SendMessageAsync(query)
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
                        Await targetMember.GrantRoleAsync(targetRole, $"Added by {commandContext.User.Username} ({commandContext.User.Id})")
                        Await commandContext.RespondAsync($"{targetMember.DisplayName} has been granted the role {targetRole.Name}")
                    Case "revoke"
                        Await targetMember.RevokeRoleAsync(targetRole, $"Revoked by {commandContext.User.Username} ({commandContext.User.Id})")
                        Await commandContext.RespondAsync($"The role {targetRole.Name} has been revoked from {targetMember.DisplayName}")
                    Case Else
                        Await commandContext.RespondAsync("Invalid action. Please specify 'grant' or 'revoke'.")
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
                Dim success = Await UserLastMessageTracker.CheckDatabaseExistenceAsync()

                If success Then
                    Dim lastMessage = Await UserLastMessageTracker.GetLastMessageForMember(member.Username)

                    If lastMessage IsNot Nothing Then
                        message = $"{member.Mention} was last seen in {MessageLinkUrl}{lastMessage.PreviousDiscordMessageUrl} on {lastMessage.DateTime} saying: {lastMessage.MessageContent}"
                    Else
                        message = $"No record has been recorded for **{member.DisplayName}**"
                    End If
                Else
                    message = "Failed to create the database."
                End If

                Await commandContext.RespondAsync(message)
            End If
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

                    Await commandContext.Channel.DeleteMessageAsync(message)
                    Await commandContext.RespondAsync(output)
                    Exit Function

                Case "explain"
                    Await commandContext.RespondAsync(ExplainDiscordMeme.GetLastMemeUsed())
                    Exit Function

                Case "create"
                    If _createDiscordMeme Is Nothing Then
                        _createDiscordMeme = New CreateDiscordMeme
                    End If

                    Dim image = Await CreateDiscordMeme.RequestImage(commandContext, remainingText)
                    Dim channel = commandContext.Channel

                    Await channel.DeleteMessageAsync(commandContext.Message)
                    Await commandContext.RespondAsync(image)
                    Await commandContext.RespondAsync(commandContext.Member.Mention)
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

            Await commandContext.RespondAsync(repostedLinksText)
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
                Await commandContext.RespondAsync("Please provide a valid number between 1 and 1000 for the number of top results to return, or '-1' to return all results.")
                Return
            End If

            Dim logic As New LeaderboardLogic()
            Dim embed = Await logic.GenerateLeaderboardAsync(numTopN)
            If embed IsNot Nothing Then
                Await commandContext.RespondAsync(embed:=embed)
            Else
                Await commandContext.RespondAsync("The leaderboard could not be generated. The data file might be missing.")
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


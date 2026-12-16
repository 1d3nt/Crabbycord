Imports Crabbycord.Classes.Analytics
Imports Crabbycord.Classes.BotManagement
Imports Crabbycord.Classes.Registry
Imports DSharpPlus.CommandsNext.Attributes

Namespace Classes.BotCommands.Commands

    ''' <summary>
    ''' Represents a collection of administrative commands available to manage and configure the server.
    ''' These commands are accessible only to users with the required permissions, typically administrators.
    ''' Although this class is restricted to administrators, additional checks ensure that only the bot creator or guild owner
    ''' can execute certain commands, as verified by the IsBotCreatorOrGuildOwner extension method.
    ''' </summary>
    <Group("admin"), Description("Administrative commands are available to manage and configure the server."), Hidden, RequirePermissions(Permissions.Administrator)>
    Public NotInheritable Class AdminCommands
        Inherits BaseCommandModule

        ''' <summary>
        ''' Event triggered when an unsubscribe operation is requested.
        ''' </summary>
        Public Shared Event UnsubscribeFromAllChannels As EventHandler(Of EventArgs)

        ''' <summary>
        ''' Raises the <see cref="UnsubscribeFromAllChannels"/> event.
        ''' </summary>
        ''' <param name="e">
        ''' Contains the data for the event.
        ''' </param>
        ''' <remarks>
        ''' The event will be raised on the thread on which the current instance was created.
        ''' </remarks>
        Private Sub OnUnsubscribeFromAllChannels(e As EventArgs)
            RaiseEvent UnsubscribeFromAllChannels(Me, e)
        End Sub

        ''' <summary>
        ''' Installs the application in Windows startup registry.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed.</param>
        ''' <remarks>
        ''' This command allows only the bot creator or guild owner to install the application in the Windows startup registry.
        ''' </remarks>
        <UsedImplicitly>
        <Command("install-startup"), Description("Installs the application in Windows startup registry.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function InstallStartupRegistryAsync(commandContext As CommandContext) As Task
            If commandContext.IsBotCreatorOrGuildOwner() Then
                Dim startup As New StartupRegistryManager
                startup.InstallStartupKey()
                Await commandContext.RespondAsync("Application added to Windows startup.").ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Uninstalls the application from Windows startup registry.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed.</param>
        ''' <remarks>
        ''' This command allows only the bot creator or guild owner to uninstall the application from the Windows startup registry.
        ''' </remarks>
        <UsedImplicitly>
        <Command("uninstall-startup"), Description("Uninstalls the application from Windows startup registry.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function UninstallStartupRegistryAsync(commandContext As CommandContext) As Task
            If commandContext.IsBotCreatorOrGuildOwner() Then
                Dim startup As New StartupRegistryManager
                startup.UninstallStartupKey()

                Await commandContext.RespondAsync("Application removed from Windows startup.").ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Sets the probability of executing bot responses.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed.</param>
        ''' <param name="probability">Optional. The new probability value (an integer) for executing bot responses. If not provided, returns the current probability value.</param>
        ''' <remarks>
        ''' This command allows users to adjust the likelihood of the bot responding to messages.
        ''' The value should be an integer representing the probability, where 2 means execute 50% of the time, and 3 means execute 33% of the time.
        ''' </remarks>
        <UsedImplicitly>
        <Command("set-bot-chance"), Description("Sets the probability of executing bot responses.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function SetBotChanceAsync(commandContext As CommandContext, Optional probability As Integer = 0) As Task
            If probability = 0 Then
                Await commandContext.RespondAsync($"Current bot response probability is **{ResponseExecutionProbability}**.").ConfigureAwait(False)
            Else
                If commandContext.IsBotCreatorOrGuildOwner() OrElse commandContext.IsLimitedPowerMember() Then
                    If {2, 3}.Contains(probability) Then
                        If ResponseExecutionProbability <> probability Then
                            ResponseExecutionProbability = probability
                            Await commandContext.RespondAsync($"Bot response probability has been set to **{probability}**.").ConfigureAwait(False)
                        End If
                    Else
                        Await commandContext.RespondAsync("Probability value must be either 2 or 3.").ConfigureAwait(False)
                    End If
                End If
            End If
        End Function

        ''' <summary>
        ''' Toggles the setting for whether moderation is enabled.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed.</param>
        ''' <remarks>
        ''' This command allows only the bot creator or guild owner to toggle the moderation functionality.
        ''' </remarks>
        <UsedImplicitly>
        <Command("toggle-moderation"), Description("Toggles the setting for whether moderation is enabled.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ToggleModerationAsync(commandContext As CommandContext) As Task
            If commandContext.IsBotCreatorOrGuildOwner() Then
                If IsModerationEnabled Then
                    IsModerationEnabled = False
                    Await commandContext.RespondAsync("Moderation functionality has been **disabled**.").ConfigureAwait(False)
                Else
                    IsModerationEnabled = True
                    Await commandContext.RespondAsync("Moderation functionality has been **enabled**.").ConfigureAwait(False)
                End If
            End If
        End Function

        ''' <summary>
        ''' Toggles the default active AI model between OpenAI (ChatGPT) and Gemini.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed.</param>
        ''' <remarks>
        ''' This command allows only the bot creator or guild owner to toggle the primary AI provider.
        ''' </remarks>
        <UsedImplicitly>
        <Command("toggle-model"), Description("Toggles the default active AI model provider.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ToggleAiModelAsync(commandContext As CommandContext) As Task
            If commandContext.IsBotCreatorOrGuildOwner() Then
                If ActiveModelType = AiModelType.Gemini Then
                    ActiveModelType = AiModelType.ChatGptModern
                    Await commandContext.RespondAsync("Active AI model toggled to **ChatGPT (Modern)**.").ConfigureAwait(False)
                Else
                    ActiveModelType = AiModelType.Gemini
                    Await commandContext.RespondAsync("Active AI model toggled to **Gemini**.").ConfigureAwait(False)
                End If
            End If
        End Function

        ''' <summary>
        ''' Displays the most recently generated engine telemetry report in the current channel.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed.</param>
        <UsedImplicitly>
        <Command("show-telemetry"), Description("Displays the latest AI telemetry report in the current channel.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ShowLatestTelemetryAsync(commandContext As CommandContext) As Task
            If commandContext.IsBotCreatorOrGuildOwner() Then
                Await commandContext.RespondAsync(LastTelemetryReport).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Updates the AI temperature used for response generation.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed.</param>
        ''' <param name="temperature">The new temperature value between 0.0 and 1.0.</param>
        ''' <remarks>
        ''' Only the bot creator or guild owner is permitted to modify this setting.
        ''' </remarks>
        <UsedImplicitly>
        <Command("set-ai-temperature"), Description("Sets the AI temperature (0.0 - 1.0).")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Command structure requirement.")>
        Public Async Function SetAiTemperatureAsync(commandContext As CommandContext, temperature As Single) As Task

            If Not commandContext.IsBotCreatorOrGuildOwner() Then
                Await commandContext.RespondAsync("You do not have permission to modify this setting.").ConfigureAwait(False)
                Return
            End If

            If temperature < 0.0F OrElse temperature > 1.0F Then
                Await commandContext.RespondAsync("Temperature must be between **0.0** and **1.0**.").ConfigureAwait(False)
                Return
            End If

            If Not IsLegacyAiEnabled AndAlso Math.Abs(temperature - 1.0F) > 0.0001F Then
                Await commandContext.RespondAsync("⚠️ The modern ChatGPT model uses its default sampling settings.").ConfigureAwait(False)
                Return
            End If

            ModernAiTemperature = temperature

            Await commandContext.RespondAsync($"AI temperature set to **{temperature:F2}**.").ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Toggles the setting for whether ChatGPT functionality is enabled.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed.</param>
        ''' <remarks>
        ''' This command allows only the bot creator or guild owner to toggle the ChatGPT functionality.
        ''' </remarks>
        <UsedImplicitly>
        <Command("toggle-chatgpt"), Description("Toggles the setting for whether ChatGPT functionality is enabled.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ToggleChatGptAsync(commandContext As CommandContext) As Task
            If commandContext.IsBotCreatorOrGuildOwner() Then
                If IsChatGptEnabled Then
                    IsChatGptEnabled = False
                    Await commandContext.RespondAsync("ChatGPT functionality has been **disabled**.").ConfigureAwait(False)
                Else
                    IsChatGptEnabled = True
                    Await commandContext.RespondAsync("ChatGPT functionality has been **enabled**.").ConfigureAwait(False)
                End If
            End If
        End Function

        ''' <summary>
        ''' Toggles the setting for whether Gemini functionality is enabled.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed.</param>
        ''' <remarks>
        ''' This command allows only the bot creator or guild owner to toggle the Gemini functionality.
        ''' </remarks>
        <UsedImplicitly>
        <Command("toggle-gemini"), Description("Toggles the setting for whether Gemini functionality is enabled.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ToggleGeminiAsync(commandContext As CommandContext) As Task
            If commandContext.IsBotCreatorOrGuildOwner() Then
                If IsGeminiEnabled Then
                    IsGeminiEnabled = False
                    Await commandContext.RespondAsync("Gemini functionality has been **disabled**.").ConfigureAwait(False)
                Else
                    IsGeminiEnabled = True
                    Await commandContext.RespondAsync("Gemini functionality has been **enabled**.").ConfigureAwait(False)
                End If
            End If
        End Function

        ''' <summary>
        ''' Toggles the setting for whether the Ngrok server is allowed to run.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed.</param>
        ''' <remarks>
        ''' This command allows only the bot creator or guild owner to toggle the Ngrok server setting.
        ''' </remarks>
        <UsedImplicitly>
        <Command("toggle-ngrok"), Description("Toggles the setting for whether the Ngrok server is allowed to run.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ToggleNgrokAsync(commandContext As CommandContext) As Task
            If commandContext.IsBotCreatorOrGuildOwner() Then
                IsNgrokRunning = Not IsNgrokRunning
                Dim status As String = If(IsNgrokRunning, "allowed to run", "not allowed to run")
                Await commandContext.RespondAsync($"Ngrok server is now **{status}**.").ConfigureAwait(False)
            End If

            If Not IsNgrokRunning Then
                OnUnsubscribeFromAllChannels(EventArgs.Empty)
            End If
        End Function

        ''' <summary>
        ''' Toggles the shortening of long URLs in bot responses.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed.</param>
        ''' <remarks>
        ''' This command allows only the bot creator or guild owner to toggle the shortening of long URLs in bot responses.
        ''' </remarks>
        <UsedImplicitly>
        <Command("toggle-shorten-urls"), Description("Toggles the shortening of long URLs in bot responses.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ToggleShortenUrlsAsync(commandContext As CommandContext) As Task
            ShortenLongUrls = Not ShortenLongUrls
            Dim status As String = If(ShortenLongUrls, "enabled", "disabled")
            Await commandContext.RespondAsync($"URL shortening has been **{status}**.").ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Toggles the announcement of user message deletions in Discord.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed.</param>
        ''' <remarks>
        ''' This command allows only the bot creator or guild owner to toggle the announcement of user message deletions in Discord.
        ''' </remarks>
        <UsedImplicitly>
        <Command("toggle-announce-message-deletion"), Description("Toggles the announcement of user message deletions in Discord.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ToggleAnnounceMessageDeletionAsync(commandContext As CommandContext) As Task
            AnnounceMessageDeletion = Not AnnounceMessageDeletion
            Dim status As String = If(AnnounceMessageDeletion, "enabled", "disabled")
            Await commandContext.RespondAsync($"Announcement of message deletions has been **{status}**.").ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Toggles the setting for whether links should be shortened.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed.</param>
        ''' <remarks>
        ''' This command allows only the bot creator or guild owner to toggle the setting for shortening links.
        ''' </remarks>
        <UsedImplicitly>
        <Command("toggle-shorten-links"), Description("Toggles the setting for whether links should be shortened.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ToggleShortenLinksAsync(commandContext As CommandContext) As Task
            ShouldShortenLinks = Not ShouldShortenLinks
            Dim status As String = If(ShouldShortenLinks, "enabled", "disabled")
            Await commandContext.RespondAsync($"Shortening of links has been **{status}**.").ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Purges a collection of messages from the server.
        ''' </summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <param name="count">The number of messages to delete.</param>
        <UsedImplicitly>
        <Command("purge"), Description("Deletes a specified amount of messages. Purge command requires Administrator role.")>
        <Aliases("p")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function DeleteMessagesAsync(commandContext As CommandContext, <RemainingText, Description("Indicates that the command argument takes the rest of the input without parsing.")> count As String) As Task
            Dim n As Integer
            If Integer.TryParse(count, n) Then
                Dim messages = Await commandContext.Channel.GetMessagesAsync(n + 1).ConfigureAwait(False)
                Await commandContext.Channel.DeleteMessagesAsync(messages).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Unsubscribes from a specific YouTube channel by its ID.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed.</param>
        ''' <param name="channelId">The ID of the YouTube channel to unsubscribe from.</param>
        ''' <remarks>
        ''' This command allows only the bot creator or guild owner to unsubscribe from a specific YouTube channel.
        ''' </remarks>
        <UsedImplicitly>
        <Command("unsubscribe-channel"), Description("Unsubscribes from a specific YouTube channel by its ID.")>
        <Aliases("us")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function UnsubscribeChannelAsync(commandContext As CommandContext, <Description("The ID of the YouTube channel to unsubscribe from.")> channelId As String) As Task
            If commandContext.IsBotCreatorOrGuildOwner() Then
                Await BotInitializer.HandleUnsubscribeFromChannelAsync(channelId).ConfigureAwait(False)
                Await commandContext.RespondAsync($"Unsubscribe request for channel ID **{channelId}** has been processed.").ConfigureAwait(False)
            Else
                Await commandContext.RespondAsync("You do not have permission to execute this command.").ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Displays the contents of the saved session JSON file in the debug room.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed.</param>
        ''' <remarks>
        ''' This command allows only the bot creator or guild owner to view the contents of the saved session JSON file.
        ''' The contents are sent to the debug room for monitoring purposes.
        ''' </remarks>
        <UsedImplicitly>
        <Command("show-session"), Description("Displays the contents of the saved session JSON file.")>
        <Aliases("ss")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ShowSessionAsync(commandContext As CommandContext) As Task
            If commandContext.IsBotCreatorOrGuildOwner() Then
                Dim sessionPath As String = GetSessionFilePath()
                If File.Exists(sessionPath) Then
                    Dim jsonContents As String = File.ReadAllText(sessionPath)
                    Dim debugMessage As String = $"```json{Environment.NewLine}{jsonContents}{Environment.NewLine}```"
                    BotInstance.SendDebugMessage(debugMessage)
                    Await commandContext.RespondAsync("The session JSON file has been sent to the debug room.").ConfigureAwait(False)
                Else
                    Await commandContext.RespondAsync("The session JSON file does not exist.").ConfigureAwait(False)
                End If
            Else
                Await commandContext.RespondAsync("You do not have permission to execute this command.").ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Removes a user's entry from the LoserStats database table.
        ''' </summary>
        ''' <param name="commandContext">The context in which the command is executed.</param>
        ''' <param name="userMentionOrId">The mention or user ID to remove from the loser stats counter.</param>
        ''' <remarks>
        ''' This command allows authorized users to delete a target user's loser stats record by mention or ID.
        ''' </remarks>
        <UsedImplicitly>
        <Command("remove-loser"), Description("Removes a user from the loser stats counter by user mention or ID.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function RemoveLoserAsync(commandContext As CommandContext, <Description("The user mention or ID to remove")> userMentionOrId As String) As Task
            Dim cleanUserId As String = Replace(userMentionOrId, "\D", "")

            If String.IsNullOrWhiteSpace(cleanUserId) Then
                Await commandContext.RespondAsync("Invalid user mention or ID provided.").ConfigureAwait(False)
                Return
            End If

            Dim wasRemoved As Boolean = Await AnalyticsDatabaseService.RemoveLoserFromDatabaseAsync(cleanUserId).ConfigureAwait(False)

            If wasRemoved Then
                Await commandContext.RespondAsync($"Successfully removed user ID **{cleanUserId}** from the loser stats counter.").ConfigureAwait(False)
            Else
                Await commandContext.RespondAsync($"Could not find an entry for user ID **{cleanUserId}** in the loser stats counter.").ConfigureAwait(False)
            End If
        End Function

        ''' <summary>Represents a context in which the logout command is executed.</summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <returns>If successful a random response to the channel which the execution was triggered, otherwise reports an exception.</returns>
        <UsedImplicitly>
        <Command("disconnect"), Description("Logout command requires Administrator role.")>
        <Aliases("dc")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function DisconnectClientAsync(commandContext As CommandContext) As Task
            Const message = "Fuck you everybody, goodnight!"
            BotInitializer.HandleUnsubscribeFromAllChannels(Nothing, EventArgs.Empty)
            Await commandContext.RespondAsync(message).ConfigureAwait(False)
            Await BotInstance.MClient.DisconnectAsync().ConfigureAwait(False)
        End Function
    End Class
End Namespace




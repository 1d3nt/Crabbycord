Namespace Classes.SeerrApi

    ''' <summary>
    ''' Routes complete Seerr command tokens to their respective handlers.
    ''' </summary>
    Friend NotInheritable Class SeerrCommandHandler

        ''' <summary>
        ''' Prevents construction of this shared command handler.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Separates the command from its arguments and dispatches the interaction.
        ''' </summary>
        ''' <param name="context">The original Discord interaction with the bot name removed.</param>
        ''' <returns>A task representing the selected interaction.</returns>
        ''' <remarks>
        ''' Search and management retain their existing permission and confirmation checks.
        ''' Unknown shortcuts never fall through to search or the AI handler.
        ''' </remarks>
        Friend Shared Async Function HandleAsync(context As BotInteractionContext) As Task
            ArgumentNullException.ThrowIfNull(context)

            Dim message = context.Message.Trim()
            Dim token = Instance.GetRegex("^\S+").Match(message).Value.ToLowerInvariant()
            Dim title = message.Remove(0, token.Length).Trim()

            Select Case token
                Case "request", "-s"
                    If title.Length = 0 Then
                        Await context.Channel.SendMessageAsync("Use `crabby -s <film or TV title>`.").ConfigureAwait(False)
                        Return
                    End If

                    Await SearchAsync(context, title).ConfigureAwait(False)
                Case "-sd", "-sdr"
                    Await SeerrRequestPreview.ShowAsync(context, title, repeat:=(token = "-sdr")).ConfigureAwait(False)
                Case "-sh"
                    Await ShowHelpAsync(context).ConfigureAwait(False)
                Case "-sq", "-ss", "-sl", "-sf"
                    Await ShowInformationAsync(context, token, title).ConfigureAwait(False)
                Case Else
                    Await context.Channel.SendMessageAsync("Unknown Seerr command. Use `crabby -sh` for help.").ConfigureAwait(False)
            End Select
        End Function

        ''' <summary>
        ''' Uses the same search and destination checks for both request spellings.
        ''' </summary>
        ''' <param name="context">The original Discord interaction.</param>
        ''' <param name="title">The search text or the destinations selector.</param>
        ''' <returns>A task representing the existing Seerr interaction.</returns>
        Private Shared Function SearchAsync(context As BotInteractionContext, title As String) As Task
            Dim config = AppConfig.BotConfiguration
            Dim client As New SeerrClient(config.SeerrBaseUrl, config.SeerrApiKey, context)

            If String.Equals(title, "destinations", StringComparison.OrdinalIgnoreCase) Then
                Return client.DisplayDestinationsAsync()
            End If

            Return client.SearchAsync(title)
        End Function

        ''' <summary>
        ''' Checks access before retrieving any request information.
        ''' </summary>
        ''' <param name="context">The invoking member and response channel.</param>
        ''' <param name="token">The complete information command.</param>
        ''' <param name="title">The film title for a status search, otherwise empty.</param>
        ''' <returns>A task representing the requested display.</returns>
        Private Shared Async Function ShowInformationAsync(context As BotInteractionContext, token As String, title As String) As Task
            If token = "-sl" OrElse token = "-sf" Then
                If context.Member Is Nothing OrElse Not context.Member.IsBotCreatorOrGuildOwner() Then
                    Return
                End If
            ElseIf Not SeerrClient.HasSeerrRole(context.Member) Then
                Await context.Channel.SendMessageAsync("You need the **Seerr** role to use this command.").ConfigureAwait(False)
                Return
            End If

            If (token = "-ss") <> (title.Length > 0) Then
                Await context.Channel.SendMessageAsync("Check the command format with `crabby -sh`.").ConfigureAwait(False)
                Return
            End If

            Try
                Dim config = AppConfig.BotConfiguration
                Dim client As New SeerrRequestClient(config.SeerrBaseUrl, config.SeerrApiKey)

                Select Case token
                    Case "-sq"
                        Dim remaining = client.GetRemainingRequests(context.Member.Id)
                        Dim allowance = If(remaining = Integer.MaxValue, "You are exempt from the daily limit.",
                                           $"You have **{remaining} of {SeerrRequestQuotaStore.DailyLimit}** requests left until midnight UK time.")
                        Await context.Channel.SendMessageAsync(allowance).ConfigureAwait(False)
                    Case "-ss"
                        Await SeerrStatusPresenter.ShowAsync(context, client, title).ConfigureAwait(False)
                    Case "-sl", "-sf"
                        Await SeerrListPresenter.ShowAsync(context, client, failedOnly:=(token = "-sf")).ConfigureAwait(False)
                End Select

                Return
            Catch ex As Exception
                Logger.WriteLogToConsole($"Seerr {token} lookup failed ({ex.GetType().Name}).")
            End Try

            Await context.Channel.SendMessageAsync("Could not retrieve the requested Seerr information.").ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Displays command syntax and access requirements without querying Seerr.
        ''' </summary>
        ''' <param name="context">The interaction receiving the help embed.</param>
        ''' <returns>The task that sends the help message.</returns>
        Private Shared Function ShowHelpAsync(context As BotInteractionContext) As Task
            Dim embed As New DiscordEmbedBuilder()
            embed.WithTitle("Crabby • Seerr commands").WithColor(New DiscordColor("#E67E22"))
            embed.WithDescription("Start each command with `crabby`, for example `crabby -s The Matrix`.")
            embed.AddField("Seerr role", "`request <title>` or `-s <title>` • Request a film or TV series" & vbLf &
                           "`-ss <film>` • Check request status" & vbLf &
                           "`-sq` • Check your daily allowance")
            embed.AddField("Bot creator and guild owner", "`-sl` • List outstanding requests" & vbLf &
                           "`-sf` • List failed requests" & vbLf &
                           "`-sd <film>` • Delete a request" & vbLf &
                           "`-sdr <film>` • Delete and request again in the same library")
            embed.AddField("Everyone", "`-sh` • Show this help")
            Return context.Channel.SendMessageAsync(New DiscordMessageBuilder().AddEmbed(embed))
        End Function
    End Class
End Namespace

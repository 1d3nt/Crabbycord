Namespace Classes.SeerrApi

    ''' <summary>
    ''' Keeps the original replacement confirmation up to date without sending extra messages.
    ''' </summary>
    Friend Class SeerrReplacementProgress

        ''' <summary>
        ''' Identifies the bot's request management embed during startup recovery.
        ''' </summary>
        Private Const Heading As String = "Seerr • Request management"

        ''' <summary>
        ''' The original confirmation message.
        ''' </summary>
        Private ReadOnly _message As DiscordMessage

        ''' <summary>
        ''' The confirmed deletion and replacement details, retained across edits.
        ''' </summary>
        Private ReadOnly _summary As String

        ''' <summary>
        ''' The last status and progress successfully displayed by Discord.
        ''' </summary>
        Private _lastDisplay As String

        ''' <summary>
        ''' Creates an updater for a confirmed replacement.
        ''' </summary>
        ''' <param name="message">The original Discord confirmation.</param>
        ''' <param name="summary">The film title, deleted request and new request number.</param>
        Friend Sub New(message As DiscordMessage, summary As String)
            _message = message
            _summary = summary
        End Sub

        ''' <summary>
        ''' Reconnects an unfinished replacement to its original bot-authored status message.
        ''' </summary>
        ''' <param name="discord">The connected Discord client.</param>
        ''' <param name="notification">The saved request and Discord message identifiers.</param>
        ''' <returns>The matching updater, or Nothing for ordinary requests or unavailable messages.</returns>
        Friend Shared Async Function RestoreAsync(discord As DiscordClient, notification As SeerrPendingNotification) As Task(Of SeerrReplacementProgress)
            If notification.MediaType <> "movie" OrElse notification.StatusMessageId = 0 Then
                Return Nothing
            End If

            Try
                Dim channel = Await discord.GetChannelAsync(notification.ChannelId).ConfigureAwait(False)
                Dim message = Await channel.GetMessageAsync(notification.StatusMessageId).ConfigureAwait(False)
                If message.Author.Id <> discord.CurrentUser.Id Then
                    Return Nothing
                End If

                Dim embed = message.Embeds.FirstOrDefault(Function(entry) entry.Title = Heading)
                If embed Is Nothing OrElse String.IsNullOrWhiteSpace(embed.Description) OrElse
                   Not embed.Description.Contains($"New request **#{notification.RequestId}**", StringComparison.Ordinal) Then
                    Return Nothing
                End If

                Return New SeerrReplacementProgress(message, embed.Description)
            Catch ex As Exception
                Logger.WriteLogToConsole($"Could not restore the progress embed for Seerr #{notification.RequestId} ({ex.GetType().Name}).")
                Return Nothing
            End Try
        End Function

        ''' <summary>
        ''' Updates the status only when the information visible to the member has changed.
        ''' </summary>
        ''' <param name="state">The latest request, availability and download data.</param>
        ''' <returns>A task representing the Discord message edit.</returns>
        Friend Async Function UpdateAsync(state As RequestTrackingState) As Task
            Dim status = GetStatus(state)
            Dim finished = state.CompletedAt.HasValue OrElse state.RequestStatus = 3 OrElse state.RequestStatus = 4
            Dim progress = If(finished, String.Empty, GetProgress(state))
            Dim display = status & vbLf & progress

            If String.Equals(display, _lastDisplay, StringComparison.Ordinal) Then
                Return
            End If

            Dim embed As New DiscordEmbedBuilder With {.Title = Heading, .Description = _summary}
            embed.AddField("Library", If(state.IsKids, "Kids", "Adults"), True)
            embed.AddField("Status", status, True)

            If Not finished Then
                embed.AddField("Download progress", progress)
                embed.WithFooter("Crabby will notify you when Seerr reports the film as available.")
            End If

            Dim builder As New DiscordMessageBuilder()
            builder.AddEmbed(embed)
            builder.AddComponents(New DiscordButtonComponent(ButtonStyle.Secondary, $"closed:{state.RequestId}", "Closed", True))

            Await _message.ModifyAsync(builder).ConfigureAwait(False)
            _lastDisplay = display
        End Function

        ''' <summary>
        ''' Distinguishes Seerr approval from processing and confirmed availability.
        ''' </summary>
        ''' <param name="state">The latest film request state.</param>
        ''' <returns>The current status label.</returns>
        Private Shared Function GetStatus(state As RequestTrackingState) As String
            If state.CompletedAt.HasValue Then
                Return "🟢 Available"
            End If

            Select Case state.RequestStatus
                Case 3
                    Return "🔴 Declined"
                Case 4
                    Return "🔴 Failed"
            End Select

            If state.MediaStatus = 3 OrElse state.Downloads.Count > 0 Then
                Return "🟠 Processing"
            End If

            Select Case state.RequestStatus
                Case 1
                    Return "Pending approval"
                Case 2
                    Return "Approved"
                Case 5
                    Return "Checking availability"
                Case Else
                    Return "Submitted"
            End Select
        End Function

        ''' <summary>
        ''' Formats the film queue entry using only data reported by Seerr.
        ''' </summary>
        ''' <param name="state">The tracked film and its download queue.</param>
        ''' <returns>The queue status, percentage and remaining time when supplied.</returns>
        Friend Shared Function GetProgress(state As RequestTrackingState) As String
            Dim download = state.Downloads.FirstOrDefault()
            Dim parts As New List(Of String)()

            If download IsNot Nothing Then
                If Not String.IsNullOrWhiteSpace(download.Status) Then
                    parts.Add(download.Status)
                End If

                If download.PercentComplete.HasValue Then
                    parts.Add($"{download.PercentComplete.Value:0.0}%")
                End If

                If Not String.IsNullOrWhiteSpace(download.TimeLeft) Then
                    parts.Add($"{download.TimeLeft} remaining")
                ElseIf download.EstimatedCompletionTime.HasValue AndAlso download.EstimatedCompletionTime.Value > DateTimeOffset.UtcNow Then
                    parts.Add($"Estimated finish <t:{download.EstimatedCompletionTime.Value.ToUnixTimeSeconds()}:R>")
                End If
            End If

            If parts.Count = 0 Then
                Return "Waiting for download information from Radarr via Seerr."
            End If

            Return String.Join(" • ", parts)
        End Function
    End Class
End Namespace

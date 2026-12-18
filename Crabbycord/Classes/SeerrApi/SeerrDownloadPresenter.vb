Namespace Classes.SeerrApi

    ''' <summary>
    ''' Confirms selected downloads and displays submission and progress information.
    ''' </summary>
    Friend Class SeerrDownloadPresenter

        ''' <summary>
        ''' The requesting member and Discord channel.
        ''' </summary>
        Private ReadOnly _context As BotInteractionContext

        ''' <summary>
        ''' The API client used for details and submission.
        ''' </summary>
        Private ReadOnly _client As SeerrRequestClient

        ''' <summary>
        ''' Prevents concurrent confirmation flows for the same Discord user.
        ''' </summary>
        Private Shared ReadOnly ActiveUsers As New System.Collections.Concurrent.ConcurrentDictionary(Of ULong, Byte)

        ''' <summary>
        ''' Initializes the download interaction.
        ''' </summary>
        ''' <param name="context">The requesting member and channel.</param>
        ''' <param name="client">The Seerr request client.</param>
        Friend Sub New(context As BotInteractionContext, client As SeerrRequestClient)
            _context = context
            _client = client
        End Sub

        ''' <summary>
        ''' Confirms the selected film or season and submits it at most once.
        ''' </summary>
        ''' <param name="result">The selected search result.</param>
        ''' <param name="isKids">True for the Kids library; false for Adults.</param>
        ''' <returns>A task representing confirmation and submission.</returns>
        Friend Async Function RequestAsync(result As MediaSearchResult, isKids As Boolean) As Task
            If Not ActiveUsers.TryAdd(_context.Member.Id, 0) Then
                Await _context.Channel.SendMessageAsync("You already have a download confirmation open. Complete or cancel it first.").ConfigureAwait(False)
                Return
            End If

            Dim notice As DiscordMessage = Nothing
            Dim state As RequestTrackingState = Nothing
            Dim failure As String = Nothing

            Try
                If _client.GetRemainingRequests(_context.Member.Id) = 0 Then
                    Throw New InvalidOperationException("You have used all 5 requests for today. Your allowance resets at midnight UK time.")
                End If
                Dim destination = Await _client.ResolveDestinationAsync(result.MediaType, isKids).ConfigureAwait(False)
                Dim season As Integer? = Nothing
                If result.MediaType = "tv" Then
                    season = Await SelectSeasonAsync(result).ConfigureAwait(False)
                    If Not season.HasValue Then
                        Return
                    End If
                End If
                If Not Await ConfirmAsync(result, season, destination, isKids).ConfigureAwait(False) Then
                    Return
                End If
                If Not _context.Member.Roles.Any(Function(r) String.Equals(r.Name, "Seerr", StringComparison.OrdinalIgnoreCase)) Then
                    Throw New InvalidOperationException("The Seerr role is required to request a download.")
                End If
                notice = Await _context.Channel.SendMessageAsync("Submitting your confirmed request to Seerr...").ConfigureAwait(False)
                state = Await _client.SubmitAsync(result, season, _context.Member.Id, isKids, destination).ConfigureAwait(False)
            Catch ex As Exception
                failure = If(TypeOf ex Is InvalidOperationException, ex.Message, "The request could not be completed. Check Seerr before retrying if submission had started.")
                Logger.WriteLogToConsole($"{StandardTimeFormat} Seerr download operation failed: {ex.GetType().Name}")
            Finally
                Dim ignored As Byte
                ActiveUsers.TryRemove(_context.Member.Id, ignored)
            End Try

            If failure IsNot Nothing Then
                If notice Is Nothing Then
                    Await _context.Channel.SendMessageAsync(failure).ConfigureAwait(False)
                Else
                    Await notice.ModifyAsync(New DiscordMessageBuilder With {.Content = failure}).ConfigureAwait(False)
                End If

                Return
            End If
            If state Is Nothing Then
                Return
            End If
            Await AcknowledgeAcceptedRequestAsync(state, notice).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Saves the notification for an accepted request, acknowledges it, and starts tracking.
        ''' </summary>
        ''' <param name="state">The accepted Seerr request.</param>
        ''' <param name="notice">The Discord message that acknowledges the request.</param>
        ''' <param name="replacementSummary">The deletion and replacement details for a managed film request.</param>
        ''' <returns>A task representing the acknowledgement and tracking setup.</returns>
        Friend Async Function AcknowledgeAcceptedRequestAsync(state As RequestTrackingState, notice As DiscordMessage, Optional replacementSummary As String = Nothing) As Task
            Dim now = DateTimeOffset.UtcNow
            Dim notification As New SeerrPendingNotification With {
                .RequestId = state.RequestId,
                .DiscordUserId = _context.Member.Id,
                .GuildId = _context.Channel.GuildId.GetValueOrDefault(),
                .ChannelId = _context.Channel.Id,
                .StatusMessageId = notice.Id,
                .MediaId = state.MediaId,
                .MediaType = state.MediaType,
                .Title = state.Title,
                .Season = state.Season,
                .ServerId = state.ServerId,
                .DestinationName = state.DestinationName,
                .IsKids = state.IsKids,
                .CreatedAtUtc = now,
                .NextCheckAtUtc = now
            }

            Dim trackingSaved As Boolean
            Try
                trackingSaved = Await SeerrPendingNotificationStore.SavePendingNotificationAsync(notification).ConfigureAwait(False)
            Catch ex As Exception
                Logger.WriteLogToConsole($"{StandardTimeFormat} Could not save tracking for accepted Seerr request #{state.RequestId}: {ex.GetType().Name}.")
            End Try

            Dim status = BuildStatus(state)
            If Not trackingSaved Then
                status &= $"{Environment.NewLine}Tracking will continue while Crabby is running, but restart recovery could not be confirmed."
            End If

            Dim progress As SeerrReplacementProgress = Nothing

            Try
                If replacementSummary Is Nothing Then
                    Await notice.ModifyAsync(New DiscordMessageBuilder With {.Content = status}).ConfigureAwait(False)
                Else
                    If Not trackingSaved Then
                        replacementSummary &= " Tracking may not resume after a restart."
                    End If

                    progress = New SeerrReplacementProgress(notice, replacementSummary)
                    Await progress.UpdateAsync(state).ConfigureAwait(False)
                End If
            Finally
                SeerrNotificationMonitor.Start(BotInstance.MClient, _client, notification, trackingSaved, progress:=progress)
            End Try
        End Function

        ''' <summary>
        ''' Asks the requesting user to select one season listed by Seerr.
        ''' </summary>
        ''' <param name="result">The selected TV series.</param>
        ''' <returns>The selected season, or Nothing when cancelled, invalid or timed out.</returns>
        Private Async Function SelectSeasonAsync(result As MediaSearchResult) As Task(Of Integer?)
            Dim details = Await _client.GetDetailsAsync(result).ConfigureAwait(False)
            Dim seasons = TryCast(details("seasons"), JArray)
            If seasons Is Nothing Then
                Throw New InvalidOperationException("Seerr did not supply seasons for this series.")
            End If
            Dim numbers = seasons.OfType(Of JObject)().Select(Function(s) s.Value(Of Integer?)("seasonNumber").GetValueOrDefault()).Where(Function(n) n > 0).Distinct().OrderBy(Function(n) n).ToList()
            If numbers.Count = 0 Then
                Throw New InvalidOperationException("No regular seasons are available to request.")
            End If
            Dim selectionText = String.Join(", ", numbers)
            If selectionText.Length > 1200 Then selectionText = selectionText.AsSpan(0, 1200).ToString() & "..."
            Dim prompt = Await _context.Channel.SendMessageAsync($"{_context.Member.Mention}, choose **one season** of {result.Name}: {selectionText}.{Environment.NewLine}Reply with its number in this channel within 60 seconds, or reply `cancel`.").ConfigureAwait(False)
            Dim reply = Await BotInstance.MClient.GetInteractivity().WaitForMessageAsync(
                Function(m) m.Author.Id = _context.Member.Id AndAlso m.Channel.Id = _context.Channel.Id AndAlso m.CreationTimestamp >= prompt.CreationTimestamp,
                TimeSpan.FromSeconds(60)).ConfigureAwait(False)
            Dim number As Integer
            If reply.TimedOut Then
                Await prompt.ModifyAsync(New DiscordMessageBuilder With {.Content = "Season selection expired. No request was sent."}).ConfigureAwait(False)
                Return Nothing
            End If
            If Not Integer.TryParse(reply.Result.Content.Trim(), number) OrElse Not numbers.Contains(number) Then
                Await prompt.ModifyAsync(New DiscordMessageBuilder With {.Content = "Season selection cancelled or invalid. No request was sent."}).ConfigureAwait(False)
                Return Nothing
            End If
            Await prompt.ModifyAsync(New DiscordMessageBuilder With {.Content = $"Selected season {number}. Confirmation required next."}).ConfigureAwait(False)
            Return number
        End Function

        ''' <summary>
        ''' Requests explicit confirmation before submitting a real download request.
        ''' </summary>
        ''' <param name="result">The selected film or TV series.</param>
        ''' <param name="season">The selected TV season, or Nothing for a film.</param>
        ''' <param name="destination">The verified destination to display.</param>
        ''' <param name="isKids">True for Kids; false for Adults.</param>
        ''' <returns>True only when the requesting member confirms within one minute.</returns>
        Private Async Function ConfirmAsync(result As MediaSearchResult, season As Integer?, destination As SeerrDestination, isKids As Boolean) As Task(Of Boolean)
            Dim id = $"seerr-confirm:{Guid.NewGuid():N}"
            Dim title = If(result.MediaType = "movie", result.Title, result.Name)
            Dim dateText = If(result.MediaType = "movie", result.ReleaseDate, result.FirstAirDate)
            If Not String.IsNullOrWhiteSpace(dateText) AndAlso dateText.Length >= 4 Then title &= $" ({dateText.AsSpan(0, 4).ToString()})"
            If season.HasValue Then title &= $", season {season.Value}"
            Dim allowanceText As String = If(SeerrRequestQuotaStore.IsExempt(_context.Member.Id),
                                              "Your account is exempt from the daily request limit.",
                                              "This uses one of your 5 daily requests.")
            Dim builder As New DiscordMessageBuilder With {.Content = $"{_context.Member.Mention}, request **{title}** for **{If(isKids, "Kids", "Adults")}** ({destination.Name})? This is a real request. {allowanceText} It may start downloading immediately. Server defaults; non-4K."}
            builder.AddComponents(New DiscordButtonComponent(ButtonStyle.Success, id & ":yes", "Confirm download"), New DiscordButtonComponent(ButtonStyle.Secondary, id & ":no", "Cancel"))
            Dim message = Await _context.Channel.SendMessageAsync(builder).ConfigureAwait(False)
            Dim choice = Await BotInstance.MClient.GetInteractivity().WaitForButtonAsync(message, _context.Member, TimeSpan.FromMinutes(1)).ConfigureAwait(False)
            Dim confirmed As Boolean = False
            If Not choice.TimedOut Then
                Await choice.Result.Interaction.CreateResponseAsync(InteractionResponseType.DeferredMessageUpdate).ConfigureAwait(False)
                confirmed = choice.Result.Id = id & ":yes"
            End If
            Dim completed As New DiscordMessageBuilder With {.Content = If(confirmed, $"{If(isKids, "Kids", "Adults")} download request confirmed for {destination.Name}.", "Cancelled or expired. No request was sent.")}
            completed.AddComponents(New DiscordButtonComponent(ButtonStyle.Success, id & ":yes", "Confirm download", True), New DiscordButtonComponent(ButtonStyle.Secondary, id & ":no", "Cancel", True))
            Await message.ModifyAsync(completed).ConfigureAwait(False)
            Return confirmed
        End Function

        ''' <summary>
        ''' Builds readable status information from the current request state.
        ''' </summary>
        ''' <param name="state">The latest tracking state.</param>
        ''' <returns>A readable Discord status message.</returns>
        Friend Shared Function BuildStatus(state As RequestTrackingState) As String
            Dim status As String
            If state.CompletedAt.HasValue Then
                status = "Finished — available in the library."
            Else
                Select Case state.RequestStatus
                    Case 1
            status = "Awaiting administrator approval."
                    Case 2
            status = "Approved. I will mention you when it is available."
                    Case 3
            status = "Declined by the administrator."
                    Case 4
            status = "Request failed. Check Seerr or ask the administrator."
                    Case 5
            status = "Request marked completed by Seerr; checking library availability."
                    Case Else
            status = "Accepted by Seerr; checking status."
                End Select
            End If
            Dim text = $"**{state.Title}**" & If(state.Season.HasValue, $" — season {state.Season}", "") & $"{Environment.NewLine}Request #{state.RequestId}: {status}"
            Return text
        End Function
    End Class
End Namespace

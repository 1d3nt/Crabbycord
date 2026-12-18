Namespace Classes.SeerrApi

    ''' <summary>
    ''' Tracks accepted Seerr requests and resumes unfinished Discord notifications.
    ''' </summary>
    Friend MustInherit Class SeerrNotificationMonitor

        ''' <summary>
        ''' Prevents duplicate workers for a request within this bot process.
        ''' </summary>
        Private Shared ReadOnly ActiveRequests As New System.Collections.Concurrent.ConcurrentDictionary(Of Integer, Byte)

        ''' <summary>
        ''' Indicates whether startup recovery has already started.
        ''' </summary>
        Private Shared _recoveryStarted As Integer

        ''' <summary>
        ''' Starts a worker for a newly accepted request or an unfinished record.
        ''' </summary>
        ''' <param name="discord">The connected Discord client.</param>
        ''' <param name="client">The Seerr client used for read-only checks.</param>
        ''' <param name="notification">The request and its delivery context.</param>
        ''' <param name="persisted">Whether the notification has been saved.</param>
        ''' <param name="resuming">Whether Discord may already have received the terminal message.</param>
        ''' <param name="progress">The original replacement embed, if this is a replacement request.</param>
        Friend Shared Sub Start(discord As DiscordClient, client As SeerrRequestClient, notification As SeerrPendingNotification,
                                persisted As Boolean, Optional resuming As Boolean = False, Optional progress As SeerrReplacementProgress = Nothing)
            If ActiveRequests.TryAdd(notification.RequestId, 0) Then
                Dim monitoringTask As Task = MonitorAsync(discord, client, notification, persisted, resuming, progress)
            End If
        End Sub

        ''' <summary>
        ''' Starts startup recovery once, including across repeated Discord ready events.
        ''' </summary>
        ''' <param name="discord">The connected Discord client.</param>
        Friend Shared Sub StartRecovery(discord As DiscordClient)
            If Interlocked.Exchange(_recoveryStarted, 1) = 0 Then
                Dim recoveryTask As Task = RecoverAsync(discord)
            End If
        End Sub

        ''' <summary>
        ''' Loads unfinished records and starts their workers, retrying a failed load.
        ''' </summary>
        ''' <param name="discord">The connected Discord client.</param>
        ''' <returns>A task representing startup recovery.</returns>
        Private Shared Async Function RecoverAsync(discord As DiscordClient) As Task
            Do
                Try
                    Dim notifications = Await SeerrPendingNotificationStore.LoadUnfinishedNotificationsAsync().ConfigureAwait(False)
                    Dim client As New SeerrRequestClient(AppConfig.BotConfiguration.SeerrBaseUrl, AppConfig.BotConfiguration.SeerrApiKey)
                    For Each notification In notifications
                        Start(discord, client, notification, True, True)
                    Next
                    Return
                Catch ex As Exception
                    Logger.WriteLogToConsole($"{StandardTimeFormat} Seerr notification recovery will retry: {ex.GetType().Name}.")
                End Try

                Await Task.Delay(TimeSpan.FromMinutes(1)).ConfigureAwait(False)
            Loop
        End Function

        ''' <summary>
        ''' Checks availability and delivers the terminal notice with bounded retry delays.
        ''' </summary>
        ''' <param name="discord">The connected Discord client.</param>
        ''' <param name="client">The Seerr client used for polling.</param>
        ''' <param name="notification">The request and its delivery context.</param>
        ''' <param name="persisted">Whether updates can be saved to the database.</param>
        ''' <param name="resuming">Whether an earlier worker may have sent the notification.</param>
        ''' <param name="progress">The replacement status message to update when progress changes.</param>
        ''' <returns>A task representing the notification worker.</returns>
        Private Shared Async Function MonitorAsync(discord As DiscordClient, client As SeerrRequestClient, notification As SeerrPendingNotification,
                                                   persisted As Boolean, resuming As Boolean, progress As SeerrReplacementProgress) As Task
            Try
                Dim state = RestoreTrackingState(notification)
                Dim tracker As New SeerrRequestTracker(client)
                Dim nextCheck = notification.NextCheckAtUtc.GetValueOrDefault()
                Dim retrySeconds = 15
                Dim sentMessage As DiscordMessage = Nothing
                Dim checkHistory = resuming

                If resuming Then
                    progress = Await SeerrReplacementProgress.RestoreAsync(discord, notification).ConfigureAwait(False)
                End If

                Do
                    Dim delay = nextCheck - DateTimeOffset.UtcNow
                    If delay > TimeSpan.Zero Then
                        Await Task.Delay(delay).ConfigureAwait(False)
                    End If

                    If Not ActiveRequests.ContainsKey(notification.RequestId) Then
                        Return
                    End If

                    Dim lastError As String = Nothing
                    Dim successfulCheck As DateTimeOffset? = Nothing
                    Try
                        If sentMessage Is Nothing Then
                            If Not state.CompletedAt.HasValue AndAlso state.RequestStatus <> 3 AndAlso state.RequestStatus <> 4 Then
                                Await tracker.RefreshAsync(state, includeDownloadProgress:=(progress IsNot Nothing)).ConfigureAwait(False)
                                successfulCheck = state.LastCheckedAt
                            End If

                            If progress IsNot Nothing AndAlso ActiveRequests.ContainsKey(notification.RequestId) Then
                                Try
                                    Await progress.UpdateAsync(state).ConfigureAwait(False)
                                Catch ex As Exception
                                    Logger.WriteLogToConsole($"Seerr #{state.RequestId} progress edit failed ({ex.GetType().Name}).")
                                End Try
                            End If

                            If state.CompletedAt.HasValue OrElse state.RequestStatus = 3 OrElse state.RequestStatus = 4 Then
                                If persisted AndAlso state.CompletedAt.HasValue Then
                                    Await SeerrPendingNotificationStore.MarkNotificationAvailableAsync(state.RequestId, state.CompletedAt.Value).ConfigureAwait(False)
                                End If

                                Dim channel = Await discord.GetChannelAsync(notification.ChannelId).ConfigureAwait(False)
                                Dim marker = $"[Seerr notification #{state.RequestId}]"
                                If checkHistory Then
                                    sentMessage = Await FindSentNotificationAsync(discord, channel, notification.StatusMessageId, state.RequestId).ConfigureAwait(False)
                                End If

                                If sentMessage Is Nothing Then
                                    If Not ActiveRequests.ContainsKey(notification.RequestId) Then
                                        Return
                                    End If

                                    checkHistory = True
                                    sentMessage = Await SendNotificationAsync(channel, notification.DiscordUserId, state, marker).ConfigureAwait(False)
                                End If
                            End If
                        End If

                        If sentMessage IsNot Nothing Then
                            If persisted Then
                                Await SeerrPendingNotificationStore.MarkNotificationSentAsync(state.RequestId, sentMessage.CreationTimestamp, sentMessage.Id).ConfigureAwait(False)
                            End If

                            Return
                        End If

                        retrySeconds = 15
                        nextCheck = DateTimeOffset.UtcNow.AddSeconds(retrySeconds)
                        If persisted Then
                            Await SeerrPendingNotificationStore.UpdateNotificationCheckAsync(state.RequestId, successfulCheck, nextCheck, Nothing).ConfigureAwait(False)
                        End If
                    Catch ex As Exception
                        lastError = ex.GetType().Name
                        If TypeOf ex Is HttpRequestException Then
                            Dim httpError = DirectCast(ex, HttpRequestException)
                            If httpError.StatusCode.HasValue Then
                                lastError &= $" (HTTP {CInt(httpError.StatusCode.Value)})"
                            End If
                        End If
                        Logger.WriteLogToConsole($"{StandardTimeFormat} Seerr request #{state.RequestId} tracking will retry: {lastError}.")
                    End Try

                    If lastError IsNot Nothing Then
                        nextCheck = DateTimeOffset.UtcNow.AddSeconds(retrySeconds)
                        retrySeconds = Math.Min(retrySeconds * 2, 900)

                        If persisted Then
                            Try
                                Await SeerrPendingNotificationStore.UpdateNotificationCheckAsync(state.RequestId, successfulCheck, nextCheck, lastError).ConfigureAwait(False)
                            Catch ex As Exception
                                Logger.WriteLogToConsole($"{StandardTimeFormat} Seerr request #{state.RequestId} retry could not be saved: {ex.GetType().Name}.")
                            End Try
                        End If
                    End If
                Loop
            Finally
                Dim ignored As Byte
                ActiveRequests.TryRemove(notification.RequestId, ignored)
            End Try
        End Function

        ''' <summary>
        ''' Restores the polling state from a notification record.
        ''' </summary>
        ''' <param name="notification">The saved notification and its tracking timestamps.</param>
        ''' <returns>The state used by the Seerr request tracker.</returns>
        Private Shared Function RestoreTrackingState(notification As SeerrPendingNotification) As RequestTrackingState
            Return New RequestTrackingState With {
                .RequestId = notification.RequestId,
                .MediaId = notification.MediaId,
                .MediaType = notification.MediaType,
                .Title = notification.Title,
                .Season = notification.Season,
                .ServerId = notification.ServerId,
                .DestinationName = notification.DestinationName,
                .IsKids = notification.IsKids,
                .StartedAt = notification.CreatedAtUtc,
                .LastCheckedAt = notification.LastCheckedAtUtc,
                .CompletedAt = notification.AvailableAtUtc
            }
        End Function

        ''' <summary>
        ''' Sends the terminal status and mentions only the requester.
        ''' </summary>
        ''' <param name="channel">The original request channel.</param>
        ''' <param name="discordUserId">The requester to mention.</param>
        ''' <param name="state">The terminal request state.</param>
        ''' <param name="marker">The stable marker used to recognise the sent message.</param>
        ''' <returns>The message accepted by Discord.</returns>
        Private Shared Async Function SendNotificationAsync(channel As DiscordChannel, discordUserId As ULong,
                                                            state As RequestTrackingState, marker As String) As Task(Of DiscordMessage)
            Dim mention = $"<@{discordUserId}>"
            Dim builder As New DiscordMessageBuilder With {.Content = mention}

            If state.CompletedAt.HasValue Then
                Dim title = state.Title
                If state.Season.HasValue Then
                    title &= $" | Season {state.Season.Value}"
                End If

                Dim embed As New DiscordEmbedBuilder With {
                    .Title = title,
                    .Description = "Ready to watch in Plex.",
                    .Color = New DiscordColor("#2ECC71")
                }
                embed.WithFooter($"Seerr request #{state.RequestId}")
                builder.AddEmbed(embed)
            Else
                builder.Content = $"{mention} {SeerrDownloadPresenter.BuildStatus(state)}{Environment.NewLine}{marker}"
            End If

            builder.WithAllowedMentions(New IMention() {New UserMention(discordUserId)})
            Return Await channel.SendMessageAsync(builder).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Looks for a bot-authored terminal notice newer than the original acknowledgement.
        ''' </summary>
        ''' <param name="discord">The connected Discord client.</param>
        ''' <param name="channel">The notification channel.</param>
        ''' <param name="statusMessageId">The original acknowledgement identifier.</param>
        ''' <param name="requestId">The Seerr request identifier used to recognise earlier notices.</param>
        ''' <returns>The sent Discord message, or <see langword="Nothing"/> if no match is visible.</returns>
        Private Shared Async Function FindSentNotificationAsync(discord As DiscordClient, channel As DiscordChannel,
                                                               statusMessageId As ULong, requestId As Integer) As Task(Of DiscordMessage)
            Dim marker = $"[Seerr notification #{requestId}]"
            Dim footer = $"Seerr request #{requestId}"
            Dim messages = Await channel.GetMessagesAsync(100).ConfigureAwait(False)

            While messages.Count > 0
                For Each message In messages
                    If message.Id > statusMessageId AndAlso message.Author.Id = discord.CurrentUser.Id AndAlso
                        (message.Content.EndsWith(vbLf & marker, StringComparison.Ordinal) OrElse
                         message.Embeds.Any(Function(embed) String.Equals(embed.Footer?.Text, footer, StringComparison.Ordinal))) Then
                        Return message
                    End If
                Next

                Dim oldestId = messages.Min(Function(message) message.Id)
                If oldestId <= statusMessageId Then
                    Exit While
                End If
                messages = Await channel.GetMessagesBeforeAsync(oldestId, 100).ConfigureAwait(False)
            End While

            Return Nothing
        End Function

        ''' <summary>
        ''' Stops polling a deleted request and removes it from startup recovery.
        ''' </summary>
        ''' <param name="requestId">The request whose deletion Seerr confirmed.</param>
        ''' <returns>A task representing notification cleanup.</returns>
        Friend Shared Function StopTrackingAsync(requestId As Integer) As Task
            Dim ignored As Byte
            ActiveRequests.TryRemove(requestId, ignored)

            Return SeerrPendingNotificationStore.RemovePendingAsync(requestId)
        End Function
    End Class
End Namespace

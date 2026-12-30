Namespace Classes.SeerrApi

    ''' <summary>
    ''' Applies a confirmed Seerr film request deletion and optional replacement.
    ''' </summary>
    Friend Module SeerrRequestActions

        ''' <summary>
        ''' Prevents two administrators from processing the same request simultaneously.
        ''' </summary>
        Private ReadOnly InProgress As New System.Collections.Concurrent.ConcurrentDictionary(Of Integer, Byte)()

        ''' <summary>
        ''' Checks the current request and processes the administrator's confirmed action once.
        ''' </summary>
        ''' <param name="context">The administrator and original Discord channel.</param>
        ''' <param name="item">The film request displayed in the confirmation.</param>
        ''' <param name="library">The destination shown in the confirmation.</param>
        ''' <param name="repeat">True to submit a replacement in the same library.</param>
        ''' <param name="notice">The original confirmation message.</param>
        ''' <returns>The result to display, or Nothing when the progress embed owns the message.</returns>
        Friend Async Function ApplyAsync(context As BotInteractionContext, item As SeerrFilmRequest, library As String,
                                         repeat As Boolean, notice As DiscordMessage) As Task(Of String)
            If context.Member Is Nothing OrElse Not context.Member.IsBotCreatorOrGuildOwner() Then
                Return "Permission denied. Nothing was changed."
            End If

            Dim requestId = item.Request.Value(Of Integer)("id")
            If Not InProgress.TryAdd(requestId, 0) Then
                Return $"Request #{requestId} is already being handled."
            End If

            Try
                Dim config = AppConfig.BotConfiguration
                Dim client As New SeerrRequestClient(config.SeerrBaseUrl, config.SeerrApiKey)
                Dim destination As SeerrDestination = Nothing

                If repeat Then
                    destination = Await CheckReplacementAsync(client, item, library, context.Member.Id).ConfigureAwait(False)
                    If destination Is Nothing Then
                        Return $"Request #{requestId} was not deleted. Could not verify the film, server restrictions, quota or original non-4K library."
                    End If
                End If

                If Not Await client.DeleteFilmRequestAsync(item).ConfigureAwait(False) Then
                    Return $"Seerr did not confirm deletion of #{requestId}. Check Seerr before retrying. No replacement was sent."
                End If

                Return Await FinishDeletionAsync(context, client, item, destination, notice).ConfigureAwait(False)
            Catch ex As InvalidOperationException
                Return $"Could not verify request #{requestId} or its library. Nothing was deleted. Search again."
            Catch ex As Exception
                Logger.WriteLogToConsole($"Seerr request #{requestId} could not be confirmed ({ex.GetType().Name}).")
                Return $"Could not confirm deletion of #{requestId}. Check Seerr before retrying. No replacement was sent."
            Finally
                Dim ignored As Byte
                InProgress.TryRemove(requestId, ignored)
            End Try
        End Function

        ''' <summary>
        ''' Verifies the replacement can use the normal film submission workflow before deleting anything.
        ''' </summary>
        ''' <param name="client">The configured Seerr request client.</param>
        ''' <param name="item">The original request and film.</param>
        ''' <param name="library">The confirmed library label.</param>
        ''' <param name="memberId">The initiating administrator's Discord identifier.</param>
        ''' <returns>The matching non-4K destination, or Nothing when replacement is unsafe.</returns>
        Friend Async Function CheckReplacementAsync(client As SeerrRequestClient, item As SeerrFilmRequest,
                                                     library As String, memberId As ULong) As Task(Of SeerrDestination)
            Dim serverId = item.Request.Value(Of Integer?)("serverId")
            If Not serverId.HasValue OrElse item.Request.Value(Of Boolean?)("is4k").GetValueOrDefault(True) OrElse
               (library <> "Adults" AndAlso library <> "Kids") OrElse client.GetRemainingRequests(memberId) <= 0 Then
                Return Nothing
            End If

            Dim destination = Await client.ResolveDestinationAsync("movie", library = "Kids").ConfigureAwait(False)
            If destination.Id <> serverId.Value Then
                Return Nothing
            End If

            Dim details = Await client.GetDetailsAsync(item.Film).ConfigureAwait(False)
            Dim status = If(details.SelectToken("mediaInfo.status")?.ToObject(Of Integer)(), 0)
            If details.Value(Of Integer)("id") <> item.Film.Id OrElse status < 1 OrElse status > 5 Then
                Return Nothing
            End If

            Return destination
        End Function

        ''' <summary>
        ''' Stops old notifications and reports deletion separately from replacement and tracking.
        ''' </summary>
        ''' <param name="context">The initiating administrator and channel.</param>
        ''' <param name="client">The client used for the confirmed deletion.</param>
        ''' <param name="item">The deleted request.</param>
        ''' <param name="destination">The verified destination, or Nothing for deletion only.</param>
        ''' <param name="notice">The confirmation message used for replacement tracking.</param>
        ''' <returns>The outcome, or Nothing when the new progress embed is already displayed.</returns>
        Private Async Function FinishDeletionAsync(context As BotInteractionContext, client As SeerrRequestClient,
                                                    item As SeerrFilmRequest, destination As SeerrDestination,
                                                    notice As DiscordMessage) As Task(Of String)
            Dim requestId = item.Request.Value(Of Integer)("id")
            Dim result = $"Deleted Seerr request **#{requestId}** for **{item.DisplayTitle}**."

            Try
                Await SeerrNotificationMonitor.StopTrackingAsync(requestId).ConfigureAwait(False)
            Catch ex As Exception
                result &= " Could not clear the old notification record."
            End Try

            If destination Is Nothing Then
                Return result
            End If

            Dim replacement As RequestTrackingState
            Try
                Dim isKids = String.Equals(destination.Name, "Radarr Kids", StringComparison.OrdinalIgnoreCase)
                replacement = Await client.SubmitAsync(item.Film, Nothing, context.Member.Id, isKids, destination, confirmedReplacement:=True).ConfigureAwait(False)
            Catch ex As InvalidOperationException When TypeOf ex.InnerException Is HttpRequestException AndAlso DirectCast(ex.InnerException, HttpRequestException).StatusCode.HasValue
                Dim responseCode = CInt(DirectCast(ex.InnerException, HttpRequestException).StatusCode.Value)
                Return result & $" **Replacement not confirmed (HTTP {responseCode}).** Check Seerr before retrying."
            Catch ex As Exception
                Logger.WriteLogToConsole($"Replacement for Seerr request #{requestId} was not confirmed ({ex.GetType().Name}).")
                Return result & " **Replacement not confirmed.** Check Seerr before submitting again."
            End Try

            result &= $" New request **#{replacement.RequestId}** submitted to {destination.Name}."
            Try
                Dim presenter As New SeerrDownloadPresenter(context, client)
                Await presenter.AcknowledgeAcceptedRequestAsync(replacement, notice, replacementSummary:=result).ConfigureAwait(False)

                Return Nothing
            Catch ex As Exception
                result &= " Could not confirm notification tracking."
            End Try

            Return result
        End Function
    End Module
End Namespace

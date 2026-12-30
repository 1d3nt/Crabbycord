Namespace Classes.SeerrApi

    ''' <summary>
    ''' Confirms deletion or replacement of a selected Seerr film request.
    ''' </summary>
    Friend Module SeerrRequestPreview

        ''' <summary>
        ''' Checks the initiating member before looking up any requests.
        ''' </summary>
        ''' <param name="context">The member, Discord channel and command text.</param>
        ''' <param name="title">The film title supplied by the member.</param>
        ''' <param name="repeat">True to submit a replacement request after deletion.</param>
        ''' <returns>A task that completes when the preview closes.</returns>
        Friend Async Function ShowAsync(context As BotInteractionContext, title As String, repeat As Boolean) As Task
            If context.Member Is Nothing OrElse Not context.Member.IsBotCreatorOrGuildOwner() Then
                Return
            End If

            If title.Length = 0 Then
                Await context.Channel.SendMessageAsync("Use `crabby -sd <film>` or `crabby -sdr <film>`.").ConfigureAwait(False)
                Return
            End If

            Dim config = AppConfig.BotConfiguration
            Dim catalogue As New SeerrClient(config.SeerrBaseUrl, config.SeerrApiKey, context)
            Dim requests As New SeerrRequestClient(config.SeerrBaseUrl, config.SeerrApiKey)
            Dim failure As String = Nothing

            Try
                Dim result = Await SeerrRequestLookup.FindAsync(title, AddressOf catalogue.FetchSearchPageAsync,
                                                               AddressOf requests.GetFilmRequestsAsync).ConfigureAwait(False)
                If result.Limited Then
                    Await context.Channel.SendMessageAsync("Only the first five film search pages were checked. Use a more specific title if needed.").ConfigureAwait(False)
                End If

                If result.Matches.Count = 0 Then
                    Await context.Channel.SendMessageAsync("No matching film request found in Seerr. A film can be available without a request.").ConfigureAwait(False)
                    Return
                End If

                Await BrowseAsync(context, result.Matches, repeat, requests).ConfigureAwait(False)
            Catch ex As Exception
                Logger.WriteLogToConsole($"Seerr request preview failed ({ex.GetType().Name}).")
                failure = "Could not display the Seerr result. If you confirmed a request, check Seerr before retrying."
            End Try

            If failure IsNot Nothing Then
                Await context.Channel.SendMessageAsync(failure).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Allows the initiating administrator to browse matching requests and confirm one action.
        ''' </summary>
        ''' <param name="context">The original interaction.</param>
        ''' <param name="matches">Existing Seerr film requests.</param>
        ''' <param name="repeat">True to submit a replacement request after deletion.</param>
        ''' <param name="client">Reads current film availability before confirmation.</param>
        ''' <returns>A task representing the complete button interaction.</returns>
        Private Async Function BrowseAsync(context As BotInteractionContext, matches As List(Of SeerrFilmRequest),
                                           repeat As Boolean, client As SeerrRequestClient) As Task
            Dim index As Integer = 0
            Dim message As DiscordMessage = Nothing
            Dim choosing = matches.Count > 1
            Dim deadline = DateTimeOffset.UtcNow.AddSeconds(60)
            Dim outcome = "Confirmation expired. Nothing was changed."

            Do
                Dim item = matches(index)
                Dim id = $"seerr-manage:{Guid.NewGuid():N}:"
                Dim library = Await SeerrRequestLookup.GetLibraryAsync(item.Request).ConfigureAwait(False)
                Dim availabilityWarning = String.Empty
                If repeat AndAlso Not choosing Then
                    Dim details = Await client.GetDetailsAsync(item.Film).ConfigureAwait(False)
                    Select Case If(details.SelectToken("mediaInfo.status")?.ToObject(Of Integer)(), 0)
                        Case 5
                            availabilityWarning = "⚠️ **Seerr says this film is already available.**"
                        Case 4
                            availabilityWarning = "⚠️ **Seerr says this film is partially available.**"
                        Case Else
                            If item.Request.Value(Of Integer)("status") = 5 Then
                                availabilityWarning = "⚠️ **Seerr marks this request as completed.**"
                            End If
                    End Select
                End If

                Dim builder = BuildPrompt(item, repeat, library, choosing, index, matches.Count, id, availabilityWarning)

                If message Is Nothing Then
                    message = Await context.Channel.SendMessageAsync(builder).ConfigureAwait(False)
                    deadline = DateTimeOffset.UtcNow.AddSeconds(60)
                Else
                    Await message.ModifyAsync(builder).ConfigureAwait(False)
                End If

                Dim remaining = deadline - DateTimeOffset.UtcNow
                If remaining <= TimeSpan.Zero Then
                    Exit Do
                End If

                Dim choice = Await BotInstance.MClient.GetInteractivity().WaitForButtonAsync(message, context.Member, remaining).ConfigureAwait(False)
                If choice.TimedOut Then
                    Exit Do
                End If

                Await choice.Result.Interaction.CreateResponseAsync(InteractionResponseType.DeferredMessageUpdate).ConfigureAwait(False)
                If DateTimeOffset.UtcNow >= deadline OrElse choice.Result.User.Id <> context.Member.Id OrElse
                   Not context.Member.IsBotCreatorOrGuildOwner() Then
                    Exit Do
                End If

                Select Case choice.Result.Id
                    Case id & "prev"
                        If Not (choosing AndAlso index > 0) Then
                            Exit Do
                        End If

                        index -= 1
                    Case id & "next"
                        If Not (choosing AndAlso index < matches.Count - 1) Then
                            Exit Do
                        End If

                        index += 1
                    Case id & "select"
                        If Not choosing Then
                            Exit Do
                        End If

                        choosing = False
                        deadline = DateTimeOffset.UtcNow.AddSeconds(60)
                    Case id & "yes"
                        If choosing Then
                            Exit Do
                        End If

                        outcome = Await SeerrRequestActions.ApplyAsync(context, item, library, repeat, message).ConfigureAwait(False)
                        Exit Do
                    Case Else
                        outcome = "Cancelled. Nothing was changed."
                        Exit Do
                End Select
            Loop

            If outcome Is Nothing Then
                Return
            End If

            Dim closed As New DiscordMessageBuilder()
            closed.AddEmbed(New DiscordEmbedBuilder().WithTitle("Seerr • Request management").WithDescription(outcome))
            closed.AddComponents(New DiscordButtonComponent(ButtonStyle.Secondary, $"closed:{Guid.NewGuid():N}", "Closed", True))
            Await message.ModifyAsync(closed).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Builds a film selection or confirmation with the original request details.
        ''' </summary>
        ''' <param name="item">The current film request.</param>
        ''' <param name="repeat">True to request a replacement.</param>
        ''' <param name="library">The resolved Radarr destination.</param>
        ''' <param name="choosing">True while browsing more than one match.</param>
        ''' <param name="index">The zero-based position of the current match.</param>
        ''' <param name="count">The number of matching requests.</param>
        ''' <param name="id">The unique button prefix for this view.</param>
        ''' <param name="availabilityWarning">The current availability warning for a replacement.</param>
        ''' <returns>The Discord message with controls for the current step.</returns>
        Friend Function BuildPrompt(item As SeerrFilmRequest, repeat As Boolean, library As String, choosing As Boolean,
                                     index As Integer, count As Integer, id As String,
                                     Optional availabilityWarning As String = "") As DiscordMessageBuilder
            Dim action = If(repeat, "delete this request and submit it again", "delete this request")
            Dim question = If(choosing, $"Select a request ({index + 1} of {count}).", $"Are you sure you want to {action}?")
            If repeat AndAlso Not choosing Then
                If availabilityWarning.Length > 0 Then
                    question = availabilityWarning & vbLf & question
                End If

                question &= vbLf & $"The new request will use the same library ({library}). " &
                            "Deleting the request is permanent, even if Seerr rejects the new one. " &
                            "This does not delete the existing file or guarantee a different copy."
            End If

            Dim embed As New DiscordEmbedBuilder()
            embed.WithTitle(If(repeat, "Delete and re-request", "Delete Seerr request"))
            embed.WithDescription($"**{item.DisplayTitle}**{Environment.NewLine}{question}")
            SeerrRequestDisplay.AddDetails(embed, item, library)
            embed.WithFooter("Live action • 60 seconds to respond")

            Dim builder As New DiscordMessageBuilder()
            builder.AddEmbed(embed)
            If choosing Then
                builder.AddComponents(New DiscordButtonComponent(ButtonStyle.Secondary, id & "prev", "Previous", index = 0),
                                      New DiscordButtonComponent(ButtonStyle.Primary, id & "select", "Select"),
                                      New DiscordButtonComponent(ButtonStyle.Secondary, id & "next", "Next", index = count - 1),
                                      New DiscordButtonComponent(ButtonStyle.Secondary, id & "no", "Cancel"))
            Else
                builder.AddComponents(New DiscordButtonComponent(ButtonStyle.Danger, id & "yes", "Yes"),
                                      New DiscordButtonComponent(ButtonStyle.Secondary, id & "no", "No"))
            End If

            Return builder
        End Function
    End Module
End Namespace

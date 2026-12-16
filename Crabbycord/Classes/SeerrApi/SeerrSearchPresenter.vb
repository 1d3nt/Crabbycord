Namespace Classes.SeerrApi

    ''' <summary>
    ''' Presents Seerr search results and handles navigation in Discord.
    ''' </summary>
    Friend Class SeerrSearchPresenter

        ''' <summary>
        ''' The Discord interaction data associated with the search.
        ''' </summary>
        Private ReadOnly _botInteractionContext As BotInteractionContext

        ''' <summary>
        ''' Builds navigation and download buttons.
        ''' </summary>
        Private ReadOnly _buttonBuilder As New SeerrSearchButtonBuilder()

        ''' <summary>
        ''' Initializes the presenter for the requesting member and channel.
        ''' </summary>
        ''' <param name="botInteractionContext">The Discord interaction data.</param>
        Friend Sub New(botInteractionContext As BotInteractionContext)
            _botInteractionContext = botInteractionContext
        End Sub

        ''' <summary>
        ''' Displays results and navigates across API pages until the search expires.
        ''' </summary>
        ''' <param name="searchResponse">The initial filtered search response.</param>
        ''' <param name="fetchPage">The function used to retrieve another API page.</param>
        ''' <param name="requestDownload">The callback that starts confirmation for the title and audience selected by the member.</param>
        ''' <returns>A task representing the search interaction.</returns>
        Friend Async Function DisplaySearchResultsAsync(searchResponse As SeerrSearchResponse,
                                                        fetchPage As Func(Of Integer, Task(Of SeerrSearchResponse)),
                                                        requestDownload As Func(Of MediaSearchResult, Boolean, Task)) As Task
            Dim expiresAt As DateTimeOffset = DateTimeOffset.UtcNow.AddMinutes(2)
            Dim session As New SeerrSearchSession(searchResponse, fetchPage)

            If session.CurrentResponse.Results.Count = 0 Then
                Await session.MoveAsync(1, expiresAt).ConfigureAwait(False)
                If session.CurrentResponse.Results.Count = 0 Then
                    Await _botInteractionContext.Channel.SendMessageAsync("No films or TV series were found.").ConfigureAwait(False)
                    Return
                End If
            End If

            Dim sessionId As String = $"seerr:{Guid.NewGuid():N}"
            Dim message As DiscordMessage = Await _botInteractionContext.Channel.SendMessageAsync(
                BuildSearchMessage(session, sessionId)).ConfigureAwait(False)
            Dim interactivity = BotInstance.MClient.GetInteractivity()

            Do
                Dim remaining As TimeSpan = expiresAt - DateTimeOffset.UtcNow
                If remaining <= TimeSpan.Zero Then
                    Exit Do
                End If

                Dim interaction = Await interactivity.WaitForButtonAsync(message, _botInteractionContext.Member, remaining).ConfigureAwait(False)
                If interaction.TimedOut Then
                    Exit Do
                End If

                Await interaction.Result.Interaction.CreateResponseAsync(InteractionResponseType.DeferredMessageUpdate).ConfigureAwait(False)
                If DateTimeOffset.UtcNow >= expiresAt Then
                    Exit Do
                End If

                If interaction.Result.Id = $"{sessionId}:adults" OrElse interaction.Result.Id = $"{sessionId}:kids" Then
                    ' Close browsing before confirmation to prevent repeated submissions.
                    Dim selected = session.CurrentResponse.Results(session.SelectedIndex)
                    Dim closed = BuildSearchMessage(session, sessionId, hasExpired:=True)
                    closed.Content = "Selected for confirmation. This search is closed; no request is sent until you confirm."
                    Await message.ModifyAsync(closed).ConfigureAwait(False)
                    Dim isKids As Boolean = interaction.Result.Id = $"{sessionId}:kids"
                    Await requestDownload(selected, isKids).ConfigureAwait(False)
                    Return
                End If

                Dim direction As Integer
                Select Case interaction.Result.Id
                    Case $"{sessionId}:back"
                        direction = -1
                    Case $"{sessionId}:next"
                        direction = 1
                    Case Else
                        Continue Do
                End Select

                Dim navigationError As Boolean = False
                Try
                    Await session.MoveAsync(direction, expiresAt).ConfigureAwait(False)
                Catch ex As Exception
                    navigationError = True
                    Logger.WriteLogToConsole($"{StandardTimeFormat} Error in Seerr page navigation: {ex.Message}")
                End Try

                If DateTimeOffset.UtcNow >= expiresAt Then
                    Exit Do
                End If
                Dim builder As DiscordMessageBuilder = BuildSearchMessage(session, sessionId)
                If navigationError Then builder.Content = "Could not load the next results page. Your previous selection is unchanged; try again."
                Await message.ModifyAsync(builder).ConfigureAwait(False)
            Loop

            Await message.ModifyAsync(BuildSearchMessage(session, sessionId, hasExpired:=True)).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Builds the message containing the selected title and its buttons.
        ''' </summary>
        ''' <param name="session">The current browsing session.</param>
        ''' <param name="sessionId">The unique identifier of this search interaction.</param>
        ''' <param name="hasExpired">Whether the interaction has expired.</param>
        ''' <returns>The Discord message for the current selection.</returns>
        Private Function BuildSearchMessage(session As SeerrSearchSession,
                                            sessionId As String,
                                            Optional hasExpired As Boolean = False) As DiscordMessageBuilder
            Dim response As SeerrSearchResponse = session.CurrentResponse
            Dim result As MediaSearchResult = response.Results(session.SelectedIndex)
            Dim isAvailable As Boolean = result.MediaInfo IsNot Nothing AndAlso result.MediaInfo.Status.GetValueOrDefault() = 5
            Dim embed As DiscordEmbedBuilder = SeerrSearchEmbedBuilder.BuildEmbed(result, session.SelectedIndex + 1, response.Results.Count, response.Page, response.TotalPages)
            Dim buttons As DiscordComponent() = _buttonBuilder.BuildButtons(sessionId, session.CanGoBack, session.CanGoNext, isAvailable, hasExpired)
            Dim builder As New DiscordMessageBuilder With {
                .Content = If(hasExpired, "This search has expired. Run the command again to browse.", "Only the requesting member can browse. This search expires in two minutes.")
            }

            builder.AddEmbed(embed)
            builder.AddComponents(buttons)
            Return builder
        End Function
    End Class
End Namespace

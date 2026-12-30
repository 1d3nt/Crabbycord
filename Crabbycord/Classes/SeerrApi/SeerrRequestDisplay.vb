Namespace Classes.SeerrApi

    ''' <summary>
    ''' Formats the request information shared by status and confirmation embeds.
    ''' </summary>
    Friend Module SeerrRequestDisplay

        ''' <summary>
        ''' Displays one read-only page at a time and restricts navigation to the caller.
        ''' </summary>
        ''' <param name="context">The original interaction.</param>
        ''' <param name="count">The number of pages available.</param>
        ''' <param name="render">Builds an embed for a zero-based page index.</param>
        ''' <returns>A task that completes after the last navigation or timeout.</returns>
        Friend Async Function BrowseAsync(context As BotInteractionContext, count As Integer,
                                          render As Func(Of Integer, Task(Of DiscordEmbedBuilder))) As Task
            Dim index = 0
            Dim message As DiscordMessage = Nothing
            Dim deadline = DateTimeOffset.UtcNow.AddMinutes(2)

            Do
                Dim embed = Await render(index).ConfigureAwait(False)
                embed.WithColor(New DiscordColor("#E67E22"))
                Dim builder As New DiscordMessageBuilder()

                If count = 1 Then
                    Await context.Channel.SendMessageAsync(builder.AddEmbed(embed)).ConfigureAwait(False)
                    Return
                End If

                Dim id = $"seerr-view:{Guid.NewGuid():N}:"
                embed.WithFooter($"Page {index + 1} of {count}")
                builder.AddEmbed(embed)
                builder.AddComponents(New DiscordButtonComponent(ButtonStyle.Secondary, id & "prev", "Previous", index = 0),
                                      New DiscordButtonComponent(ButtonStyle.Secondary, id & "next", "Next", index = count - 1))

                If message Is Nothing Then
                    message = Await context.Channel.SendMessageAsync(builder).ConfigureAwait(False)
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
                If choice.Result.User.Id <> context.Member.Id OrElse DateTimeOffset.UtcNow >= deadline Then
                    Exit Do
                End If

                Select Case choice.Result.Id
                    Case id & "prev"
                        index = Math.Max(0, index - 1)
                    Case id & "next"
                        index = Math.Min(count - 1, index + 1)
                    Case Else
                        Exit Do
                End Select
            Loop

            Dim closed As New DiscordMessageBuilder()
            closed.AddEmbed(message.Embeds.First())
            closed.AddComponents(New DiscordButtonComponent(ButtonStyle.Secondary, $"closed:{Guid.NewGuid():N}", "Expired", True))
            Await message.ModifyAsync(closed).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Adds request metadata and the film poster without attaching any controls.
        ''' </summary>
        ''' <param name="embed">The embed being prepared.</param>
        ''' <param name="item">The selected film and its Seerr request.</param>
        ''' <param name="library">The resolved destination label.</param>
        Friend Sub AddDetails(embed As DiscordEmbedBuilder, item As SeerrFilmRequest, library As String)
            Dim row = item.Request
            Dim requester = If(row.SelectToken("requestedBy.displayName")?.ToString(), row.SelectToken("requestedBy.username")?.ToString())
            Dim requestedOn = FormatRequestedOn(row("createdAt"))

            embed.AddField("Request ID", $"#{row.Value(Of Integer)("id")}", True)
            embed.AddField("Request status", StatusName(row.Value(Of Integer)("status")), True)
            embed.AddField("Library", library, True)
            embed.AddField("Requested by (Seerr)", If(String.IsNullOrWhiteSpace(requester), "Unknown", requester), True)
            embed.AddField("Requested on", requestedOn, True)

            If Not String.IsNullOrWhiteSpace(item.Film.PosterPath) Then
                embed.WithThumbnail($"https://image.tmdb.org/t/p/w342{item.Film.PosterPath}")
            End If
        End Sub

        ''' <summary>
        ''' Formats the Seerr creation timestamp as a Discord calendar date.
        ''' </summary>
        ''' <param name="timestamp">The createdAt token from the request.</param>
        ''' <returns>A Discord timestamp or Unknown when the date is missing or invalid.</returns>
        ''' <remarks>
        ''' Read dates parsed by Newtonsoft directly to avoid swapping the day and month.
        ''' Interpret timestamps without an explicit offset as UTC.
        ''' </remarks>
        Private Function FormatRequestedOn(timestamp As JToken) As String
            If timestamp Is Nothing Then
                Return "Unknown"
            End If

            Dim created As DateTimeOffset
            Select Case timestamp.Type
                Case JTokenType.Date
                    created = timestamp.ToObject(Of DateTimeOffset)()
                Case JTokenType.String
                    If Not DateTimeOffset.TryParse(timestamp.ToString(), Globalization.CultureInfo.InvariantCulture,
                                                   Globalization.DateTimeStyles.AssumeUniversal, created) Then
                        Return "Unknown"
                    End If
                Case Else
                    Return "Unknown"
            End Select

            Return $"<t:{created.ToUnixTimeSeconds()}:D>"
        End Function

        ''' <summary>
        ''' Describes the request state independently of library availability.
        ''' </summary>
        ''' <param name="status">The Seerr request status code.</param>
        ''' <returns>The status label shown in the embed.</returns>
        Friend Function StatusName(status As Integer) As String
            Select Case status
                Case 1
                    Return "Pending"
                Case 2
                    Return "Approved"
                Case 3
                    Return "Declined"
                Case 4
                    Return "Failed"
                Case 5
                    Return "Completed"
                Case Else
                    Return "Unknown"
            End Select
        End Function
    End Module
End Namespace

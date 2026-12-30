Imports System.Globalization

Namespace Classes.BotOutput.BirthdaysHandler

    ''' <summary>
    ''' Displays upcoming birthdays for the current guild.
    ''' </summary>
    Friend MustInherit Class BirthdayListPresenter

        ''' <summary>
        ''' Sends the guild birthday list in order of the next occurrence.
        ''' </summary>
        ''' <param name="context">The command context for the current guild.</param>
        ''' <returns>A task representing delivery of the birthday list.</returns>
        ''' <exception cref="UnauthorizedException">Discord denied access to the channel.</exception>
        ''' <exception cref="SQLiteException">Saved birthdays could not be loaded.</exception>
        Friend Shared Async Function DisplayAsync(context As CommandContext) As Task
            Dim entries = Await BirthdayMemberResolver.GetUpcomingAsync(context.Guild).ConfigureAwait(False)

            If entries.Count = 0 Then
                Dim emptyList As New DiscordEmbedBuilder With {
                    .Title = "Upcoming birthdays",
                    .Description = "Nobody in this server has a saved birthday yet."
                }
                Await context.RespondAsync(embed:=emptyList).ConfigureAwait(False)

                Return
            End If

            For Each page In entries.Chunk(25)
                Dim lines = page.Select(Function(entry) $"**{entry.Due.ToString("d MMMM", CultureInfo.GetCultureInfo("en-GB"))}** {entry.Member.Mention}")
                Dim embed As New DiscordEmbedBuilder With {
                    .Title = "Upcoming birthdays",
                    .Description = String.Join(vbLf, lines)
                }
                Await context.RespondAsync(embed:=embed).ConfigureAwait(False)
            Next
        End Function
    End Class
End Namespace

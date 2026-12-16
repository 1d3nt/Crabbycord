Imports System.Globalization

Namespace Classes.BotOutput.BirthdaysHandler

    ''' <summary>
    ''' Displays the upcoming birthdays of members in the current guild.
    ''' </summary>
    Friend MustInherit Class BirthdayListPresenter

        ''' <summary>
        ''' Sends the guild birthday list in order of the next occurrence.
        ''' </summary>
        ''' <param name="context">The command context for the current guild.</param>
        ''' <returns>A task representing delivery of the birthday list.</returns>
        Friend Shared Async Function DisplayAsync(context As CommandContext) As Task
            Dim ukTimeZone = TimeZoneInfo.FindSystemTimeZoneById("GMT Standard Time")
            Dim today = TimeZoneInfo.ConvertTimeFromUtc(Date.UtcNow, ukTimeZone).Date
            Dim birthdays = Await BirthdayRecords.GetBirthdayDatesAsync().ConfigureAwait(False)
            Dim entries As New List(Of (Due As Date, Member As DiscordMember))

            For Each birthday In birthdays
                Try
                    Dim member = Await context.Guild.GetMemberAsync(birthday.UserId).ConfigureAwait(False)
                    entries.Add((GetNextBirthday(today, birthday.Month, birthday.Day), member))
                Catch ex As NotFoundException
                    Continue For
                End Try
            Next

            If entries.Count = 0 Then
                Dim emptyList As New DiscordEmbedBuilder With {
                    .Title = "Upcoming birthdays",
                    .Description = "Nobody in this server has a saved birthday yet."
                }
                Await context.RespondAsync(embed:=emptyList).ConfigureAwait(False)

                Return
            End If

            Dim ordered = entries.OrderBy(Function(entry) entry.Due).
                ThenBy(Function(entry) entry.Member.DisplayName, StringComparer.OrdinalIgnoreCase)

            For Each page In ordered.Chunk(25)
                Dim lines = page.Select(Function(entry) $"**{entry.Due.ToString("d MMMM", CultureInfo.GetCultureInfo("en-GB"))}** {entry.Member.Mention}")
                Dim embed As New DiscordEmbedBuilder With {
                    .Title = "Upcoming birthdays",
                    .Description = String.Join(vbLf, lines)
                }
                Await context.RespondAsync(embed:=embed).ConfigureAwait(False)
            Next
        End Function

        ''' <summary>
        ''' Finds the next date that matches a saved birthday, including leap days.
        ''' </summary>
        ''' <param name="today">The current UK date.</param>
        ''' <param name="month">The birthday month.</param>
        ''' <param name="day">The birthday day.</param>
        ''' <returns>The next matching date, including today.</returns>
        Private Shared Function GetNextBirthday(today As Date, month As Integer, day As Integer) As Date
            Dim year = today.Year

            While year <= Date.MaxValue.Year
                If day <= Date.DaysInMonth(year, month) Then
                    Dim candidate As New Date(year, month, day)

                    If candidate >= today Then
                        Return candidate
                    End If
                End If

                year += 1
            End While

            Throw New ArgumentOutOfRangeException(NameOf(day), "The birthday does not occur in the supported date range.")
        End Function
    End Class
End Namespace

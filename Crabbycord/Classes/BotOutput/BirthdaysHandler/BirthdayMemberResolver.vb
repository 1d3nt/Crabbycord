Namespace Classes.BotOutput.BirthdaysHandler

    ''' <summary>
    ''' Matches saved birthdays to current guild members for greetings and lists.
    ''' </summary>
    Friend MustInherit Class BirthdayMemberResolver

        ''' <summary>
        ''' Retrieves the guild members with a birthday on the supplied date.
        ''' </summary>
        ''' <param name="guild">The guild where birthdays are announced.</param>
        ''' <param name="birthdayDate">The date to check for birthdays.</param>
        ''' <returns>The current members whose birthdays match the date.</returns>
        ''' <exception cref="SQLiteException">The birthday lookup failed.</exception>
        Friend Shared Async Function GetBirthdayMembersAsync(guild As DiscordGuild, birthdayDate As Date) As Task(Of List(Of DiscordMember))
            Dim userIds = Await BirthdayDatabaseHandler.GetBirthdayUserIdsAsync(birthdayDate).ConfigureAwait(False)
            Dim members As New List(Of DiscordMember)

            For Each userId In userIds
                Try
                    Dim member = Await guild.GetMemberAsync(userId, updateCache:=True).ConfigureAwait(False)
                    members.Add(member)
                Catch ex As NotFoundException
                    ' The saved user is no longer a member of this guild.
                End Try
            Next

            Return members
        End Function

        ''' <summary>
        ''' Resolves upcoming birthdays for current members of a guild.
        ''' </summary>
        ''' <param name="guild">The guild whose members should be listed.</param>
        ''' <returns>Upcoming dates and members ordered by date and display name.</returns>
        ''' <exception cref="SQLiteException">The saved dates could not be read.</exception>
        ''' <exception cref="ArgumentOutOfRangeException">A saved month or day is invalid.</exception>
        ''' <remarks>
        ''' Members who left the guild are omitted. Leap days use their next actual occurrence.
        ''' </remarks>
        Friend Shared Async Function GetUpcomingAsync(guild As DiscordGuild) As Task(Of List(Of (Due As Date, Member As DiscordMember)))
            Dim today = TimeZoneInfo.ConvertTimeFromUtc(Date.UtcNow, BirthdayDateCalculator.UkTimeZone).Date
            Dim birthdays = Await BirthdayDatabaseHandler.GetBirthdayDatesAsync().ConfigureAwait(False)
            Dim entries As New List(Of (Due As Date, Member As DiscordMember))

            For Each birthday In birthdays
                Try
                    Dim member = Await guild.GetMemberAsync(birthday.UserId).ConfigureAwait(False)
                    entries.Add((BirthdayDateCalculator.GetNextBirthday(today, birthday.Month, birthday.Day), member))
                Catch ex As NotFoundException
                    Continue For
                End Try
            Next

            Return entries.OrderBy(Function(entry) entry.Due).
                ThenBy(Function(entry) entry.Member.DisplayName, StringComparer.OrdinalIgnoreCase).ToList()
        End Function
    End Class
End Namespace

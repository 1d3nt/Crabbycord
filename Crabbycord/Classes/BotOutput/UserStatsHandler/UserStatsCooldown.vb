Namespace Classes.BotOutput.UserStatsHandler

    ''' <summary>
    ''' Limits manual leaderboard requests to one per member and report type each hour.
    ''' </summary>
    ''' <remarks>
    ''' Aliases share the same limit. Scheduled posts bypass this in-memory check.
    ''' </remarks>
    Friend NotInheritable Class UserStatsCooldown

        ''' <summary>
        ''' Identifies the two accounts belonging to Sam and Richy.
        ''' </summary>
        Private Shared ReadOnly ExemptUserIds As New HashSet(Of ULong) From {308197083037433857UL, 403849489812684811UL}

        ''' <summary>
        ''' Stores the next permitted UTC time for each member and report type.
        ''' </summary>
        Private Shared ReadOnly Expiries As New Dictionary(Of (UserId As ULong, Weekly As Boolean), DateTimeOffset)()

        ''' <summary>
        ''' Prevents instances of this shared cooldown tracker.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Reserves a request or replies with the time the member can try again.
        ''' </summary>
        ''' <param name="context">The incoming Discord command.</param>
        ''' <param name="isWeekly">True for weekly reports and False for daily reports.</param>
        ''' <returns>A task returning True when the report may proceed.</returns>
        ''' <remarks>
        ''' The reservation starts when the command is accepted. Discord calls occur outside the lock.
        ''' </remarks>
        ''' <exception cref="ArgumentNullException">The command context is Nothing.</exception>
        Friend Shared Async Function TryBeginAsync(context As CommandContext, isWeekly As Boolean) As Task(Of Boolean)
            ArgumentNullException.ThrowIfNull(context)
            Dim userId = context.User.Id
            If ExemptUserIds.Contains(userId) Then Return True

            Dim key = (UserId:=userId, Weekly:=isWeekly)
            Dim retryAt As DateTimeOffset
            SyncLock Expiries
                Dim nowUtc = DateTimeOffset.UtcNow
                If Not Expiries.TryGetValue(key, retryAt) OrElse retryAt <= nowUtc Then
                    For Each expired In Expiries.Where(Function(entry) entry.Value <= nowUtc).ToArray()
                        Expiries.Remove(expired.Key)
                    Next
                    Expiries(key) = nowUtc.AddHours(1)
                    Return True
                End If
            End SyncLock

            Dim report = If(isWeekly, "Weekly", "Daily")
            Await context.RespondAsync($"⏳ {report} stats have a 1-hour cooldown. Try again <t:{retryAt.ToUnixTimeSeconds()}:R>.").ConfigureAwait(False)
            Return False
        End Function

    End Class

End Namespace

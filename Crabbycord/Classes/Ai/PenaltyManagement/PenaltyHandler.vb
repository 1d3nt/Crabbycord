Imports Crabbycord.Classes.Ai.PenaltyManagement.Classes

Namespace Classes.Ai.PenaltyManagement

    ''' <summary>
    ''' Applies the same strike window and blacklist rules to all four AI routes.
    ''' </summary>
    Friend MustInherit Class PenaltyHandler

        ''' <summary>
        ''' Limits concurrent operations on the same member without retaining a lock per user.
        ''' </summary>
        Private Shared ReadOnly MemberLocks As SemaphoreSlim() =
            Enumerable.Range(0, 128).Select(Function(index) New SemaphoreSlim(1, 1)).ToArray()

        ''' <summary>
        ''' Specifies the number of violations that trigger a blacklist.
        ''' </summary>
        Private Const StrikeLimit As Integer = 3

        ''' <summary>
        ''' Defines the fixed interval starting at the first strike.
        ''' </summary>
        Private Shared ReadOnly StrikeWindow As TimeSpan = TimeSpan.FromMinutes(10)

        ''' <summary>
        ''' Defines how long the third strike blocks AI access.
        ''' </summary>
        Private Shared ReadOnly PenaltyDuration As TimeSpan = TimeSpan.FromHours(2)

        ''' <summary>
        ''' Checks saved restrictions and acquires the provider lock for an eligible request.
        ''' </summary>
        ''' <remarks>
        ''' The bot creator and guild owner wait silently for the provider lock and bypass all penalty checks.
        ''' For other members, a busy provider or an active cooldown counts as one violation. The caller
        ''' releases the provider lock in Finally only when this method returns Nothing.
        ''' API results never change the strike count.
        ''' </remarks>
        ''' <param name="member">The requesting guild member.</param>
        ''' <param name="tryAcquire">Attempts to reserve the provider.</param>
        ''' <param name="isCoolingDown">Checks the current handler cooldown.</param>
        ''' <returns>Nothing for admission, otherwise the message to deliver.</returns>
        Friend Shared Async Function TryBeginAsync(member As DiscordMember, tryAcquire As Func(Of Boolean),
                                                  isCoolingDown As Func(Of Boolean)) As Task(Of String)
            If member.IsBotCreatorOrGuildOwner() Then
                While Not tryAcquire()
                    Await Task.Delay(100).ConfigureAwait(False)
                End While

                Return Nothing
            End If

            Dim gate = GetMemberLock(member.Id)
            Await gate.WaitAsync().ConfigureAwait(False)
            Try
                Dim record = Await PenaltyDatabaseHandler.AccessAsync(member.Guild.Id, member.Id).ConfigureAwait(False)
                If record IsNot Nothing AndAlso record.BlacklistExpiresUtc.HasValue Then
                    If record.BlacklistExpiresUtc.Value > DateTimeOffset.UtcNow Then
                        Return FormatPenalty(record)
                    End If

                    Await PenaltyRoleHandler.ReconcileAsync(member.Guild, record).ConfigureAwait(False)
                End If

                If Not isCoolingDown() AndAlso tryAcquire() Then
                    Return Nothing
                End If

                Return Await RecordViolationAsync(member).ConfigureAwait(False)
            Catch ex As Exception
                Logger.WriteErrorToConsole($"Failed to check AI penalties for member {member.Id}.", ex)
                Return "I couldn't check the AI spam limit. Please try again later."
            Finally
                gate.Release()
            End Try
        End Function

        ''' <summary>
        ''' Commits a strike before attempting to assign a Discord role.
        ''' </summary>
        ''' <param name="member">The member who triggered the violation.</param>
        ''' <returns>The numbered warning or the saved penalty expiry.</returns>
        ''' <exception cref="SQLiteException">The strike could not be persisted.</exception>
        Private Shared Async Function RecordViolationAsync(member As DiscordMember) As Task(Of String)
            Dim nowUtc = DateTimeOffset.UtcNow
            Dim record = Await PenaltyDatabaseHandler.AccessAsync(member.Guild.Id, member.Id,
                Function(previous) AddStrike(previous, member, nowUtc)).ConfigureAwait(False)

            If record.StrikeCount < StrikeLimit Then
                Return $"⚠️ **Warning ({record.StrikeCount}/{StrikeLimit} strikes):** I'm currently processing a request or cooldown is active. Please wait!"
            End If

            Try
                Await PenaltyRoleHandler.ReconcileAsync(member.Guild, record).ConfigureAwait(False)
            Catch ex As Exception
                Logger.WriteErrorToConsole($"AI blacklist update pending for member {member.Id}.", ex)
            End Try

            Return FormatPenalty(record)
        End Function

        ''' <summary>
        ''' Calculates the next strike within a single database transaction.
        ''' </summary>
        ''' <param name="previous">The existing row, or Nothing for the first violation.</param>
        ''' <param name="member">The member whose strikes are being counted.</param>
        ''' <param name="nowUtc">The current violation time in UTC.</param>
        ''' <returns>The updated record with a fixed expiry once the limit is reached.</returns>
        Private Shared Function AddStrike(previous As PenaltyRecord, member As DiscordMember, nowUtc As DateTimeOffset) As PenaltyRecord
            If previous IsNot Nothing AndAlso previous.BlacklistExpiresUtc.HasValue Then
                Return previous
            End If

            If previous Is Nothing OrElse nowUtc - previous.FirstStrikeUtc > StrikeWindow Then
                previous = New PenaltyRecord With {
                    .GuildId = member.Guild.Id,
                    .UserId = member.Id,
                    .FirstStrikeUtc = nowUtc,
                    .PenaltyStatus = "Warning"
                }
            End If

            previous.UserName = member.Username
            previous.LastStrikeUtc = nowUtc
            previous.StrikeCount += 1

            If previous.StrikeCount >= StrikeLimit Then
                previous.BlacklistExpiresUtc = nowUtc.Add(PenaltyDuration)
                previous.PenaltyStatus = "Pending"
            End If

            Return previous
        End Function

        ''' <summary>
        ''' Formats the saved AI restriction without assuming Discord accepted a role change.
        ''' </summary>
        ''' <param name="record">The unexpired penalty.</param>
        ''' <returns>The strike limit and expiry in the member's local Discord time.</returns>
        Private Shared Function FormatPenalty(record As PenaltyRecord) As String
            Return $"⛔ **Access denied ({StrikeLimit}/{StrikeLimit} strikes).** AI access is suspended until <t:{record.BlacklistExpiresUtc.Value.ToUnixTimeSeconds()}:f>."
        End Function

        ''' <summary>
        ''' Reloads a scheduled penalty under the same lock used for live requests.
        ''' </summary>
        ''' <param name="guild">The available Discord guild.</param>
        ''' <param name="userId">The member whose role needs reconciliation.</param>
        ''' <returns>A task representing one recovery attempt.</returns>
        ''' <exception cref="SQLiteException">The record could not be loaded or saved.</exception>
        ''' <exception cref="UnauthorizedException">Discord refused the role change.</exception>
        Friend Shared Async Function RecoverAsync(guild As DiscordGuild, userId As ULong) As Task
            Dim gate = GetMemberLock(userId)
            Await gate.WaitAsync().ConfigureAwait(False)
            Try
                Dim record = Await PenaltyDatabaseHandler.AccessAsync(guild.Id, userId).ConfigureAwait(False)
                If record IsNot Nothing AndAlso record.BlacklistExpiresUtc.HasValue Then
                    Await PenaltyRoleHandler.ReconcileAsync(guild, record).ConfigureAwait(False)
                End If
            Finally
                gate.Release()
            End Try
        End Function

        ''' <summary>
        ''' Selects the same asynchronous lock for every request from a member.
        ''' </summary>
        ''' <param name="userId">The Discord user ID.</param>
        ''' <returns>The lock guarding this member's penalty operations.</returns>
        Private Shared Function GetMemberLock(userId As ULong) As SemaphoreSlim
            Return MemberLocks(CInt(userId Mod CULng(MemberLocks.Length)))
        End Function
    End Class
End Namespace

Imports Crabbycord.Classes.Ai.PenaltyManagement.Classes

Namespace Classes.Ai.PenaltyManagement

    ''' <summary>
    ''' Reconciles saved penalties with Discord blacklist roles.
    ''' </summary>
    Friend MustInherit Class PenaltyRoleHandler

        ''' <summary>
        ''' Applies or expires one saved penalty while the member's operation is serialized.
        ''' </summary>
        ''' <remarks>
        ''' Only roles recorded for a grant attempt may be removed. Missing roles and
        ''' failed Discord requests leave the record available for the next pass.
        ''' </remarks>
        ''' <param name="guild">The guild owning the role.</param>
        ''' <param name="record">The saved penalty with an expiry time.</param>
        ''' <returns>A task representing reconciliation.</returns>
        ''' <exception cref="UnauthorizedException">Discord refused the role change.</exception>
        Friend Shared Async Function ReconcileAsync(guild As DiscordGuild, record As PenaltyRecord) As Task
            Dim member As DiscordMember
            Try
                member = Await guild.GetMemberAsync(record.UserId, updateCache:=True).ConfigureAwait(False)
            Catch ex As NotFoundException
                member = Nothing
            End Try

            If member Is Nothing Then
                If record.BlacklistExpiresUtc.Value <= DateTimeOffset.UtcNow Then
                    Await ClearAsync(record).ConfigureAwait(False)
                End If
                Return
            End If

            If record.BlacklistExpiresUtc.Value <= DateTimeOffset.UtcNow OrElse member.IsBotCreatorOrGuildOwner() Then
                Await RemoveAsync(member, record).ConfigureAwait(False)
                Return
            End If

            If record.PenaltyStatus = "Pending" OrElse record.PenaltyStatus = "Granting" Then
                Await GrantAsync(member, record).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Records grant intent before requesting a role from Discord.
        ''' </summary>
        ''' <param name="member">The current guild member.</param>
        ''' <param name="record">The pending penalty.</param>
        ''' <returns>A task representing the grant and status update.</returns>
        ''' <exception cref="UnauthorizedException">Crabby cannot assign the role.</exception>
        Private Shared Async Function GrantAsync(member As DiscordMember, record As PenaltyRecord) As Task
            Dim role = member.Guild.Roles.Values.FirstOrDefault(
                Function(candidate) candidate.Name.Equals("BotBlackList", StringComparison.OrdinalIgnoreCase) AndAlso
                                    (Not record.BlacklistRoleId.HasValue OrElse candidate.Id = record.BlacklistRoleId.Value))

            If role Is Nothing Then
                Return
            End If

            If member.Roles.Any(Function(existing) existing.Id = role.Id) Then
                If record.PenaltyStatus = "Pending" Then
                    Await SaveStatusAsync(record, "External").ConfigureAwait(False)
                    Return
                End If
            Else
                record.BlacklistRoleId = role.Id
                Await SaveStatusAsync(record, "Granting").ConfigureAwait(False)
                Dim refusal As UnauthorizedException = Nothing
                Try
                    Await member.GrantRoleAsync(role, "Three AI spam strikes").ConfigureAwait(False)
                Catch ex As UnauthorizedException
                    refusal = ex
                End Try

                If refusal IsNot Nothing Then
                    record.BlacklistRoleId = Nothing
                    Await SaveStatusAsync(record, "Pending").ConfigureAwait(False)
                    Throw refusal
                End If
            End If

            Await SaveStatusAsync(record, "Active").ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Removes only the recorded blacklist role and clears the completed penalty.
        ''' </summary>
        ''' <param name="member">The member whose penalty ended.</param>
        ''' <param name="record">The saved role assignment.</param>
        ''' <returns>A task representing removal and cleanup.</returns>
        ''' <exception cref="UnauthorizedException">Crabby cannot revoke the role.</exception>
        Private Shared Async Function RemoveAsync(member As DiscordMember, record As PenaltyRecord) As Task
            If record.BlacklistRoleId.HasValue AndAlso record.PenaltyStatus <> "External" Then
                Dim role = member.Roles.FirstOrDefault(Function(item) item.Id = record.BlacklistRoleId.Value)
                If role IsNot Nothing AndAlso role.Name.Equals("BotBlackList", StringComparison.OrdinalIgnoreCase) Then
                    Await SaveStatusAsync(record, "Removing").ConfigureAwait(False)
                    Await member.RevokeRoleAsync(role, "AI spam penalty ended").ConfigureAwait(False)
                End If
            End If

            Await ClearAsync(record).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Saves the current stage so interrupted Discord operations can resume.
        ''' </summary>
        ''' <param name="record">The penalty being processed.</param>
        ''' <param name="status">The new role assignment stage.</param>
        ''' <returns>A task representing the committed update.</returns>
        ''' <exception cref="SQLiteException">The status could not be saved.</exception>
        Private Shared Async Function SaveStatusAsync(record As PenaltyRecord, status As String) As Task
            record.PenaltyStatus = status
            Await PenaltyDatabaseHandler.AccessAsync(record.GuildId, record.UserId, Function(previous) record).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Deletes a completed penalty after the role is resolved.
        ''' </summary>
        ''' <param name="record">The completed penalty.</param>
        ''' <returns>A task representing deletion.</returns>
        ''' <exception cref="SQLiteException">The record could not be deleted.</exception>
        Private Shared Async Function ClearAsync(record As PenaltyRecord) As Task
            Await PenaltyDatabaseHandler.AccessAsync(record.GuildId, record.UserId, Function(previous) Nothing).ConfigureAwait(False)
        End Function
    End Class
End Namespace

Imports System.Threading
Imports DSharpPlus.Interactivity.EventHandling

Namespace Classes.BotOutput

    ''' <summary>
    ''' The <see cref="LotteryMute"/> class handles the lottery system, which grants timeout powers.
    ''' </summary>
    ''' <remarks>
    ''' This class is not currently integrated into the active bot runtime commands but is preserved for future automated server event implementation layers.
    ''' </remarks>
    <UsedImplicitly>
    Friend Class LotteryMute

        ''' <summary>
        ''' Represents the time window for user interaction after the lottery starts (30 minutes).
        ''' </summary>
        Private Const InteractionDuration As Integer = 1 ' In minutes

        ' ReSharper disable once UnusedMember.Local
        ''' <summary>
        ''' Stores the timer instance for the lottery.
        ''' </summary>
        Private Shared _lotteryTimer As Timer

        ' ReSharper disable once UnusedMember.Global
        ''' <summary>
        ''' Checks if anyone has been assigned the @TimeoutTyrant role.
        ''' </summary>
        Friend Shared Async Sub CheckTimeoutTyrantRole()
            Dim channel As DiscordChannel = Await GetDefaultTextChannel()
            Dim members As IReadOnlyCollection(Of DiscordMember) = Nothing

            If BotInstance.MGuild IsNot Nothing Then
                Dim guildId As ULong = BotInstance.MGuild.Id
                Dim guild = Await BotInstance.MClient.GetGuildAsync(guildId)
        
                If guild IsNot Nothing Then
                    members = Await guild.GetAllMembersAsync()
                Else
                    Await SendMessageAsync(channel, "The guild could not be found.")
                End If
            Else
                Await SendMessageAsync(channel, "MGuild is not initialized.")
            End If

            Const timeoutTyrantRoleId As ULong = 1345841230671515829
            Dim timeoutTyrantUsers = members.Where(Function(member) member.Roles.Any(Function(role) role.Id = timeoutTyrantRoleId)).ToList()

            If timeoutTyrantUsers.Count <> 0 Then
                Await HandleTimeoutTyrantRoleAssigned(timeoutTyrantUsers)
            Else
                Await StartLotterySystem()
            End If
        End Sub


        ''' <summary>
        ''' Starts the lottery system, allowing users to participate.
        ''' </summary>
        Private Shared Async Function StartLotterySystem() As Task
            Dim channel = Await GetDefaultTextChannel()
            Await RemoveTimeoutTyrantRoleFromUsers(channel)
            Dim lotteryMessage = Await SendMessageAsync(channel, "@here The mute lottery has started! React with 🎉 to enter.")
            Dim reactions = Await CollectReactionsAsync(lotteryMessage, TimeSpan.FromMinutes(InteractionDuration))
            Dim reactionNames = String.Join(", ", reactions.Select(Function(r) r.Emoji.Name))
            Await SendMessageAsync(channel, $"Reactions count: {reactions.Count} | Reaction names: {reactionNames}")
            Dim enteredUsers = GetUsersWhoReacted(reactions)


            If enteredUsers.Count > 0 Then
                Dim winner = enteredUsers(New Random().Next(enteredUsers.Count))
                Dim guild = Await BotInstance.MClient.GetGuildAsync(channel.GuildId.Value)
                Dim role = guild.Roles.FirstOrDefault(Function(r) r.Value.Name = "TimeoutTyrant").Value

                If role Is Nothing Then
                    Await SendMessageAsync(channel, "The @TimeoutTyrant role does not exist.")
                    Return
                End If

                Await SendMessageAsync(channel, $"Congratulations {winner.Mention}, you have won the lottery! You have been assigned {role.Mention} for a week!")
                Await AssignRoleToUser(winner, role)
            Else
                Await SendMessageAsync(channel, "No one entered the lottery.")
            End If
        End Function

        ''' <summary>
        ''' Removes the @TimeoutTyrant role from all users in the channel.
        ''' </summary>
        Private Shared Async Function RemoveTimeoutTyrantRoleFromUsers(channel As DiscordChannel) As Task
            Dim guild = Await BotInstance.MClient.GetGuildAsync(channel.GuildId.Value)
            Dim role = guild.Roles.FirstOrDefault(Function(r) r.Value.Name = "TimeoutTyrant").Value

            If role Is Nothing Then
                Return
            End If

            Dim membersWithRole = Await GetUsersWithRole(role.Name, guild.Id)
            For Each member In membersWithRole
                Await RemoveRoleFromUser(member, role)
            Next
        End Function

        ''' <summary>
        ''' Retrieves a list of users who have a specific role.
        ''' </summary>
        Private Shared Async Function GetUsersWithRole(roleName As String, guildId As ULong) As Task(Of List(Of DiscordMember))
            Dim guild = Await BotInstance.MClient.GetGuildAsync(guildId)
            Dim role = guild.Roles.FirstOrDefault(Function(r) r.Value.Name = roleName).Value
            If role Is Nothing Then
                Return New List(Of DiscordMember)()
            End If
            Dim members = Await BotInstance.MGuild.GetAllMembersAsync()
            Return members.Where(Function(m) m.Roles.Contains(role)).ToList()
        End Function

        ''' <summary>
        ''' Removes a role from a user.
        ''' </summary>
        Private Shared Async Function RemoveRoleFromUser(user As DiscordMember, role As DiscordRole) As Task
            Await user.RevokeRoleAsync(role)
            Dim channel = Await GetDefaultTextChannel()
            Await SendMessageAsync(channel, $"Role {role.Mention} has been removed from {user.Mention}.")
        End Function

        ''' <summary>
        ''' Assigns a role to a user.
        ''' </summary>
        Private Shared Async Function AssignRoleToUser(user As DiscordMember, role As DiscordRole) As Task
            Await user.GrantRoleAsync(role)
            Dim channel = Await GetDefaultTextChannel()
            Await SendMessageAsync(channel, $"Role {role.Mention} has been assigned to {user.Mention}.")
        End Function


        ''' <summary>
        ''' Handles the case where a user has been assigned the @TimeoutTyrant role.
        ''' Currently, does nothing for now, but can be implemented later.
        ''' </summary>
        ''' <param name="users">A list of users who have the @TimeoutTyrant role.</param>
        Private Shared Async Function HandleTimeoutTyrantRoleAssigned(users As List(Of DiscordMember)) As Task
            Dim usernames = String.Join(", ", users.Select(Function(user) user.Username))
            Dim channel = Await GetDefaultTextChannel()
            Await SendMessageAsync(channel, $"Users with the @TimeoutTyrant role: {usernames}")
            Await Task.CompletedTask
        End Function

        ''' <summary>
        ''' Retrieves the default text channel by its specific ID.
        ''' </summary>
        ''' <returns>The Discord channel with the given ID.</returns>
        Private Shared Async Function GetDefaultTextChannel() As Task(Of DiscordChannel)
            Return Await BotInstance.MClient.GetChannelAsync(765942214706069539)
        End Function

        ''' <summary>
        ''' Sends a message to the specified channel asynchronously.
        ''' </summary>
        ''' <param name="channel">The channel to send the message to.</param>
        ''' <param name="message">The message to send.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        Private Shared Async Function SendMessageAsync(channel As DiscordChannel, message As String) As Task(Of DiscordMessage)
            Return Await channel.SendMessageAsync(message)
        End Function

        ''' <summary>
        ''' Collects reactions on a message for a specified duration asynchronously.
        ''' </summary>
        ''' <param name="message">The message to collect reactions on.</param>
        ''' <param name="duration">The duration to collect reactions for.</param>
        ''' <returns>A collection of reactions.</returns>
        Private Shared Async Function CollectReactionsAsync(message As DiscordMessage, duration As TimeSpan) As Task(Of IReadOnlyCollection(Of Reaction))
            Dim interactivity = BotInstance.MClient.GetInteractivity()
            Return Await interactivity.CollectReactionsAsync(message, duration)
        End Function

        ''' <summary>
        ''' Retrieves the users who reacted with the 🎉 emoji.
        ''' </summary>
        ''' <param name="reactions">The reactions to analyze.</param>
        ''' <returns>A list of users who reacted with the 🎉 emoji.</returns>
        Private Shared Function GetUsersWhoReacted(reactions As IEnumerable(Of Reaction)) As List(Of DiscordMember)
            Return reactions.Where(Function(r) r.Emoji.Name = "🎉").
                    SelectMany(Function(r) r.Users).
                    Select(Function(user) BotInstance.GetDiscordMemberAsync(user.Id).Result).
                    ToList()
        End Function

    End Class
End Namespace

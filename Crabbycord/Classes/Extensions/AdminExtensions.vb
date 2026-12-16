Namespace Classes.Extensions

    ''' <summary>Contains methods that extend the <see cref="IEnumerable(Of DiscordRole)"/> interface.</summary>
    Public Module AdminExtensions

        ''' <summary>
        ''' The lead programmers identification number.
        ''' </summary>
        ''' <remarks>While this should allow basic control over the bot it should not super-seed owner.</remarks>
        Private Const MLeadArchitect As Long = 403849489812684811

        ''' <summary>
        ''' Checks whether the user executing the command has owner permissions within the guild context.
        ''' </summary>
        ''' <param name="commandContext">Represents the context in which a command is executed.</param>
        ''' <returns>True if the user is the owner of the guild; otherwise, false.</returns>
        <Extension>
        Private Function IsOwner(commandContext As CommandContext) As Boolean
            Return commandContext.User.Id = commandContext.Guild.Owner.Id
        End Function

        ''' <summary>
        ''' Checks whether the user executing the command has owner permissions within the guild context.
        ''' </summary>
        ''' <param name="interactionContext">Represents the context in which the slash command is executed.</param>
        ''' <returns>True if the user is the owner of the guild; otherwise, false.</returns>
        <Extension>
        Private Function IsOwner(interactionContext As InteractionContext) As Boolean
            Return interactionContext.User.Id = interactionContext.Guild.Owner.Id
        End Function

        ''' <summary>
        ''' Checks whether given permissions are allowed, denied, or not set.
        ''' This method is currently not in use but is kept for possible future use and for completeness.
        ''' The method is marked with <b>UsedImplicitly</b>  to indicate that it is expected to be used implicitly.
        ''' </summary>
        ''' <param name="roles">Represents a Discord role to which users can be assigned.</param>
        ''' <returns><b>True</b> if the user has the admin permission, otherwise <b>False</b>.</returns>
        <Extension, UsedImplicitly>
        Public Function IsAdmin(roles As IEnumerable(Of DiscordRole)) As Boolean
            Return roles.Any(Function(role) role.CheckPermission(Permissions.Administrator) = PermissionLevel.Allowed)
        End Function

        ''' <summary>
        ''' Checks Whether DiscordMember is assigned to the bots BlackList.
        ''' </summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <returns><b>True</b> if the user is blacklisted, otherwise <b>False</b>.</returns>
        <Extension>
        Public Function IsBotBlackList(commandContext As CommandContext) As Boolean
            Return commandContext.Member.Roles.Any(Function(r) r.Name = "BotBlackList")
        End Function

        ''' <summary>
        ''' Checks Whether DiscordMember is assigned to the bots BlackList.
        ''' </summary>
        ''' <param name="discordMember">Represents a Discord member.</param>
        ''' <returns><b>True</b> if the user is blacklisted, otherwise <b>False</b>.</returns>
        <Extension>
        Public Function IsBotBlackList(discordMember As DiscordMember) As Boolean
            Return discordMember.Roles.Any(Function(r) r.Name = "BotBlackList")
        End Function

        ''' <summary>
        ''' Checks Whether DiscordMember is assigned to the bots BlackList.
        ''' </summary>
        ''' <param name="interactionContext">Represents the context in which the slash command is executed.</param>
        ''' <returns><b>True</b> if the user is blacklisted, otherwise <b>False</b>.</returns>
        <Extension>
        Public Function IsBotBlackList(interactionContext As InteractionContext) As Boolean
            Return interactionContext.Member.Roles.Any(Function(r) r.Name = "BotBlackList")
        End Function

        ''' <summary>
        ''' Determines whether the user is authorized to use bot commands.
        ''' </summary>
        ''' <param name="discordMember">Represents a Discord member.</param>
        ''' <returns>True if the user is authorized to use bot commands, otherwise False.</returns>
        ''' <remarks>
        ''' This method evaluates whether the specified user has the necessary permissions to execute bot commands.
        ''' The user's permissions are determined based on various factors such as roles and ownership status.
        ''' If the user is the owner or their role is not in the "BotBlackList" role, they are considered authorized.
        ''' <para/>
        ''' Note: This administrative extension is currently bypassed in the active command pipeline but is preserved for future automated permission-gating systems.
        ''' </remarks>
        <Extension>
        <UsedImplicitly>
        Public Function IsAuthorizedForBotCommands(discordMember As DiscordMember) As Boolean
            Dim role = discordMember.Roles.Any(Function(r) r.Name = "BotBlackList")
            Return discordMember.IsOwner() OrElse discordMember.Id = MLeadArchitect OrElse Not role
        End Function

        ''' <summary>
        ''' Determines whether the command should proceed based on the provided command context.
        ''' The command can proceed if the user is the owner of the command context or has the ID of the lead architect.
        ''' </summary>
        ''' <param name="commandContext">The context of the command being executed.</param>
        ''' <returns>True if the command should proceed; otherwise, false.</returns>
        <Extension>
        Public Function IsBotCreatorOrGuildOwner(commandContext As CommandContext) As Boolean
            Return commandContext.IsOwner() OrElse commandContext.User.Id = MLeadArchitect
        End Function

        ''' <summary>
        ''' Determines whether the command should proceed based on the provided discord member.
        ''' The command can proceed if the user is the owner of the server or has the ID of the lead architect.
        ''' </summary>
        ''' <param name="discordMember">Represents a Discord member.</param>
        ''' <returns>True if the command should proceed; otherwise, false.</returns>
        <Extension>
        Public Function IsBotCreatorOrGuildOwner(discordMember As DiscordMember) As Boolean
            Return discordMember.IsOwner orelse discordMember.Id = MLeadArchitect
        End Function

        ''' <summary>
        ''' Determines whether the command should proceed based on the provided command context.
        ''' The command can proceed if the user is the owner of the command context or has the ID of the lead architect.
        ''' </summary>
        ''' <param name="interactionContext">Represents the context in which the slash command is executed.</param>
        ''' <returns>True if the command should proceed; otherwise, false.</returns>
        <Extension>
        Public Function IsBotCreatorOrGuildOwner(interactionContext As InteractionContext) As Boolean
            Return interactionContext.IsOwner() OrElse interactionContext.User.Id = MLeadArchitect
        End Function

        ''' <summary>
        ''' Determines whether a Discord member has limited powers.
        ''' </summary>
        ''' <param name="discordMember">Represents a Discord member.</param>
        ''' <returns>True if the member has limited powers, otherwise False.</returns>
        <Extension>
        Public Function IsLimitedPowerMember(discordMember As DiscordMember) As Boolean
            Return discordMember.Roles.Any(Function(r) r.Name = "BotOP")
        End Function

        ''' <summary>
        ''' Determines whether a Discord member has limited powers.
        ''' </summary>
        ''' <param name="commandContext">Represents the context in which a command is executed.</param>
        ''' <returns><b>True</b> if the member has limited powers, otherwise <b>False</b>.</returns>
        <Extension>
        Public Function IsLimitedPowerMember(commandContext As CommandContext) As Boolean
            Return commandContext.Member.Roles.Any(Function(r) r.Name = "BotOP")
        End Function

        ''' <summary>
        ''' Determines whether a Discord member has limited powers.
        ''' </summary>
        ''' <param name="interactionContext">Represents the context in which the slash command is executed.</param>
        ''' <returns><b>True</b> if the member has limited powers, otherwise <b>False</b>.</returns>
        <Extension>
        Public Function IsLimitedPowerMember(interactionContext As InteractionContext) As Boolean
            Return interactionContext.Member.Roles.Any(Function(r) r.Name = "BotOP")
        End Function
    End Module
End Namespace
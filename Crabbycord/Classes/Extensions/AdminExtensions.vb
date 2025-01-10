Namespace Classes.Extensions

    ''' <summary>
    ''' Provides a collection of extension methods designed to enhance the functionality of 
    ''' the <see cref="IEnumerable(Of DiscordRole)"/> interface and other related types 
    ''' within the Discord bot context.
    ''' </summary>
    ''' <remarks>
    ''' This module includes utility methods for checking user roles, permissions, and 
    ''' ownership status within a Discord guild. These methods are intended to simplify 
    ''' common operations related to user and role management in the bot's functionality.
    ''' 
    ''' The methods in this module are marked as <b>Friend</b> to restrict their usage 
    ''' to the current assembly, ensuring encapsulation and preventing external access.
    ''' </remarks>
    Friend Module AdminExtensions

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
        ''' <remarks>
        ''' This method is marked with <see cref="UsedImplicitlyAttribute"/> because it is not currently being used,
        ''' but is included for completeness and potential future use.
        ''' </remarks>
        <Extension, UsedImplicitly>
        Friend Function IsOwner(commandContext As CommandContext) As Boolean
            Return commandContext.User.Id = commandContext.Guild.Owner.Id
        End Function

        ''' <summary>
        ''' Checks whether the user executing the command has owner permissions within the guild context.
        ''' </summary>
        ''' <param name="interactionContext">Represents the context in which the slash command is executed.</param>
        ''' <returns>True if the user is the owner of the guild; otherwise, false.</returns>
        ''' <remarks>
        ''' This method is marked with <see cref="UsedImplicitlyAttribute"/> because it is not currently being used,
        ''' but is included for completeness and potential future use.
        ''' </remarks>
        <Extension, UsedImplicitly>
        Friend Function IsOwner(interactionContext As InteractionContext) As Boolean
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
        Friend Function IsAdmin(roles As IEnumerable(Of DiscordRole)) As Boolean
            Return roles.Any(Function(role) role.CheckPermission(Permissions.Administrator) = PermissionLevel.Allowed)
        End Function

        ''' <summary>
        ''' Checks Whether DiscordMember is assigned to the bots BlackList.
        ''' </summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <returns><b>True</b> if the user is blacklisted, otherwise <b>False</b>.</returns>
        <Extension>
        Friend Function IsBotBlackList(commandContext As CommandContext) As Boolean
            Return commandContext.Member.Roles.Any(Function(r) r.Name = "BotBlackList")
        End Function

        ''' <summary>
        ''' Checks Whether DiscordMember is assigned to the bots BlackList.
        ''' </summary>
        ''' <param name="discordMember">Represents a Discord member.</param>
        ''' <returns><b>True</b> if the user is blacklisted, otherwise <b>False</b>.</returns>
        <Extension>
        Friend Function IsBotBlackList(discordMember As DiscordMember) As Boolean
            Return discordMember.Roles.Any(Function(r) r.Name = "BotBlackList")
        End Function

        ''' <summary>
        ''' Checks Whether DiscordMember is assigned to the bots BlackList.
        ''' </summary>
        ''' <param name="interactionContext">Represents the context in which the slash command is executed.</param>
        ''' <returns><b>True</b> if the user is blacklisted, otherwise <b>False</b>.</returns>
        <Extension>
        Friend Function IsBotBlackList(interactionContext As InteractionContext) As Boolean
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
        ''' </remarks>
        <Extension>
        Friend Function IsAuthorizedForBotCommands(discordMember As DiscordMember) As Boolean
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
        Friend Function IsBotCreatorOrGuildOwner(commandContext As CommandContext) As Boolean
            Return commandContext.IsOwner() OrElse commandContext.User.Id = MLeadArchitect
        End Function

        ''' <summary>
        ''' Determines whether the command should proceed based on the provided discord member.
        ''' The command can proceed if the user is the owner of the server or has the ID of the lead architect.
        ''' </summary>
        ''' <param name="discordMember">Represents a Discord member.</param>
        ''' <returns>True if the command should proceed; otherwise, false.</returns>
        <Extension>
        Friend Function IsBotCreatorOrGuildOwner(discordMember As DiscordMember) As Boolean
            Return discordMember.IsOwner OrElse discordMember.Id = MLeadArchitect
        End Function

        ''' <summary>
        ''' Determines whether the command should proceed based on the provided command context.
        ''' The command can proceed if the user is the owner of the command context or has the ID of the lead architect.
        ''' </summary>
        ''' <param name="interactionContext">Represents the context in which the slash command is executed.</param>
        ''' <returns>True if the command should proceed; otherwise, false.</returns>
        <Extension>
        Friend Function IsBotCreatorOrGuildOwner(interactionContext As InteractionContext) As Boolean
            Return interactionContext.IsOwner() OrElse interactionContext.User.Id = MLeadArchitect
        End Function

        ''' <summary>
        ''' Determines whether a Discord member has limited powers.
        ''' </summary>
        ''' <param name="discordMember">Represents a Discord member.</param>
        ''' <returns>True if the member has limited powers, otherwise False.</returns>
        <Extension>
        Friend Function IsLimitedPowerMember(discordMember As DiscordMember) As Boolean
            Return discordMember.Roles.Any(Function(r) r.Name = "BotOP")
        End Function

        ''' <summary>
        ''' Determines whether a Discord member has limited powers.
        ''' </summary>
        ''' <param name="commandContext">Represents the context in which a command is executed.</param>
        ''' <returns><b>True</b> if the member has limited powers, otherwise <b>False</b>.</returns>
        <Extension>
        Friend Function IsLimitedPowerMember(commandContext As CommandContext) As Boolean
            Return commandContext.Member.Roles.Any(Function(r) r.Name = "BotOP")
        End Function

        ''' <summary>
        ''' Determines whether a Discord member has limited powers.
        ''' </summary>
        ''' <param name="interactionContext">Represents the context in which the slash command is executed.</param>
        ''' <returns><b>True</b> if the member has limited powers, otherwise <b>False</b>.</returns>
        <Extension>
        Friend Function IsLimitedPowerMember(interactionContext As InteractionContext) As Boolean
            Return interactionContext.Member.Roles.Any(Function(r) r.Name = "BotOP")
        End Function
    End Module
End Namespace
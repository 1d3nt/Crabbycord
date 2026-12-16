Namespace Classes.BotCommands.UtilityCommands.DiscordChannelTopics

    ''' <summary>
    ''' Responsible for checking member and channel conditions.
    ''' </summary>
    Friend MustInherit Class Validator

        Private Const SquatJuiceChannelIdentification As Long = 337325630356062210

        ''' <summary>
        ''' Checks if the member is either a bot creator or guild owner, or if the channel is SquatJuice and the member is not in the bot blacklist.
        ''' </summary>
        ''' <param name="member">The member to check.</param>
        ''' <param name="channel">The channel to check.</param>
        ''' <returns>True if the conditions are met, otherwise false.</returns>
        Friend Shared Function CheckMemberAndChannel(member As DiscordMember, channel As DiscordChannel) As Boolean
            Dim isMemberBotCreatorOrGuildOwner As Boolean = member.IsBotCreatorOrGuildOwner()
            Dim isChannelSquatJuice As Boolean = (channel.Id = SquatJuiceChannelIdentification)
            Dim isMemberNotInBotBlackList As Boolean = Not member.IsBotBlackList
            Return isMemberBotCreatorOrGuildOwner OrElse (isChannelSquatJuice AndAlso isMemberNotInBotBlackList)
        End Function
    End Class
End Namespace

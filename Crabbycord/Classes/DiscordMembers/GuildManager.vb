Imports Crabbycord.Classes.DiscordMembers.Classes

Namespace Classes.DiscordMembers

    ''' <summary>
    ''' Manages guild members and creates a file containing member information.
    ''' </summary>
    Friend MustInherit Class GuildManager

        ''' <summary>
        ''' Creates a file containing guild members' information for the specified guild ID.
        ''' </summary>
        ''' <param name="guildId">The ID of the guild.</param>
        ''' <returns>The number of members processed.</returns>
        Friend Shared Async Function CreateGuildMembersFile(guildId As ULong) As Task(Of IEnumerable(of GuildMemberInfo))
            Dim guild = Await BotInstance.MClient.GetGuildAsync(guildId)
            Dim members = Await guild.GetAllMembersAsync()
            Dim memberInfos = PopulateGuildMemberInfo(members)

            Return memberInfos
        End Function

        ''' <summary>
        ''' Populates member information for the provided list of Discord members.
        ''' </summary>
        ''' <param name="members">The list of Discord members.</param>
        ''' <returns>An enumerable collection of member information.</returns>
        Private Shared Function PopulateGuildMemberInfo(members As IReadOnlyCollection(Of DiscordMember)) As IEnumerable(Of GuildMemberInfo)
            Return From member In members
                Select New GuildMemberInfo With {
                        .Id = member.Id,
                        .DisplayName = member.DisplayName,
                        .Username = member.Username,
                        .AvatarUrl = member.AvatarUrl,
                        .Presence = member.Presence
                    }
        End Function
    End Class
End Namespace

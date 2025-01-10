Namespace Classes.DiscordMembers.Classes

    ''' <summary>
    ''' Represents information about a guild member.
    ''' </summary>
    Friend Structure GuildMemberInfo
        ''' <summary>
        ''' Gets or sets the unique identifier of the member.
        ''' </summary>
        Friend Property Id As ULong

        ''' <summary>
        ''' Gets or sets the nickname of the member in the guild.
        ''' </summary>
        Friend Property DisplayName As String

        ''' <summary>
        ''' Gets or sets the username of the member.
        ''' </summary>
        Friend Property Username As String

        ''' <summary>
        ''' Gets or sets the URL of the member's avatar.
        ''' </summary>
        Friend Property AvatarUrl As String

        ''' <summary>
        ''' Gets or sets the presence information of the member.
        ''' </summary>
        Friend Property Presence As DiscordPresence
    End Structure
End Namespace

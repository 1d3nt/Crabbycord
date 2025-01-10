Namespace Classes.BotCommands.UtilityCommands.MemberUtilities

    ''' <summary>
    ''' Handles querying and summarizing Discord member information.
    ''' </summary>
    Friend Class DiscordMemberQuery

        ''' <summary>
        ''' The context of the command. Passed to the constructor during initialization.
        ''' </summary>
        Private ReadOnly _mCommandContext As CommandContext

        ''' <summary>
        ''' The Discord member object. Passed to the constructor during initialization.
        ''' </summary>
        Private ReadOnly _mDiscordMember As DiscordMember

        ''' <summary>
        ''' Initializes a new instance of the <see cref="DiscordMemberQuery"/> class.
        ''' </summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <param name="discordMember">Represents a Discord guild member.</param>
        Friend Sub New(commandContext As CommandContext, discordMember As DiscordMember)
            _mCommandContext = commandContext
            _mDiscordMember = discordMember
        End Sub

        ''' <summary>
        ''' Summarizes a <see cref="DiscordMember"/> object's information.
        ''' </summary>
        ''' <returns>Returns a task representing the asynchronous operation, with a result of a DiscordEmbedBuilder containing information about the Discord guild member.</returns>
        Friend Async Function RequestMemberData() As Task(Of DiscordEmbedBuilder)
            Dim member = Await GetDiscordMemberAsync()
            Dim user = _mCommandContext.Message.Author
            Dim memberDetails = GetMemberDetails(member)
            Dim builder = BuildMemberEmbed(member, user, memberDetails)
            Return builder
        End Function

        ''' <summary>
        ''' Gets the Discord member object asynchronously.
        ''' </summary>
        ''' <returns>A task representing the asynchronous operation, with a result of the Discord member object.</returns>
        Private Async Function GetDiscordMemberAsync() As Task(Of DiscordMember)
            Dim member = _mDiscordMember
            If member Is Nothing Then
                Dim user = _mCommandContext.Message.Author
                member = Await BotInstance.GetDiscordMemberAsync(user.Id)
            End If
            Return member
        End Function

        ''' <summary>
        ''' Gets the details of the Discord member.
        ''' </summary>
        ''' <param name="member">The Discord member object.</param>
        ''' <returns>A dictionary containing the member details.</returns>
        Private Function GetMemberDetails(member As DiscordMember) As Dictionary(Of String, String)
            Dim roles = GetMemberRoles(member)
            Dim highest = If(roles.FirstOrDefault(), "@everyone")
            Return New Dictionary(Of String, String) From {
                {"ID:", member.Id.ToString()},
                {"Display Name:", member.DisplayName},
                {"Created Account On:", member.CreationTimestamp.DateTime.ToString("dd/MM/yy H:mm:ss")},
                {"Joined Server On:", member.JoinedAt.ToString("dd/MM/yy H:mm:ss")},
                {"Roles:", String.Join(String.Empty, roles.ToArray())},
                {"Highest Role:", highest}
            }
        End Function

        ''' <summary>
        ''' Gets the roles of the Discord member.
        ''' </summary>
        ''' <param name="member">The Discord member object.</param>
        ''' <returns>A list of roles of the Discord member.</returns>
        Private Function GetMemberRoles(member As DiscordMember) As List(Of String)
            Dim roles = (From role In member.Roles Order By role.Position Descending Select role.Mention).ToList()
            roles.Add("@everyone")
            Return roles
        End Function

        ''' <summary>
        ''' Builds the embed for the Discord member.
        ''' </summary>
        ''' <param name="member">The Discord member object.</param>
        ''' <param name="user">The Discord user object.</param>
        ''' <param name="memberDetails">The details of the Discord member.</param>
        ''' <returns>A DiscordEmbedBuilder object representing the constructed embed.</returns>
        Private Function BuildMemberEmbed(member As DiscordMember, user As DiscordUser, memberDetails As Dictionary(Of String, String)) As DiscordEmbedBuilder
            Dim builder = DiscordEmbedHelper.BuildEmbed(
                title:=$"User Info - {member.Username}",
                footerText:=$"Requested by {user.Username}",
                timestamp:=_mCommandContext.Message.CreationTimestamp,
                imageUrl:=member.AvatarUrl
            )
            For Each detail In memberDetails
                DiscordEmbedHelper.AddFieldToEmbed(builder, detail.Key, detail.Value)
            Next
            Return builder
        End Function
    End Class
End Namespace

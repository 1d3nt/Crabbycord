Namespace Classes.BotOutput.RepostedLinksService.Classes

    ''' <summary>
    ''' Represents information about a reposted link by a Discord member.
    ''' </summary>
    Friend Structure RepostedLinkInfo

        ''' <summary>
        ''' Gets or sets the name of the Discord member.
        ''' </summary>
        ''' <value>The name of the member.</value>
        Friend Property MemberName As String

        ''' <summary>
        ''' Gets or sets the ID of the Discord member.
        ''' </summary>
        ''' <value>The ID of the member.</value>
        Friend Property MemberId As String

        ''' <summary>
        ''' Gets or sets the count of reposted links by the member.
        ''' </summary>
        ''' <value>The number of reposted links.</value>
        Friend Property RepostedCount As String

        ''' <summary>
        ''' Overrides the default ToString method to provide a formatted string representation of the reposted link information.
        ''' </summary>
        ''' <returns>A string representation of the reposted link information.</returns>
        Public Overrides Function ToString() As String
            Return $"[{MemberName}, {RepostedCount}]"
        End Function
    End Structure
End Namespace

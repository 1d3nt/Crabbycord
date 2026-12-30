Namespace Classes.Ai.PenaltyManagement.Classes

    ''' <summary>
    ''' Represents a guild member's AI spam strikes and temporary blacklist details.
    ''' </summary>
    ''' <remarks>
    ''' The guild and user IDs identify one record shared by ChatGPT and Gemini
    ''' across direct requests and web searches.
    ''' </remarks>
    Friend Class PenaltyRecord

        ''' <summary>
        ''' Gets or sets the guild where the strikes occurred.
        ''' </summary>
        ''' <value>The Discord guild ID.</value>
        Friend Property GuildId As ULong

        ''' <summary>
        ''' Gets or sets the member whose strikes are tracked.
        ''' </summary>
        ''' <value>The Discord user ID.</value>
        Friend Property UserId As ULong

        ''' <summary>
        ''' Gets or sets the username recorded at the last violation.
        ''' </summary>
        ''' <value>The member's last known Discord username.</value>
        Friend Property UserName As String

        ''' <summary>
        ''' Gets or sets the number of strikes in the current window.
        ''' </summary>
        ''' <value>The strike count shared across all four AI routes.</value>
        Friend Property StrikeCount As Integer

        ''' <summary>
        ''' Gets or sets the time of the first strike in the current window.
        ''' </summary>
        ''' <value>The UTC timestamp that starts the ten-minute window.</value>
        Friend Property FirstStrikeUtc As DateTimeOffset

        ''' <summary>
        ''' Gets or sets the time of the most recent strike.
        ''' </summary>
        ''' <value>The UTC timestamp of the latest violation.</value>
        Friend Property LastStrikeUtc As DateTimeOffset

        ''' <summary>
        ''' Gets or sets the expiry time of the temporary blacklist.
        ''' </summary>
        ''' <value>The UTC expiry time, or <c>Nothing</c> when no expiry is scheduled.</value>
        Friend Property BlacklistExpiresUtc As DateTimeOffset?

        ''' <summary>
        ''' Gets or sets the role ID associated with this penalty.
        ''' </summary>
        ''' <value>The Discord role ID, or <c>Nothing</c> when no role is recorded.</value>
        Friend Property BlacklistRoleId As ULong?

        ''' <summary>
        ''' Gets or sets the current stage of the penalty.
        ''' </summary>
        ''' <value>The stored status used to resume pending role changes and active penalties.</value>
        Friend Property PenaltyStatus As String
    End Class
End Namespace

Namespace Classes.BotOutput.UserStatsHandler.Classes

    ''' <summary>
    ''' Represents the daily word count, character count, and message metrics for a specific user to be stored in the database.
    ''' </summary>
    Friend Class UserStatsData

        ''' <summary>
        ''' Gets or sets the unique Discord User ID.
        ''' </summary>
        ''' <value>The unique identifier of the Discord user.</value>
        Friend Property UserId As ULong

        ''' <summary>
        ''' Gets or sets the username of the Discord user.
        ''' </summary>
        ''' <value>The username of the user.</value>
        Friend Property Username As String

        ''' <summary>
        ''' Gets or sets the total number of words processed for the day.
        ''' </summary>
        ''' <value>The total word count integer.</value>
        Friend Property WordCount As Integer

        ''' <summary>
        ''' Gets or sets the total number of characters processed for the day.
        ''' </summary>
        ''' <value>The total character count integer.</value>
        Friend Property CharacterCount As Integer

        ''' <summary>
        ''' Gets or sets the total number of individual messages sent by the user for the day.
        ''' </summary>
        ''' <value>The total message count integer.</value>
        Friend Property MessageCount As Integer

        ''' <summary>
        ''' Gets or sets the specific date string for tracking daily metrics.
        ''' </summary>
        ''' <value>The logging date formatted as a string (e.g., dd MMM yyyy).</value>
        Friend Property [Date] As String

        ''' <summary>
        ''' Gets or sets the key used to group and identify the weekly aggregation period for these user statistics.
        ''' </summary>
        ''' <value>
        ''' A string key representing the week that these stats belong to (for example, a week identifier or start-date string).
        ''' Used when storing or querying weekly aggregated metrics for the user.
        ''' </value>
        Friend Property WeeklyKey As String
    End Class
End Namespace
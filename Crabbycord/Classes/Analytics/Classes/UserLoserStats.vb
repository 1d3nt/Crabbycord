Namespace Classes.Analytics.Classes

    ''' <summary>
    ''' Represents user loser board statistics for analytics tracking.
    ''' </summary>
    Friend Class UserLoserStats

        ''' <summary>
        ''' Gets or sets the auto-incremented primary key for the record.
        ''' </summary>
        Friend Property Id As Integer

        ''' <summary>
        ''' Gets or sets the Discord User ID of the user.
        ''' </summary>
        Friend Property UserId As ULong

        ''' <summary>
        ''' Gets or sets the username of the user.
        ''' </summary>
        Friend Property Username As String

        ''' <summary>
        ''' Gets or sets the total count of loser points or occurrences.
        ''' </summary>
        Friend Property Count As Integer

        ''' <summary>
        ''' Gets or sets the timestamp when the record was last updated.
        ''' </summary>
        Friend Property CreatedAt As DateTime = DateTime.UtcNow
    End Class
End Namespace
Namespace Classes.Analytics.Classes

    ''' <summary>
    ''' Represents an individual link posted by a user for analytics tracking.
    ''' </summary>
    Friend Class UserLinkStats

        ''' <summary>
        ''' Gets or sets the auto-incremented primary key for the record.
        ''' </summary>
        Friend Property Id As Integer

        ''' <summary>
        ''' Gets or sets the Discord User ID of the sender.
        ''' </summary>
        Friend Property UserId As ULong

        ''' <summary>
        ''' Gets or sets the username of the sender.
        ''' </summary>
        Friend Property Username As String

        ''' <summary>
        ''' Gets or sets the extracted link URL.
        ''' </summary>
        Friend Property LinkUrl As String

        ''' <summary>
        ''' Gets or sets the timestamp when the link was logged.
        ''' </summary>
        Friend Property CreatedAt As DateTime = DateTime.UtcNow
    End Class
End Namespace
Namespace Classes.Analytics.Classes

    ''' <summary>
    ''' Represents an individual quote posted by a user for analytics tracking.
    ''' </summary>
    Friend Class UserQuoteStats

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
        ''' Gets or sets the extracted quote content.
        ''' </summary>
        Friend Property QuoteText As String

        ''' <summary>
        ''' Gets or sets the timestamp when the quote was logged.
        ''' </summary>
        Friend Property CreatedAt As DateTime = DateTime.UtcNow
    End Class
End Namespace
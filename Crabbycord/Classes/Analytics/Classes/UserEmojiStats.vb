Namespace Classes.Analytics.Classes

    ''' <summary>
    ''' Represents an individual emoji posted in a message for analytics tracking.
    ''' </summary>
    Friend Class UserEmojiStats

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
        ''' Gets or sets the extracted emoji text or custom emoji tag (e.g., &lt;:name:id&gt;).
        ''' </summary>
        Friend Property EmojiName As String

        ''' <summary>
        ''' Gets or sets the timestamp when the emoji was logged.
        ''' </summary>
        Friend Property CreatedAt As DateTime = DateTime.UtcNow

    End Class

End Namespace
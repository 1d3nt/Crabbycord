Namespace Classes.BotOutput.TellServiceHandler.Classes

    ''' <summary>
    ''' Represents the data for a "tell" message to be stored in the database.
    ''' </summary>
    Friend Class TellMessageData

        ''' <summary>
        ''' Gets or sets the username of the person who will be tagged.
        ''' </summary>
        ''' <value>The username of the person to be tagged.</value>
        Friend Property Username As String

        ''' <summary>
        ''' Gets or sets the ID of the person who will be tagged.
        ''' </summary>
        ''' <value>The unique identifier of the person to be tagged.</value>
        Friend Property UserId As ULong

        ''' <summary>
        ''' Gets or sets the display name of the person who made the "tell" request.
        ''' </summary>
        ''' <value>The display name of the person who made the request.</value>
        Friend Property RequestDisplayName As String

        ''' <summary>
        ''' Gets or sets the ID of the person who made the "tell" request.
        ''' </summary>
        ''' <value>The unique identifier of the person who made the request.</value>
        Friend Property RequestUserId As ULong

        ''' <summary>
        ''' Gets or sets the message content of the "tell" request.
        ''' </summary>
        ''' <value>The message content to be stored.</value>
        Friend Property Message As String

        ''' <summary>
        ''' Gets or sets the date and time when the "tell" request was made.
        ''' </summary>
        ''' <value>The date and time of the request in UTC format.</value>
        Friend Property [Date] As String
    End Class
End Namespace

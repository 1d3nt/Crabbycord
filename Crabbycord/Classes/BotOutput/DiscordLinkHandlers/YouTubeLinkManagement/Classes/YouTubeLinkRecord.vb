Namespace Classes.BotOutput.DiscordLinkHandlers.YouTubeLinkManagement.Classes

    ''' <summary>
    ''' Represents a record of a YouTube link with associated details.
    ''' </summary>
    Public Class YouTubeLinkRecord

        ''' <summary>
        ''' Gets or sets the username of the person who posted the YouTube link.
        ''' </summary>
        ''' <value>The username of the person who posted the link.</value>
        Public Property Username As String

        ''' <summary>
        ''' Gets or sets the name of the channel where the YouTube link was posted.
        ''' </summary>
        ''' <value>The name of the channel where the link was posted.</value>
        Public Property Channel As String

        ''' <summary>
        ''' Gets or sets the URL of the YouTube video.
        ''' </summary>
        ''' <value>The URL of the YouTube video.</value>
        Public Property Link As String

        ''' <summary>
        ''' Gets or sets the ID of the YouTube video.
        ''' </summary>
        ''' <value>The ID of the YouTube video.</value>
        Public Property VideoId As String

        ''' <summary>
        ''' Gets or sets the date and time when the YouTube link was posted.
        ''' </summary>
        ''' <value>The date and time when the link was posted.</value>
        Public Property DatePosted As String

        ''' <summary>
        ''' Gets or sets the URL of the Discord message where this YouTube link was previously posted.
        ''' </summary>
        ''' <value>The URL of the Discord message that originally contained this YouTube link.</value>
        Public Property PreviousDiscordMessageUrl As String
    End Class
End Namespace

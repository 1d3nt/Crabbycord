Namespace Classes.BotOutput.DiscordLinkHandlers.YouTubeLinkManagement

    ''' <summary>
    ''' A factory class responsible for processing and managing YouTube links within Discord messages.
    ''' This class extracts YouTube video details from messages, creates a record of the link, 
    ''' and interacts with the database to store and check for existing links.
    ''' </summary>
    Friend Class YouTubeLinkFactory

        ''' <summary>
        ''' The YouTube regular expression pattern.
        ''' </summary>
        Private Const YouTubePattern As String = "(?:youtube\.com\/(?:[^\/]+\/.+\/|(?:v|e(?:mbed)?)\/|.*[?&]v=)|youtu\.be\/|youtube\.com\/shorts\/|youtube\.com\/live\/)([^""&?\/\s]{11})"

        ''' <summary>
        ''' The YouTube regular expression instance.
        ''' </summary>
        Private Shared ReadOnly YouTubeRegex As New Regex(YouTubePattern, RegexOptions.IgnoreCase Or RegexOptions.Compiled)

        ''' <summary>
        ''' Handles the YouTube link in a Discord message.
        ''' </summary>
        ''' <param name="message">Represents a Discord message.</param>
        ''' <param name="channel">Represents a Discord channel.</param>
        ''' <param name="member">Represents a Discord member.</param>
        Friend Shared Async Sub HandleYouTubeLinkAsync(message As DiscordMessage, channel As DiscordChannel, member As DiscordMember)
            Dim youTubeUrl = ExtractYouTubeUrlFromMessage(message)
            Dim videoId = ExtractVideoIdFromMessage(message)
            Dim linkRecord As New Classes.YouTubeLinkRecord With {
                .Username = member.Username,
                .Channel = channel.Name,
                .Link = youTubeUrl,
                .VideoId = videoId,
                .DatePosted = $"{Date.Now:dd MMM yyyy HH:mm}",
                .PreviousDiscordMessageUrl = DiscordUtilities.BuildMessageLink(message, channel)
            }
            Dim interactionData As New DiscordInteractionData With {
                .Channel = channel,
                .Member = member,
                .Message = message.Content
            }
            Using linkRecordHandler As New YouTubeLinkDatabaseHandler(linkRecord, interactionData)
                Await linkRecordHandler.InsertMessageIfNotExistsAsync()
            End Using
        End Sub

        ''' <summary>
        ''' Extracts the YouTube URL from the Discord message.
        ''' </summary>
        ''' <param name="message">The Discord message.</param>
        ''' <returns>The extracted YouTube URL.</returns>
        Private Shared Function ExtractYouTubeUrlFromMessage(message As DiscordMessage) As String
            Return $"https://{YouTubeRegex.Match(message.Content).Value}"
        End Function

        ''' <summary>
        ''' Extracts the video ID from the Discord message.
        ''' </summary>
        ''' <param name="message">The Discord message.</param>
        ''' <returns>The extracted video ID.</returns>
        Private Shared Function ExtractVideoIdFromMessage(message As DiscordMessage) As String
            Return YouTubeRegex.Match(message.Content).Groups(1).Value
        End Function
    End Class
End Namespace

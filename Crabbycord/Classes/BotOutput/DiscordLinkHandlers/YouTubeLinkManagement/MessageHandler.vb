Imports Google.Apis.YouTube.v3.Data
Imports Crabbycord.Classes.BotResponses.Messages
Imports Crabbycord.Classes.BotOutput.YouTubeTracking
Imports Crabbycord.Classes.GoogleAPIs.YouTube.Classes
Imports Crabbycord.Classes.BotOutput.DiscordLinkHandlers.YouTubeLinkManagement.Classes

Namespace Classes.BotOutput.DiscordLinkHandlers.YouTubeLinkManagement

    ''' <summary>
    ''' This class is responsible for generating messages based on different conditions.
    ''' </summary>
    Friend Class MessageHandler

        ''' <summary>
        ''' Error message indicating failure to retrieve video publish time from YouTube or Discord.
        ''' </summary>
        Private Const FriendlyChannelErrorMessageFormat As String = "YouTube or Discord is absolutely failing to provide the video publish time for video **{0}** and won't be added to the database."

        ''' <summary>
        ''' The Discord channel where messages are handled.
        ''' </summary>
        Private ReadOnly _discordChannel As DiscordChannel

        ''' <summary>
        ''' Gets the error message format used when failing to retrieve video publish time.
        ''' </summary>
        ''' <value>
        ''' A string that specifies the error message format for video publish time retrieval failures.
        ''' </value>
        Friend Shared ReadOnly Property FriendlyChannelErrorMessageFormatValue As String = FriendlyChannelErrorMessageFormat

        ''' <summary>
        ''' Initializes a new instance of the <see cref="MessageHandler"/> class.
        ''' </summary>
        ''' <param name="channel">The Discord channel to be used by this handler.</param>
        Public Sub New(channel As DiscordChannel)
            _discordChannel = channel
        End Sub

        ''' <summary>
        ''' Handles cases where the owner of the content reposts it.
        ''' </summary>
        ''' <param name="member">The member who reposted the content.</param>
        ''' <param name="record">The record that was found to already exist in the database.</param>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        Friend Async Function HandleOwnerRepostAsync(member As DiscordMember, record As YouTubeLinkRecord) As Task
            Dim ownerMessage = GenerateOwnerRepostMessage(member, record)
            Await MessageSender.SendMessageToChannelAsync("MessageHandler", _discordChannel, ownerMessage).ConfigureAwait(false)
        End Function

        ''' <summary>
        ''' Handles cases where a non-owner of the content reposts it.
        ''' </summary>
        ''' <param name="member">The member who reposted the content.</param>
        ''' <param name="record">The record that was found to already exist in the database.</param>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        Friend Async Function HandleNonOwnerRepostAsync(member As DiscordMember, record As YouTubeLinkRecord) As Task
            ' Added ConfigureAwait(false) to both async steps here
            Dim nonOwnerMessage = Await GenerateNonOwnerRepostMessageAsync(member, record).ConfigureAwait(false)
            Await MessageSender.SendMessageToChannelAsync("MessageHandler", _discordChannel, nonOwnerMessage).ConfigureAwait(false)
        End Function

        ''' <summary>
        ''' Checks the upload time of a YouTube video and returns the result.
        ''' </summary>
        ''' <param name="videoId">The ID of the YouTube video.</param>
        ''' <param name="discordMember">The Discord member who requested the video check.</param>
        ''' <returns>A string indicating the upload time of the video.</returns>
        <SuppressMessage("CodeQuality", "CA1822:Mark members as static", Justification:="Not marking this method as static to preserve flexibility for future instance-level interactions.")>
        Friend Async Function GenerateUploadTimeMessageAsync(videoId As String, discordMember As DiscordMember) As Task(Of String)
            Dim videoInfo As Video = Await GetVideoDetailsAsync(videoId, discordMember).ConfigureAwait(false)
            If videoInfo Is Nothing OrElse Not videoInfo.Snippet.PublishedAtDateTimeOffset.HasValue Then
                Dim fakeException As New Exception("videoInfo is nothing")
                Return ReportError("GenerateUploadTimeMessageAsync", fakeException, discordMember.Username, "videoInfo is nothing or PublishedAtDateTimeOffset has no value", videoId)
            End If
            Dim timeDifference As TimeSpan = CalculateTimeDifference(videoInfo)
            Return GenerateMessage(timeDifference, discordMember)
        End Function

        ''' <summary>
        ''' Retrieves video details from Google Services.
        ''' </summary>
        ''' <param name="videoId">The ID of the YouTube video.</param>
        ''' <param name="discordMember">The Discord member who requested the video check.</param>
        ''' <returns>The video details.</returns>
        Private Async Function GetVideoDetailsAsync(videoId As String, discordMember As DiscordMember) As Task(Of Video)
            Try
                ' Swapped to the singleton instance inline with ConfigureAwait(False)
                Return Await BotGoogleServices.Instance.GetVideoDetailsAsync(videoId).ConfigureAwait(False)
            Catch ex As Exception
                ReportError("GenerateUploadTimeMessageAsync", ex, discordMember.Username, "Exception was thrown attempting GetVideoDetails()", videoId)
                Return Nothing
            End Try
        End Function

        ''' <summary>
        ''' Calculates the time difference between now and the video's upload time.
        ''' </summary>
        ''' <param name="videoInfo">The video details.</param>
        ''' <returns>The time difference.</returns>
        Private shared Function CalculateTimeDifference(videoInfo As Video) As TimeSpan
            Dim publishedAt As DateTimeOffset = videoInfo.Snippet.PublishedAtDateTimeOffset.Value
            Return DateTimeOffset.Now - publishedAt
        End Function

        ''' <summary>
        ''' Generates a message based on the time difference.
        ''' </summary>
        ''' <param name="timeDifference">The time difference.</param>
        ''' <param name="discordMember">The Discord member who requested the video check.</param>
        ''' <returns>The generated message, or an empty string if no message should be sent.</returns>
        Private Shared Function GenerateMessage(timeDifference As TimeSpan, discordMember As DiscordMember) As String
            Dim posted As String = DeterminePostedTime(timeDifference)
            If timeDifference.TotalMinutes < 30 Then
                Return $"**{discordMember.Mention}** with a #fresh content drop **{posted}**"
            Else
                Return GenerateRandomMessage()
            End If
        End Function

        ''' <summary>
        ''' Generates a random message with a specified probability.
        ''' </summary>
        ''' <remarks>
        ''' While a random response check is already performed in the <see cref="OutputManager"/> class, 
        ''' this additional check is necessary to ensure that the logic for generating 
        ''' random responses is encapsulated and reusable within this context. 
        ''' The repetition is unavoidable because the <see cref="OutputManager"/> operates at a broader 
        ''' scope, whereas this method is designed to handle specific message generation logic 
        ''' within the <see cref="MessageHandler"/> class. This separation of concerns ensures that 
        ''' the <see cref="MessageHandler"/> can independently manage its own response logic 
        ''' without relying on external checks.
        ''' </remarks>
        ''' <returns>A random message or an empty string if no message should be sent.</returns>
        Private Shared Function GenerateRandomMessage() As String
            Dim rng As New Random()
            Dim chance As Integer = rng.Next(1, 4)
            If chance = 1 Then
                Return YoutubeMessages.YoutubeMessagesValues.ChooseRandom()
            Else
                Return String.Empty
            End If
        End Function

        ''' <summary>
        ''' Determines the posted time based on the time difference.
        ''' </summary>
        ''' <param name="timeDifference">The time difference.</param>
        ''' <returns>A string indicating the posted time.</returns>
        Private Shared Function DeterminePostedTime(timeDifference As TimeSpan) As String
            If timeDifference.TotalMinutes < 1 Then
                Return $"{Math.Round(timeDifference.TotalSeconds)} seconds ago"
            Else
                Return $"{Math.Round(timeDifference.TotalMinutes)} minutes ago"
            End If
        End Function

        ''' <summary>
        ''' Generates a message indicating the repost count of a Discord member.
        ''' </summary>
        ''' <param name="member">The Discord member whose repost count is to be retrieved.</param>
        ''' <returns>
        ''' A <see cref="Task(Of String)"/> representing the asynchronous operation,
        ''' containing the formatted message indicating the repost count of the member.
        ''' </returns>
        Private Shared Async Function GenerateRepostCountMessageAsync(member As DiscordMember) As Task(Of String)
            Dim username = member.Username
            Dim message As String = GenerateFirstRepostMessage(member)

            Using youTubeRepostedCount As New YouTubeRepostCountHandler(username)
                If Await IsUserExistsInDatabase(youTubeRepostedCount).ConfigureAwait(false) Then
                    message = GenerateRepostCountMessage(member, Await GetRepostCount(youTubeRepostedCount).ConfigureAwait(false))
                End If
                Await UpdateRepostCount(youTubeRepostedCount).ConfigureAwait(false)
            End Using

            Return message
        End Function

        ''' <summary>
        ''' Generates a message for the first repost of a Discord member.
        ''' </summary>
        ''' <param name="member">The Discord member who made the repost.</param>
        ''' <returns>A string message indicating the first repost of the member.</returns>
        Private Shared Function GenerateFirstRepostMessage(member As DiscordMember) As String
            Return $"This is {member.Mention} **first** repost"
        End Function

        ''' <summary>
        ''' Checks if a user exists in the database.
        ''' </summary>
        ''' <param name="youTubeRepostedCount">The handler for YouTube repost count.</param>
        ''' <returns>A boolean indicating whether the user exists in the database.</returns>
        Private Shared Async Function IsUserExistsInDatabase(youTubeRepostedCount As YouTubeRepostCountHandler) As Task(Of Boolean)
            Return Await youTubeRepostedCount.IsUserExistsAsync().ConfigureAwait(false)
        End Function

        ''' <summary>
        ''' Retrieves the repost count of a user.
        ''' </summary>
        ''' <param name="YouTubeRepostedCount">The handler for YouTube repost count.</param>
        ''' <returns>An integer representing the repost count of the user.</returns>
        Private Shared Async Function GetRepostCount(youTubeRepostedCount As YouTubeRepostCountHandler) As Task(Of Integer)
            Return Await youTubeRepostedCount.GetRepostCountAsync().ConfigureAwait(false)
        End Function

        ''' <summary>
        ''' Generates a message
        ''' the repost count of a Discord member.
        ''' </summary>
        ''' <param name="member">The Discord member whose repost count is to be retrieved.</param>
        ''' <param name="repostedCount">The repost count of the Discord member.</param>
        ''' <returns>A string message indicating the repost count of the member.</returns>
        Private Shared Function GenerateRepostCountMessage(member As DiscordMember, repostedCount As Integer) As String
            Return $"{member.Mention} has reposted content **{repostedCount}** times"
        End Function

        ''' <summary>
        ''' Updates the repost count of a user in the database.
        ''' </summary>
        ''' <param name="YouTubeRepostedCount">The handler for YouTube repost count.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Private Shared Async Function UpdateRepostCount(youTubeRepostedCount As YouTubeRepostCountHandler) As Task
            Await youTubeRepostedCount.InsertOrUpdateRepostCountAsync().ConfigureAwait(false)
        End Function

        ''' <summary>
        ''' Generates a message for when the owner of the content reposts it.
        ''' </summary>
        ''' <param name="member">The member who reposted the content.</param>
        ''' <param name="record">The record that was found to already exist in the database.</param>
        ''' <returns>A string message for the owner repost.</returns>
        Private Shared Function GenerateOwnerRepostMessage(member As DiscordMember, record As YouTubeLinkRecord) As String
            Dim originalPostMessage As String = If(Not String.IsNullOrEmpty(record.PreviousDiscordMessageUrl), $"Check out their original post here: {MessageLinkUrl}{record.PreviousDiscordMessageUrl}.", "Original post link not available.")
            Return $"**{member.DisplayName}** is the original content provider of this video. {originalPostMessage}"
        End Function

        ''' <summary>
        ''' Generates a message for when a non-owner of the content reposts it.
        ''' </summary>
        ''' <param name="member">The member who reposted the content.</param>
        ''' <param name="record">The record that was found to already exist in the database.</param>
        ''' <returns>A Task representing the string message for the non-owner repost.</returns>
        ''' <remarks>
        ''' The long string concatenation is kept in a single line for readability and consistency. 
        ''' Breaking it up visually might affect readability and the string formatting might become less clear. 
        ''' The content is also hidden in a region to maintain a clean and organized codebase.
        ''' </remarks>
        Private Shared Async Function GenerateNonOwnerRepostMessageAsync(member As DiscordMember, record As YouTubeLinkRecord) As Task(Of String)
            Dim repostFeedbackMessage = Await GenerateRepostCountMessageAsync(member).ConfigureAwait(false)
            Dim originalPostMessage As String = If(Not String.IsNullOrEmpty(record.PreviousDiscordMessageUrl), $"Check out their original post here: {MessageLinkUrl}{record.PreviousDiscordMessageUrl}. ", "Original post link not available.")
            Return $"This video was originally posted by **{record.Username}**. {originalPostMessage}{repostFeedbackMessage} and since you're not the original poster, it might be a good idea to make room for fresh content by deleting your repost!"
        End Function

        ''' <summary>
        ''' Reports an issue and returns a formatted error message.
        ''' </summary>
        ''' <param name="issue">The issue to be reported.</param>
        ''' <param name="exception">The exception that occurred.</param>
        ''' <param name="username">The username of the Discord member.</param>
        ''' <param name="errorMessage">The error message to be reported.</param>
        ''' <param name="videoId">The ID of the YouTube video.</param>
        ''' <returns>A formatted error message.</returns>
        Private Function ReportError(issue As String, exception As Exception, username As String, errorMessage As String, videoId As String) As String
            ErrorUtils.HandleExceptionMessage("MessageHandler", issue, _discordChannel, $"Error: {errorMessage}, Username: {username}, Video ID: {videoId}", exception)
            Return String.Format(FriendlyChannelErrorMessageFormat, videoId)
        End Function
    End Class
End Namespace

Imports Crabbycord.Classes.GoogleAPIs.YouTube.Classes
Imports Google.Apis.YouTube.v3.Data

Namespace Classes.GoogleAPIs.YouTube

    ''' <summary>
    ''' Class responsible for interacting with the YouTube Data API v3.
    ''' </summary>
    ''' <remarks>
    ''' This class provides methods for initializing the YouTube service and executing search queries.
    ''' </remarks> 
    Friend MustInherit Class YouTube

        ''' <summary>
        ''' Dictionary mapping the YouTube resource kinds to functions extracting the corresponding resource IDs.
        ''' </summary>
        ''' <remarks>
        ''' The keys represent the kinds of YouTube resources, and the values are functions that take a <see cref="SearchResult"/> object
        ''' and return the corresponding resource ID.
        ''' </remarks>
        Private Shared ReadOnly KindMapping As New Dictionary(Of String, Func(Of SearchResult, String))() From {
                {"youtube#video", Function(result) result.Id.VideoId},
                {"youtube#channel", Function(result) result.Id.ChannelId},
                {"youtube#playlist", Function(result) result.Id.PlaylistId}
            }

#Disable Warning IDE1006 ' Naming Styles
        ''' <summary>
        ''' Represents the instance of spam protection for the YouTube API.
        ''' </summary>
        ''' <remarks>
        ''' This field holds the instance of the spam protection mechanism used to prevent excessive requests to the YouTube API.
        ''' The spam protection mechanism ensures that the YouTube API does not receive too many requests too quickly, helping to maintain a controlled rate of API calls.
        ''' </remarks>
        Private Shared WithEvents _spamProtection As SpamProtection
#Enable Warning IDE1006 ' Naming Styles

        ''' <summary>
        ''' YouTubes url and parameters for the value to be appended to.
        ''' </summary>
        Private Const YouTubePathParameter As String = "https://www.youtube.com/watch?v="

        ''' <summary>
        ''' The command search list pattern.
        ''' </summary>
        Private Const CommandPattern As String = "(-l )(.+)"

        ''' <summary>
        ''' Search's YouTube for a video based on the specified query.
        ''' </summary>
        ''' <param name="botInteractionContext">The Discord interaction data containing information about the member, channel, and message.</param>
        Friend Shared Async Function TrySearchAsync(botInteractionContext As BotInteractionContext) As Task
            Dim interactionContext = botInteractionContext
            Dim channel = interactionContext.Channel
            Dim message = interactionContext.Message
            Dim reply As String
            Dim response As SearchListResponse

            reply = SpamControlUtils.GetCooldownMessage(_spamProtection)

            If reply Is Nothing Then
                StartSpamProtection()

                If message.Contains("-l") Then
                    Dim query = Instance.GetRegex(CommandPattern, RegexOptions.IgnoreCase).Match(message).Groups(2).Value

                    response = Await BotGoogleServices.Instance.SearchVideos(query).ConfigureAwait(False)

                    If response?.Items IsNot Nothing AndAlso response.Items.Count > 0 Then
                        YouTubeResources = New List(Of YouTubeSearchResult)(PopulateResults(response))
                        reply = ReplyBuilder(query)
                    Else
                        reply = "No results found or an error occurred while searching YouTube."
                    End If
                Else
                    response = Await BotGoogleServices.Instance.SearchVideos(message).ConfigureAwait(False)

                    If response?.Items IsNot Nothing AndAlso response.Items.Count > 0 Then
                        YouTubeResources = New List(Of YouTubeSearchResult)(PopulateResults(response))
                        reply = YouTubeResources(0).ResourceUrl
                    Else
                        reply = "No results found or an error occurred while searching YouTube."
                    End If
                End If
            End If

            Await channel.SendMessageAsync(reply).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Builds a message of video  results to be sent to the server.
        ''' </summary>
        ''' <returns>A string message.</returns>
        Private Shared Function ReplyBuilder(query As String) As String
            Dim reply = $"The results from *""{query}""* have been created to a play list. Type **.playlist number** to post the corresponding resource.{Environment.NewLine}" &
                        $"{Environment.NewLine}{String.Join(Environment.NewLine, Enumerable.Range(0, YouTubeResources.Count()).Select(Function(n) $"**{n + 1}**) {YouTubeResources(n).Title}"))}"

            Return reply
        End Function

        ''' <summary>
        ''' Assigns the returned YouTube data to <see cref="YouTubeSearchResult" />.
        ''' </summary>
        ''' <param name="response">The YouTube service response.</param>
        ''' <returns>A IEnumerable of <see cref="YouTubeSearchResult" /> </returns>
        Private Shared Function PopulateResults(response As SearchListResponse) As IEnumerable(Of YouTubeSearchResult)
            Return (From line In response.Items
                    Let kind = line.Id.Kind
                    Select New YouTubeSearchResult With {
                            .Title = line.Snippet.Title,
                            .ResourceId = KindMapping(kind)?.Invoke(line),
                            .ResourceUrl = $"{YouTubePathParameter}{KindMapping(kind)?.Invoke(line)}",
                            .Thumbnail = line.Snippet.Thumbnails.Default__.Url,
                            .ResourceType = kind
                        }).ToList()
        End Function

        ''' <summary>
        ''' Starts the spam protection mechanism.
        ''' </summary>
        ''' <remarks>
        ''' This method initializes and starts the spam protection mechanism, preventing excessive usage or spamming of the YouTube search functionality.
        ''' </remarks>
        Private Shared Sub StartSpamProtection()
            SpamControlUtils.InitializeSpamProtection(_spamProtection, 1000, AddressOf ConnectedTimeStamp)
        End Sub

        ''' <summary>
        ''' Releases all resources used by the spam protection mechanism.
        ''' </summary>
        ''' <param name="sender">The control/object that raised the event.</param>
        ''' <param name="e">The event data.</param>
        ''' <remarks>
        ''' This method disposes of the spam protection instance when it is no longer needed, releasing any resources it holds.
        ''' </remarks>
        Private Shared Sub ConnectedTimeStamp(sender As Object, e As EventArgs)
            If _spamProtection IsNot Nothing Then
                RemoveHandler _spamProtection.TimeStamp, AddressOf ConnectedTimeStamp
                _spamProtection.Dispose()
                _spamProtection = Nothing
            End If
        End Sub
    End Class
End Namespace

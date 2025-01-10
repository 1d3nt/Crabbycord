Imports Crabbycord.Classes.HttpManipulation

Namespace Classes.BotOutput

    ''' <summary>
    ''' 
    ''' </summary>
    Friend Class LastYouTubeVideoInformation
        ''' <summary>
        '''     Instantiate a new object.
        ''' </summary>
        Friend Sub New()
        End Sub

        ''' <summary>
        '''     Represents a color used in Discord API.
        ''' </summary>
        Public Property DiscordEmbedColor as DiscordColor = New DiscordColor("#6d37da")

        ''' <summary>
        ''' 
        ''' </summary>
        ''' <returns></returns>
        Friend Function GetLastYouTubeVideoInformation() As DiscordEmbedBuilder
            Dim builder As DiscordEmbedBuilder = Nothing

            If Not LastYouTubeVideoPosted = My.Resources.LastYouTubeVideoPosted Then
                Dim youtubeLink = LastYouTubeVideoPosted
                Dim dataManager As New GetDataManager(youtubeLink)
                Dim source = dataManager.TryRequestSearch()


                Dim rx As New Regex("(?<=channelId"":"").+?(?="")")
                Dim query = rx.Match(source).Value

                Dim forNow = foo(query)

                builder = DiscordEmbedBuilder(forNow(2))
                With builder
                    .AddField(name := "Title of latest video:", value := forNow(0), inline := True)
                    .AddField(name := "VideoId:", value := forNow(1), inline := True)
                    .AddField(name := "Channel title:", value := forNow(3), inline := True)
                    .AddField(name := "Channel description:", value := forNow(4), inline := True)
                End With
            End If

            Return builder
        End Function

        Private Shared function Foo(id As String) As String()
            Dim apiKey = "AIzaSyDexYooGfihkdMqcQxfkELbcZ9S8_Z87Bk"
            Dim channelId As String = id

            Dim youtubeService = New YouTubeService(New BaseClientService.Initializer() With {
                                                       .apiKey = apiKey,
                                                       .ApplicationName = "Crabby"
                                                       })

            Dim request = youtubeService.Search.List("snippet")
            request.ChannelId = channelId
            request.Order = SearchResource.ListRequest.OrderEnum.Date
            request.MaxResults = 1 ' Set the number of results you want

            Dim response = request.Execute()

            If response.Items.Count > 0 Then
                Dim video = response.Items(0)
                Dim inputs As String() = {video.Snippet.Title, video.Id.VideoId, video.Snippet.Thumbnails.Default__.Url.ToString, video.Snippet.ChannelTitle, video.Snippet.Description}

                Return inputs

            Else
                Debug.WriteLine("No videos found.")
            End If


        End function


        Private Function DiscordEmbedBuilder(img As string) As DiscordEmbedBuilder
            Return New DiscordEmbedBuilder With
                {
                .Color = DiscordEmbedColor,
                .Title = "YouTube Video Information",
                .ThumbnailUrl = img,
                .Footer = New DiscordEmbedBuilder.EmbedFooter() With {.Text = String.Empty}
                }
        End Function
    End Class
End Namespace

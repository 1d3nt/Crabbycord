Imports Crabbycord.Classes.BotCommands.UtilityCommands.LegacyMemes.Structures

Namespace Classes.BotCommands.UtilityCommands.LegacyMemes

    ''' <summary>
    ''' Represents a class for interacting with the Imgflip API to create memes.
    ''' </summary>
    ''' <remarks>
    ''' The Imgflip API uses a RESTful JSON interface. Request parameters are standard HTTP form urlencoded parameters, and return data is JSON.
    ''' <para>This class is not actively maintained and is provided as is.</para>
    ''' <para>Note: This class uses HttpClient, which is the recommended class for HTTP operations.</para>
    ''' </remarks>
    Friend Class ImageFlapApi

        ''' <summary>
        ''' The URL of the host API.
        ''' </summary>
        Private Const ImageFlipApiUrl As String = "https://api.imgflip.com/"

        ''' <summary>
        ''' Username of a valid Imgflip account. This is used to track where API requests are coming from.
        ''' </summary>
        Private Const UserName As String = "ident"

        ''' <summary>
        ''' Add a caption to an Imgflip meme template Href.
        ''' </summary>
        Private Const CreateHref As String = "caption_image"

        ''' <summary>
        ''' Add a caption to an Imgflip meme template post data.
        ''' </summary>
        Private Const CreatePostData As String = "template_id={0}&text0={1}&text1={2}&username={3}&password={4}"

        ''' <summary>
        ''' The number of seconds that the HTTP request will wait for a response from the server
        ''' before throwing a Timeout exception. Default is 30 seconds.
        ''' </summary>
        Private Const TimeoutSeconds As Integer = 30

        ''' <summary>
        ''' The HTTP Status Code (ex. 200, 404) returned by the most recent server request.
        ''' </summary>
        ''' <remarks></remarks>
        Friend LastStatusCode As HttpStatusCode?

        ''' <summary>
        ''' Details about the last error experienced. The InnerException may contain more information as well.
        ''' </summary>
        ''' <remarks></remarks>
        Friend LastError As Exception

        ''' <summary>
        ''' A template ID as returned by the get_memes response. Any ID that was ever returned from the get_memes response should work for this parameter.
        ''' </summary>
        Private ReadOnly _templateId As String

        ''' <summary>
        ''' Top text for the meme (do not use this parameter if you are using the boxes parameter below).
        ''' </summary>
        Private ReadOnly _topText As String

        ''' <summary>
        ''' Bottom text for the meme (do not use this parameter if you are using the boxes parameter below).
        ''' </summary>
        Private ReadOnly _bottomText As String

        ''' <summary>
        ''' The API key used to authenticate with the Imgflip API.
        ''' </summary>
        Private ReadOnly _apiKey As String

        ''' <summary>
        ''' An instance of HttpClient for making HTTP requests.
        ''' </summary>
        Private ReadOnly _httpClient As HttpClient

        ''' <summary>
        ''' Creates a new instance of the <see cref="ImageFlapApi"/> class.
        ''' </summary>
        ''' <param name="apiKey">The API key for Imgflip.</param>
        ''' <param name="templateId">The ID of the template.</param>
        ''' <param name="topText">The top text for the meme.</param>
        ''' <param name="bottomText">The bottom text for the meme.</param>
        Friend Sub New(apiKey As String, templateId As String, topText As String, bottomText As String)
            _apiKey = apiKey
            _templateId = templateId
            _topText = topText
            _bottomText = bottomText
            _httpClient = New HttpClient()
            _httpClient.Timeout = TimeSpan.FromSeconds(TimeoutSeconds)
        End Sub

        ''' <summary>
        ''' Represents a class for interacting with the Imgflip API to create memes.
        ''' </summary>
        ''' <remarks>
        ''' The Imgflip API uses a RESTful JSON interface. Request parameters are standard HTTP form urlencoded parameters, and return data is JSON.
        ''' <para>This class is not actively maintained and is provided as is.</para>
        ''' <para>Note: This class uses HttpClient, which is the recommended class for HTTP operations.</para>
        ''' </remarks>
        Friend Async Function TryCreateImage() As Task(Of ImageFlipResponse)
            Dim createUri As Uri = GetAbsoluteUri(CreateHref)
            If createUri Is Nothing Then
                Return Nothing ' Oh my, what in the name of dave?
            End If
            Dim createPostDataFormatted = FormatCreatePostData()
            Dim createPostDataBuffer As New StringContent(createPostDataFormatted, Encoding.ASCII, "application/x-www-form-urlencoded")
            Try
                Using createResponse As HttpResponseMessage = Await _httpClient.PostAsync(createUri, createPostDataBuffer)
                    createResponse.EnsureSuccessStatusCode()
                    LastStatusCode = createResponse.StatusCode
                    Dim payload As String = Await createResponse.Content.ReadAsStringAsync()
                    Return JsonConvert.DeserializeObject(Of ImageFlipResponse)(payload)
                End Using
            Catch ex As HttpRequestException
                HandleException(createUri, ex)
                Return Nothing
            Catch ex As Exception
                HandleException(createUri, ex)
                Return Nothing
            End Try
        End Function

        ''' <summary>
        ''' Gets an absolute URI based on the ImageFlip API URL and a path relative to it.
        ''' </summary>
        ''' <param name="relativePath">The relative path.</param>
        ''' <returns>An absolute URI if successful; otherwise, <c>Nothing</c>.</returns>
        Private Function GetAbsoluteUri(relativePath As String) As Uri
            Dim baseUri As Uri = Nothing
            If Not Uri.TryCreate(ImageFlipApiUrl, UriKind.RelativeOrAbsolute, baseUri) Then
                LastError = New UriFormatException($"The URI string '{ImageFlipApiUrl}' is invalid.")
                Return Nothing
            End If

            Dim absoluteUri As Uri = Nothing
            If Not Uri.TryCreate(baseUri, relativePath, absoluteUri) Then
                LastError = New UriFormatException($"The relative URI string '{relativePath}' is invalid.")
                Return Nothing
            End If
            Return absoluteUri
        End Function

        ''' <summary>
        ''' Formats the post data for the create image request.
        ''' </summary>
        ''' <returns>A formatted string containing the post data.</returns>
        Private Function FormatCreatePostData() As String
            Return String.Format(CreatePostData,
                                 HttpUtility.UrlEncode(_templateId),
                                 HttpUtility.UrlEncode(_topText),
                                 HttpUtility.UrlEncode(_bottomText),
                                 HttpUtility.UrlEncode(UserName),
                                 HttpUtility.UrlEncode(_apiKey))
        End Function

        ''' <summary>
        ''' Handles exceptions by setting the LastError and LastStatusCode properties.
        ''' </summary>
        ''' <param name="uri">The URI that caused the exception.</param>
        ''' <param name="ex">The exception that was thrown.</param>
        Private Sub HandleException(uri As Uri, ex As Exception)
            LastError = New Exception($"Failed to process response from '{uri}'. See InnerException for more details.", ex)
            LastStatusCode = Nothing
        End Sub
    End Class
End Namespace

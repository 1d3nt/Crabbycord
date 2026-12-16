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
        ''' Gets or sets the last error message encountered by the application.
        ''' </summary>
        ''' <remarks>
        ''' This property is used to store the most recent error message for debugging or logging purposes.
        ''' </remarks>
        Private Shared Property LastError As String

        ''' <summary>
        ''' Gets or sets the last HTTP status code encountered by the application.
        ''' </summary>
        ''' <remarks>
        ''' This property is used to store the most recent HTTP status code for debugging or logging purposes.
        ''' </remarks>
        Private Shared Property LastStatusCode As HttpStatusCode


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
                Return Nothing ' Oh my, what in the world of Dave?
            End If
            
            Dim createPostDataFormatted = FormatCreatePostData()
            
            Using createPostDataBuffer As New StringContent(createPostDataFormatted, Encoding.ASCII, "application/x-www-form-urlencoded")
                Try
                    Using createResponse As HttpResponseMessage = Await BotHttpClient.Instance.PostAsync(createUri, createPostDataBuffer).ConfigureAwait(False)
                        createResponse.EnsureSuccessStatusCode()
                        
                        Dim payload As String = Await createResponse.Content.ReadAsStringAsync().ConfigureAwait(False)
                        Return JsonConvert.DeserializeObject(Of ImageFlipResponse)(payload)
                    End Using
                Catch ex As HttpRequestException
                    HandleException(createUri, ex)
                    Return Nothing
                Catch ex As Exception
                    HandleException(createUri, ex)
                    Return Nothing
                End Try
            End Using
        End Function

        ''' <summary>
        ''' Gets an absolute URI based on the ImageFlip API URL and a path relative to it.
        ''' </summary>
        ''' <param name="relativePath">The relative path.</param>
        ''' <returns>An absolute URI if successful; otherwise, <c>Nothing</c>.</returns>
        Private Shared Function GetAbsoluteUri(relativePath As String) As Uri
            Dim baseUri As Uri = Nothing
            If Not Uri.TryCreate(ImageFlipApiUrl, UriKind.RelativeOrAbsolute, baseUri) Then
                Return Nothing
            End If

            Dim absoluteUri As Uri = Nothing
            If Not Uri.TryCreate(baseUri, relativePath, absoluteUri) Then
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
        Private Shared Sub HandleException(uri As Uri, ex As Exception)
            Logger.WriteLogToConsole($"Exception occurred while accessing URI: {uri}")
            Logger.WriteLogToConsole($"Exception Message: {ex.Message}")
            Logger.WriteLogToConsole($"Stack Trace: {ex.StackTrace}")

            LastError = ex.Message
            Dim httpEx = TryCast(ex, HttpRequestException)

            If httpEx IsNot Nothing AndAlso httpEx.StatusCode.HasValue Then
                LastStatusCode = httpEx.StatusCode.Value
            Else
                LastStatusCode = HttpStatusCode.InternalServerError
            End If
        End Sub
    End Class
End Namespace

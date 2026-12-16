Imports Crabbycord.Classes.CuttlyApi.Classes

Namespace Classes.CuttlyApi

    ''' <summary>
    ''' Represents a client for interacting with the Cutt.ly URL shortening API.
    ''' </summary>
    Friend Class CuttlyApiClient

        ''' <summary>
        ''' Dictionary to map enum values to descriptions for CuttlyStatus.
        ''' </summary>
        Private Shared ReadOnly StatusDescriptions As New Dictionary(Of CuttlyStatus, String)() From {
                {CuttlyStatus.SuccessFromShorteningDomain, "The shortened link comes from the domain that shortens the link, i.e. the link has already been shortened."},
                {CuttlyStatus.InvalidUrl, "The entered link is not a valid URL."},
                {CuttlyStatus.NameAlreadyTaken, "The preferred link name is already taken."},
                {CuttlyStatus.InvalidApiKey, "Invalid API key."},
                {CuttlyStatus.InvalidCharacters, "The link has not passed the validation. Includes invalid characters."},
                {CuttlyStatus.BlockedDomain, "The link provided is from a blocked domain."},
                {CuttlyStatus.Success, "OK - the link has been shortened."},
                {CuttlyStatus.MonthlyLimitReached, "The user has reached the monthly link limit."}
            }

        ''' <summary>
        ''' The base URL for accessing the Cutt.ly API.
        ''' </summary>
        Private Const BaseUrl As String = "https://cutt.ly/api/api.php?key="

        ''' <summary>
        ''' The API key for accessing the Cutt.ly API.
        ''' </summary>
        Private ReadOnly _apiKey As String

        ''' <summary>
        ''' Initializes a new instance of the <see cref="CuttlyApiClient"/> class with the specified API key.
        ''' </summary>
        ''' <param name="apiKey">The API key used for accessing the Cutt.ly API.</param>
        Friend Sub New(apiKey As String)
            _apiKey = apiKey
        End Sub

        ''' <summary>         
        ''' Shortens a URL using the Cutt.ly API and returns the shortened URL or an error message.
        ''' </summary>
        ''' <param name="longUrl">The long URL to be shortened.</param>
        ''' <returns>A task representing the asynchronous operation. The task result is a <see cref="ShortenedUrlResult"/>.</returns>
        Friend Async Function ShortenUrlAndCheckStatus(longUrl As String) As Task(Of ShortenedUrlResult)
            Dim response = Await ShortenUrlAsync(longUrl).ConfigureAwait(False)

            If response?.Url IsNot Nothing Then
                Return CreateShortenedUrlResult(response.Url)
            Else
                Return CreateErrorResult(response)
            End If
        End Function

        ''' <summary>
        ''' Creates a <see cref="ShortenedUrlResult"/> object based on the provided <paramref name="url"/>.
        ''' </summary>
        ''' <param name="url">The Cuttly URL response to create the result from.</param>
        ''' <returns>A <see cref="ShortenedUrlResult"/> object representing the shortened URL or an error message.</returns>
        Private Shared Function CreateShortenedUrlResult(url As CuttlyUrl) As ShortenedUrlResult
            Dim status = DirectCast(url.Status, CuttlyStatus)

            If status = CuttlyStatus.Success Then
                Return New ShortenedUrlResult With {
                    .ShortenedUrl = url.ShortLink,
                    .Status = status
                }
            Else
                Dim statusDescription = GetStatusDescription(url.Status)
                Return New ShortenedUrlResult With {
                    .ErrorMessage = $"Error: {statusDescription}",
                    .Status = status
                }
            End If
        End Function

        ''' <summary>
        ''' Creates a <see cref="ShortenedUrlResult"/> object representing an error when shortening the URL.
        ''' </summary>
        ''' <param name="response">The Cuttly API response containing the error.</param>
        ''' <returns>A <see cref="ShortenedUrlResult"/> object representing the error.</returns>
        Private Shared Function CreateErrorResult(response As CuttlyResponse) As ShortenedUrlResult
            Dim status = If(response?.Url IsNot Nothing, DirectCast(response.Url.Status, CuttlyStatus), CuttlyStatus.Unknown)
            Return New ShortenedUrlResult With {
                            .ErrorMessage = "Error: Unable to shorten the URL.",
                            .Status = status
                        }
        End Function

        ''' <summary>
        ''' Retrieves the description corresponding to the provided CuttlyStatus enum value.
        ''' </summary>
        ''' <param name="status">The CuttlyStatus enum value for which to retrieve the description.</param>
        ''' <returns>
        ''' The description of the provided status if found in the StatusDescriptions dictionary; otherwise, "Unknown status".
        ''' </returns>
        Private Shared Function GetStatusDescription(status As Object) As String
            Dim castedStatus = DirectCast(status, CuttlyStatus)
            Dim value As String = Nothing

            If StatusDescriptions.TryGetValue(castedStatus, value) Then
                Return value
            Else
                Return "Unknown status"
            End If
        End Function

        ''' <summary>
        ''' Shortens a URL using the Cutt.ly API.
        ''' </summary>
        ''' <param name="longUrl">The long URL to be shortened.</param>
        ''' <returns>
        ''' A <see cref="Task(Of CuttlyResponse)"/> representing the asynchronous operation.
        ''' The task result contains a <see cref="CuttlyResponse"/> object representing the response from the Cutt.ly API 
        ''' if the request is successful; otherwise, <c>Nothing</c>.
        ''' </returns>
        ''' <remarks>
        ''' This method constructs a request URL using the provided long URL and the Cutt.ly API key. 
        ''' It sends an HTTP GET request to the Cutt.ly API using the <see cref="BotHttpClient"/> singleton instance. 
        ''' If the request is successful, the response is deserialized into a <see cref="CuttlyResponse"/> object. 
        ''' Any exceptions that occur during the process are logged using the <see cref="ErrorUtils.HandleExceptionMessage"/> method.
        ''' </remarks>
        Private Async Function ShortenUrlAsync(longUrl As String) As Task(Of CuttlyResponse)
            Dim encodedUrl = WebUtility.UrlEncode(longUrl)
            Dim requestUrl = $"{BaseUrl}{_apiKey}&short={encodedUrl}"

            Try
                Using request As New HttpRequestMessage(HttpMethod.Get, requestUrl)
                    Using response As HttpResponseMessage = Await BotHttpClient.Instance.SendAsync(request).ConfigureAwait(False)
                        Dim responseContent = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)

                        If response.IsSuccessStatusCode Then
                            Dim cuttlyResponse = JsonConvert.DeserializeObject(Of CuttlyResponse)(responseContent)
                            Return cuttlyResponse
                        End If
                    End Using
                End Using
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("CuttlyApiClient", "ShortenUrlAsync", Nothing, longUrl, ex)
            End Try

            Return Nothing
        End Function
    End Class
End Namespace

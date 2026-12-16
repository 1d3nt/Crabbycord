Namespace Classes.GoogleAPIs.YouTube.VideoAnnouncements.PubSub

    ''' <summary>
    ''' A class for interacting with the PubSubHub service for subscribing and unsubscribing to YouTube channel notifications.
    ''' </summary>
    ''' <remarks>
    ''' The <see cref="PubSubClient"/> class provides methods for subscribing and unsubscribing to YouTube channel notifications 
    ''' using the PubSubHub service via the shared <see cref="BotHttpClient.Instance"/> singleton.
    ''' </remarks>
    Friend Class PubSubClient

        ''' <summary>
        ''' The URL endpoint for subscribing and unsubscribing from PubSubHub.
        ''' </summary>
        ''' <remarks>
        ''' This URL is used to send subscription and unsubscription requests to the PubSubHub service.
        ''' </remarks>
        Private Const HubUrl As String = "https://pubsubhubbub.appspot.com/subscribe"

        ''' <summary>
        ''' The base URL for YouTube video feed requests.
        ''' </summary>
        ''' <remarks>
        ''' This URL is used to construct the topic URL for YouTube channels based on their channel ID.
        ''' </remarks>
        Private Const TopicUrl As String = "https://www.youtube.com/xml/feeds/videos.xml?channel_id="

        ''' <summary>
        ''' Asynchronously subscribes to notifications for a specific YouTube channel.
        ''' </summary>
        ''' <param name="channelId">The unique identifier of the YouTube channel to subscribe to.</param>
        ''' <param name="verifyToken">A token used to verify the subscription request.</param>
        ''' <param name="callbackUrl">The URL to which notifications will be sent.</param>
        ''' <returns>A task representing the asynchronous operation. The task result contains <c>True</c> if the subscription was successful, otherwise <c>False</c>.</returns>
        Public Shared Async Function SubscribeAsync(channelId As String, verifyToken As String, callbackUrl As String) As Task(Of Boolean)
            Return Await PrivateSubscribeAsync(channelId, verifyToken, callbackUrl).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Asynchronously unsubscribes from notifications for a specific YouTube channel.
        ''' </summary>
        ''' <param name="channelId">The unique identifier of the YouTube channel to unsubscribe from.</param>
        ''' <param name="verifyToken">A token used to verify the unsubscription request.</param>
        ''' <param name="callbackUrl">The URL to which notifications were being sent.</param>
        ''' <returns>A task representing the asynchronous operation. The task result contains <c>True</c> if the unsubscription was successful, otherwise <c>False</c>.</returns>
        Public Shared Async Function UnsubscribeAsync(channelId As String, verifyToken As String, callbackUrl As String) As Task(Of Boolean)
            Return Await PrivateUnsubscribeAsync(channelId, verifyToken, callbackUrl).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Asynchronously subscribes to notifications for a specific YouTube channel.
        ''' </summary>
        ''' <param name="channelId">The unique identifier of the YouTube channel to subscribe to.</param>
        ''' <param name="verifyToken">A token used to verify the subscription request.</param>
        ''' <param name="callbackUrl">The URL to which notifications will be sent.</param>
        ''' <returns>A task representing the asynchronous operation. The task result contains <c>True</c> if the subscription was successful, otherwise <c>False</c>.</returns>
        ''' <remarks>
        ''' This method sends a subscription request to the PubSubHub service with the provided channel ID,
        ''' verify token, and callback URL. The request is made using the shared <see cref="BotHttpClient.Instance"/> singleton.
        ''' </remarks>
        Private Shared Async Function PrivateSubscribeAsync(channelId As String, verifyToken As String, callbackUrl As String) As Task(Of Boolean)
            Try

                Using parameters = CreateParameters("subscribe", channelId, verifyToken, callbackUrl)


                    Using response = Await BotHttpClient.Instance.PostAsync(HubUrl, parameters).ConfigureAwait(False)
                        Return response.StatusCode = HttpStatusCode.Accepted
                    End Using

                End Using
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Asynchronously unsubscribes from notifications for a specific YouTube channel.
        ''' </summary>
        ''' <param name="channelId">The unique identifier of the YouTube channel to unsubscribe from.</param>
        ''' <param name="verifyToken">A token used to verify the unsubscription request.</param>
        ''' <param name="callbackUrl">The URL to which notifications were being sent.</param>
        ''' <returns>A task representing the asynchronous operation. The task result contains <c>True</c> if the unsubscription was successful, otherwise <c>False</c>.</returns>
        ''' <remarks>
        ''' This method sends an unsubscription request to the PubSubHub service with the provided channel ID,
        ''' verify token, and callback URL. The request is made using the shared <see cref="BotHttpClient.Instance"/> singleton.
        ''' </remarks>
        Private Shared Async Function PrivateUnsubscribeAsync(channelId As String, verifyToken As String, callbackUrl As String) As Task(Of Boolean)
            Try
                Using parameters = CreateParameters("unsubscribe", channelId, verifyToken, callbackUrl)
                    Using response = Await BotHttpClient.Instance.PostAsync(HubUrl, parameters).ConfigureAwait(False)
                        Return response.StatusCode = HttpStatusCode.Accepted
                    End Using
                End Using
            Catch
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Creates a MultipartFormDataContent object with the provided parameters.
        ''' </summary>
        ''' <param name="mode">The mode of the operation ("subscribe" or "unsubscribe").</param>
        ''' <param name="channelId">The unique identifier of the YouTube channel.</param>
        ''' <param name="verifyToken">A token used to verify the request.</param>
        ''' <param name="callbackUrl">The URL to which notifications will be sent.</param>
        ''' <returns>A MultipartFormDataContent object containing the parameters for the request.</returns>
        Private Shared Function CreateParameters(mode As String, channelId As String, verifyToken As String, callbackUrl As String) As MultipartFormDataContent
            Return New MultipartFormDataContent From {
                    {New StringContent(mode), "hub.mode"},
                    {New StringContent(callbackUrl), "hub.callback"},
                    {New StringContent(TopicUrl & channelId), "hub.topic"},
                    {New StringContent("async"), "hub.verify"},
                    {New StringContent(verifyToken), "hub.verify_token"}
                }
        End Function
    End Class
End Namespace

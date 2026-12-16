Imports Crabbycord.Classes.CuttlyApi.Classes

Namespace Classes.BotOutput

    ''' <summary>
    ''' Detects and analyzes long URLs in message content, shortening them if necessary.
    ''' </summary>
    Friend MustInherit Class LongUrlDetector

        ''' <summary>
        ''' The maximum length allowed for a URL.
        ''' </summary>
        Private Const MaxUrlLength As Integer = 300

        ''' <summary>
        ''' Regular expression pattern to match URLs excluding those from the "tenor" domain.
        ''' </summary>

        Private Const UrlPattern As String = "https?:\/\/(?!tenor)([-\w]*\.)(?!tenor)\S*"

        ''' <summary>
        ''' Dictionary to map CuttlyStatus enum values to corresponding messages.
        ''' </summary>
        Private Shared ReadOnly StatusMessages As New Dictionary(Of CuttlyStatus, String) From {
                {CuttlyStatus.Success, "trying to break the internet with that URL? Use this shorter one instead: {0}."},
                {CuttlyStatus.MonthlyLimitReached, "Sorry, can't shorten your link! My creator's too tight-fisted, and we've run out of free monthly usage."},
                {CuttlyStatus.Unknown, ErrorFallbackMessage}
            }

        ''' <summary>
        ''' The message displayed when all else fails and there's an error in processing.
        ''' </summary>
        Private Const ErrorFallbackMessage As String = "Wow, looks like your link is too long for my delicate sensibilities. And guess what? My creator only bothered to handle the successful cases and the 'out of credits' situation. Maybe next time!"

        ''' <summary>
        ''' Analyzes the message content for a long URL and shortens it if necessary.
        ''' </summary>
        ''' <param name="e">The MessageCreateEventArgs containing the message to be analyzed.</param>
        Friend Shared Async Function AnalyzeMessageForLongUrl(e As MessageCreateEventArgs) As Task
            If Not ShortenLongUrls Then
                Return
            End If

            Dim messageContent = e.Message.Content

            Dim rx = Instance.GetRegex(UrlPattern, RegexOptions.IgnoreCase)
            If rx.IsMatch(messageContent) Then
                Dim matchedUrl = rx.Match(messageContent).Value

                If matchedUrl.Length > MaxUrlLength Then
                    Await ProcessLongUrl(e, matchedUrl).ConfigureAwait(False)
                End If
            End If
        End Function

        ''' <summary>
        ''' Processes a long URL by shortening it and sending a message to the channel.
        ''' </summary>
        ''' <param name="e">The MessageCreateEventArgs containing the message to be analyzed.</param>
        ''' <param name="matchedUrl">The matched URL to be shortened.</param>
        Private Shared Async Function ProcessLongUrl(e As MessageCreateEventArgs, matchedUrl As String) As Task
            Await SimulateDelayedResponse().ConfigureAwait(False)
            Dim shortenUrlResult = Await ShortenUrl(matchedUrl).ConfigureAwait(False)
            Dim message = GetMessageBasedOnCuttlyStatus(shortenUrlResult, e.Message.Content, e.Channel)
            Await SendMessageToChannel(e, message).ConfigureAwait(False)
            If shortenUrlResult.Status = CuttlyStatus.Success Then
                Await DeleteOriginalMessage(e).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Shortens a given URL using the Cuttly API.
        ''' </summary>
        ''' <param name="matchedUrl">The URL to be shortened.</param>
        ''' <returns>The result of the URL shortening operation.</returns>
        Private Shared Async Function ShortenUrl(matchedUrl As String) As Task(Of ShortenedUrlResult)
            Dim apiKey = AppConfig.BotConfiguration.CuttlyApiKey
            Dim cuttly = New CuttlyApiClient(apiKey)
            Return Await cuttly.ShortenUrlAndCheckStatus(matchedUrl).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Sends a message to the channel where the original message was posted.
        ''' </summary>
        ''' <param name="e">The MessageCreateEventArgs containing the message to be analyzed.</param>
        ''' <param name="message">The message to be sent to the channel.</param>
        Private Shared Async Function SendMessageToChannel(e As MessageCreateEventArgs, message As String) As Task
            Dim member = e.Author
            Await e.Channel.SendMessageAsync($"{member.Mention} {message}").ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Deletes the original message from the channel.
        ''' </summary>
        ''' <param name="e">The MessageCreateEventArgs containing the message to be deleted.</param>
        ''' <remarks>
        ''' This method sets the <see cref="SharedResources.BotIsDeletingMessage"/> to True just before deleting the message 
        ''' to indicate that the subsequent message deletion is being performed by the bot itself. This flag is used
        ''' to distinguish between messages deleted by the bot and those deleted by other users or administrators,
        ''' ensuring that event handlers that respond to message deletions can accurately determine the source of the deletion.
        ''' This is particularly important in environments where multiple agents (users, bots, administrators) can delete messages,
        ''' and the system needs to react differently based on who initiated the deletion.
        ''' </remarks>
        Private Shared Async Function DeleteOriginalMessage(e As MessageCreateEventArgs) As Task
            SharedResources.BotIsDeletingMessage = True
            Await e.Message.DeleteAsync().ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Gets the message to be sent based on the status of the Cuttly API response.
        ''' </summary>
        ''' <param name="shortenUrlResult">The result of the Cuttly API call.</param>
        ''' <param name="messageContent">The original message content.</param>
        ''' <param name="channel">The channel where the message was sent.</param>
        Private Shared Function GetMessageBasedOnCuttlyStatus(shortenUrlResult As ShortenedUrlResult, messageContent As String, channel As DiscordChannel) As String
            Dim message As String = Nothing
            If StatusMessages.TryGetValue(shortenUrlResult.Status, message) Then
                Return String.Format(message, shortenUrlResult.ShortenedUrl)
            Else
                ErrorUtils.HandleExceptionMessage("LongUrlDetector", "GetMessageBasedOnCuttlyStatus", channel, $"An error occurred while processing AnalyzeMessageForLongUrl: {messageContent}", New Exception($"Cuttly status: {shortenUrlResult.Status}{Environment.NewLine}Cuttly error: {shortenUrlResult.ErrorMessage}"))
                Return ErrorFallbackMessage
            End If
        End Function

    End Class
End Namespace

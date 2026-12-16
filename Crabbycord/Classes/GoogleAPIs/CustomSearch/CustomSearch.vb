Namespace Classes.GoogleAPIs.CustomSearch

    ''' <summary>
    ''' Provides functionality for executing custom search operations using the Google Custom Search API.
    ''' </summary>
    ''' <remarks>
    ''' This class is now considered a <b>legacy feature</b> because Google is discontinuing access to the Custom Search JSON API.
    ''' Developers should transition to alternative search solutions, such as Vertex AI or other search APIs.
    ''' </remarks>
    Friend MustInherit Class CustomSearch

        ''' <summary>
        ''' Executes a Google Custom Search based on the provided Discord interaction data
        ''' and sends the top 3 results as plain text messages to the specified Discord channel.
        ''' </summary>
        ''' <param name="botInteractionContext">
        ''' The <see cref="BotInteractionContext"/> object containing information about
        ''' the Discord channel, member, and the search query message.
        ''' </param>
        Friend Shared Async Sub DisplayCustomSearchAsync(botInteractionContext As BotInteractionContext)
            Dim channel = botInteractionContext.Channel
            Await SendMessageToChannelAsync(channel, "⚠️ This Google Custom Search command is legacy and has been discontinued by Google.").ConfigureAwait(false)
            Return ' Exit the method early
            ' Legacy code is moved to a separate method for reference
            ' LegacyCustomSearch(botInteractionContext)
        End Sub

        ''' <summary>
        ''' Legacy implementation of the custom search logic.
        ''' </summary>
        ''' <param name="botInteractionContext">The interaction context.</param>
        <UsedImplicitly, SuppressMessage("ReSharper", "VbUnreachableCode", Justification:="Code is kept for legacy reference but bypassed to prevent API errors.")>
        Private Shared Async Sub LegacyCustomSearch(botInteractionContext As BotInteractionContext)
            Dim channel = botInteractionContext.Channel
            Dim query = botInteractionContext.Message
            Dim messagesToSend As New List(Of String)
            Try
                Dim searchResults = Await FetchSearchResultsAsync(query).ConfigureAwait(false)
                messagesToSend = ParseSearchResults(searchResults)
            Catch ex As Exception
                messagesToSend.Clear()
                messagesToSend.Add("Failed to retrieve search results.")
                ErrorUtils.HandleExceptionMessage(
                    "CustomSearch",
                    NameOf(LegacyCustomSearch),
                    channel,
                    ex.Message,
                    ex)
            End Try
            Await SendMessagesToChannelAsync(channel, messagesToSend).ConfigureAwait(false)
        End Sub

        ''' <summary>
        ''' Sends a search request to the Google Custom Search API and retrieves the raw JSON response.
        ''' </summary>
        ''' <param name="query">The search query string.</param>
        ''' <returns>A task representing the raw JSON response as a string.</returns>
        Private Shared Async Function FetchSearchResultsAsync(query As String) As Task(Of String)
            Dim searchEngineId As String = AppConfig.BotConfiguration.GoogleCustomSearchEngineId
            Dim apiKey As String = AppConfig.BotConfiguration.GoogleCustomSearchApiKey
            Dim requestUrl As String = $"https://www.googleapis.com/customsearch/v1?q={Uri.EscapeDataString(query)}&key={apiKey}&cx={searchEngineId}&num=3"

            ' Swapped to the global BotHttpClient singleton instance for clean historical reference
            Using request As New HttpRequestMessage(HttpMethod.Get, requestUrl)
                Using response As HttpResponseMessage = Await BotHttpClient.Instance.SendAsync(request).ConfigureAwait(False)
                    response.EnsureSuccessStatusCode()
                    Return Await response.Content.ReadAsStringAsync().ConfigureAwait(False)
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Parses the JSON response from the Google Custom Search API and extracts the top search results.
        ''' </summary>
        ''' <param name="jsonContent">The raw JSON response as a string.</param>
        ''' <returns>A list of formatted messages containing the search results.</returns>
        Private Shared Function ParseSearchResults(jsonContent As String) As List(Of String)
            Dim messagesToSend As New List(Of String)
            Dim json As JObject = JObject.Parse(jsonContent)
            Dim items = json("items")
            If items IsNot Nothing Then
                For Each item In items
                    Dim title As String = item("title")?.ToString()
                    Dim link As String = item("link")?.ToString()
                    messagesToSend.Add($"🔹 {title}")
                    messagesToSend.Add($"🔗 {link}")
                Next
            Else
                messagesToSend.Add("No results found.")
            End If
            Return messagesToSend
        End Function

        ''' <summary>
        ''' Sends a list of messages to the specified Discord channel with a delay between each message.
        ''' </summary>
        ''' <param name="channel">The Discord channel where the messages will be sent.</param>
        ''' <param name="messages">The list of messages to send.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Private Shared Async Function SendMessagesToChannelAsync(channel As DiscordChannel, messages As List(Of String)) As Task
            For Each msg In messages
                Await SendMessageToChannelAsync(channel, msg).ConfigureAwait(false)
                Await Task.Delay(1000).ConfigureAwait(false)
            Next
        End Function

        ''' <summary>
        ''' Sends a single plain text message to the specified Discord channel.
        ''' </summary>
        ''' <param name="discordChannel">The Discord channel where the message will be sent.</param>
        ''' <param name="message">The plain text message to send.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Private Shared Async Function SendMessageToChannelAsync(discordChannel As DiscordChannel, message As String) As Task
            Try
                Await discordChannel.SendMessageAsync(message).ConfigureAwait(false)
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("CustomSearch", "SendMessageToChannelAsync", discordChannel, message, ex)
            End Try
        End Function
    End Class
End Namespace

Namespace Classes.GoogleAPIs.CustomSearch

    ''' <summary>
    ''' Provides functionality for executing custom search operations using the Google Custom Search API.
    ''' </summary>
    ''' <remarks>
    ''' This class enables retrieval of search results for queries submitted through Discord interactions.
    ''' </remarks>
    Friend MustInherit Class CustomSearch

        ''' <summary>
        ''' Executes a Google Custom Search based on the provided Discord interaction data
        ''' and sends the top 3 results as plain text messages to the specified Discord channel.
        ''' </summary>
        ''' <param name="interactionData">
        ''' The <see cref="DiscordInteractionData"/> object containing information about
        ''' the Discord channel, member, and the search query message.
        ''' </param>
        ''' <remarks>
        ''' This method constructs a request URL for the Google Custom Search API using
        ''' the global API key and search engine ID. It retrieves the search results,
        ''' formats the title and link for each result, and sends them sequentially
        ''' to the Discord channel with a 1-second delay between messages to avoid spamming.
        ''' In case of an error, a failure message is sent to the channel instead.
        ''' </remarks>
        Friend Shared Async Sub DisplayCustomSearchAsync(interactionData As DiscordInteractionData)
            Dim channel = interactionData.Channel
            Dim query = interactionData.Message
            Dim searchEngineId As String = AppConfig.BotConfiguration.GoogleCustomSearchEngineId
            Dim apiKey As String = AppConfig.BotConfiguration.GoogleCustomSearchApiKey
            Dim requestUrl As String = $"https://www.googleapis.com/customsearch/v1?q={Uri.EscapeDataString(query)}&key={apiKey}&cx={searchEngineId}&num=3"

            Dim messagesToSend As New List(Of String)

            Try
                Using client As New HttpClient()
                    Dim response As HttpResponseMessage = Await client.GetAsync(requestUrl)
                    response.EnsureSuccessStatusCode()
                    Dim content As String = Await response.Content.ReadAsStringAsync()

                    Dim json As JObject = JObject.Parse(content)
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
                End Using
            Catch ex As Exception
                messagesToSend.Clear()
                messagesToSend.Add("Failed to retrieve search results.")
            End Try

            For Each msg In messagesToSend
                Await SendMessageToChannelAsync(channel, msg)
                Await Task.Delay(1000) ' Pause between messages
            Next
        End Sub

        ''' <summary>
        ''' Asynchronously sends a plain text message to the specified Discord channel.
        ''' </summary>
        ''' <param name="discordChannel">The Discord channel where the message will be sent.</param>
        ''' <param name="message">The plain text message to send.</param>
        ''' <returns>Returns a Task representing the asynchronous operation of sending the message.</returns>
        Private Shared Async Function SendMessageToChannelAsync(discordChannel As DiscordChannel, message As String) As Task
            Try
                Await discordChannel.SendMessageAsync(message)
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("CustomSearch", "SendPlainTextToChannelAsync", discordChannel, message, ex)
            End Try
        End Function
    End Class
End Namespace

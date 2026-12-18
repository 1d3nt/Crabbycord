Imports Crabbycord.Classes.Ai.Gemini
Imports Crabbycord.Classes.Ai.ChatGpt
Imports Crabbycord.Classes.OpenWeatherApi
Imports Crabbycord.Classes.GoogleAPIs.YouTube
Imports Crabbycord.Classes.GoogleAPIs.CustomSearch

Namespace Classes.BotOutput

    ''' <summary>
    ''' Provides a factory for creating and scheduling command tasks based on Discord interaction data.
    ''' </summary>
    Friend MustInherit Class CommandFactory

        ''' <summary>
        ''' Dictionary mapping regular expressions to action delegates for handling commands.
        ''' </summary>
        Private Shared ReadOnly Commands As New Dictionary(Of Regex, Action(Of BotInteractionContext)) From {
                {CreateCommandRegex("youtube"), Sub(context) RunTask(HandleYouTubeSearch(context), "YouTube")},
                {CreateCommandRegex("weather"), Sub(context) RunTask(HandleOpenWeatherWeather(context), "Weather")},
                {CreateCommandRegex("google"), AddressOf HandleCustomSearch},
                {CreateCommandRegex("chatgpt"), Sub(context) RunTask(HandleChatGpt(context), "ChatGPT")},
                {CreateCommandRegex("cw"), Sub(context) RunTask(HandleChatGptWebSearch(context), "ChatGPT Web")},
                {CreateCommandRegex("gemini"), Sub(context) RunTask(HandleGeminiSearch(context), "Gemini")},
                {CreateCommandRegex("gw"), Sub(context) RunTask(HandleGeminiWebSearch(context), "Gemini Web")},
                {CreateCommandRegex("delete", allowEmpty:=True), Sub(context) RunTask(HandleSeerrDelete(context), "Seerr delete")},
                {CreateCommandRegex("-dr", allowEmpty:=True), Sub(context) RunTask(HandleSeerrDeleteAndRequest(context), "Seerr re-request")},
                {CreateCommandRegex("request"), Sub(context) RunTask(HandleSeerrSearch(context), "Seerr")}
            }

        ''' <summary>
        ''' Safely executes an async task on a background thread with error handling.
        ''' </summary>
        Private Shared Sub RunTask(taskFunc As Task, commandName As String)
            Task.Run(Async Function()
                         Try
                             Await taskFunc.ConfigureAwait(False)
                         Catch ex As Exception
                             Logger.WriteLogToConsole($"{StandardTimeFormat} Error in {commandName} Task: {ex.Message}")
                         End Try
                     End Function)
        End Sub

        ''' <summary>
        ''' The instance of the ChatGPTInteractionHandler used for interacting with the OpenAI ChatGPT model.
        ''' </summary>
        Private Shared _mChatGptInteractionHandler As ChatGptInteractionHandler

        ''' <summary>
        ''' Provides support for creating and scheduling command Tasks based on Discord interaction data.
        ''' </summary>
        ''' <param name="botInteractionContext">The Discord interaction data containing information about the member, channel, and message.</param>
        Friend Shared Sub DispatchCommand(botInteractionContext As BotInteractionContext)
            If botInteractionContext.Member.IsBotBlackList() Then
                Exit Sub
            End If

            Dim message = botInteractionContext.Message
            Dim commandRegex = Commands.Keys.FirstOrDefault(Function(cr) cr.IsMatch(message))

            If commandRegex IsNot Nothing Then
                Commands(commandRegex).Invoke(botInteractionContext)
                Exit Sub
            End If

            Task.Run(Function() HandleAiInteraction(botInteractionContext))
        End Sub

        ''' <summary>
        ''' Handles the execution of a YouTube search command based on the provided interaction data.
        ''' </summary>
        ''' <param name="botInteractionContext">The Discord interaction data containing information about the member, channel, and message.</param>
        ''' <remarks>
        ''' This method extracts the channel and message from the Discord interaction data.
        ''' It then searches for a YouTube match in the message using regex.
        ''' After finding the YouTube match, it creates a new interaction data object with the matched value.
        ''' Finally, it calls the TrySearch method of the YouTube class with the interaction data to execute the search.
        ''' </remarks>
        Private Shared Async Function HandleYouTubeSearch(botInteractionContext As BotInteractionContext) As Task
            Try
                Dim channel = botInteractionContext.Channel
                Dim message = botInteractionContext.Message
                Dim youTubeMatchValue = Commands.Keys(0).Match(message).Value
                Dim interactionContext As New BotInteractionContext With {
                            .Channel = channel,
                            .Member = Nothing,
                            .Message = youTubeMatchValue
                        }

                Await YouTube.TrySearchAsync(interactionContext).ConfigureAwait(False)
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("YouTube", NameOf(HandleYouTubeSearch), Nothing, $"User: {botInteractionContext.Member?.Username}", ex)
                Logger.WriteLogToConsole($"{StandardTimeFormat} Error in HandleYouTubeSearch: {ex.Message}")
            End Try
        End Function

        ''' <summary>
        ''' Processes weather data from the OpenWeather API based on a Discord interaction.
        ''' </summary>
        ''' <param name="botInteractionContext">The Discord interaction data containing information about the member, channel, and message.</param>
        ''' <remarks>
        ''' This method extracts the channel and message content from the provided Discord interaction data.
        ''' It uses a regular expression to search the message for relevant weather-related data.
        ''' If a match is found, it creates a new Discord interaction data object containing the matched value.
        ''' The method then asynchronously calls <see cref="OpenWeather.DisplayWeatherAsync"/> with the updated interaction data to retrieve and display weather information.
        ''' </remarks>
        Private Shared Async Function HandleOpenWeatherWeather(botInteractionContext As BotInteractionContext) As Task
            Try
                Dim channel = botInteractionContext.Channel
                Dim message = botInteractionContext.Message
                Dim openWeatherTempMatchValue = Commands.Keys(1).Match(message).Value
                Dim interactionContext As New BotInteractionContext With {
                            .Channel = channel,
                            .Member = Nothing,
                            .Message = openWeatherTempMatchValue
                        }

                Await OpenWeather.DisplayWeatherAsync(interactionContext).ConfigureAwait(False)
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("OpenWeather", NameOf(HandleOpenWeatherWeather), Nothing, $"User: {botInteractionContext.Member?.Username}", ex)
                Logger.WriteLogToConsole($"{StandardTimeFormat} Error in HandleOpenWeatherWeather: {ex.Message}")
            End Try
        End Function

        ''' <summary>
        ''' Executes a custom search operation based on the provided interaction data.
        ''' </summary>
        ''' <param name="botInteractionContext">The Discord interaction data containing information about the member, channel, and message.</param>
        Private Shared Sub HandleCustomSearch(botInteractionContext As BotInteractionContext)
            Dim channel = botInteractionContext.Channel
            Dim message = botInteractionContext.Message
            Dim customSearchMatchValue = Commands.Keys(2).Match(message).Value

            Dim interactionContext = New BotInteractionContext With {
                        .Channel = channel,
                        .Member = Nothing,
                        .Message = customSearchMatchValue
                    }

            CustomSearch.DisplayCustomSearchAsync(interactionContext)
        End Sub

        ''' <summary>
        ''' Executes a request operation using ChatGPT based on the provided interaction data.
        ''' </summary>
        ''' <param name="botInteractionContext">The Discord interaction data containing information about the member, channel, and message.</param>
        Private Shared Async Function HandleChatGpt(botInteractionContext As BotInteractionContext) As Task
            Try
                Dim rawMessage As String = botInteractionContext.Message
                Dim cleanPrompt As String = Replace(rawMessage, "^.*?\bchatgpt\b\s*", "", RegexOptions.IgnoreCase)

                If String.IsNullOrWhiteSpace(cleanPrompt) Then
                    cleanPrompt = rawMessage
                End If

                Dim cleanContext As New BotInteractionContext With {
                            .Channel = botInteractionContext.Channel,
                            .Member = botInteractionContext.Member,
                            .Message = cleanPrompt
                        }

                Dim chatGptHandler As New ChatGptInteractionHandler(cleanContext)
                Await chatGptHandler.DisplayInteractionResponse().ConfigureAwait(False)
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("ChatGptInteractionHandler", NameOf(HandleChatGpt), Nothing, $"User: {botInteractionContext.Member?.Username}", ex)
                Logger.WriteLogToConsole($"{StandardTimeFormat} Error in HandleChatGPT: {ex.Message}")
            End Try
        End Function

        ''' <summary>
        ''' Executes a web search operation using ChatGPT web search based on the provided interaction data.
        ''' </summary>
        ''' <param name="botInteractionContext">The Discord interaction data containing information about the member, channel, and message.</param>
        Private Shared Async Function HandleChatGptWebSearch(botInteractionContext As BotInteractionContext) As Task
            Try
                Dim rawMessage As String = botInteractionContext.Message
                Dim cleanPrompt As String = Replace(rawMessage, "^.*?\bcw\b\s*", "", RegexOptions.IgnoreCase)

                If String.IsNullOrWhiteSpace(cleanPrompt) Then
                    cleanPrompt = rawMessage
                End If

                Dim cleanContext As New BotInteractionContext With {
                            .Channel = botInteractionContext.Channel,
                            .Member = botInteractionContext.Member,
                            .Message = cleanPrompt
                        }

                Dim webHandler As New ChatGptWebSearchHandler(cleanContext)
                Await webHandler.DisplayInteractionResponse().ConfigureAwait(False)
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("ChatGptWebSearchHandler", NameOf(HandleChatGptWebSearch), Nothing, $"User: {botInteractionContext.Member?.Username}", ex)
                Logger.WriteLogToConsole($"{StandardTimeFormat} Error in HandleChatGptWebSearch: {ex.Message}")
            End Try
        End Function

        ''' <summary>
        ''' Handles general AI interactions, routing to Gemini or ChatGPT based on the active model setting.
        ''' </summary>
        ''' <param name="botInteractionContext">The data for the current interaction.</param>
        Private Shared Async Function HandleAiInteraction(botInteractionContext As BotInteractionContext) As Task
            Try
                If ActiveModelType = AiModelType.Gemini Then
                    Dim geminiHandler As New GeminiInteractionHandler(botInteractionContext)
                    Await geminiHandler.DisplayInteractionResponse().ConfigureAwait(False)
                Else
                    _mChatGptInteractionHandler = New ChatGptInteractionHandler(botInteractionContext)
                    Await _mChatGptInteractionHandler.DisplayInteractionResponse().ConfigureAwait(False)
                End If
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("AiInteractionHandler", NameOf(HandleAiInteraction), Nothing, $"User: {botInteractionContext.Member.Username}", ex)
                Logger.WriteLogToConsole($"{StandardTimeFormat} Error in HandleAiInteraction: {ex.Message}")
            End Try
        End Function

        ''' <summary>
        ''' Executes a request operation using Gemini based on the provided interaction data.
        ''' </summary>
        ''' <param name="botInteractionContext">The Discord interaction data containing information about the member, channel, and message.</param>
        Private Shared Async Function HandleGeminiSearch(botInteractionContext As BotInteractionContext) As Task
            Try
                Dim rawMessage As String = botInteractionContext.Message
                Dim cleanPrompt As String = Replace(rawMessage, "^.*?\bgemini\b\s*", "", RegexOptions.IgnoreCase)

                If String.IsNullOrWhiteSpace(cleanPrompt) Then
                    cleanPrompt = rawMessage
                End If

                Dim cleanContext As New BotInteractionContext With {
                            .Channel = botInteractionContext.Channel,
                            .Member = botInteractionContext.Member,
                            .Message = cleanPrompt
                        }

                Dim geminiHandler As New GeminiInteractionHandler(cleanContext)
                Await geminiHandler.DisplayInteractionResponse().ConfigureAwait(False)
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("GeminiInteractionHandler", NameOf(HandleGeminiSearch), Nothing, $"User: {botInteractionContext.Member?.Username}", ex)
                Logger.WriteLogToConsole($"{StandardTimeFormat} Error in HandleGemini: {ex.Message}")
            End Try
        End Function

        ''' <summary>
        ''' Executes a web search operation using Gemini based on the provided interaction data.
        ''' </summary>
        ''' <param name="botInteractionContext">The Discord interaction data containing information about the member, channel, and message.</param>
        Private Shared Async Function HandleGeminiWebSearch(botInteractionContext As BotInteractionContext) As Task
            Try
                Dim rawMessage As String = botInteractionContext.Message
                Dim cleanPrompt As String = Replace(rawMessage, "^.*?\bgw\b\s*", "", RegexOptions.IgnoreCase)

                If String.IsNullOrWhiteSpace(cleanPrompt) Then
                    cleanPrompt = rawMessage
                End If

                Dim cleanContext As New BotInteractionContext With {
                    .Channel = botInteractionContext.Channel,
                    .Member = botInteractionContext.Member,
                    .Message = cleanPrompt
                }

                Dim geminiWebHandler As New GeminiWebSearchHandler(cleanContext)
                Await geminiWebHandler.DisplayInteractionResponse().ConfigureAwait(False)
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("GeminiWebSearchHandler", NameOf(HandleGeminiWebSearch), Nothing, $"User: {botInteractionContext.Member?.Username}", ex)
                Logger.WriteLogToConsole($"{StandardTimeFormat} Error in HandleGeminiWebSearch: {ex.Message}")
            End Try
        End Function

        ''' <summary>
        ''' Searches Seerr for a film or TV series using the provided interaction data.
        ''' </summary>
        ''' <param name="botInteractionContext">
        ''' The Discord interaction data containing information about the member,
        ''' channel and requested title.
        ''' </param>
        Private Shared Async Function HandleSeerrSearch(botInteractionContext As BotInteractionContext) As Task
            Try
                Dim rawMessage As String = botInteractionContext.Message
                Dim cleanPrompt As String = Replace(rawMessage, "^.*?\brequest\b\s*", "", RegexOptions.IgnoreCase)

                If String.IsNullOrWhiteSpace(cleanPrompt) Then
                    cleanPrompt = rawMessage
                End If

                Dim seerrClient As New SeerrApi.SeerrClient(AppConfig.BotConfiguration.SeerrBaseUrl, 
                                                            AppConfig.BotConfiguration.SeerrApiKey, 
                                                            botInteractionContext)

                If String.Equals(cleanPrompt.Trim(), "destinations", StringComparison.OrdinalIgnoreCase) Then
                    Await seerrClient.DisplayDestinationsAsync().ConfigureAwait(False)
                Else
                    Await seerrClient.SearchAsync(cleanPrompt).ConfigureAwait(False)
                End If
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("SeerrClient", NameOf(HandleSeerrSearch), Nothing, $"User: {botInteractionContext.Member?.Username}", ex)
                Logger.WriteLogToConsole($"{StandardTimeFormat} Error in HandleSeerrSearch: {ex.Message}")
            End Try
        End Function

        ''' <summary>
        ''' Asks the administrator to confirm deletion of an existing film request.
        ''' </summary>
        ''' <param name="botInteractionContext">The member, channel and command text.</param>
        ''' <returns>A task representing the deletion interaction.</returns>
        Private Shared Async Function HandleSeerrDelete(botInteractionContext As BotInteractionContext) As Task
            Dim rawMessage As String = botInteractionContext.Message
            Dim title As String = Replace(rawMessage, "^\s*delete(?:\s+|$)", "", RegexOptions.IgnoreCase).Trim()

            Await SeerrApi.SeerrRequestPreview.ShowAsync(botInteractionContext, title, repeat:=False).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Asks the administrator to confirm deleting and re-requesting a film.
        ''' </summary>
        ''' <param name="botInteractionContext">The member, channel and command text.</param>
        ''' <returns>A task representing the delete and re-request interaction.</returns>
        Private Shared Async Function HandleSeerrDeleteAndRequest(botInteractionContext As BotInteractionContext) As Task
            Dim rawMessage As String = botInteractionContext.Message
            Dim title As String = Replace(rawMessage, "^\s*-dr(?:\s+|$)", "", RegexOptions.IgnoreCase).Trim()

            Await SeerrApi.SeerrRequestPreview.ShowAsync(botInteractionContext, title, repeat:=True).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Generates a regex to match commands at the start of a message.
        ''' </summary>
        ''' <param name="command">The literal command name.</param>
        ''' <param name="allowEmpty">True to route a bare command to its usage prompt.</param>
        ''' <returns>
        ''' A <see cref="Regex"/> object set to ignore case and compiled for performance, 
        ''' designed to match the specified command followed by any content.
        ''' </returns>
        Private Shared Function CreateCommandRegex(command As String, Optional allowEmpty As Boolean = False) As Regex
            Dim keyword = Regex.Escape(command)
            Dim pattern = If(allowEmpty, $"^\s*{keyword}(?=\s|$)", $"(?<=^{keyword} ).*$")

            Return Instance.GetRegex(pattern, RegexOptions.IgnoreCase)
        End Function
    End Class
End Namespace

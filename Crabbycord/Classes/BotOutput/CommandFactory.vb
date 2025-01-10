Imports Crabbycord.Classes.ChatGpt
Imports Crabbycord.Classes.GoogleAPIs.YouTube
Imports Crabbycord.Classes.OpenWeatherApi

Namespace Classes.BotOutput

    ''' <summary>
    ''' Provides a factory for creating and scheduling command tasks based on Discord interaction data.
    ''' </summary>
    Friend Class CommandFactory

        ''' <summary>
        ''' Dictionary mapping regular expressions to action delegates for handling commands.
        ''' </summary>
        Private Shared ReadOnly Commands As New Dictionary(Of Regex, Action(Of DiscordInteractionData)) From {
            {CreateCommandRegex("youtube"), AddressOf HandleYouTubeSearch},
            {CreateCommandRegex("weather"), AddressOf HandleOpenWeatherWeather}
        }

        ''' <summary>
        ''' The instance of the ChatGPTInteractionHandler used for interacting with the OpenAI ChatGPT model.
        ''' </summary>
        Private Shared _mChatGptInteractionHandler As ChatGptInteractionHandler

        ''' <summary>
        ''' Provides support for creating and scheduling command Tasks based on Discord interaction data.
        ''' </summary>
        ''' <param name="discordInteractionData">The Discord interaction data containing information about the member, channel, and message.</param>
        Friend Shared Sub DispatchCommand(discordInteractionData As DiscordInteractionData)
            If discordInteractionData.Member.IsBotBlackList() Then
                Exit Sub
            End If

            Dim message = discordInteractionData.Message
            Dim commandRegex = Commands.Keys.FirstOrDefault(Function(cr) cr.Match(message).Success)

            If commandRegex IsNot Nothing Then
                Commands(commandRegex).Invoke(discordInteractionData)
                Exit Sub
            End If

            HandleChatGPTInteraction(discordInteractionData)
        End Sub

        ''' <summary>
        ''' Handles the execution of a YouTube search command based on the provided interaction data.
        ''' </summary>
        ''' <param name="discordInteractionData">The Discord interaction data containing information about the member, channel, and message.</param>
        ''' <remarks>
        ''' This method extracts the channel and message from the Discord interaction data.
        ''' It then searches for a YouTube match in the message using regex.
        ''' After finding the YouTube match, it creates a new interaction data object with the matched value.
        ''' Finally, it calls the TrySearch method of the YouTube class with the interaction data to execute the search.
        ''' </remarks>
        Private Shared Sub HandleYouTubeSearch(discordInteractionData As DiscordInteractionData)
            Dim channel = discordInteractionData.Channel
            Dim message = discordInteractionData.Message
            Dim youTubeMatchValue = Commands.Keys(0).Match(message).Value
            Dim interactionData = New DiscordInteractionData With {
                        .Channel = channel,
                        .Member = Nothing,
                        .Message = youTubeMatchValue
                    }

            YouTube.TrySearch(interactionData)
        End Sub

        ''' <summary>
        ''' Processes weather data from the OpenWeather API based on a Discord interaction.
        ''' </summary>
        ''' <param name="discordInteractionData">The Discord interaction data containing information about the member, channel, and message.</param>
        ''' <remarks>
        ''' This method extracts the channel and message content from the provided Discord interaction data.
        ''' It uses a regular expression to search the message for relevant weather-related data.
        ''' If a match is found, it creates a new Discord interaction data object containing the matched value.
        ''' The method then asynchronously calls <see cref="OpenWeather.DisplayWeatherAsync"/> with the updated interaction data to retrieve and display weather information.
        ''' </remarks>
        Private Shared Sub HandleOpenWeatherWeather(discordInteractionData As DiscordInteractionData)
            Dim channel = discordInteractionData.Channel
            Dim message = discordInteractionData.Message
            Dim openWeatherTempMatchValue = Commands.Keys(1).Match(message).Value
            Dim interactionData = New DiscordInteractionData With {
                        .Channel = channel,
                        .Member = Nothing,
                        .Message = openWeatherTempMatchValue
                    }

            OpenWeather.DisplayWeatherAsync(interactionData)
        End Sub

        ''' <summary>
        ''' Handles interactions with the ChatGPTInteractionHandler.
        ''' </summary>
        ''' <param name="interactionData">The data for the current interaction.</param>
        ''' <remarks>
        ''' If the _mChatGPTInteractionHandler field is Nothing, a new ChatGPTInteractionHandler instance is created.
        ''' Then, the DisplayInteractionResponse method of _mChatGPTInteractionHandler is called to display the response.
        ''' </remarks>
        Private Shared Sub HandleChatGptInteraction(interactionData As DiscordInteractionData)
            _mChatGPTInteractionHandler = New ChatGptInteractionHandler(interactionData)
            _mChatGPTInteractionHandler.DisplayInteractionResponse()
        End Sub

        ''' <summary>
        ''' Generates a regex to match commands at the start of a message.
        ''' </summary>
        ''' <param name="command">The command to match, e.g., "YouTube", "Temp", "Wind".</param>
        ''' <returns>
        ''' A Regex object set to ignore case and compiled for performance, designed to match the specified command followed by any content.
        ''' </returns>
        Private Shared Function CreateCommandRegex(command As String) As Regex
            Return New Regex($"(?<=^\b{command} ).*$", RegexOptions.IgnoreCase Or RegexOptions.Compiled)
        End Function
    End Class
End Namespace
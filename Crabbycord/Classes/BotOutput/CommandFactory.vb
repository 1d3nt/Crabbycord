Imports Crabbycord.Classes.ChatGpt
Imports Crabbycord.Classes.GoogleAPIs.CustomSearch
Imports Crabbycord.Classes.GoogleAPIs.YouTube
Imports Crabbycord.Classes.OpenWeatherApi
Namespace Classes.BotOutput

    ''' <summary>
    ''' Provides a factory for creating and scheduling command tasks based on Discord interaction data.
    ''' </summary>
    Friend MustInherit Class CommandFactory

        ''' <summary>
        ''' Dictionary mapping regular expressions to action delegates for handling commands.
        ''' </summary>
        Private Shared ReadOnly Commands As New Dictionary(Of Regex, Action(Of DiscordInteractionData)) From {
            {CreateCommandRegex("youtube"), AddressOf HandleYouTubeSearch},
            {CreateCommandRegex("weather"), AddressOf HandleOpenWeatherWeather},
            {CreateCommandRegex("search"), AddressOf HandleCustomSearch} 
        }

        ''' <summary>
        ''' The instance of the ChatGPTInteractionHandler used for interacting with the OpenAI ChatGPT model.
        ''' </summary>
        Private Shared _mChatGptInteractionHandler As ChatGptInteractionHandler

        ''' <summary>
        ''' Provides support for creating and scheduling command Tasks based on Discord interaction data.
        ''' </summary>
        ''' <param name="discordInteractionData">The Discord interaction data containing information about the member, channel, and message.</param>
        Friend Shared Async Sub DispatchCommand(discordInteractionData As DiscordInteractionData)
            If discordInteractionData.Member.IsBotBlackList() Then
                Exit Sub
            End If
            Dim message = discordInteractionData.Message
            Dim commandRegex = Commands.Keys.FirstOrDefault(Function(cr) cr.Match(message).Success)
            If commandRegex IsNot Nothing Then
                Commands(commandRegex).Invoke(discordInteractionData)
                Exit Sub
            End If
            Await HandleChatGPTInteraction(discordInteractionData)
        End Sub

        ''' <summary>
        ''' Handles the execution of a YouTube search command based on the provided interaction data.
        ''' </summary>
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
        ''' Executes a custom search operation based on the provided interaction data.
        ''' </summary>
        ''' <param name="discordInteractionData">The Discord interaction data containing information about the member, channel, and message.</param>
        Private Shared Sub HandleCustomSearch(discordInteractionData As DiscordInteractionData)
            Dim channel = discordInteractionData.Channel
            Dim message = discordInteractionData.Message
            Dim customSearchMatchValue = Commands.Keys(2).Match(message).Value

            Dim interactionData = New DiscordInteractionData With {
                      .Channel = channel,
                      .Member = Nothing,
                      .Message = customSearchMatchValue
                    }

            CustomSearch.DisplayCustomSearchAsync(interactionData)
        End Sub

        ''' <summary>
        ''' Handles interactions with the ChatGPTInteractionHandler.
        ''' </summary>
        Private Shared Async Function HandleChatGptInteraction(interactionData As DiscordInteractionData) As Task
            If _mChatGptInteractionHandler Is Nothing Then
                _mChatGptInteractionHandler = New ChatGptInteractionHandler(interactionData)
            End If
            Await _mChatGptInteractionHandler.DisplayInteractionResponseAsync()
        End Function


        ''' <summary>
        ''' Generates a regex to match commands at the start of a message.
        ''' </summary>
        Private Shared Function CreateCommandRegex(command As String) As Regex
            Return New Regex($"(?<=^\b{command} ).*$", RegexOptions.IgnoreCase Or RegexOptions.Compiled)
        End Function
    End Class
End Namespace

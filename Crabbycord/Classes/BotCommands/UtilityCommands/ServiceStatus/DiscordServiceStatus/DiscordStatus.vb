Imports Crabbycord.Classes.BotCommands.UtilityCommands.ServiceStatus.DiscordServiceStatus.Classes

Namespace Classes.BotCommands.UtilityCommands.ServiceStatus.DiscordServiceStatus

    ''' <summary>
    ''' Provides functionality to retrieve and display the current status of Discord.
    ''' </summary>
    Friend MustInherit Class DiscordStatus

        ''' <summary>
        ''' The URL of the Discord status API summary endpoint.
        ''' </summary>
        ''' <remarks>
        ''' This URL is used to fetch full status data, including components and active incidents, from the Discord status API.
        ''' </remarks>
        Private Const ApiUrl As String = "https://discordstatus.com/api/v2/summary.json"

        ''' <summary>
        ''' The URL of the Discord logo used in embeds.
        ''' </summary>
        ''' <remarks>
        ''' This value is retrieved from the application configuration.
        ''' </remarks>
        Private Shared ReadOnly DiscordLogoUrl As String = AppConfig.BotConfiguration.DiscordLogoUrl

        ''' <summary>
        ''' Retrieves the current Discord status from the API and formats the status information.
        ''' </summary>
        ''' <returns>A task that represents the asynchronous operation. The task result contains a DiscordEmbedBuilder object representing the Discord status.</returns>
        Friend Shared Async Function GetDiscordStatusAsync() As Task(Of DiscordEmbedBuilder)
            Dim dataFetcher As New DiscordDataFetcher(ApiUrl)
            Dim jsonResponse As String = Await dataFetcher.FetchDataAsync().ConfigureAwait(False)
            Dim statusResponse = JsonResponseDeserializer.DeserializeResponse(Of DiscordStatusResponse)(jsonResponse)
            Dim embedBuilder As New DiscordStatusEmbedBuilder(DiscordLogoUrl, StatusMapper.StatusDescriptions, StatusMapper.StatusColors)
            Return embedBuilder.BuildStatusEmbed(statusResponse)
        End Function
    End Class
End Namespace

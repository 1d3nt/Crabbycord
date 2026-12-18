Namespace Classes.ApplicationFileSystem
    ''' <summary>
    ''' Provides functionality to validate bot secrets.
    ''' </summary>
    ''' <remarks>
    ''' This class allows validating if the bot secrets have been loaded successfully.
    ''' </remarks>
    Friend MustInherit Class BotSecretsValidator

        ''' <summary>
        ''' Checks if the bot secrets have been loaded successfully.
        ''' </summary>
        ''' <returns>
        ''' A task representing the asynchronous operation. The task result indicates whether the bot secrets have been loaded successfully.
        ''' </returns>
        Public Shared Async Function HasLoadedBotSecrets() As Task(Of Boolean)
            Dim botConfig As BotConfiguration = Await BotSecretsReader.GetBotSecrets().ConfigureAwait(false)
            If Not ValidateBotSecrets(botConfig) Then
                Return False
            End If

            ConfigurationUpdater.UpdateConfiguration(botConfig)

            Return True
        End Function

        ''' <summary>
        ''' Checks the required server entries and settings without changing the active configuration.
        ''' </summary>
        ''' <param name="botConfig">The configuration to check.</param>
        ''' <returns>True if both server entries and all required settings are present.</returns>
        Friend Shared Function ValidateBotSecrets(botConfig As BotConfiguration) As Boolean
            If Not AreBotSecretsValid(botConfig) Then
                Return False
            End If

            If Not IsServerConfigValid(botConfig, "squatjuice") Then
                Return False
            End If

            If Not IsServerConfigValid(botConfig, "secondserver") Then
                Return False
            End If

            Return botConfig.AreAllKeysLoaded()
        End Function

        ''' <summary>
        ''' Checks if the bot secrets are valid.
        ''' </summary>
        ''' <param name="botConfig">The bot configuration to check.</param>
        ''' <returns>True if the bot secrets are valid, otherwise False.</returns>
        Private Shared Function AreBotSecretsValid(botConfig As BotConfiguration) As Boolean
            Return botConfig IsNot Nothing AndAlso
                   botConfig.Discord IsNot Nothing AndAlso
                   botConfig.Discord.Servers IsNot Nothing
        End Function

        ''' <summary>
        ''' Checks if the server configuration is valid.
        ''' </summary>
        ''' <param name="botConfig">The bot configuration to validate.</param>
        ''' <param name="serverName">The name of the server to check.</param>
        ''' <returns>True if the server configuration is valid, otherwise False.</returns>
        Private Shared Function IsServerConfigValid(botConfig As BotConfiguration, serverName As String) As Boolean
            Dim value As BotConfig = Nothing
            Return botConfig.Discord.Servers.TryGetValue(serverName, value) AndAlso value IsNot Nothing
        End Function
    End Class
End Namespace

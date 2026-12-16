Namespace Classes.ApplicationFileSystem

    ''' <summary>
    ''' Provides functionality to update the configuration.
    ''' </summary>
    ''' <remarks>
    ''' This class allows updating the configuration with the loaded bot secrets.
    ''' </remarks>
    Friend MustInherit Class ConfigurationUpdater

        ''' <summary>
        ''' Updates the configuration with the loaded bot secrets.
        ''' </summary>
        ''' <param name="botConfig">The bot configuration to update.</param>
        Friend Shared Sub UpdateConfiguration(botConfig As BotConfiguration)
            appconfig.BotConfiguration = botConfig
        End Sub
    End Class
End Namespace

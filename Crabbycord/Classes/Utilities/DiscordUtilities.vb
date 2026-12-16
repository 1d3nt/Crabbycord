Namespace Classes.Utilities

    ''' <summary>
    ''' Provides utility methods for Discord-related operations.
    ''' </summary>
    Friend MustInherit Class DiscordUtilities

        ''' <summary>
        ''' Builds a path to the posted Discord message.
        ''' </summary>
        ''' <param name="message">Represents a Discord message.</param>
        ''' <param name="channel">Represents a Discord channel.</param>
        ''' <returns>The path to the Discord message.</returns>
        ''' <remarks>
        ''' This method is marked with the JetBrains' <b>UsedImplicitly</b> attribute to suppress 
        ''' the warning from ReSharper. The warning suggests using Snowflake type instead of DiscordMessage 
        ''' for the discordMessage parameter, and Snowflake type instead of DiscordChannel for the discordChannel parameter.
        ''' However, DiscordMessage and DiscordChannel types are explicitly required for the functionality of this method.
        ''' </remarks>
        <UsedImplicitly>
        Public Shared Function BuildMessageLink(message As DiscordMessage, channel As DiscordChannel) As String
            Return $"{BotInstance.MGuild.Id}/{channel.Id}/{message.Id}"
        End Function
    End Class
End Namespace

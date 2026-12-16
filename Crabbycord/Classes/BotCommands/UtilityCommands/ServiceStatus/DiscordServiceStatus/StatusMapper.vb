Imports Crabbycord.Classes.BotCommands.UtilityCommands.ServiceStatus.DiscordServiceStatus.Classes

Namespace Classes.BotCommands.UtilityCommands.ServiceStatus.DiscordServiceStatus

    ''' <summary>
    ''' Provides mappings for status indicators to descriptions and colors.
    ''' </summary>
    Friend MustInherit Class StatusMapper
        Friend Shared ReadOnly StatusDescriptions As New Dictionary(Of StatusIndicator, String)() From {
                {StatusIndicator.None, "Indicates that all systems are operational and there are no reported issues."},
                {StatusIndicator.Minor, "Indicates that there are minor issues affecting some Discord services, but overall functionality is still operational."},
                {StatusIndicator.Major, "Indicates that there are major issues affecting Discord services, potentially causing widespread disruption or outages."},
                {StatusIndicator.Critical, "Indicates that there are critical issues affecting Discord services, resulting in severe disruption or complete service outages."}
            }
        Friend Shared ReadOnly StatusColors As New Dictionary(Of StatusIndicator, DiscordColor)() From {
                {StatusIndicator.None, DiscordColor.Green},
                {StatusIndicator.Minor, DiscordColor.Orange},
                {StatusIndicator.Major, DiscordColor.Red},
                {StatusIndicator.Critical, DiscordColor.DarkRed}
            }
    End Class
End Namespace

Namespace Classes.BotCommands.UtilityCommands.ServiceStatus.DiscordServiceStatus.Classes

    ''' <summary>
    ''' Enumeration for the possible Discord status indicators.
    ''' </summary>
    Friend Enum StatusIndicator

        ''' <summary>
        ''' All systems are operational and there are no reported issues.
        ''' </summary>
        None

        ''' <summary>
        ''' Minor issues affecting some Discord services, but overall functionality is still operational.
        ''' </summary>
        Minor

        ''' <summary>
        ''' Major issues affecting Discord services, potentially causing widespread disruption or outages.
        ''' </summary>
        Major

        ''' <summary>
        ''' Critical issues affecting Discord services, resulting in severe disruption or complete service outages.
        ''' </summary>
        Critical
    End Enum
End Namespace

Namespace Classes.BotCommands.UtilityCommands.ServiceStatus.DiscordServiceStatus.Classes

    ''' <summary>
    ''' Represents the response structure from the Discord status API.
    ''' </summary>
    Public Class DiscordStatusResponse

        ''' <summary>
        ''' Gets or sets the page information from the API response.
        ''' </summary>
        Public Property Page As Page

        ''' <summary>
        ''' Gets or sets the status information from the API response.
        ''' </summary>
        Public Property Status As Status
    End Class

    ''' <summary>
    ''' Represents the page information in the Discord status API response.
    ''' </summary>
    Public Class Page

        ''' <summary>
        ''' Gets or sets the page ID.
        ''' </summary>
        Public Property Id As String

        ''' <summary>
        ''' Gets or sets the page name.
        ''' </summary>
        Public Property Name As String

        ''' <summary>
        ''' Gets or sets the URL of the page.
        ''' </summary>
        Public Property Url As String

        ''' <summary>
        ''' Gets or sets the time zone of the page.
        ''' </summary>
        ''' <remarks>
        ''' This property is populated via API deserialization but is currently preserved for future analytical features.
        ''' </remarks>
        <UsedImplicitly>
        <JsonProperty("time_zone")>
        Public Property TimeZone As String

        ''' <summary>
        ''' Gets or sets the last updated date and time of the page.
        ''' </summary>
        <JsonProperty("updated_at")>
        Public Property UpdatedAt As DateTime
    End Class

    ''' <summary>
    ''' Represents the status information in the Discord status API response.
    ''' </summary>
    Public Class Status

        ''' <summary>
        ''' Gets or sets the status indicator.
        ''' </summary>
        Public Property Indicator As String

        ''' <summary>
        ''' Gets or sets the description of the status.
        ''' </summary>
        Public Property Description As String
    End Class

End Namespace
Namespace Classes.SeerrApi.Classes

    ''' <summary>
    ''' Represents the media availability information reported by Seerr.
    ''' </summary>
    Friend Class MediaAvailability

        ''' <summary>
        ''' Gets or sets the media availability status reported by Seerr.
        ''' </summary>
        ''' <value>
        ''' The numeric availability status, or Nothing when no status is supplied.
        ''' </value>
        <JsonProperty("status")>
        Friend Property Status As Integer?
    End Class
End Namespace

Namespace Classes.SeerrApi.Classes

    ''' <summary>
    ''' Represents the non-sensitive identity of a Seerr download destination.
    ''' </summary>
    <JsonObject(MemberSerialization.OptIn)>
    Friend Class SeerrDestination

        ''' <summary>
        ''' Gets or sets the destination server identifier assigned by Seerr.
        ''' </summary>
        ''' <value>The server ID; zero is a valid identifier.</value>
        <JsonProperty("id", Required:=Required.Always)>
        Friend Property Id As Integer

        ''' <summary>
        ''' Gets or sets the destination name configured by the administrator.
        ''' </summary>
        ''' <value>The Radarr or Sonarr server display name.</value>
        <JsonProperty("name", Required:=Required.Always)>
        Friend Property Name As String

        ''' <summary>
        ''' Gets or sets whether this destination is the configured default.
        ''' </summary>
        ''' <value>True for a default server, or Nothing when the API does not supply the flag.</value>
        <JsonProperty("isDefault")>
        Friend Property IsDefault As Boolean?

        ''' <summary>
        ''' Gets or sets whether the destination is configured for 4K requests.
        ''' </summary>
        ''' <value>True for a 4K server, or Nothing when the API does not supply the flag.</value>
        <JsonProperty("is4k")>
        Friend Property Is4k As Boolean?
    End Class
End Namespace

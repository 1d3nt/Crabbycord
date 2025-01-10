Namespace Classes.CuttlyApi.Classes

    ''' <summary>
    ''' Represents the response returned by the Cutt.ly API.
    ''' </summary>
    Friend Class CuttlyResponse
        ''' <summary>
        ''' Gets or sets the URL details returned by the Cutt.ly API.
        ''' </summary>
        <JsonProperty("url")>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", 
                                      Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        Friend Property Url As CuttlyUrl
    End Class

    ''' <summary>
    ''' Represents the URL details returned by the Cutt.ly API.
    ''' </summary>
    Friend Class CuttlyUrl
        ''' <summary>
        ''' Gets or sets the status code returned by the Cutt.ly API.
        ''' </summary>
        <JsonProperty("status")>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", 
                                      Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        Friend Property Status As Integer

        ''' <summary>
        ''' Gets or sets the full original URL.
        ''' </summary>
        <JsonProperty("fullLink")>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", 
                                      Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        Friend Property FullLink As String

        ''' <summary>
        ''' Gets or sets the date of the shortened URL creation.
        ''' </summary>
        <JsonProperty("date")>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", 
                                      Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        Friend Property [Date] As Date

        ''' <summary>
        ''' Gets or sets the shortened URL.
        ''' </summary>
        <JsonProperty("shortLink")>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", 
                                      Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        Friend Property ShortLink As String

        ''' <summary>
        ''' Gets or sets the title associated with the URL.
        ''' </summary>
        <JsonProperty("title")>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", 
                                      Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        Friend Property Title As String
    End Class
End Namespace

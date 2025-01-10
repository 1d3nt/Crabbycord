Namespace Classes.BotCommands.UtilityCommands.LegacyMemes.Structures

    ''' <summary>
    ''' Response from ImgFlip when generating meme.
    ''' </summary>
    Friend Structure ImageFlipResponse
        ''' <summary>
        ''' Whether the request was successful.
        ''' </summary>
        <JsonProperty("success")>
        Public Success As Boolean

        ''' <summary>
        ''' If successful, contains the payload.
        ''' </summary>
        <JsonProperty("data")>
        Public Data As ImageFlipResponseData

        ''' <summary>
        ''' On failure, an error message reported by the API.
        ''' </summary>
        <JsonProperty("error_message")>
        Public ErrorMessage As String
    End Structure
End Namespace

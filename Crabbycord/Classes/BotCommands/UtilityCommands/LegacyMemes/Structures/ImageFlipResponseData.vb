Namespace Classes.BotCommands.UtilityCommands.LegacyMemes.Structures

    ''' <summary>
    ''' Abstracts the JSON payload returned by the ImgFlip API on success.
    ''' </summary>
    Friend Structure ImageFlipResponseData

        ''' <summary>
        ''' The memes returned by the get_memes API.
        ''' </summary>
        <JsonProperty("memes")>
        Public Memes As List(Of ImageFlipMeme)

        ''' <summary>
        ''' The URL of the created meme for the caption_image API.
        ''' </summary>
        <JsonProperty("url")>
        Public Url As String

        ''' <summary>
        ''' A page created for the created meme for the caption_image API.
        ''' </summary>
        <JsonProperty("page_url")>
        Public PageUrl As String
    End Structure
End Namespace

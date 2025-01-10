Namespace Classes.BotCommands.UtilityCommands.LegacyMemes.Structures

    ''' <summary>
    ''' Abstracts a meme. Conveniently serializable to JSON spewed out by ImgFlip API.
    ''' </summary>
    Friend Structure ImageFlipMeme

        ''' <summary>
        ''' ID of the template. A random unique string.
        ''' </summary>
        <JsonProperty("id")>
        Public Id As String

        ''' <summary>
        ''' A non-unique name for the template.
        ''' </summary>
        <JsonProperty("name")>
        Public Name As String

        ''' <summary>
        ''' URL of the base image.
        ''' </summary>
        <JsonProperty("url")>
        Public Url As String

        ''' <summary>
        ''' Width of the base image.
        ''' </summary>
        <JsonProperty("width")>
        Public Width As Integer

        ''' <summary>
        ''' Height of the base image.
        ''' </summary>
        <JsonProperty("height")>
        Public Height As Integer
    End Structure
End Namespace

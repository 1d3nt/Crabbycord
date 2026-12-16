Imports Newtonsoft.Json

Namespace Classes.Ai.ChatGpt.Classes

    ''' <summary>
    ''' Represents a single message within a ChatGPT conversation payload.
    ''' This is used for serializing and deserializing messages exchanged with the OpenAI API.
    ''' </summary>
    Friend Class GptMessage

        ''' <summary>
        ''' Gets or sets the role of the message sender (e.g. "user", "assistant", or "system").
        ''' </summary>
        <JsonProperty("role")>
        Public Property Role As String

        ''' <summary>
        ''' Gets or sets the textual content of the message.
        ''' </summary>
        <JsonProperty("content")>
        Public Property Content As String
    End Class
End Namespace
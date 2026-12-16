Namespace Classes.Ai.ChatGpt.Classes

    ''' <summary>
    ''' Represents a tool definition within a ChatGPT request payload.
    ''' </summary>
    Friend Class Tool

        ''' <summary>
        ''' Gets or sets the type of tool being defined (e.g. "function").
        ''' </summary>
        <JsonProperty("type")>
        Public Property Type As String
    End Class
End NameSpace
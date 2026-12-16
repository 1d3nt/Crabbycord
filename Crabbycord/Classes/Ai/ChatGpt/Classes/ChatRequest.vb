Namespace Classes.Ai.ChatGpt.Classes

    ''' <summary>
    ''' Represents a request payload sent to the ChatGPT API, including model, input messages, tools, and storage options.
    ''' </summary>
    Friend Class ChatRequest

        ''' <summary>
        ''' Gets or sets the model identifier used for the request. Defaults to the modern ChatGPT model if Legacy is not selected.
        ''' </summary>
        <JsonProperty("model")>
        Public Property Model As String = If(ActiveModelType = AiModelType.ChatGptLegacy, ChatGptLegacyModel, ChatGptModernModel)

        ''' <summary>
        ''' Gets or sets the input messages sent to the model.
        ''' </summary>
        <JsonProperty("input")>
        Public Property Input As List(Of GptMessage)

        ''' <summary>
        ''' Gets or sets the tools available for the model during execution.
        ''' </summary>
        <JsonProperty("tools")>
        Public Property Tools As List(Of Tool)

        ''' <summary>
        ''' Gets or sets a value indicating whether the conversation should be stored by the API provider.
        ''' </summary>
        <JsonProperty("store")>
        Public Property Store As Boolean = False
    End Class
End NameSpace
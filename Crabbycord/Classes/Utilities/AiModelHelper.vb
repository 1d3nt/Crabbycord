Namespace Classes.Utilities

    ''' <summary>
    ''' Provides shared helper utilities for AI model resolution and configuration.
    ''' </summary>
    Friend NotInheritable Class AiModelHelper

        ''' <summary>
        ''' Prevents a default instance of the <see cref="AiModelHelper"/> class from being created.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Resolves and returns the active ChatGPT model identifier based on current configuration.
        ''' </summary>
        ''' <returns>The legacy ChatGPT model identifier if selected; otherwise, the modern ChatGPT model identifier.</returns>
        Friend Shared Function GetActiveChatGptModel() As String
            Return If(ActiveModelType = AiModelType.ChatGptLegacy, ChatGptLegacyModel, ChatGptModernModel)
        End Function
    End Class
End Namespace
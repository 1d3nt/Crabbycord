Namespace Classes

    ''' <summary>
    ''' Represents data related to a Discord interaction, including the member, channel, and message.
    ''' </summary>
    Friend Class BotInteractionContext

        ''' <summary>
        ''' Gets or sets the Discord channel where the interaction occurred.
        ''' </summary>
        Friend Property Channel As DiscordChannel

        ''' <summary>
        ''' Gets or sets the Discord member involved in the interaction.
        ''' </summary>
        Friend Property Member As DiscordMember

        ''' <summary>
        ''' Gets or sets the message associated with the interaction.
        ''' </summary>
        Friend Property Message As String

        ''' <summary>
        ''' Gets or sets the text of the Discord message being replied to, when available.
        ''' </summary>
        Friend Property ReplyText As String

        ''' <summary>
        ''' Builds the user prompt with the original Discord message quoted for context.
        ''' </summary>
        ''' <remarks>
        ''' Command routing and permission checks use the member's own message separately.
        ''' </remarks>
        ''' <returns>The original prompt when no reply text is available, otherwise the quote and prompt.</returns>
        Friend Function GetAiPrompt() As String
            If String.IsNullOrWhiteSpace(ReplyText) Then
                Return Message
            End If

            Return $"Discord quoted message:{vbLf}{ReplyText}{vbLf}{vbLf}Current question:{vbLf}{Message}"
        End Function
    End Class
End Namespace

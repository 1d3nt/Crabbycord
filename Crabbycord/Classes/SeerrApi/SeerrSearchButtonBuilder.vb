Namespace Classes.SeerrApi

    ''' <summary>
    ''' Builds navigation and explicit Adults/Kids destination buttons.
    ''' </summary>
    Friend Class SeerrSearchButtonBuilder

        ''' <summary>
        ''' Builds the buttons for the selected film or TV result.
        ''' </summary>
        ''' <param name="sessionId">The unique identifier of this search.</param>
        ''' <param name="canGoBack">Whether an earlier title can be visited.</param>
        ''' <param name="canGoNext">Whether a later title can be visited.</param>
        ''' <param name="isAvailable">Whether Seerr already reports the title available.</param>
        ''' <param name="hasExpired">Whether this search has expired or closed.</param>
        ''' <returns>The Back, Next, Download Adults and Download Kids buttons.</returns>
        Friend Function BuildButtons(sessionId As String,
                                     canGoBack As Boolean,
                                     canGoNext As Boolean,
                                     isAvailable As Boolean,
                                     Optional hasExpired As Boolean = False) As DiscordComponent()
            Dim back As New DiscordButtonComponent(ButtonStyle.Secondary, $"{sessionId}:back", "Back", hasExpired OrElse Not canGoBack)
            Dim forward As New DiscordButtonComponent(ButtonStyle.Secondary, $"{sessionId}:next", "Next", hasExpired OrElse Not canGoNext)
            Dim adults As New DiscordButtonComponent(ButtonStyle.Success, $"{sessionId}:adults", "Download Adults", hasExpired OrElse isAvailable)
            Dim kids As New DiscordButtonComponent(ButtonStyle.Success, $"{sessionId}:kids", "Download Kids", hasExpired OrElse isAvailable)
            Return {back, forward, adults, kids}
        End Function
    End Class
End Namespace

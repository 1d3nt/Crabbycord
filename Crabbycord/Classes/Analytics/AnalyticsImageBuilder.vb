Namespace Classes.Analytics

    ''' <summary>
    ''' Generates image-based analytics dashboards by rendering HTML content using a headless Chromium browser.
    ''' </summary>
    Friend Class AnalyticsImageBuilder

        ''' <summary>
        ''' The width of the Chromium browser viewport in pixels.
        ''' </summary>
        Private Const ViewportWidth As Integer = 1040

        ''' <summary>
        ''' The height of the Chromium browser viewport in pixels.
        ''' </summary>
        Private Const ViewportHeight As Integer = 800

        ''' <summary>
        ''' Asynchronously builds an analytics dashboard image from statistical summary data.
        ''' </summary>
        ''' <param name="summary">The analytics summary DTO containing categorized statistical data.</param>
        ''' <param name="client">The Discord client context used to resolve emojis.</param>
        ''' <returns>A task containing a memory stream of the rendered PNG image.</returns>
        Friend Shared Async Function BuildAnalyticsImageStream(summary As AnalyticsSummaryDto, client As BaseDiscordClient) As Task(Of Stream)
            Dim htmlContent As String = DashboardHtmlGenerator.GenerateHtmlString(summary, client)
            Dim browser As IBrowser = Await PuppeteerManager.GetBrowserAsync().ConfigureAwait(False)

            Using page = Await browser.NewPageAsync().ConfigureAwait(False)
                Await page.SetViewportAsync(New ViewPortOptions With {.Width = ViewportWidth, .Height = ViewportHeight}).ConfigureAwait(False)

                Await page.SetContentAsync(htmlContent, New SetContentOptions With {
                                              .WaitUntil = {WaitUntilNavigation.Load}
                                              }).ConfigureAwait(False)

                Dim imageBytes = Await page.ScreenshotDataAsync(New ScreenshotOptions With {.FullPage = True}).ConfigureAwait(False)

                Return New MemoryStream(imageBytes)
            End Using
        End Function
    End Class
End Namespace
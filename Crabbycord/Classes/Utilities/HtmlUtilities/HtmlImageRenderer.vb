Namespace Classes.Utilities.HtmlUtilities

    ''' <summary>
    ''' Renders HTML documents as full-page PNG images.
    ''' </summary>
    ''' <remarks>
    ''' Each request uses a separate page in the browser managed by
    ''' <see cref="PuppeteerManager"/>. Callers supply the layout and styles.
    ''' </remarks>
    Friend NotInheritable Class HtmlImageRenderer

        #Region "Constructor"

        ''' <summary>
        ''' Prevents creation of renderer instances.
        ''' </summary>
        ''' <remarks>
        ''' Rendering requires no instance state.
        ''' </remarks>
        Private Sub New()
        End Sub

        #End Region

        #Region "Rendering"

        ''' <summary>
        ''' Loads the supplied HTML and captures the entire page as a PNG.
        ''' </summary>
        ''' <param name="html">The trusted HTML document to render.</param>
        ''' <param name="viewportWidth">The browser viewport width in CSS pixels.</param>
        ''' <param name="viewportHeight">The browser viewport height in CSS pixels.</param>
        ''' <returns>
        ''' A task that returns a read-only PNG stream positioned at the beginning.
        ''' The caller is responsible for disposing of the stream.
        ''' </returns>
        ''' <remarks>
        ''' Encode user-supplied text before inserting it into the HTML.
        ''' The viewport controls layout. Content extending beyond it is included
        ''' in the capture. The page is disposed of after each request.
        ''' </remarks>
        ''' <exception cref="ArgumentNullException">
        ''' <paramref name="html"/> is Nothing.
        ''' </exception>
        ''' <exception cref="ArgumentException">
        ''' <paramref name="html"/> is empty or contains only whitespace.
        ''' </exception>
        ''' <exception cref="ArgumentOutOfRangeException">
        ''' Either viewport dimension is less than one pixel.
        ''' </exception>
        ''' <exception cref="PuppeteerException">
        ''' Chromium reports an error while creating, loading or capturing the page.
        ''' </exception>
        Friend Shared Async Function RenderAsync(html As String,
                                                 viewportWidth As Integer,
                                                 viewportHeight As Integer) As Task(Of Stream)

            ArgumentException.ThrowIfNullOrWhiteSpace(html)
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(viewportWidth)
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(viewportHeight)

            Dim browser As IBrowser = Await PuppeteerManager.GetBrowserAsync().ConfigureAwait(False)

            Using page = Await browser.NewPageAsync().ConfigureAwait(False)
                Dim viewport As New ViewPortOptions With {
                    .Width = viewportWidth,
                    .Height = viewportHeight
                }
                Await page.SetViewportAsync(viewport).ConfigureAwait(False)

                Dim contentOptions As New SetContentOptions With {
                    .WaitUntil = {WaitUntilNavigation.Load}
                }
                Await page.SetContentAsync(html, contentOptions).ConfigureAwait(False)

                Dim captureOptions As New ScreenshotOptions With {
                    .Type = ScreenshotType.Png,
                    .FullPage = True
                }
                Dim imageBytes As Byte() = Await page.ScreenshotDataAsync(captureOptions).ConfigureAwait(False)

                Return New MemoryStream(imageBytes, writable:=False)
            End Using
        End Function

        #End Region

    End Class

End Namespace

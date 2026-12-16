Namespace Classes.Utilities

    ''' <summary>
    ''' Manages a thread-safe singleton instance of the Puppeteer Chromium browser process.
    ''' </summary>
    Friend Class PuppeteerManager

        ''' <summary>
        ''' Semaphore to enforce thread safety and prevent double-initialization of the Chromium process across concurrent requests.
        ''' </summary>
        Private Shared ReadOnly Semaphore As New SemaphoreSlim(1, 1)

        ''' <summary>
        ''' Initializes static members of the <see cref="PuppeteerManager"/> class and registers the automatic process exit handler.
        ''' </summary>
        Shared Sub New()
            AddHandler AppDomain.CurrentDomain.ProcessExit, AddressOf OnProcessExit
        End Sub

        ''' <summary>
        ''' The single persistent Chromium browser instance reused across all image render calls.
        ''' </summary>
        Private Shared _browser As IBrowser

        ''' <summary>
        ''' Gets the active single Chromium browser instance, initializing it if necessary.
        ''' </summary>
        Friend Shared Async Function GetBrowserAsync() As Task(Of IBrowser)
            If _browser IsNot Nothing AndAlso _browser.IsConnected Then
                Return _browser
            End If

            Await Semaphore.WaitAsync().ConfigureAwait(False)
            Try
                If _browser IsNot Nothing AndAlso _browser.IsConnected Then
                    Return _browser
                End If

                Dim browserFetcher = New BrowserFetcher()
                Await browserFetcher.DownloadAsync().ConfigureAwait(False)

                _browser = Await Puppeteer.LaunchAsync(New LaunchOptions With {
                    .Headless = True
                }).ConfigureAwait(False)

                Return _browser
            Finally
                Semaphore.Release()
            End Try
        End Function

        ''' <summary>
        ''' Gracefully closes and disposes the running Chromium instance during application shutdown.
        ''' </summary>
        Friend Shared Async Function CloseBrowserAsync() As Task
            Await Semaphore.WaitAsync().ConfigureAwait(False)
            Try
                If _browser IsNot Nothing Then
                    Await _browser.CloseAsync().ConfigureAwait(False)
                    _browser.Dispose()
                    _browser = Nothing
                End If
            Finally
                Semaphore.Release()
            End Try
        End Function

        ''' <summary>
        ''' Event handler that executes synchronously when the host application process exits.
        ''' </summary>
        Private Shared Sub OnProcessExit(sender As Object, e As EventArgs)
            CloseBrowserAsync().GetAwaiter().GetResult()
        End Sub
    End Class
End Namespace
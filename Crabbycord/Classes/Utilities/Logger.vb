Namespace Classes.Utilities

    ''' <summary>
    ''' Provides logging functionality for the application.
    ''' </summary>
    Friend Class Logger

        ''' <summary>
        ''' Logs an informational message to the console, prefixed with the current date and time.
        ''' </summary>
        ''' <param name="message">The message to be logged to the console.</param>
        ''' <remarks>
        ''' This method formats the log message with the current timestamp and outputs it to the console window.
        ''' </remarks>
        Friend Shared Sub WriteLogToConsole(message As String)
            Dim formattedMessage = $"{StandardTimeFormat} {message}"
            Console.WriteLine(formattedMessage)
        End Sub

        ''' <summary>
        ''' Reads a line of input from the console.
        ''' </summary>
        ''' <remarks>
        ''' This method reads a line of input from the console but does not return or process it.
        ''' </remarks>
        Friend Shared Sub ReadConsoleLine()
            Console.ReadLine()
        End Sub
    End Class
End Namespace

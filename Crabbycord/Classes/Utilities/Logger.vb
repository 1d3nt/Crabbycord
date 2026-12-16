Namespace Classes.Utilities

    ''' <summary>
    ''' Provides logging functionality for the application.
    ''' </summary>
    Friend MustInherit Class Logger

        ''' <summary>
        ''' Logs an informational message to the console, prefixed with the current date and time.
        ''' </summary>
        ''' <param name="message">The message to be logged to the console.</param>
        ''' <remarks>
        ''' This method formats the log message with the current timestamp and outputs it to the console window.
        ''' </remarks>
        Friend Shared Sub WriteLogToConsole(message As String)
            Console.WriteLine($"{StandardTimeFormat} [INFO] {message}")
        End Sub

        ''' <summary>
        ''' Logs an error message to the console, prefixed with the current date and time.
        ''' </summary>
        ''' <param name="message">The error message to be logged to the console.</param>
        ''' <param name="ex">An optional exception whose message will be included in the log output.</param>
        ''' <remarks>
        ''' This method formats the error message with the current timestamp and outputs it to the console window.
        ''' If an exception is provided, its message is appended to the log output.
        ''' </remarks>
        Friend Shared Sub WriteErrorToConsole(message As String, Optional ex As Exception = Nothing)
            Dim out = $"{StandardTimeFormat} [ERROR] {message}"
            If ex IsNot Nothing Then out &= $" | Exception: {ex.Message}"
            Console.WriteLine(out)
        End Sub

        ''' <summary>
        ''' Reads a line of input from the console.
        ''' </summary>
        ''' <remarks>
        ''' This method reads a line of input from the console but does not return or process it.
        ''' It is typically used to pause the application and wait for user input.
        ''' </remarks>
        Friend Shared Sub ReadConsoleLine()
            Console.ReadLine()
        End Sub
    End Class
End Namespace

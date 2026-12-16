Namespace Classes.Utilities

    ''' <summary>
    ''' Provides centralized logging utility methods across the application.
    ''' </summary>
    Friend Class LoggingUtils

        ''' <summary>
        ''' Initializes a new instance of the <see cref="LoggingUtils"/> class.
        ''' </summary>
        Friend Sub New()
        End Sub

        ''' <summary>
        ''' Logs a message to the console with the standard time format.
        ''' </summary>
        ''' <param name="message">The message to log.</param>
        Friend Shared Sub LogWithTimestamp(message As String)
            Logger.WriteLogToConsole(message)
        End Sub
    End Class
End Namespace
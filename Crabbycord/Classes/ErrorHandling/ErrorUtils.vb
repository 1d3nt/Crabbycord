Imports System

Namespace Classes.ErrorHandling

    ''' <summary>
    ''' Provides centralized utility methods and circuit-breaker mechanics for handling and processing exceptions across asynchronous bot operations.
    ''' </summary>
    ''' <remarks>
    ''' This class serves as the primary entry point for capturing failures in the application layer. It abstracts the assembly of environmental context 
    ''' into discrete data payloads before forwarding them to the reporting infrastructure, minimizing structural coupling between application modules 
    ''' and underlying file or network I/O operations.
    ''' </remarks>
    Friend MustInherit Class ErrorUtils

        ''' <summary>
        ''' A primitive, atomic synchronization flag utilized as a state-based circuit breaker to prevent cascade failure loops during active error processing. 
        ''' This value evaluates to <see langword="True"/> if an exception reporting sequence is actively executing on any application thread; otherwise, <see langword="False"/>.
        ''' </summary>
        Private Shared _isReporting As Boolean = False

        ''' <summary>
        ''' Intercepts application exceptions, evaluates active circuit-breaker states, synthesizes runtime context, and safely delegates execution to the system logging pipeline.
        ''' </summary>
        ''' <param name="className">The fully qualified or short name of the class where the unhandled exception originated.</param>
        ''' <param name="methodName">The name of the method executing when the exception runtime fault occurred.</param>
        ''' <param name="discordChannel">The instance of the contextual Discord channel reference where the originating transaction was initiated, if available.</param>
        ''' <param name="message">The raw input text or application state payload captured at the time of the fault transaction.</param>
        ''' <param name="ex">The actual exception instance thrown by the runtime execution engine.</param>
        Friend Shared Sub HandleExceptionMessage(className As String, methodName As String, discordChannel As DiscordChannel, message As String, ex As Exception)

            If _isReporting Then
                Logger.WriteErrorToConsole($"Recursion blocked in {methodName} during active report", ex)
                Exit Sub
            End If

            Try
                _isReporting = True

                ex = EnsureException(ex)

                Dim errorDetails As New ErrorDetails() With {
                            .ClassName = className,
                            .MethodName = methodName,
                            .Exception = ex,
                            .ErrorMessage = GetErrorMessage(discordChannel),
                            .AdditionalInfo = $"Message content: {message}"
                        }

                ReportIssue(errorDetails)

            Catch fatalEx As Exception
                Logger.WriteLogToConsole("--- CRITICAL ERROR REPORTER FAILURE ---")
                Logger.WriteErrorToConsole("Original Error context", ex)
                Logger.WriteErrorToConsole("Reporter breakdown details", fatalEx)
            Finally
                _isReporting = False
            End Try
        End Sub

        ''' <summary>
        ''' Validates the integrity of an incoming exception instance, returning a structured diagnostic fallback exception if the reference evaluates to null.
        ''' </summary>
        ''' <param name="ex">The source exception reference being evaluated for integrity.</param>
        ''' <returns>The original <see cref="Exception"/> instance if valid; otherwise, a synthesized <see cref="Exception"/> indicating missing reference metadata.</returns>
        Private Shared Function EnsureException(ex As Exception) As Exception
            If ex Is Nothing Then
                Return New Exception("No exception details provided.")
            End If
            Return ex
        End Function

        ''' <summary>
        ''' Extrapolates environmental channel metadata to construct a human-readable destination identifier string for diagnostic output channels.
        ''' </summary>
        ''' <param name="discordChannel">The raw channel reference context extracted from the active event payload boundary.</param>
        ''' <returns>A formatted diagnostic location string containing the verified channel name, an unnamed channel token, or an unknown state designation.</returns>
        Private Shared Function GetErrorMessage(discordChannel As DiscordChannel) As String
            If discordChannel IsNot Nothing Then
                Dim chanName As String = If(String.IsNullOrEmpty(discordChannel.Name), "Unnamed Channel", discordChannel.Name)
                Return $"An error occurred while performing an operation on channel: {chanName}"
            Else
                Return "An error occurred while performing an operation on an unknown channel."
            End If
        End Function
    End Class
End Namespace
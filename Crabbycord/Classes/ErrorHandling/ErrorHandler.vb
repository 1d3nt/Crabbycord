Namespace Classes.ErrorHandling

    ''' <summary>
    ''' Provides methods for setting up global exception handling.
    ''' </summary>
    Friend MustInherit Class ErrorHandler

        ''' <summary>
        ''' Error code used for application exit.
        ''' </summary>
        Private Const ErrorCode As Integer = 1

        ''' <summary>
        ''' Sets up an event handler for unhandled exceptions in the application domain.
        ''' </summary>
        Friend Shared Sub SetupGlobalExceptionHandler()
            Dim currentDomain As AppDomain = AppDomain.CurrentDomain
            AddHandler currentDomain.UnhandledException, New UnhandledExceptionEventHandler(AddressOf GlobalExceptionHandler)
            AddHandler TaskScheduler.UnobservedTaskException, AddressOf GlobalTaskExceptionHandler
        End Sub

        ''' <summary>
        ''' Handles unhandled exceptions in the application domain.
        ''' </summary>
        Private Shared Sub GlobalExceptionHandler(sender As Object, args As UnhandledExceptionEventArgs)
            Dim ex = CType(args.ExceptionObject, Exception)
            
            ' Use the new loop-proof Reporter
            Dim details As New ErrorDetails With {
                        .ClassName = "ErrorHandler",
                        .MethodName = "GlobalExceptionHandler",
                        .Exception = ex,
                        .ErrorMessage = "Application Domain Unhandled Exception",
                        .AdditionalInfo = "Optional additional info here"
                    }
           ReportIssue(details)
            
            Environment.Exit(ErrorCode)
        End Sub

        ''' <summary>
        ''' Handles exceptions from Tasks that were never awaited.
        ''' </summary>
        ''' <param name="sender">The source of the unobserved exception.</param>
        ''' <param name="e">The event arguments containing the unobserved exception.</param>
        ''' <remarks>
        ''' This method is triggered when a Task throws an exception that is not awaited and becomes unobserved.
        ''' <para>
        ''' The exception is flattened using <c>AggregateException.Flatten</c> to retrieve the underlying error.
        ''' </para>
        ''' <para>
        ''' An <see cref="ErrorDetails"/> object is created using object initializer syntax to store details about the exception, 
        ''' including the class name, method name, exception details, error message, and additional information.
        ''' </para>
        ''' <para>
        ''' The error is reported using the loop-proof <c>ErrorReporter.ReportIssue</c> method to ensure recursive error reporting is avoided.
        ''' </para>
        ''' <para>
        ''' Finally, the exception is marked as observed using <c>e.SetObserved</c> to prevent the process from crashing.
        ''' </para>
        ''' </remarks>
        Private Shared Sub GlobalTaskExceptionHandler(sender As Object, e As UnobservedTaskExceptionEventArgs)
            Dim actualException As Exception = e.Exception.Flatten()
            Dim details As New ErrorDetails With {
                        .ClassName = "ErrorHandler",
                        .MethodName = "GlobalTaskExceptionHandler",
                        .Exception = actualException,
                        .ErrorMessage = "Unobserved Task Exception detected.",
                        .AdditionalInfo = "This error was caught by the TaskScheduler during garbage collection."
                    }

            HandleException("GlobalTaskExceptionHandler", actualException)
            ReportIssue(details)
            e.SetObserved()
        End Sub

        ''' <summary>
        ''' Handles exceptions by logging the error and sending debug messages.
        ''' </summary>
        ''' <param name="handlerName">The name of the handler where the exception occurred.</param>
        ''' <param name="ex">The exception that was thrown.</param>
        ''' <remarks>
        ''' This method logs the exception details to the console for quick visibility during runtime.
        ''' <para>
        ''' The method no longer uses <c>BotInstance.SendDebugMessage</c> for Discord notifications. Instead, 
        ''' it relies on <c>ErrorReporter.ReportIssue</c> for more reliable error reporting and Discord notifications.
        ''' </para>
        ''' </remarks>
        Private Shared Sub HandleException(handlerName As String, ex As Exception)
            Logger.WriteErrorToConsole($"Unhandled exception in {handlerName}", ex)
        End Sub
    End Class
End Namespace

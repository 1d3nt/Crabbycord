Namespace Classes.ErrorHandling

    ''' <summary>
    ''' Provides methods for setting up global exception handling.
    ''' </summary>
    Friend Class ErrorHandler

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
            HandleException("GlobalExceptionHandler", ex)
            Environment.Exit(ErrorCode)
        End Sub

        ''' <summary>
        ''' Handles unobserved task exceptions in the application.
        ''' </summary>
        Private Shared Sub GlobalTaskExceptionHandler(sender As Object, e As UnobservedTaskExceptionEventArgs)
            Dim aggregateException = e.Exception
            HandleException("GlobalTaskExceptionHandler", aggregateException)
            e.SetObserved()
        End Sub

        ''' <summary>
        ''' Handles exceptions by logging and sending debug messages.
        ''' </summary>
        Private Shared Sub HandleException(handlerName As String, ex As Exception)
            ErrorUtils.HandleExceptionMessage(handlerName, handlerName, Nothing, $"An exception occurred in {handlerName}.", ex)
            Logger.WriteLogToConsole($"Unhandled exception in {handlerName}: {ex.Message}")
            BotInstance.SendDebugMessage($"Oops! An exception occurred in {handlerName}: {ex.Message}")
        End Sub
    End Class
End Namespace

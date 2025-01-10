Imports Crabbycord.Classes.BotWatcher.Classes

Namespace Classes.GoogleAPIs.YouTube.Ngrok

    ''' <summary>
    ''' Responsible for managing and running the Ngrok process.
    ''' </summary>
    ''' <remarks>
    ''' This class handles the setup and execution of Ngrok with predefined arguments.
    ''' It includes methods to configure Ngrok with an authentication token and start Ngrok.
    ''' </remarks>
    Friend Class NgrokRunner
        Implements IDisposable
        
        ''' <summary>
        ''' The command-line arguments to pass to the Ngrok executable for starting the tunnel.
        ''' </summary>
        ''' <remarks>
        ''' This format string specifies the full command to configure Ngrok to create an HTTP tunnel
        ''' to localhost on port 8065, with the specified host header and domain for the tunnel.
        ''' The placeholder {0} is used to insert the authentication token.
        ''' </remarks>
        Private Const NgrokArgumentsFormat As String = "http http://localhost:8065 --host-header=""localhost:8065"" --domain legal-viper-bold.ngrok-free.app --authtoken {0}"

        ''' <summary>
        ''' Indicates whether the object has been disposed.
        ''' </summary>
        Private _isDisposed As Boolean

        ''' <summary>
        ''' Timer object used to trigger the monitoring process periodically.
        ''' </summary>
        Private ReadOnly _timer As MinuteTimer

        ''' <summary>
        ''' Initializes a new instance of the <see cref="NgrokRunner"/> class.
        ''' </summary>
        ''' <remarks>
        ''' The constructor initializes the class with the provided API key and prepares
        ''' the command for configuring Ngrok with this API key.
        ''' </remarks>
        Friend Sub New()
            _timer = New MinuteTimer()
            AddHandler _timer.MinuteElapsed, AddressOf TimerElapsedHandler
        End Sub

        ''' <summary>
        ''' Monitors Ngrok process and performs necessary actions.
        ''' </summary>
        Friend Sub StartAndMonitorNgrok()
            If CheckAndSpawnNgrokProcess() Then
                StartMonitoring()
            Else
                Logger.WriteLogToConsole("Ngrok still refuses to start after all these attempts.")
            End If
        End Sub

        ''' <summary>
        ''' Creates the process information for running the Ngrok executable.
        ''' </summary>
        ''' <param name="authToken">The authentication token to include in the Ngrok command-line arguments.</param>
        ''' <returns>
        ''' The process start information for the Ngrok process.
        ''' </returns>
        Private Shared Function CreateNgrokProcessInfo(authToken As String) As ProcessStartInfo
            Dim arguments As String = String.Format(NgrokArgumentsFormat, authToken)
    
            Return New ProcessStartInfo With {
                .FileName = GetNgrokExecutablePath(),
                .Arguments = arguments,
                .UseShellExecute = True,
                .CreateNoWindow = False,
                .WindowStyle = ProcessWindowStyle.Normal
                }
        End Function

#Region " Watcher "

        ''' <summary>
        ''' Handles the timer elapsed event.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">An EventArgs that contains no event data.</param>
        Private Sub TimerElapsedHandler(sender As Object, e As EventArgs)
            If IsNgrokRunning Then
                HandleNgrokRunning()
            Else
                CloseNgrokProcess()
            End If
        End Sub

        ''' <summary>
        ''' Handles the case when Ngrok is running.
        ''' </summary>
        Private Sub HandleNgrokRunning()
            If Not CheckAndSpawnNgrokProcess() Then
                ErrorUtils.HandleExceptionMessage("NgrokRunner", "HandleNgrokRunning", Nothing, String.Empty, Nothing)
                StopMonitoring()
            End If
            Logger.WriteLogToConsole($"Ngrok Running!: Checking the process every {_timer.GetTimerInterval()}")
        End Sub

        ''' <summary>
        ''' Closes the Ngrok process.
        ''' </summary>
        Private Sub CloseNgrokProcess()
            Dim ngrokProcess = Path.GetFileNameWithoutExtension(GetNgrokExecutableName).CloseProcessByName
            Logger.WriteLogToConsole($"Attempted to close the Ngrok process: {ngrokProcess}")
            StopMonitoring()
        End Sub

        ''' <summary>
        ''' Checks if the Ngrok process is running and spawns it if not.
        ''' </summary>
        ''' <returns>True if the process was successfully started or if it was already running, otherwise False.</returns>
        Private Shared Function CheckAndSpawnNgrokProcess() As Boolean
            Dim ngrokProcess = Path.GetFileNameWithoutExtension(GetNgrokExecutableName)
            Dim ngrokProcessFullPath = GetNgrokExecutablePath
            Dim processStatus = ngrokProcess.GetProcessStatus()

            Select Case processStatus
                Case ProcessStatus.RunningAndResponding
                    Return True
                Case ProcessStatus.RunningButNotResponding
                    If ngrokProcess.KillProcess() Then
                        Return StartNewProcess(ngrokProcessFullPath)
                    Else
                        Return False
                    End If
                Case ProcessStatus.NotRunning
                    If File.Exists(ngrokProcessFullPath) Then
                        Return StartNewProcess(ngrokProcessFullPath)
                    Else
                        Return False
                    End If
            End Select

            Return False
        End Function

        ''' <summary>
        ''' Starts a new process with the specified path.
        ''' </summary>
        ''' <param name="processPath">The path of the process executable.</param>
        ''' <returns>True if the process was successfully started, otherwise False.</returns>
        Private Shared Function StartNewProcess(processPath As String) As Boolean
            Try
                Dim apiKey = AppConfig.BotConfiguration.NgrokApiKey
                Dim processStartInfo = CreateNgrokProcessInfo(apiKey)
                Process.Start(processStartInfo)
                Return True
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("NgrokRunner", "StartNewProcess", Nothing, processPath, ex)
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Activates the ngrok forwarding handler to start listening for notifications.
        ''' </summary>
        ''' <remarks>
        ''' This method initiates the ngrok forwarding handler, allowing it to monitor for incoming notifications. 
        ''' It also starts the associated timer to periodically check for updates and logs an informational message
        ''' to indicate that notification monitoring has commenced.
        ''' </remarks>
        Private Sub StartMonitoring()
            Const message = "Ngrok forwarding handler is now active and monitoring for notifications."
            _timer.Start()
            Logger.WriteLogToConsole(message)
            BotInstance.SendDebugMessage(message)
        End Sub

        ''' <summary>
        ''' Deactivates the ngrok forwarding handler and halts notifications monitoring.
        ''' </summary>
        ''' <remarks>
        ''' This method stops the ngrok forwarding handler from monitoring for notifications and disposes of the timer. 
        ''' It logs an informational message to indicate that notification monitoring has been stopped.
        ''' </remarks>
        Friend Sub StopMonitoring()
            Const message = "Ngrok forwarding handler is now inactive and monitoring has stopped."
            _timer.Stop()
            Logger.WriteLogToConsole(message)
            BotInstance.SendDebugMessage(message)
        End Sub
#End Region ' Watcher

#Region " IDisposable "

        ''' <summary>
        ''' Releases all resources used by the <see cref="_timer"/> object.
        ''' </summary>
        Public Sub Dispose() Implements IDisposable.Dispose
            Dispose(True)
            GC.SuppressFinalize(Me)
        End Sub

        ''' <summary>
        ''' Disposes the managed resources.
        ''' </summary>
        ''' <param name="disposing">A boolean value indicating whether to dispose managed resources.</param>
        Private Sub Dispose(disposing As Boolean)
            If disposing AndAlso Not _isDisposed Then
                _isDisposed = True
                StopMonitoring()
                _timer.Dispose()
            End If
        End Sub
#End Region ' IDisposable

    End Class
End Namespace

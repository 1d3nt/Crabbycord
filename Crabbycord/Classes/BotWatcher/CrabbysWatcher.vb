Imports Crabbycord.Classes.BotWatcher.Classes

Namespace Classes.BotWatcher

    ''' <summary>
    ''' Represents a watcher process responsible for keeping an eye on the CrabbyBot.
    ''' </summary>
    ''' <remarks>
    ''' This class was written in a hurry and intended to be used as is. It will not be updated.
    ''' </remarks>

    Friend Class CrabbyWatcher

        ''' <summary>
        ''' Timer object used to trigger the monitoring process periodically.
        ''' </summary>
        Private ReadOnly _timer As MinuteTimer

        ''' <summary>
        ''' Creates a new instance of the <see cref="CrabbyWatcher"/> class.
        ''' </summary>
        Public Sub New()
            _timer = New MinuteTimer()
            AddHandler _timer.MinuteElapsed, AddressOf TimerElapsedHandler
        End Sub

        ''' <summary>
        ''' Starts monitoring the CrabbyBot process.
        ''' </summary>
        Private Sub StartMonitoring()
            Const message = "The watcher is up and ready to snap at any issues!"
            _timer.Start()
            Logger.WriteLogToConsole(message)
        End Sub

        ''' <summary>
        ''' Stops monitoring the CrabbyBot process.
        ''' </summary>
        Friend Sub StopMonitoring()
            Const message = "Stopping the watcher. It's time for a break!"
            _timer.Stop()
            _timer.Dispose()
            Logger.WriteLogToConsole(message)
        End Sub

        ''' <summary>
        ''' Handles the elapsed event of the timer.
        ''' </summary>
        Private Sub TimerElapsedHandler(sender As Object, e As EventArgs)
            If Not CheckAndSpawnBotProcess() Then
                ErrorUtils.HandleExceptionMessage("CrabbysWatcher", "TimerElapsedHandler", Nothing, "Could not launch the watcher!", Nothing)
                StopMonitoring()
            End If
            
            Logger.WriteLogToConsole($"Watcher Running!: Checking the process every {_timer.GetTimerInterval()}")
        End Sub

        ''' <summary>
        ''' Monitors the CrabbyBot process and performs necessary actions.
        ''' </summary>
        Friend Sub MonitorCrabbyBot()
            If CheckAndSpawnBotProcess() Then
                StartMonitoring()
            Else
                Logger.WriteLogToConsole("Watcher still refuses to start after all these attempts.")
            End If
        End Sub

        ''' <summary>
        ''' Checks if the CrabbyBot process is running and spawns it if not.
        ''' </summary>
        ''' <returns>True if the process was successfully started or if it was already running, otherwise False.</returns>
        Private Shared Function CheckAndSpawnBotProcess() As Boolean
            Dim watcherProcess = GetWatcherProcessNameFileName
            Dim watcherProcessFullPath = GetWatcherProcessFullPath
            Dim processStatus = watcherProcess.GetProcessStatus()

            Select Case processStatus
                Case ProcessStatus.RunningAndResponding
                    Return True
                Case ProcessStatus.RunningButNotResponding
                    If watcherProcess.KillProcess() Then
                        Return StartNewProcess(watcherProcessFullPath)
                    Else
                        Return False
                    End If
                Case ProcessStatus.NotRunning
                    If File.Exists(watcherProcessFullPath) Then
                        Return StartNewProcess(watcherProcessFullPath)
                    Else
                        Return False
                    End If
            End Select

            Return False
        End Function

        ''' <summary>
        ''' Starts a new process with the specified path, ensuring the working directory is set correctly.
        ''' </summary>
        ''' <param name="processPath">The path of the process executable.</param>
        ''' <returns>True if the process was successfully started, otherwise False.</returns>
        Private Shared Function StartNewProcess(processPath As String) As Boolean
            Try
                Dim directoryPath = Path.GetDirectoryName(processPath)
                Dim processStartInfo As New ProcessStartInfo(processPath) With {
                            .Arguments = "--startwatcher",
                            .WorkingDirectory = directoryPath,
                            .UseShellExecute = True
                        }
                
                Process.Start(processStartInfo)
                Return True
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("CrabbysWatcher", "StartNewProcess", Nothing, $"Failed to start process with path: {processPath}", ex)
                Return False
            End Try
        End Function
    End Class
End Namespace

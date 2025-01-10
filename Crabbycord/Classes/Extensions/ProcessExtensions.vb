Imports Crabbycord.Classes.BotWatcher.Classes

Namespace Classes.Extensions

    ''' <summary>
    ''' Provides extension methods for working with processes.
    ''' </summary>
    Public Module ProcessExtensions

        ''' <summary>
        ''' Checks the status of a process with the specified name.
        ''' </summary>
        ''' <param name="processName">The name of the process to check.</param>
        ''' <returns>
        ''' A <see cref="ProcessStatus"/> value representing the status of the process:
        ''' <list type="bullet">
        '''     <item><description><see cref="ProcessStatus.NotRunning"/> if no processes with the specified name are found or if all found processes have exited.</description></item>
        '''     <item><description><see cref="ProcessStatus.RunningAndResponding"/> if at least one process with the specified name is running and responding.</description></item>
        '''     <item><description><see cref="ProcessStatus.RunningButNotResponding"/> if at least one process with the specified name is running but not responding.</description></item>
        ''' </list>
        ''' </returns>
        <Extension>
        Public Function GetProcessStatus(processName As String) As ProcessStatus
            Dim processes = Process.GetProcessesByName(processName)
            If processes.Length = 0 Then
                Return ProcessStatus.NotRunning
            End If

            For Each process As Process In processes
                If Not process.HasExited Then
                    If process.Responding Then
                        Return ProcessStatus.RunningAndResponding
                    Else
                        Return ProcessStatus.RunningButNotResponding
                    End If
                End If
            Next

            Return ProcessStatus.NotRunning
        End Function

        ''' <summary>
        ''' Kills the specified process.
        ''' </summary>
        ''' <param name="processName">The name of the process to kill.</param>
        ''' <returns>True if the process was successfully killed, otherwise False.</returns>
        <Extension>
        Public Function KillProcess(processName As String) As Boolean
            Try
                Dim processes = Process.GetProcessesByName(processName).
                        Where(Function(proc) Not proc.HasExited)

                For Each proc As Process In processes
                    proc.Kill()
                Next
                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Attempts to close a process by its name. If the process does not close within 10 seconds, it will be forcefully terminated.
        ''' </summary>
        ''' <param name="processName">The name of the process to close.</param>
        ''' <returns><c>True</c> if the process was successfully closed or terminated; otherwise, <c>False</c>.</returns>
        <Extension>
        Public Function CloseProcessByName(processName As String) As Boolean
            Dim targetProcesses = Process.GetProcessesByName(processName)
            Dim isProcessClosed = False
            For Each process In targetProcesses
                Try
                    process.CloseMainWindow()
                    isProcessClosed = process.WaitForExit(10000)
                    If Not isProcessClosed Then
                        process.Kill()
                        isProcessClosed = True
                    End If
                Catch ex As Exception
                End Try
            Next
            Return isProcessClosed
        End Function
    End Module
End Namespace

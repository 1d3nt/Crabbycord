Imports Crabbycord.Classes.BotWatcher
Imports Crabbycord.Classes.GoogleAPIs.YouTube.Ngrok

Namespace Classes.ProcessManagement

    ''' <summary>
    ''' Manages the deployment and monitoring of processes like CrabbyWatcher and NgrokRunner.
    ''' </summary>
    Friend MustInherit Class ProcessManager

        ''' <summary>
        ''' The instance of the CrabbyWatcher class.
        ''' </summary>
        Private Shared _crabbyWatcher As CrabbyWatcher

        ''' <summary>
        ''' The instance of the NgrokRunner class.
        ''' </summary>
        Private Shared _ngrokRunner As NgrokRunner

        ''' <summary>
        ''' Deploys the application watcher and the Ngrok process based on the build configuration.
        ''' </summary>
        Friend Shared Sub DeployProcessesBasedOnBuildConfiguration()
            ' ReSharper disable once InactivePreprocessorBranch
#If Not DEBUG Then
            DeployApplicationWatcher()
            DeployNgrokAndWatcher()
#End If
        End Sub

        '<UsedImplicitly, SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification:="Method is used in release builds only")>
        'Private Shared Async Sub DeployApplicationWatcher()
        '    Await Task.Run(Sub()
        '                       Try
        '                           If _crabbyWatcher Is Nothing Then
        '                               _crabbyWatcher = New CrabbyWatcher()
        '                           End If
        '                           _crabbyWatcher.MonitorCrabbyBot()
        '                       Catch ex As Exception
        '                           Logger.WriteLogToConsole($"Error deploying application watcher: {ex.Message}")
        '                       End Try
        '                   End Sub)
        'End Sub

        ''' <summary>
        ''' Deploys the application watcher and monitors the CrabbyBot process asynchronously.
        ''' </summary>
        ''' <remarks>
        ''' This method is intended for deployment in release builds and is not necessary for debugging.
        ''' It can be safely disabled by ReSharper in debug mode as it is only required for production environments.
        ''' The SuppressMessage attribute should, in theory, suppress the warning; however, the ReSharper disable and restore tags 
        ''' were used to ensure the suppression works as intended. The SuppressMessage attribute is still included for clarity and readability.
        ''' </remarks>
        <UsedImplicitly, SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification:="Method is used in release builds only")>
        Private Shared Sub DeployApplicationWatcher()
            Call Task.Run(Sub()
                              Try
                                  If _crabbyWatcher Is Nothing Then
                                      _crabbyWatcher = New CrabbyWatcher()
                                  End If
                                  _crabbyWatcher.MonitorCrabbyBot()
                              Catch ex As Exception
                                  Logger.WriteLogToConsole($"Error deploying application watcher: {ex.Message}")
                              End Try
                          End Sub)
        End Sub

        '<UsedImplicitly, SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification:="Method is used in release builds only")>
        'Private Shared Async Sub DeployNgrokAndWatcher()
        '    Await Task.Run(Sub()
        '                       Try
        '                           If _ngrokRunner Is Nothing Then
        '                               _ngrokRunner = New NgrokRunner()
        '                           End If
        '                           _ngrokRunner.StartAndMonitorNgrok()
        '                       Catch ex As Exception
        '                           Logger.WriteLogToConsole($"Error deploying Ngrok: {ex.Message}")
        '                       End Try
        '                   End Sub)
        'End Sub

        ''' <summary>
        ''' Deploys the Ngrok process and monitors its status asynchronously.
        ''' </summary>
        ''' <remarks>
        ''' This method is intended for deployment in release builds and is not necessary for debugging.
        ''' It can be safely disabled by ReSharper in debug mode as it is only required for production environments.
        ''' The SuppressMessage attribute should, in theory, suppress the warning; however, the ReSharper disable and restore tags 
        ''' were used to ensure the suppression works as intended. The SuppressMessage attribute is still included for clarity and readability.
        ''' </remarks>
        <UsedImplicitly, SuppressMessage("CodeQuality", "IDE0051:Remove unused private members", Justification:="Method is used in release builds only")>
            Private Shared Sub DeployNgrokAndWatcher()
            Call Task.Run(Sub()
                Try
                    If _ngrokRunner Is Nothing Then
                        _ngrokRunner = New NgrokRunner()
                    End If
                    _ngrokRunner.StartAndMonitorNgrok()
                Catch ex As Exception
                    Logger.WriteLogToConsole($"Error deploying Ngrok: {ex.Message}")
                End Try
            End Sub)
        End Sub

        ''' <summary>
        ''' Stops the monitoring processes for CrabbyWatcher and NgrokRunner.
        ''' </summary>
        Friend Shared Sub StopMonitoringProcesses()
            _crabbyWatcher?.StopMonitoring()
            _ngrokRunner?.StopMonitoring()
        End Sub
    End Class
End Namespace

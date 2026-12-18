Imports Crabbycord.Classes.ApplicationFileSystem.Interface

Namespace Classes.ApplicationFileSystem

    ''' <summary>
    ''' Represents the application and its setup process.
    ''' </summary>
    ''' <remarks>
    ''' This class handles the setup of the application by deploying it to the default Microsoft directory.
    ''' </remarks>
    Friend MustInherit Class ApplicationSetupManager

        Friend Shared Sub InitializeApplication()
            Dim microsoftDirectory As IDirectory = New MicrosoftDirectory()
            
            Try
                Dim directoryCreated As Boolean = microsoftDirectory.Create()
                
                If Not directoryCreated Then
                    HandleSetupFailure()
                    Return
                End If

                FileInitializer.SynchronizeSecrets(GetBotSecretsFilePath(), secrets)
                FileInitializer.EnsureFileExists(GetNgrokExecutablePath(), ngrok) 

                Logger.WriteLogToConsole(Application_Setup_Success)
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("ApplicationSetupManager",
                                                 "Setup", 
                                                  Nothing, 
                                                  "Error setting up the application.", 
                                                  ex)
                HandleSetupFailure()
            End Try
        End Sub

        ''' <summary>
        ''' Handles the failure of the setup process.
        ''' </summary>
        Private Shared Sub HandleSetupFailure()
            Const exitCode = 0
            Logger.WriteLogToConsole(Application_Setup_Fail)
            Logger.ReadConsoleLine()
            Environment.Exit(exitCode)
        End Sub
    End Class
End Namespace

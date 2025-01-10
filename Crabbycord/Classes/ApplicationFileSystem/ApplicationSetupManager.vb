Namespace Classes.ApplicationFileSystem

    ''' <summary>
    ''' Represents the application and its setup process.
    ''' </summary>
    ''' <remarks>
    ''' This class handles the setup of the application by deploying it to the default Microsoft directory.
    ''' </remarks>
    Friend Class ApplicationSetupManager

        ''' <summary>
        ''' Sets up the application by deploying it to the default Microsoft directory.
        ''' </summary>
        ''' <remarks>
        ''' This method creates a new instance of the MicrosoftDirectory class and invokes its Create method.
        ''' </remarks>
        Friend Shared Sub InitializeApplication()
            Dim microsoftDirectory = New MicrosoftDirectory()
            Dim fileManagerInstance = New FileManager()
            Dim success As Boolean
            Try
                success = microsoftDirectory.CreateDirectories()
                If success Then
                    fileManagerInstance.CreateSecretsFile(GetBotSecretsFilePath())
                    fileManagerInstance.CreateNgrokFile(GetNgrokExecutablePath())
                End If
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("ApplicationSetupManager", "Setup", Nothing, "Error setting up the application.", ex)
            End Try
            If success Then
                Logger.WriteLogToConsole(Application_Setup_Success)
            Else
                HandleSetupFailure()
            End If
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

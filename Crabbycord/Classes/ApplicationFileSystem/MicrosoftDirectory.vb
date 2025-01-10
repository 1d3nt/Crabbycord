Imports Crabbycord.Classes.ApplicationFileSystem.Interface

Namespace Classes.ApplicationFileSystem

    ''' <summary>
    ''' Manages the creation of directories.
    ''' </summary>
    ''' <remarks>
    ''' This class provides functionality for creating directories in the default application deployment location.
    ''' </remarks>
    Friend Class MicrosoftDirectory
        Implements IDirectory

        ''' <summary>
        ''' The list of paths for directories to be created.
        ''' </summary>
        Private Shared ReadOnly DirectoryPaths As New List(Of String) From {
                GetSecretsPath(),
                GetDiscordDataPath(),
                GetCrabbysWatcherPath(),
                GetNgrokPath(),
                GetYouTubeListenerSessionFolderPath(),
                GetLogsPath()
            }

        ''' <summary>
        ''' Creates a directory in the default application deployment location.
        ''' </summary>
        Friend Function CreateDirectories() As Boolean Implements IDirectory.Create
            Try
                CreateDirectory(GetAppDataPath)
                If CreatedAppDataPath Then
                    CreateSubDirectories()
                End If
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("MicrosoftDirectory", "Create", Nothing, "An error occurred while creating the directory.", ex)
                CreatedAppDataPath = False
            End Try
            Return CreatedAppDataPath
        End Function

        ''' <summary>
        ''' Creates a directory at the specified path.
        ''' </summary>
        Private Shared Sub CreateDirectory(directoryPath As String)
            Try
                Directory.CreateDirectory(directoryPath)
                CreatedAppDataPath = True
            Catch ex As Exception
                CreatedAppDataPath = False
                Throw
            End Try
        End Sub

        ''' <summary>
        ''' Creates subdirectories.
        ''' </summary>
        Private Shared Sub CreateSubDirectories()
            DirectoryPaths.ToList().ForEach(Sub(path)
                                                Try
                                                    Directory.CreateDirectory(path)
                                                Catch ex As Exception
                                                    Throw
                                                End Try
                                            End Sub)
        End Sub
    End Class
End Namespace

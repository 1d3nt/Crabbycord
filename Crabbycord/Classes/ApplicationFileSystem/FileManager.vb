Namespace Classes.ApplicationFileSystem

    ''' <summary>
    ''' Manages the creation of files.
    ''' </summary>
    ''' <remarks>
    ''' This class provides functionality for creating specific files if they do not exist.
    ''' </remarks>
    Friend Class FileManager

        ''' <summary>
        ''' Creates a secrets file if it does not exist.
        ''' </summary>
        Friend Sub CreateSecretsFile(secrets As String)
            If Not File.Exists(secrets) Then
                Try
                    File.WriteAllBytes(secrets, My.Resources.secrets)
                Catch ex As Exception
                    Throw
                End Try
            End If
        End Sub

        ''' <summary>
        ''' Creates a Ngrok file if it does not exist.
        ''' </summary>
        ''' <param name="ngrokFile">
        ''' The path to the Ngrok file.
        ''' </param>
        Friend Sub CreateNgrokFile(ngrokFile As String)
            If Not File.Exists(ngrokFile) Then
                Try
                    File.WriteAllBytes(ngrokFile, ngrok)
                Catch ex As Exception
                    Throw
                End Try
            End If
        End Sub
    End Class
End Namespace

Namespace Classes.GoogleAPIs.YouTube.Ngrok

    ''' <summary>
    ''' Manages the creation of the Ngrok authentication file.
    ''' </summary>
    ''' <remarks>
    ''' This class was designed to handle the creation of the Ngrok authentication file programmatically.
    ''' Previously, the Ngrok authentication token was added via the command line using the command 
    ''' <c>ngrok config add-authtoken &lt;token&gt;</c>. To streamline the process and avoid handling 
    ''' multiple command-line arguments, this class created and wrote the authentication file directly.
    ''' However, this approach is no longer necessary as the authentication token can now be added 
    ''' directly via the command line. This class is provided for historical context but is not required 
    ''' for current Ngrok setup procedures.
    ''' </remarks>
    <UsedImplicitly>
    Friend Class NgrokAuthFileManager

        ''' <summary>
        ''' The API key used to configure Ngrok.
        ''' </summary>
        Private ReadOnly _apiKey As String

        ''' <summary>
        ''' The content of the Ngrok configuration file.
        ''' </summary>
        Private ReadOnly _ngrokConfigContent As String

        ''' <summary>
        ''' Initializes a new instance of the <see cref="NgrokAuthFileManager"/> class.
        ''' </summary>
        ''' <param name="apiKey">The API key to use for configuring Ngrok.</param>
        Friend Sub New(apiKey As String)
            _apiKey = apiKey
            _ngrokConfigContent = $"version: ""2""{Environment.NewLine}authtoken: {_apiKey}"
        End Sub

        ''' <summary>
        ''' Creates the Ngrok authentication file if it does not exist asynchronously.
        ''' </summary>
        ''' <returns>A task that represents the asynchronous operation. The task result contains True if the file was created or already exists; False if an error occurred.</returns>
        Private Async Function CreateNgrokAuthFileAsync() As Task(Of Boolean)
            Dim filePath As String = GetNgrokConfigFilePath()
            If File.Exists(filePath) Then
                Return True
            End If
            Return Await TryCreateFileAsync(filePath)
        End Function

        ''' <summary>
        ''' Tries to create a file with the specified content.
        ''' </summary>
        ''' <param name="filePath">The path of the file to create.</param>
        ''' <returns>A task that represents the asynchronous operation. The task result contains True if the file was created; False if an error occurred.</returns>
        Private Async Function TryCreateFileAsync(filePath As String) As Task(Of Boolean)
            Try
                Dim directoryPath As String = Path.GetDirectoryName(filePath)
                If Not Directory.Exists(directoryPath) Then
                    Directory.CreateDirectory(directoryPath)
                End If
                Await File.WriteAllTextAsync(filePath, _ngrokConfigContent)
                Return True
            Catch ex As Exception
                Logger.WriteLogToConsole($"Error creating file at {filePath}: {ex.Message}")
                Return False
            End Try
        End Function

        ' ReSharper disable once UnusedMember.Global
        ''' <summary>
        ''' Wrapper for creating the Ngrok authentication file asynchronously.
        ''' </summary>
        ''' <returns>A task that represents the asynchronous operation. The task result contains True if the file was created or already exists; False if an error occurred.</returns>
        Friend Async Function TryCreateNgrokAuthFileAsync() As Task(Of Boolean)
            Return Await CreateNgrokAuthFileAsync()
        End Function
    End Class
End Namespace

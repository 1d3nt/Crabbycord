Namespace Classes.ApplicationFileSystem

    ''' <summary>
    ''' Handles the safe initialization and creation of system deployment files.
    ''' </summary>
    Friend MustInherit Class FileInitializer
        
        ''' <summary>
        ''' Prevents instantiation of the <see cref="FileInitializer"/> class.
        ''' </summary>
        ''' <remarks>
        ''' This class contains only shared (static) members. The private constructor
        ''' ensures the class cannot be instantiated and is used only as a helper/utility.
        ''' </remarks>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Ensures a file exists at the specified path. If it does not, creates it using the provided template data.
        ''' </summary>
        ''' <param name="filePath">The target path on disk.</param>
        ''' <param name="templateBytes">The default byte data to write if the file is missing.</param>
        Friend Shared Sub EnsureFileExists(filePath As String, templateBytes() As Byte)
            If String.IsNullOrWhiteSpace(filePath) Then Throw New ArgumentException("File path cannot be null or empty.", NameOf(filePath))
            
            ArgumentNullException.ThrowIfNull(templateBytes)

            If File.Exists(filePath) Then Return

            Dim targetDirectory As String = Path.GetDirectoryName(filePath)
            If Not String.IsNullOrEmpty(targetDirectory) AndAlso Not Directory.Exists(targetDirectory) Then
                Directory.CreateDirectory(targetDirectory)
            End If

            File.WriteAllBytes(filePath, templateBytes)
        End Sub

        ''' <summary>
        ''' Creates or updates the runtime secrets file from the embedded configuration.
        ''' </summary>
        ''' <remarks>
        ''' Compares decoded text so a byte order mark alone does not cause a rewrite.
        ''' Validates changed settings before replacing the file in the same directory.
        ''' </remarks>
        ''' <param name="filePath">The runtime path to secrets.json.</param>
        ''' <param name="templateBytes">The configuration embedded in the current build.</param>
        ''' <exception cref="ArgumentNullException">The embedded configuration is missing.</exception>
        ''' <exception cref="InvalidDataException">The embedded settings are malformed or incomplete.</exception>
        ''' <exception cref="IOException">The runtime file cannot be read or updated.</exception>
        ''' <exception cref="UnauthorizedAccessException">Access to the secrets directory is denied.</exception>
        Friend Shared Sub SynchronizeSecrets(filePath As String, templateBytes As Byte())
            ArgumentException.ThrowIfNullOrWhiteSpace(filePath)
            ArgumentNullException.ThrowIfNull(templateBytes)

            Dim embeddedText As String

            Using stream As New MemoryStream(templateBytes, writable:=False)
                Using reader As New StreamReader(stream)
                    embeddedText = reader.ReadToEnd()
                End Using
            End Using

            If File.Exists(filePath) AndAlso String.Equals(File.ReadAllText(filePath), embeddedText, StringComparison.Ordinal) Then
                Return
            End If

            ValidateEmbeddedSecrets(embeddedText)

            Dim folder As String = Path.GetDirectoryName(Path.GetFullPath(filePath))
            Directory.CreateDirectory(folder)

            Dim temporaryPath As String = Path.Combine(folder, Path.GetRandomFileName())

            Try
                File.WriteAllBytes(temporaryPath, templateBytes)
                File.Move(temporaryPath, filePath, overwrite:=True)
            Finally
                File.Delete(temporaryPath)
            End Try
        End Sub

        ''' <summary>
        ''' Checks the embedded configuration without including credential values in setup errors.
        ''' </summary>
        ''' <param name="embeddedText">The decoded JSON resource.</param>
        ''' <exception cref="InvalidDataException">The JSON is invalid or required settings are missing.</exception>
        Private Shared Sub ValidateEmbeddedSecrets(embeddedText As String)
            Dim configuration As BotConfiguration

            Try
                configuration = JsonConvert.DeserializeObject(Of BotConfiguration)(embeddedText)
            Catch ex As Newtonsoft.Json.JsonException
                Throw New InvalidDataException("Embedded secrets.json contains invalid JSON.")
            End Try

            If Not BotSecretsValidator.ValidateBotSecrets(configuration) Then
                Throw New InvalidDataException("Embedded secrets.json is missing required settings.")
            End If
        End Sub

    End Class
End Namespace
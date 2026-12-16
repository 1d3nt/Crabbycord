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

    End Class
End Namespace
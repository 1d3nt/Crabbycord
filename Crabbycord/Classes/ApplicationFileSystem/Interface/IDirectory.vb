Namespace Classes.ApplicationFileSystem.Interface

    ''' <summary>
    ''' Represents an interface for directory operations.
    ''' </summary>
    ''' <remarks>
    ''' This interface defines a method to create a directory.
    ''' </remarks>
    Friend Interface IDirectory

        ''' <summary>
        ''' Creates the directory if it does not already exist.
        ''' </summary>
        ''' <returns>
        ''' True if the directory is created successfully or already exists; otherwise, False.
        ''' </returns>
        Function Create() As Boolean
    End Interface
End Namespace

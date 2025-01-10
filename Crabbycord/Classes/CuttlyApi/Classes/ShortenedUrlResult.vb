Namespace Classes.CuttlyApi.Classes

''' <summary>
''' Represents the result of shortening a URL using the Cutt.ly API.
''' </summary>
Friend Class ShortenedUrlResult

    ''' <summary>
    ''' Gets or sets the shortened URL.
    ''' </summary>
    ''' <value>The shortened URL if the operation is successful; otherwise, <see langword="null"/>.</value>
    Friend Property ShortenedUrl As String

    ''' <summary>
    ''' Gets or sets the error message if the operation fails.
    ''' </summary>
    ''' <value>The error message describing the reason for the failure if the operation fails; otherwise, <see langword="null"/>.</value>
    Friend Property ErrorMessage As String

    ''' <summary>
    ''' Gets or sets the status of the shortening operation.
    ''' </summary>
    ''' <value>The status of the shortening operation as a <see cref="CuttlyStatus"/> enum value.</value>
    Friend Property Status As CuttlyStatus
End Class
End Namespace

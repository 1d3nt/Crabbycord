Namespace Classes.ErrorHandling.Classes

    ''' <summary>
    ''' Represents detailed information about an error that occurred during the execution of a method.
    ''' </summary>
    Friend Class ErrorDetails

        ''' <summary>
        ''' Gets or sets the name of the class where the error occurred.
        ''' </summary>
        ''' <value>The name of the class.</value>
        Friend Property ClassName As String

        ''' <summary>
        ''' Gets or sets the name of the method where the error occurred.
        ''' </summary>
        ''' <value>The name of the method.</value>
        Friend Property MethodName As String

        ''' <summary>
        ''' Gets or sets the exception that was thrown.
        ''' </summary>
        ''' <value>The exception that was thrown.</value>
        Friend Property Exception As Exception

        ''' <summary>
        ''' Gets or sets the error message.
        ''' </summary>
        ''' <value>The error message.</value>
        Friend Property ErrorMessage As String

        ''' <summary>
        ''' Gets or sets any additional information relevant to the error.
        ''' </summary>
        ''' <value>Additional information about the error.</value>
        Friend Property AdditionalInfo As String
    End Class
End Namespace

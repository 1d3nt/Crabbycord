Namespace Classes.ErrorHandling

    ''' <summary>
    ''' Provides utility methods for handling errors in asynchronous operations.
    ''' </summary>
    Friend NotInheritable Class ErrorUtils

        ''' <summary>
        ''' Handles any errors that occur during the asynchronous sending of a message to a Discord channel.
        ''' </summary>
        ''' <param name="className">The name of the class where the error occurred.</param>
        ''' <param name="methodName">The name of the method where the error occurred.</param>
        ''' <param name="discordChannel">The Discord channel where the message was being sent.</param>
        ''' <param name="message">The message that was attempted to be sent.</param>
        ''' <param name="ex">The exception that was thrown. If null, a default exception will be used.</param>
        Friend Shared Sub HandleExceptionMessage(className As String, methodName As String, discordChannel As DiscordChannel, message As String, ex As Exception)
            ex = EnsureException(ex)

            Dim errorDetails As New ErrorDetails() With {
                        .ClassName = className,
                        .MethodName = methodName,
                        .Exception = ex,
                        .ErrorMessage = GetErrorMessage(discordChannel),
                        .AdditionalInfo = $"Message content: {message}"
                    }

            ReportIssue(errorDetails)
        End Sub

        ''' <summary>
        ''' Ensures that the exception is not null.
        ''' </summary>
        ''' <param name="ex">The exception to check.</param>
        ''' <returns>The original exception if not null; otherwise, a default exception.</returns>
        Private Shared Function EnsureException(ex As Exception) As Exception
            If ex Is Nothing Then
                Return New Exception("No exception details provided.")
            End If

            Return ex
        End Function

        ''' <summary>
        ''' Returns the error message based on the Discord channel.
        ''' </summary>
        ''' <param name="discordChannel">The Discord channel where the exception occurred.</param>
        ''' <returns>The error message.</returns>
        Private Shared Function GetErrorMessage(discordChannel As DiscordChannel) As String
            If discordChannel IsNot Nothing Then
                Return $"An error occurred while performing an operation on channel: {discordChannel.Name}"
            Else
                Return "An error occurred while performing an operation on an unknown channel."
            End If
        End Function
    End Class
End Namespace

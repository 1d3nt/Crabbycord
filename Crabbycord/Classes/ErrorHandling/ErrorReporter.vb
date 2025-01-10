Namespace Classes.ErrorHandling

    ''' <summary>
    ''' Handles uncaught exceptions and logs error details to a debug channel.
    ''' </summary>
    <UsedImplicitly>
    Friend Class ErrorReporter

        ''' <summary>
        ''' Reports an issue based on the provided error details.
        ''' </summary>
        ''' <param name="errorDetails">The details of the error to report.</param>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="errorDetails"/> is null.</exception>
        Friend Shared Sub ReportIssue(errorDetails As ErrorDetails)
            ValidateErrorDetails(errorDetails)
            Dim errorMessage As New StringBuilder()
            AppendErrorDetails(errorMessage, errorDetails)
            SendDebugMessage(errorMessage)
            CreateErrorReport(errorDetails)
        End Sub

        ''' <summary>
        ''' Validates the provided error details.
        ''' </summary>
        ''' <param name="errorDetails">The details of the error to validate.</param>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="errorDetails"/> is null.</exception>
        Private Shared Sub ValidateErrorDetails(errorDetails As ErrorDetails)
            If errorDetails Is Nothing Then
                Throw New ArgumentNullException(NameOf(errorDetails), "Error details cannot be null.")
            End If
        End Sub

        ''' <summary>
        ''' Appends detailed error information, including the header, body, and exception details, to the provided error message.
        ''' </summary>
        ''' <param name="errorMessage">The StringBuilder instance to append the error details to.</param>
        ''' <param name="errorDetails">The ErrorDetails instance containing the error information.</param>
        ''' <remarks>
        ''' This method consolidates the error details by appending the error header, body, and exception specifics to the provided 
        ''' StringBuilder instance. It ensures that all critical information about the error is included in the final message.
        ''' </remarks>
        Private Shared Sub AppendErrorDetails(errorMessage As StringBuilder, errorDetails As ErrorDetails)
            AppendErrorHeader(errorMessage)
            AppendErrorBody(errorMessage, errorDetails)
            AppendExceptionDetails(errorMessage, errorDetails.Exception)
        End Sub

        ''' <summary>
        ''' Appends a header to the error message indicating the start of an error report.
        ''' </summary>
        ''' <param name="errorMessage">The StringBuilder instance to append the error header to.</param>
        ''' <remarks>
        ''' This method adds a specific format header to the provided StringBuilder instance. The header includes a marker and 
        ''' a message indicating that an error has occurred, helping to organize and identify error reports.
        ''' </remarks>
        Private Shared Sub AppendErrorHeader(errorMessage As StringBuilder)
            errorMessage.AppendLine("```")
            errorMessage.AppendLine("An error occurred:")
        End Sub

        ''' <summary>
        ''' Appends the detailed error information, including class, method, error message, and additional info, to the provided error message.
        ''' </summary>
        ''' <param name="errorMessage">The StringBuilder instance to append the error body to.</param>
        ''' <param name="errorDetails">The ErrorDetails instance containing detailed information about the error.</param>
        ''' <remarks>
        ''' This method adds key pieces of information about the error to the StringBuilder instance. It includes details such as 
        ''' the class name, method name, error message, and any additional information provided. Only non-empty values are appended.
        ''' </remarks>
        Private Shared Sub AppendErrorBody(errorMessage As StringBuilder, errorDetails As ErrorDetails)
            Dim details As New Dictionary(Of String, String) From {
                        {"Class", errorDetails.ClassName},
                        {"Method", $"{errorDetails.MethodName}()"},
                        {"Error message", errorDetails.ErrorMessage},
                        {"Additional Info", errorDetails.AdditionalInfo}
                    }
            For Each detail In details
                AppendIfNotEmpty(errorMessage, detail.Key, detail.Value)
            Next
        End Sub

        ''' <summary>
        ''' Appends a line to the StringBuilder if the provided value is not null or empty.
        ''' </summary>
        ''' <param name="errorMessage">The StringBuilder instance to which the line will be appended.</param>
        ''' <param name="label">The label or key to prepend to the value.</param>
        ''' <param name="value">The string value to be appended if it is not null or empty.</param>
        ''' <remarks>
        ''' This method checks if the provided value is not null or empty before appending it to the StringBuilder instance. 
        ''' If the value is not empty, it appends a line formatted with the label and the value.
        ''' </remarks>
        Private Shared Sub AppendIfNotEmpty(errorMessage As StringBuilder, label As String, value As String)
            If Not String.IsNullOrEmpty(value) Then
                errorMessage.AppendLine($"{label}: {value}")
            End If
        End Sub

        ''' <summary>
        ''' Appends details of the provided exception, including the message and stack trace, to the error message.
        ''' </summary>
        ''' <param name="errorMessage">The StringBuilder instance to which the exception details will be appended.</param>
        ''' <param name="exception">The Exception instance that contains the details to be appended.</param>
        ''' <remarks>
        ''' This method adds the exception message and stack trace to the StringBuilder instance. It only appends these details if
        ''' the provided exception is not null. The method also adds a closing marker to indicate the end of the exception details.
        ''' </remarks>
        Private Shared Sub AppendExceptionDetails(errorMessage As StringBuilder, exception As Exception)
            If exception IsNot Nothing Then
                errorMessage.AppendLine($"Exception: {exception.Message}")
                errorMessage.AppendLine($"Stack Trace: {exception.StackTrace}")
                errorMessage.AppendLine("```")
            End If
        End Sub

        ''' <summary>
        ''' Sends the error message to the debug channel.
        ''' </summary>
        ''' <param name="errorMessage">The StringBuilder instance containing the error message.</param>
        Private Shared Sub SendDebugMessage(errorMessage As StringBuilder)
            BotInstance.SendDebugMessage(errorMessage.ToString())
        End Sub
        ''' <summary>
        ''' Creates a report for the error using the provided error details.
        ''' </summary>
        ''' <param name="errorDetails">The ErrorDetails instance containing the error details.</param>
        Private Shared Sub CreateErrorReport(errorDetails As ErrorDetails)
            GenerateXmlReport(errorDetails.Exception, $"{errorDetails.MethodName}() in {errorDetails.ClassName}")
        End Sub

        ''' <summary>
        ''' Generates an XML report for the provided exception and message.
        ''' </summary>
        ''' <param name="exception">The exception to be reported.</param>
        ''' <param name="message">A custom message to be included in the report.</param>
        ''' <remarks>
        ''' This method generates an XML report of the exception and its details.
        ''' </remarks>
        Private Shared Sub GenerateXmlReport(exception As Exception, message As String)
            ValidateException(exception)
            ValidateMessage(message)
            Dim fileName As String = UnhandledExceptionFilePathValue
            Dim doc As XDocument = LoadOrCreateDocument(fileName)
            AddExceptionToDocument(doc, exception, message)
            SaveDocument(doc, fileName)
        End Sub

        ''' <summary>
        ''' Validates the provided exception.
        ''' </summary>
        ''' <param name="exception">The exception to validate.</param>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="exception"/> is null.</exception>
        Private Shared Sub ValidateException(exception As Exception)
            If exception Is Nothing Then
                Throw New ArgumentNullException(NameOf(exception), "Exception cannot be null.")
            End If
        End Sub

        ''' <summary>
        ''' Validates the provided message.
        ''' </summary>
        ''' <param name="message">The message to validate.</param>
        ''' <exception cref="ArgumentException">Thrown when <paramref name="message"/> is null or empty.</exception>
        Private Shared Sub ValidateMessage(message As String)
            If String.IsNullOrEmpty(message) Then
                Throw New ArgumentException("Message cannot be null or empty.", NameOf(message))
            End If
        End Sub

        ''' <summary>
        ''' Loads an existing XML document or creates a new one if it doesn't exist.
        ''' </summary>
        ''' <param name="fileName">The file name of the XML document.</param>
        ''' <returns>An XDocument instance representing the loaded or created XML document.</returns>
        ''' <remarks>
        ''' This method attempts to load an existing XML document from the specified file. If the file does not exist or is empty,
        ''' a new XML document is created. Exceptions during the loading process are handled and logged appropriately.
        ''' </remarks>
        ''' <exception cref="Xml.XmlException">Thrown when there is an error parsing the XML document.</exception>
        ''' <exception cref="IOException">Thrown when there is an I/O error while accessing the file.</exception>
        ''' <exception cref="Exception">Thrown when any other error occurs during the loading process.</exception>
        Private Shared Function LoadOrCreateDocument(fileName As String) As XDocument
            ValidateFileName(fileName)
            If FileExistsAndNotEmpty(fileName) Then
                Try
                    Return XDocument.Load(fileName)
                Catch ex As Exception
                    HandleDocumentLoadingError(fileName, ex)
                End Try
            End If
            Return CreateNewDocument()
        End Function

        ''' <summary>
        ''' Handles exceptions that occur during the loading of an XML document.
        ''' </summary>
        ''' <param name="fileName">The file name of the XML document.</param>
        ''' <param name="ex">The exception that was thrown.</param>
        Private Shared Sub HandleDocumentLoadingError(fileName As String, ex As Exception)
            If TypeOf ex Is Xml.XmlException Then
                HandleXmlException(fileName, DirectCast(ex, Xml.XmlException))
            ElseIf TypeOf ex Is IOException Then
                HandleError("HandleDocumentLoadingError", $"Failed to load XML document: {fileName} due to IO error.", ex)
            Else
                HandleError("HandleDocumentLoadingError", $"An unexpected error occurred while loading XML document: {fileName}.", ex)
            End If
        End Sub

        ''' <summary>
        ''' Handles error messages using the ErrorUtils utility.
        ''' </summary>
        ''' <param name="methodName">The method name where the error occurred.</param>
        ''' <param name="message">The custom message to include in the error handling.</param>
        ''' <param name="ex">The exception that was thrown.</param>
        Private Shared Sub HandleError(methodName As String, message As String, ex As Exception)
            ErrorUtils.HandleExceptionMessage("ErrorReporter", methodName, Nothing, message, ex)
        End Sub

        ''' <summary>
        ''' Handles an exception that occurs when loading an XML document.
        ''' </summary>
        ''' <param name="fileName">The file name of the XML document.</param>
        ''' <param name="ex">The exception that occurred.</param>
        Private Shared Sub HandleXmlException(fileName As String, ex As Xml.XmlException)
            LogXmlException(fileName, ex)
            MoveCorruptedFile(fileName)
        End Sub

        ''' <summary>
        ''' Logs the XML exception details.
        ''' </summary>
        ''' <param name="fileName">The file name of the XML document.</param>
        ''' <param name="ex">The exception that occurred.</param>
        Private Shared Sub LogXmlException(fileName As String, ex As Xml.XmlException)
            ErrorUtils.HandleExceptionMessage("ErrorReporter", "LoadOrInitializeDocument", Nothing, $"Failed to load XML document: {fileName}. The file might be corrupted.", ex)
        End Sub

        ''' <summary>
        ''' Moves the corrupted XML file to a new location with a timestamp.
        ''' </summary>
        ''' <param name="fileName">The file name of the XML document.</param>
        Private Shared Sub MoveCorruptedFile(fileName As String)
            Dim corruptedFileName As String = $"{Path.GetFileNameWithoutExtension(fileName)}_corrupted_{Now:yyyyMMddHHmmss}.xml"
            Try
                File.Move(fileName, Path.Combine(Path.GetDirectoryName(fileName), corruptedFileName))
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("ErrorReporter", "MoveCorruptedFile", Nothing, $"Failed to move corrupted file: {fileName}.", ex)
            End Try
        End Sub

        ''' <summary>
        ''' Checks if a file exists and is not empty.
        ''' </summary>
        ''' <param name="fileName">The file name to check.</param>
        ''' <returns>True if the file exists and is not empty, false otherwise.</returns>
        ''' <exception cref="ArgumentException">Thrown when <paramref name="fileName"/> is null or empty.</exception>
        Private Shared Function FileExistsAndNotEmpty(fileName As String) As Boolean
            ValidateFileName(fileName)
            Return File.Exists(fileName) AndAlso New FileInfo(fileName).Length > 0
        End Function

        ''' <summary>
        ''' Validates the provided file name.
        ''' </summary>
        ''' <param name="fileName">The file name to validate.</param>
        ''' <exception cref="ArgumentException">Thrown when <paramref name="fileName"/> is null or empty.</exception>
        Private Shared Sub ValidateFileName(fileName As String)
            If String.IsNullOrEmpty(fileName) Then
                Throw New ArgumentException("File name cannot be null or empty.", NameOf(fileName))
            End If
        End Sub

        ''' <summary>
        ''' Creates a new XML document.
        ''' </summary>
        ''' <returns>A new XDocument instance.</returns>
        Private Shared Function CreateNewDocument() As XDocument
            Const newXmlDocument = "<?xml version=""1.0"" encoding=""utf-8""?><Exceptions></Exceptions>"
            Return XDocument.Parse(newXmlDocument)
        End Function

        ''' <summary>
        ''' Adds an exception to the XML document.
        ''' </summary>
        ''' <param name="doc">The XML document.</param>
        ''' <param name="exception">The exception to be added.</param>
        ''' <param name="message">A custom message to be included in the report.</param>
        Private Shared Sub AddExceptionToDocument(doc As XDocument, exception As Exception, message As String)
            Try
                Dim config = doc.<Exceptions>(0)
                config.Add(<Exception>
                               <Date_Time><%= Now %></Date_Time>
                               <Message><%= exception.Message %></Message>
                               <StackTrace><%= Environment.NewLine %><%= exception.StackTrace %></StackTrace>
                               <Remarks><%= message %></Remarks>
                           </Exception>)
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("ErrorReporter", "AddExceptionToDocument", Nothing, message, ex)
            End Try
        End Sub

        ''' <summary>
        ''' Saves the XML document to a file.
        ''' </summary>
        ''' <param name="doc">The XML document.</param>
        ''' <param name="fileName">The file name of the XML document.</param>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="doc"/> is null.</exception>
        ''' <exception cref="ArgumentException">Thrown when <paramref name="fileName"/> is null or empty.</exception>
        Private Shared Sub SaveDocument(doc As XDocument, fileName As String)
            ValidateDocument(doc)
            ValidateFileName(fileName)
            Try
                doc.Save(fileName)
            Catch ex As Exception
                HandleError("SaveDocument", $"Failed to save XML document: {fileName}.", ex)
            End Try
        End Sub

        ''' <summary>
        ''' Validates the provided XML document.
        ''' </summary>
        ''' <param name="doc">The XML document to validate.</param>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="doc"/> is null.</exception>
        Private Shared Sub ValidateDocument(doc As XDocument)
            If doc Is Nothing Then
                Throw New ArgumentNullException(NameOf(doc), "Document cannot be null.")
            End If
        End Sub
    End Class
End Namespace

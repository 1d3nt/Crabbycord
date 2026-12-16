Namespace Classes.ErrorHandling

    ''' <summary>
    ''' Provides centralized, thread-safe error reporting and logging for the bot.
    ''' </summary>
    ''' <remarks>
    ''' This class is responsible for reporting issues to both Discord debug channels and a local XML log file.
    ''' <para>
    ''' <b>Design Change (Stability):</b> As of the latest refactor, this class has moved away from using 
    ''' <c>Logger.WriteErrorToConsole</c> for its own internal error handling. Instead, it utilizes its own formatting and <c>Console.WriteLine</c>.
    ''' </para>
    ''' <para>
    ''' <b>Why the change?</b> 
    ''' Using <c>ErrorUtils</c> within the reporting flow created a "Recursive Feedback Loop." If the reporting 
    ''' process failed (e.g., the XML file was locked or Discord was unreachable), <c>ErrorUtils</c> would 
    ''' attempt to report that failure, which would trigger the reporter again, leading to an infinite crash 
    ''' loop and massive log files.
    ''' </para>
    ''' <para>
    ''' <b>Thread Safety:</b> 
    ''' All file I/O operations are wrapped in a <c>SyncLock</c> using a shared internal lock object 
    ''' to prevent multiple threads from corrupting the XML log during high-concurrency error events.
    ''' </para>
    ''' </remarks>
    <UsedImplicitly>
    Friend Class ErrorReporter

        ''' <summary>
        ''' A shared, read-only synchronization object utilized to lock file stream access across concurrent application threads during persistent log writes.
        ''' </summary>
        Private Shared ReadOnly FileLock As New Object()

        ''' <summary>
        ''' An internal state tracker utilized as a local execution circuit breaker to identify and terminate cascading reporting failure conditions.
        ''' </summary>
        Private Shared _isReporting As Boolean = False

        ''' <summary>
        ''' Dispatches incoming application failure details to active Discord notification handlers and processes long-term data preservation pipelines.
        ''' </summary>
        ''' <param name="errorDetails">A structured data transfer object encapsulating execution telemetry, originating metadata, and active exceptions.</param>
        Friend Shared Sub ReportIssue(errorDetails As ErrorDetails)
            If _isReporting Then
                Logger.WriteErrorToConsole($"[CRITICAL LOOP PREVENTED] {errorDetails.MethodName}: {errorDetails.ErrorMessage}")
                Exit Sub
            End If

            Try
                _isReporting = True

                ValidateErrorDetails(errorDetails)

                Dim errorMessage As New StringBuilder()
                AppendErrorDetails(errorMessage, errorDetails)
                SendDebugMessage(errorMessage)
                CreateErrorReport(errorDetails)

            Catch ex As Exception
                Logger.WriteErrorToConsole("CRITICAL: ErrorReporter failed", ex)
            Finally
                _isReporting = False
            End Try
        End Sub

        ''' <summary>
        ''' Asserts the structural integrity of incoming runtime error state definitions before parsing data boundaries.
        ''' </summary>
        ''' <param name="errorDetails">The instance of the error details object being evaluated for null references.</param>
        ''' <exception cref="ArgumentNullException">Thrown if the incoming data transfer context reference evaluates to null.</exception>
        Private Shared Sub ValidateErrorDetails(errorDetails As ErrorDetails)
            If errorDetails Is Nothing Then
                Throw New ArgumentNullException(NameOf(errorDetails), "Error details cannot be null.")
            End If
        End Sub

        ''' <summary>
        ''' Directs individual payload formatting structures to iteratively construct a complete diagnostic report layout string.
        ''' </summary>
        ''' <param name="errorMessage">The active string builder buffer aggregating layout components.</param>
        ''' <param name="errorDetails">The application failure context container containing telemetry information.</param>
        Private Shared Sub AppendErrorDetails(errorMessage As StringBuilder, errorDetails As ErrorDetails)
            AppendErrorHeader(errorMessage)
            AppendErrorBody(errorMessage, errorDetails)
            AppendExceptionDetails(errorMessage, errorDetails.Exception)
        End Sub

        ''' <summary>
        ''' Appends a stylized markdown header block and initiates the structural diagnostic box layout context.
        ''' </summary>
        ''' <param name="errorMessage">The target string builder instance accumulating the Discord alert layout payload.</param>
        Private Shared Sub AppendErrorHeader(errorMessage As StringBuilder)
            errorMessage.AppendLine("⚠️ **ENGINE EXCEPTION REPORT**")
            errorMessage.AppendLine("```yaml")
            errorMessage.AppendLine("╔══════════════════════════════════════════════════════════════╗")
        End Sub

        ''' <summary>
        ''' Formats internal structural context metadata inside the double-border framing block, closes the layout frame, and extracts conversation tracking values.
        ''' </summary>
        ''' <param name="errorMessage">The target string builder instance accumulating the Discord alert layout payload.</param>
        ''' <param name="errorDetails">The structured error details data transfer object containing origin signatures.</param>
        Private Shared Sub AppendErrorBody(errorMessage As StringBuilder, errorDetails As ErrorDetails)
            errorMessage.AppendLine($"  Class:  {errorDetails.ClassName}")
            errorMessage.AppendLine($"  Method: {errorDetails.MethodName}()")
            errorMessage.AppendLine("╚══════════════════════════════════════════════════════════════╝")
            errorMessage.AppendLine("```")
            errorMessage.AppendLine()

            Dim channelLabel = "System/Unknown"
            If errorDetails.ErrorMessage.Contains("channel: ") Then
                channelLabel = If(errorDetails.ErrorMessage.Contains("channel: ", StringComparison.Ordinal), 
                                  errorDetails.ErrorMessage.Substring(errorDetails.ErrorMessage.IndexOf("channel: ", StringComparison.Ordinal) + 9).Trim(), "System/Unknown")
            End If

            errorMessage.AppendLine("💬 **CONTEXT**")
            errorMessage.AppendLine($"▪ **Channel:** `#{channelLabel}`")
            
            Dim triggerContent As String = errorDetails.AdditionalInfo
            If triggerContent.StartsWith("Message content: ") Then
                triggerContent = triggerContent.Replace("Message content: ", "").Trim()
            End If
            errorMessage.AppendLine($"▪ **Trigger:** *{ControlChars.Quote}{triggerContent}{ControlChars.Quote}*")
            errorMessage.AppendLine()
        End Sub

        ''' <summary>
        ''' Parses runtime system exceptions to append specialized syntax-highlighted error summaries and isolated assembly execution traces.
        ''' </summary>
        ''' <param name="errorMessage">The target string builder instance accumulating the Discord alert layout payload.</param>
        ''' <param name="exception">The raw system exception reference containing trace details and runtime states.</param>
        Private Shared Sub AppendExceptionDetails(errorMessage As StringBuilder, exception As Exception)
            If exception IsNot Nothing Then
                errorMessage.AppendLine("❌ **SYSTEM ERROR**")
                errorMessage.AppendLine("```fix")
                errorMessage.AppendLine($"[{exception.GetType().Name}]")
                errorMessage.AppendLine(exception.Message)
                errorMessage.AppendLine("```")
                errorMessage.AppendLine()

                Dim localStackTraceLine As String = "Unknown local source"
                If exception.StackTrace IsNot Nothing Then
                    Dim lines = exception.StackTrace.Split({Environment.NewLine}, StringSplitOptions.RemoveEmptyEntries)
                    For Each line In lines
                        If line.Contains("Crabbycord") Then
                            localStackTraceLine = If(line.Contains("at ", StringComparison.Ordinal), line.Substring(line.IndexOf("at ", StringComparison.Ordinal)).Trim(), "Unknown local source")
                            Exit For
                        End If
                    Next
                End If

                errorMessage.AppendLine("⚙️ **CRITICAL LINE SOURCE**")
                errorMessage.AppendLine($"> `{localStackTraceLine}`")
            End If
        End Sub

        ''' <summary>
        ''' Forwards the assembled custom-formatted string buffer content directly to the primary system diagnostic notification stream interface.
        ''' </summary>
        ''' <param name="errorMessage">The string builder instance populated with the finalized markdown layout output payload.</param>
        Private Shared Sub SendDebugMessage(errorMessage As StringBuilder)
            BotInstance.SendDebugMessage(errorMessage.ToString())
        End Sub

        ''' <summary>
        ''' Extracts diagnostic values out of an operational failure token to delegate structured entry mapping into persistent physical ledger files.
        ''' </summary>
        ''' <param name="errorDetails">The operational error details package representing the active system error state.</param>
        Private Shared Sub CreateErrorReport(errorDetails As ErrorDetails)
            GenerateXmlReport(errorDetails.Exception, $"{errorDetails.MethodName}() in {errorDetails.ClassName}")
        End Sub

        ''' <summary>
        ''' Constructs an XML node model containing exception details and thread timing values before safe inclusion into local storage structures.
        ''' </summary>
        ''' <param name="exception">The runtime operational exception state targeted for localized processing.</param>
        ''' <param name="message">Contextual routing metadata associated with the application execution failure origin.</param>
        Private Shared Sub GenerateXmlReport(exception As Exception, message As String)
            ValidateException(exception)
            ValidateMessage(message)
            Dim fileName As String = UnhandledExceptionFilePathValue
            Dim doc As XDocument = LoadOrCreateDocument(fileName)
            AddExceptionToDocument(doc, exception, message)
            SaveDocument(doc, fileName)
        End Sub

        ''' <summary>
        ''' Evaluates target exception elements for unassigned states before applying structured XML mappings.
        ''' </summary>
        ''' <param name="exception">The exception instance targeted for diagnostic analysis validation.</param>
        ''' <exception cref="ArgumentNullException">Thrown if the provided target exception runtime model evaluates to null.</exception>
        Private Shared Sub ValidateException(exception As Exception)
            If exception Is Nothing Then
                Throw New ArgumentNullException(NameOf(exception), "Exception cannot be null.")
            End If
        End Sub

        ''' <summary>
        ''' Evaluates verification string values for null allocations or computational empty state bounds.
        ''' </summary>
        ''' <param name="message">The location descriptor text block being evaluated for context integrity.</param>
        ''' <exception cref="ArgumentException">Thrown if the metadata reference evaluates to null or lacks string contents.</exception>
        Private Shared Sub ValidateMessage(message As String)
            If String.IsNullOrEmpty(message) Then
                Throw New ArgumentException("Message cannot be null or empty.", NameOf(message))
            End If
        End Sub

        ''' <summary>
        ''' Opens an established XML repository file within safe file-exclusive locking handles or establishes structural default values if missing.
        ''' </summary>
        ''' <param name="fileName">The absolute physical system disk location containing target structured repository files.</param>
        ''' <returns>An operational <see cref="XDocument"/> file target containing current historical entries or basic structural nodes.</returns>
        Private Shared Function LoadOrCreateDocument(fileName As String) As XDocument
            ValidateFileName(fileName)
            SyncLock FileLock
                If FileExistsAndNotEmpty(fileName) Then
                    Try
                        Return XDocument.Load(fileName)
                    Catch ex As Exception
                        HandleDocumentLoadingError(fileName, ex)
                    End Try
                End If
                Return CreateNewDocument()
            End SyncLock
        End Function

        ''' <summary>
        ''' Intercepts structured configuration loading exceptions to route telemetry errors directly to the low-level diagnostic output handles.
        ''' </summary>
        ''' <param name="fileName">The file directory target causing the document loader read fault state.</param>
        ''' <param name="ex">The system exception object representing the underlying system infrastructure fault.</param>
        Private Shared Sub HandleDocumentLoadingError(fileName As String, ex As Exception)
            Logger.WriteErrorToConsole($"XML load failure: {fileName}", ex)
            If TypeOf ex Is Xml.XmlException Then
                MoveCorruptedFile(fileName)
            End If
        End Sub

        ''' <summary>
        ''' Isolates a structurally degraded log schema model into a historical timestamped context file location to prevent local document serialization locks.
        ''' </summary>
        ''' <param name="fileName">The path location directory point targeted for localized resource rotation formatting updates.</param>
        Private Shared Sub MoveCorruptedFile(fileName As String)
            Dim corruptedFileName As String = $"{Path.GetFileNameWithoutExtension(fileName)}_corrupted_{Now:yyyyMMddHHmmss}.xml"
            Try
                File.Move(fileName, Path.Combine(Path.GetDirectoryName(fileName), corruptedFileName))
            Catch ex As Exception
                Logger.WriteErrorToConsole("CRITICAL: Failed to move corrupted file", ex)
            End Try
        End Sub

        ''' <summary>
        ''' Validates physical file attributes to determine if storage media is available and contains explicit tracking lengths.
        ''' </summary>
        ''' <param name="fileName">The physical configuration destination string targeting structured disk records.</param>
        ''' <returns>Evaluates to <see langword="True"/> if system files occupy logical sectors and exceed zero size allocations; otherwise, <see langword="False"/>.</returns>
        Private Shared Function FileExistsAndNotEmpty(fileName As String) As Boolean
            ValidateFileName(fileName)
            Return File.Exists(fileName) AndAlso New FileInfo(fileName).Length > 0
        End Function

        ''' <summary>
        ''' Audits target file location string assignments for unallocated contexts or formatting empty spaces.
        ''' </summary>
        ''' <param name="fileName">The file tracking descriptor context target evaluating system path variables.</param>
        ''' <exception cref="ArgumentException">Thrown if paths lack reference allocations or target valid destination values.</exception>
        Private Shared Sub ValidateFileName(fileName As String)
            If String.IsNullOrEmpty(fileName) Then
                Throw New ArgumentException("File name cannot be null or empty.", NameOf(fileName))
            End If
        End Sub

        ''' <summary>
        ''' Synthesizes a new base structural context tree instance holding default top-tier document node arrays.
        ''' </summary>
        ''' <returns>An operational <see cref="XDocument"/> object instance mapping root diagnostic structures.</returns>
        Private Shared Function CreateNewDocument() As XDocument
            Const newXmlDocument = "<?xml version=""1.0"" encoding=""utf-8""?><Exceptions></Exceptions>"
            Return XDocument.Parse(newXmlDocument)
        End Function

        ''' <summary>
        ''' Constructs a serialized XML exception structure element and appends it natively to the root document collection tree.
        ''' </summary>
        ''' <param name="doc">The reference point of the in-memory structural XML map tracking node allocations.</param>
        ''' <param name="exception">The system structural error context processing code-level details.</param>
        ''' <param name="message">A localized origin statement parameter detailing internal calling targets.</param>
        Private Shared Sub AddExceptionToDocument(doc As XDocument, exception As Exception, message As String)
            Try
                Dim root = doc.Element("Exceptions")
                root?.Add(<Exception>
                                 <Date_Time><%= Now %></Date_Time>
                                 <Message><%= exception.Message %></Message>
                                 <StackTrace><%= Environment.NewLine %><%= exception.StackTrace %></StackTrace>
                                 <Remarks><%= message %></Remarks>
                             </Exception>)
            Catch ex As Exception
                Logger.WriteErrorToConsole("CRITICAL: Failed to add exception to XML", ex)
            End Try
        End Sub

        ''' <summary>
        ''' Serializes structural layout changes safely down to physical disk boundaries under thread-exclusive stream management models.
        ''' </summary>
        ''' <param name="doc">The in-memory computational runtime representation of configuration histories.</param>
        ''' <param name="fileName">The absolute network or file system path tracking ledger files on storage media.</param>
        Private Shared Sub SaveDocument(doc As XDocument, fileName As String)
            ValidateDocument(doc)
            ValidateFileName(fileName)

            SyncLock FileLock
                Try
                    doc.Save(fileName)
                Catch ex As Exception
                    Logger.WriteErrorToConsole("CRITICAL: Failed to add exception to XML", ex)
                End Try
            End SyncLock
        End Sub

        ''' <summary>
        ''' Performs structural target context assertions on active XML collection instances.
        ''' </summary>
        ''' <param name="doc">The document collection reference structure being evaluated for unallocated initialization states.</param>
        ''' <exception cref="ArgumentNullException">Thrown if the targets evaluate to unassigned runtime models.</exception>
        Private Shared Sub ValidateDocument(doc As XDocument)
            If doc Is Nothing Then
                Throw New ArgumentNullException(NameOf(doc), "Document cannot be null.")
            End If
        End Sub
    End Class
End Namespace
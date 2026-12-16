Imports Crabbycord.Classes.BotOutput.TellServiceHandler.Classes

Namespace Classes.BotOutput.TellServiceHandler

    ''' <summary>
    ''' Handles operations related to retrieving "tell" GetAllMessagesByUsername from the SQLite database.
    ''' </summary>
    Friend MustInherit Class TellMessageRetrieverService

        ''' <summary>
        ''' Represents the connection string used for the SQLite database.
        ''' </summary>
        Private Shared ReadOnly ConnectionString As String = $"Data Source={GetDatabaseTellMessagesPath};Version=3;"

        ''' <summary>
        ''' Processes incoming Discord messages and retrieves all "tell" messages targeting the user or any of their assigned roles.
        ''' </summary>
        ''' <param name="e">Represents the arguments for the MessageCreateEventArgs event, containing details about the new message.</param>
        Friend Shared Async Function ProcessIncomingDiscordMessage(e As MessageCreateEventArgs) As Task
            Try
                Dim channel = e.Channel
                Dim author = e.Author

                If author.IsBot Then Exit Function
                

                Dim member = TryCast(author, DiscordMember)
                If member IsNot Nothing AndAlso member.IsBotBlackList() Then Exit Function

                Dim targetIds As New List(Of ULong) From {author.Id}

                If member IsNot Nothing AndAlso member.Roles IsNot Nothing Then
                    targetIds.AddRange(member.Roles.Select(Function(r) r.Id))
                End If

                Dim userMessages As List(Of TellMessageData) = Await GetPendingMessagesForTargetsAsync(targetIds).ConfigureAwait(False)

                If userMessages.Count = 0 Then
                    Exit Function
                End If

                Dim formattedMessages As List(Of String) = (From messageData In userMessages
                                                            Select $"<@{author.Id}>, <@{messageData.RequestUserId}> wants you to know: **{messageData.Message}**").ToList()

                Await MessageSender.SendMessagesToChannelAsync("TellMessageRetrieverService", channel, formattedMessages).ConfigureAwait(False)

                Await DeleteMessagesByTargetIdsAsync(targetIds).ConfigureAwait(False)

            Catch ex As Exception
                LogWithTimestamp($"Error processing discord message {ex.Message}")
                ErrorUtils.HandleExceptionMessage(
                    "TellMessageRetrieverService",
                    NameOf(ProcessIncomingDiscordMessage),
                    Nothing,
                    "Error processing discord message for TellService.",
                    ex)
            End Try
        End Function

        ''' <summary>
        ''' Retrieves all "tell" messages matching a list of User IDs or Role IDs from the SQLite database.
        ''' </summary>
        ''' <param name="targetIds">The list of User IDs and Role IDs to search for.</param>
        ''' <returns>A task that represents the asynchronous operation containing a list of matching TellMessageData objects.</returns>
        Private Shared Async Function GetPendingMessagesForTargetsAsync(targetIds As List(Of ULong)) As Task(Of List(Of TellMessageData))
            Try
                If Not Await CheckDatabaseExistenceAsync().ConfigureAwait(False) Then
                    Return New List(Of TellMessageData)()
                End If

                Dim messages As List(Of TellMessageData)
                Dim idStrings = targetIds.Select(Function(id) id.ToString()).ToList()
                Dim inClause = String.Join(",", idStrings.Select(Function(id, idx) $"@id{idx}"))

                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Dim sql = $"SELECT Username, UserId, RequestDisplayName, RequestUserId, Message, [Date] FROM TellMessages WHERE UserId IN ({inClause})"

                    Using command As New SQLiteCommand(sql, connection)
                        For i = 0 To idStrings.Count - 1
                            command.Parameters.AddWithValue($"@id{i}", idStrings(i))
                        Next

                        messages = Await ReadMessagesFromDatabase(command).ConfigureAwait(False)
                    End Using

                    Await connection.CloseAsync().ConfigureAwait(False)
                End Using

                Return messages

            Catch ex As Exception
                LogWithTimestamp($"Error getting pending messages: {ex.Message}")
                ErrorUtils.HandleExceptionMessage(
                    "TellMessageRetrieverService",
                    NameOf(GetPendingMessagesForTargetsAsync),
                    Nothing,
                    "Failed to retrieve pending messages.",
                    ex)

                Return New List(Of TellMessageData)()
            End Try
        End Function

        ''' <summary>
        ''' Checks if the database file exists. If not, creates the database.
        ''' </summary>
        ''' <returns>True if the database exists or was successfully created; otherwise, false.</returns>
        Private Shared Async Function CheckDatabaseExistenceAsync() As Task(Of Boolean)
            Try
                If Not File.Exists(GetDatabaseTellMessagesPath()) Then
                    Dim success As Boolean = Await CreateDatabaseAsync().ConfigureAwait(False)

                    If Not success Then
                        ErrorUtils.HandleExceptionMessage(
                            "TellMessageRetrieverService",
                            NameOf(CheckDatabaseExistenceAsync),
                            Nothing,
                            "Database file missing and creation failed.",
                            New Exception("CreateDatabaseAsync returned False"))
                        Return False
                    End If
                End If

                Return True
            Catch ex As Exception
                LogWithTimestamp($"Error checking database {ex.Message}")
                ErrorUtils.HandleExceptionMessage(
                    "TellMessageRetrieverService",
                    NameOf(CheckDatabaseExistenceAsync),
                    Nothing,
                    "Error during database existence check.",
                    ex)
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Creates the database and the necessary table if they do not exist.
        ''' </summary>
        ''' <returns>True if the database and table were successfully created; otherwise, false.</returns>
        Private Shared Async Function CreateDatabaseAsync() As Task(Of Boolean)
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Using command As New SQLiteCommand(connection)
                        command.CommandText = "CREATE TABLE IF NOT EXISTS TellMessages (Username TEXT, UserId TEXT, RequestDisplayName TEXT, RequestUserId TEXT, Message TEXT, Date TEXT)"
                        Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                    End Using

                    Await connection.CloseAsync().ConfigureAwait(False)
                End Using

                Return True
            Catch ex As Exception
                LogWithTimestamp($"Error creating database {ex.Message}")
                ErrorUtils.HandleExceptionMessage(
                    "TellMessageRetrieverService",
                    NameOf(CreateDatabaseAsync),
                    Nothing,
                    "Failed to initialize SQLite database table.",
                    ex)
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Reads messages from the database using the provided SQLite command.
        ''' </summary>
        ''' <param name="command">The SQLite command to execute.</param>
        ''' <returns>A task that represents the asynchronous operation. The task result contains a list of TellMessageData objects read from the database.</returns>
        Private Shared Async Function ReadMessagesFromDatabase(command As SQLiteCommand) As Task(Of List(Of TellMessageData))
            Dim messages As New List(Of TellMessageData)
            Try
                Using reader = Await command.ExecuteReaderAsync().ConfigureAwait(False)
                    While Await reader.ReadAsync().ConfigureAwait(False)
                        Dim messageData As New TellMessageData With {
                                    .Username = reader("Username").ToString(),
                                    .UserId = ULong.Parse(reader("UserId").ToString()),
                                    .RequestDisplayName = reader("RequestDisplayName").ToString(),
                                    .RequestUserId = ULong.Parse(reader("RequestUserId").ToString()),
                                    .Message = reader("Message").ToString(),
                                    .Date = reader("Date").ToString()
                                }
                        messages.Add(messageData)
                    End While
                End Using
            Catch ex As Exception
                LogWithTimestamp($"Error reading from database: {ex.Message}")
            End Try
            Return messages
        End Function

        ''' <summary>
        ''' Deletes all tell messages matching any of the specified target User or Role IDs from the database.
        ''' </summary>
        ''' <param name="targetIds">The target IDs whose messages should be removed after delivery.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Private Shared Async Function DeleteMessagesByTargetIdsAsync(targetIds As List(Of ULong)) As Task
            Try
                Dim idStrings = targetIds.Select(Function(id) id.ToString()).ToList()
                Dim inClause = String.Join(",", idStrings.Select(Function(id, idx) $"@id{idx}"))

                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Dim deleteSql = $"DELETE FROM TellMessages WHERE UserId IN ({inClause})"

                    Using deleteCommand As New SQLiteCommand(deleteSql, connection)
                        For i As Integer = 0 To idStrings.Count - 1
                            deleteCommand.Parameters.AddWithValue($"@id{i}", idStrings(i))
                        Next

                        Await deleteCommand.ExecuteNonQueryAsync().ConfigureAwait(False)
                    End Using

                    Await connection.CloseAsync().ConfigureAwait(False)
                End Using
            Catch ex As Exception
                LogWithTimestamp($"Error deleting pending messages: {ex.Message}")
                ErrorUtils.HandleExceptionMessage(
                    "TellMessageRetrieverService",
                    NameOf(DeleteMessagesByTargetIdsAsync),
                    Nothing,
                    "Failed to delete delivered tell messages.",
                    ex)
            End Try
        End Function

        ''' <summary>
        ''' Logs a message to the console with the standard time format.
        ''' </summary>
        ''' <param name="message">The message to log.</param>
        Private Shared Sub LogWithTimestamp(message As String)
            Logger.WriteLogToConsole(message)
        End Sub
    End Class
End Namespace

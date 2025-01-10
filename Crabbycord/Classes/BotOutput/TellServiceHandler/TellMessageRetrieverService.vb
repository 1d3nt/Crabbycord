Imports Crabbycord.Classes.BotOutput.TellServiceHandler.Classes

Namespace Classes.BotOutput.TellServiceHandler

    ''' <summary>
    ''' Handles operations related to retrieving "tell" messages from the SQLite database.
    ''' </summary>
    Friend Class TellMessageRetrieverService

        ''' <summary>
        ''' Represents the connection string used for the SQLite database.
        ''' </summary>
        Private Shared ReadOnly ConnectionString As String = $"Data Source={GetDatabaseTellMessagesPath};Version=3;"

        ''' <summary>
        ''' Processes incoming Discord messages and retrieves all "tell" messages for the user if their username matches.
        ''' </summary>
        ''' <param name="e">Represents the arguments for the MessageCreateEventArgs event, containing details about the new message.</param>
        Friend Shared Async Function ProcessIncomingDiscordMessage(e As MessageCreateEventArgs) As Task
            Dim channel = e.Channel
            Dim username As String = e.Author.Username
            Dim userMessages As List(Of TellMessageData) = Await GetAllMessagesByUsername(username)

            If userMessages Is Nothing OrElse userMessages.Count = 0 Then
                Exit Function
            End If

            Dim formattedMessages As List(Of String) = (From messageData In userMessages Select $"<@{messageData.UserId}>, <@{messageData.RequestUserId}> wants you to know: **{messageData.Message}**").ToList()

            Await MessageSender.SendMessagesToChannelAsync("TellMessageRetrieverService", channel, formattedMessages)
            Await DeleteMessagesByUsername(username)
        End Function

        ''' <summary>
        ''' Retrieves all "tell" messages associated with a specific username from the SQLite database.
        ''' </summary>
        ''' <param name="username">The username to search for in the database.</param>
        ''' <returns>A task that represents the asynchronous operation. The task result contains a list of TellMessageData objects associated with the specified username.</returns>
        ''' <remarks>
        ''' This method opens a connection to the SQLite database, executes a SELECT SQL command to retrieve all messages associated with the specified username, 
        ''' and then reads the results into a list of TellMessageData objects. If an error occurs during this process, it is caught and logged to the console.
        ''' </remarks>
        Private Shared Async Function GetAllMessagesByUsername(username As String) As Task(Of List(Of TellMessageData))
            If Not Await CheckDatabaseExistenceAsync() Then Return Nothing

            Dim messages As List(Of TellMessageData)
            Using connection As New SQLiteConnection(ConnectionString)
                Await connection.OpenAsync()
                Const sql = "SELECT Username, UserId, RequestDisplayName, RequestUserId, Message, [Date] FROM TellMessages WHERE Username = @Username"
                Using command As New SQLiteCommand(sql, connection)
                    command.Parameters.AddWithValue("@Username", username)
                    messages = Await ReadMessagesFromDatabase(command)
                End Using
                Await connection.CloseAsync()
            End Using

            Return messages
        End Function

        ''' <summary>
        ''' Checks if the database file exists. If not, creates the database.
        ''' </summary>
        ''' <returns>True if the database exists or was successfully created; otherwise, false.</returns>
        Private Shared Async Function CheckDatabaseExistenceAsync() As Task(Of Boolean)
            If Not File.Exists(GetDatabaseTellMessagesPath()) Then
                Dim success As Boolean = Await CreateDatabaseAsync()

                If Not success Then
                    Throw New Exception("Failed to create database.")
                End If
            End If

            Return True
        End Function

        ''' <summary>
        ''' Creates the database and the necessary table if they do not exist.
        ''' </summary>
        ''' <returns>True if the database and table were successfully created; otherwise, false.</returns>
        Private Shared Async Function CreateDatabaseAsync() As Task(Of Boolean)
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync()

                    Using command As New SQLiteCommand(connection)
                        command.CommandText = "CREATE TABLE IF NOT EXISTS TellMessages (Username TEXT, UserId TEXT, RequestDisplayName TEXT, RequestUserId TEXT, Message TEXT, Date TEXT)"
                        Await command.ExecuteNonQueryAsync()
                    End Using

                    Await connection.CloseAsync()
                End Using

                Return True
            Catch ex As Exception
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
                Using reader = Await command.ExecuteReaderAsync()
                    While Await reader.ReadAsync()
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
                Console.WriteLine($"Error retrieving messages: {ex.Message}")
            End Try
            Return messages
        End Function

        ''' <summary>
        ''' Deletes all tell messages by a specified username from the database.
        ''' </summary>
        ''' <param name="username">The username whose messages should be deleted.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Private Shared Async Function DeleteMessagesByUsername(username As String) As Task
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync()

                    Const deleteSql = "DELETE FROM TellMessages WHERE Username = @Username"

                    Using deleteCommand As New SQLiteCommand(deleteSql, connection)
                        deleteCommand.Parameters.AddWithValue("@Username", username)
                        Await deleteCommand.ExecuteNonQueryAsync()
                    End Using

                    Await connection.CloseAsync()
                End Using
            Catch ex As Exception
                Console.WriteLine($"Error deleting messages for user {username}: {ex.Message}")
            End Try
        End Function
    End Class
End Namespace

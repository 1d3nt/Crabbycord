Imports Crabbycord.Classes.BotOutput.UserLastMessageHandler.Classes

Namespace Classes.BotOutput.UserLastMessageHandler

    ''' <summary>
    ''' Tracks the last message sent by each user in a Discord channel and manages interactions with the database.
    ''' </summary>
    Friend MustInherit Class UserLastMessageTracker
        Implements IDisposable

        ''' <summary>
        ''' Indicates whether the object has been disposed.
        ''' </summary>
        Private _isDisposed As Boolean

        ''' <summary>
        ''' Represents the connection string used for the SQLite database.
        ''' </summary>
        Private Shared ReadOnly ConnectionString As String = $"Data Source={GetDatabaselastspokepath};Version=3;"

        ''' <summary>
        ''' Constructor for initializing the UserLastMessageTracker.
        ''' </summary>
        Public Sub New()
        End Sub

        ''' <summary>
        ''' Inserts a message sent by a user into the database.
        ''' </summary>
        ''' <param name="e">The event arguments containing information about the message.</param>
        Friend Shared Async Function InsertMessageIntoDatabase(e As MessageCreateEventArgs) As Task
            Dim success = Await CheckDatabaseExistenceAsync().ConfigureAwait(False)

            If success Then
                Dim userName = e.Author
                Dim channelName = e.Channel.Name
                Dim messageContent As String = If(String.IsNullOrEmpty(e.Message.Content), $"Last message was an attachment of some sort(no actually an attachment, {userName.Mention} didn't actually say that!", e.Message.Content)
                Dim currentTime = Date.Now
                Dim message As New LastMessageData() With {
                            .UserName = userName.Username,
                            .ChannelName = channelName,
                            .MessageContent = messageContent,
                            .DateTime = currentTime,
                            .PreviousDiscordMessageUrl = DiscordUtilities.BuildMessageLink(e.Message, e.Channel)
                        }

                InsertMessage(message)
            End If
        End Function

        ''' <summary>
        ''' Checks if the database file exists. If not, creates the database.
        ''' </summary>
        ''' <returns>True if the database exists or was successfully created; otherwise, false.</returns>
        Friend Shared Async Function CheckDatabaseExistenceAsync() As Task(Of Boolean)
            If Not File.Exists(GetDatabaseLastSpokePath) Then
                Dim success As Boolean = Await CreateDatabaseAsync().ConfigureAwait(False)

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
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Using command As New SQLiteCommand(connection)
                        command.CommandText = "CREATE TABLE IF NOT EXISTS LastSpoke (UserName TEXT, ChannelName TEXT, Message TEXT, DateTime TEXT, PreviousDiscordMessageUrl TEXT)"

                        Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                        Await connection.CloseAsync().ConfigureAwait(False)
                    End Using
                End Using

                Return True
            Catch ex As Exception
                LogWithTimestamp($"Database creation failure for LastSpoke table: {ex.Message}")
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Inserts a message sent by a user into the database after checking if a message from the same user already exists.
        ''' If a message from the same user exists, it is deleted before inserting the new message.
        ''' </summary>
        ''' <param name="message">The message to insert into the database.</param>
        Private Shared Async Sub InsertMessage(message As LastMessageData)
            Dim userExists As Boolean = Await MessageExistsForUser(message.UserName).ConfigureAwait(False)

            If userExists Then
                DeleteMessageForUser(message.UserName)
            End If

            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Const commandText = "INSERT INTO LastSpoke (UserName, ChannelName, Message, DateTime, PreviousDiscordMessageUrl) VALUES (@UserName, @ChannelName, @Message, @DateTime, @PreviousDiscordMessageUrl)"
                    Using command As New SQLiteCommand(commandText, connection)
                        command.Parameters.AddWithValue("@UserName", message.UserName)
                        command.Parameters.AddWithValue("@ChannelName", message.ChannelName)
                        command.Parameters.AddWithValue("@Message", message.MessageContent)
                        command.Parameters.AddWithValue("@DateTime", message.DateTime.ToString("dd MMM yyyy HH:mm"))
                        command.Parameters.AddWithValue("@PreviousDiscordMessageUrl", message.PreviousDiscordMessageUrl)

                        Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                        Await connection.CloseAsync().ConfigureAwait(False)
                    End Using
                End Using
            Catch ex As Exception
                LogWithTimestamp($"Error inserting message {message}")
            End Try
        End Sub


        ''' <summary>
        ''' Checks if there are any messages in the database for the specified user.
        ''' </summary>
        ''' <param name="userName">The username of the user to check for.</param>
        ''' <returns>True if messages exist for the user; otherwise, false.</returns>
        Private Shared Async Function MessageExistsForUser(userName As String) As Task(Of Boolean)
            Const sqlSelect As String = "SELECT COUNT(*) FROM LastSpoke WHERE UserName = @UserName"

            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Using command As New SQLiteCommand(sqlSelect, connection)
                        command.Parameters.AddWithValue("@UserName", userName)

                        Dim result = Await command.ExecuteScalarAsync().ConfigureAwait(False)
                        Dim count As Integer = Convert.ToInt32(result)

                        Return count > 0
                    End Using
                End Using
            Catch ex As Exception
                LogWithTimestamp($"Error checking if message exists for user {userName}: {ex.Message}")
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Deletes messages from the database for the specified user.
        ''' </summary>
        ''' <param name="userName">The username of the user whose messages are to be deleted.</param>
        Private Shared Async Sub DeleteMessageForUser(userName As String)
            Dim sqlDelete = $"DELETE FROM LastSpoke WHERE UserName = @UserName"

            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Using command As New SQLiteCommand(sqlDelete, connection)
                        command.Parameters.AddWithValue("@UserName", userName)
                        Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                    End Using
                    Await connection.CloseAsync().ConfigureAwait(False)
                End Using
            Catch ex As SqliteException 
                LogWithTimestamp($"Failed to delete message(s) for user {userName} from the database: {ex.Message}")
            End Try
        End Sub

        ''' <summary>
        ''' Retrieves the last message sent by the specified user from the database.
        ''' </summary>
        ''' <param name="userName">The username of the user whose last message is to be retrieved.</param>
        ''' <returns>
        ''' The last message sent by the user, or <see langword="Nothing"/> if no message is found.
        ''' </returns>
        Friend Shared Async Function GetLastMessageForMember(userName As String) As Task(Of LastMessageData)
            Dim sqlSelect As String = $"SELECT * FROM LastSpoke WHERE UserName = @UserName ORDER BY DateTime DESC LIMIT 1"

            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Using command As New SQLiteCommand(sqlSelect, connection)
                        command.Parameters.AddWithValue("@UserName", userName)

                        Dim reader = Await command.ExecuteReaderAsync().ConfigureAwait(False)
                        If reader.Read() Then
                            Dim message As New LastMessageData() With {
                                        .UserName = reader.GetString(0),
                                        .ChannelName = reader.GetString(1),
                                        .MessageContent = reader.GetString(2),
                                        .DateTime = DateTime.Parse(reader.GetString(3)),
                                        .PreviousDiscordMessageUrl = reader.GetString(4)
                                    }
                            Return message
                        End If
                    End Using

                    Await connection.CloseAsync().ConfigureAwait(False)
                End Using
            Catch ex As Exception
                LogWithTimestamp($"Error retrieving last message for user {userName}: {ex.Message}")
            End Try

            Return Nothing
        End Function

        ''' <summary>
        ''' Logs a message to the console with the standard time format.
        ''' </summary>
        ''' <param name="message">The message to log.</param>
        Private Shared Sub LogWithTimestamp(message As String)
            Logger.WriteLogToConsole(message)
        End Sub

#Region " IDisposable "

        ''' <summary>
        ''' Releases all resources used by the object.
        ''' </summary>
        ''' <param name="disposing">
        ''' <b>true</b> to release both managed and unmanaged resources; <b>false</b> to release only unmanaged resources.
        ''' </param>
        Private Sub Dispose(disposing As Boolean)
            If Not _isDisposed Then
                If disposing Then
                    ' Managed resources can be cleaned up here if needed.
                    ' Handled naturally by .NET without forced GC pauses.
                End If
            End If

            _isDisposed = True
        End Sub

        ''' <summary>
        ''' Releases all resources used by the object.
        ''' </summary>
        ''' <remarks>
        ''' This method should be called when the object is no longer needed.
        ''' </remarks>
        Public Sub Dispose() Implements IDisposable.Dispose
            Dispose(True)
        End Sub

#End Region ' IDisposable

    End Class
End Namespace
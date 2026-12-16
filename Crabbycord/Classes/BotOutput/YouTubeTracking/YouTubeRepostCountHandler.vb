Namespace Classes.BotOutput.YouTubeTracking

    ''' <summary>
    ''' Handles operations related to tracking the repost count of YouTube URLs.
    ''' </summary>
    Friend Class YouTubeRepostCountHandler
        Implements IDisposable

        ''' <summary>
        ''' SQL query to check the existence of a user in the RepostedCounts table.
        ''' This query counts the number of records with the specified username.
        ''' </summary>
        Private Const UserExistsQueryCommandText As String = "SELECT COUNT(*) FROM RepostedCounts WHERE Username = @Username"

        ''' <summary>
        ''' Indicates whether the object has been disposed.
        ''' </summary>
        Private _isDisposed As Boolean

        ''' <summary>
        ''' Represents the connection string used for the SQLite database.
        ''' </summary>
        Private Shared ReadOnly ConnectionString As String = $"Data Source={GetDatabaseYouTubeUrlRepostedCountPath};Version=3;"

        ''' <summary>
        ''' The username associated with the repost count.
        ''' </summary>
        Private ReadOnly _username As String

        ''' <summary>
        ''' Initializes a new instance of the <see cref="YouTubeRepostCountHandler"/> class with the specified username.
        ''' </summary>
        ''' <param name="username">The username for which to track the repost count.</param>
        Public Sub New(username As String)
            _username = username
        End Sub

        ''' <summary>
        ''' Checks if the specified username exists in the RepostedCounts table.
        ''' </summary>
        ''' <returns>A task that represents the asynchronous operation. The task result is <b>true</b> if the username exists; otherwise, <b>false</b>.</returns>
        ''' <remarks>
        ''' This method leverages the <see cref="ExecuteUserExistenceQueryAsync"/> method to query the database. 
        ''' It returns <b>true</b> if the username is found in the table and <b>false</b> otherwise. 
        ''' Although <see cref="GetRepostCountAsync"/> could be used to check existence by looking for a non-zero repost count,
        ''' a dedicated method for existence checks is preferable for clarity and efficiency.
        ''' </remarks>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking methods.")>
        Friend Async Function IsUserExistsAsync() As Task(Of Boolean)
            Try
                Return Await ExecuteUserExistenceQueryAsync(_username)
            Catch ex As Exception
                Logger.WriteErrorToConsole($"User existence check failure: {_username}", ex)
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Executes the query to check if a user exists in the RepostedCounts table.
        ''' </summary>
        ''' <param name="username">The username to check for existence.</param>
        ''' <returns>A task that represents the asynchronous operation. The task result is <b>true</b> if the username exists; otherwise, <b>false</b>.</returns>
        Private Shared Async Function ExecuteUserExistenceQueryAsync(username As String) As Task(Of Boolean)
            Dim success As Boolean = Await CheckDatabaseExistenceAsync()

            If success Then
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync()

                    Using command As New SQLiteCommand(UserExistsQueryCommandText, connection)
                        command.Parameters.AddWithValue("@Username", username)
                        Dim count = Convert.ToInt32(Await command.ExecuteScalarAsync())
                        Return count > 0
                    End Using
                End Using
            End If

            Return False
        End Function

        ''' <summary>
        ''' Inserts or updates the repost count for the specified username in the database.
        ''' </summary>
        ''' <returns>A task that represents the asynchronous operation.</returns>
        Friend Async Function InsertOrUpdateRepostCountAsync() As Task
            Dim success As Boolean = Await CheckDatabaseExistenceAsync()

            If success Then
                Try
                    Using connection As New SQLiteConnection(ConnectionString)
                        Await connection.OpenAsync()

                        Dim userExists = Await UserExistsInDatabaseAsync(connection, _username)
                        If userExists Then
                            Await UpdateRepostCountAsync(connection, _username)
                        Else
                            Await InsertRepostCountAsync(connection, _username)
                        End If

                        Await connection.CloseAsync()
                    End Using
                Catch ex As Exception
                    Logger.WriteErrorToConsole($"Repost count update failure: {_username}", ex)
                End Try
            End If
        End Function

        ''' <summary>
        ''' Checks if a user exists in the database.
        ''' </summary>
        ''' <param name="connection">The SQLite connection.</param>
        ''' <param name="username">The username to check.</param>
        ''' <returns>A task that represents the asynchronous operation. The task result contains a boolean indicating whether the user exists in the database.</returns>
        Private Shared Async Function UserExistsInDatabaseAsync(connection As SQLiteConnection, username As String) As Task(Of Boolean)
            Using command As New SQLiteCommand(UserExistsQueryCommandText, connection)
                command.Parameters.AddWithValue("@Username", username)
                Dim count As Long = Convert.ToInt64(Await command.ExecuteScalarAsync())
                Return count > 0
            End Using
        End Function

        ''' <summary>
        ''' Updates the repost count for a user in the database.
        ''' </summary>
        ''' <param name="connection">The SQLite connection.</param>
        ''' <param name="username">The username to update the repost count for.</param>
        ''' <returns>A task that represents the asynchronous operation.</returns>
        Private Shared Async Function UpdateRepostCountAsync(connection As SQLiteConnection, username As String) As Task
            Const commandText = "UPDATE RepostedCounts SET RepostedCount = RepostedCount + 1 WHERE Username = @Username"
            Using command As New SQLiteCommand(commandText, connection)
                command.Parameters.AddWithValue("@Username", username)
                Await command.ExecuteNonQueryAsync()
            End Using
        End Function

        ''' <summary>
        ''' Inserts a new record for a user in the database with a repost count of 2.
        ''' </summary>
        ''' <param name="connection">The SQLite connection.</param>
        ''' <param name="username">The username to insert a new record for.</param>
        ''' <returns>A task that represents the asynchronous operation.</returns>
        ''' <remarks>
        ''' This method inserts a new record into the RepostedCounts table with a repost count of 2.
        ''' The count starts at 2 because the first repost is considered as a standalone message indicating it is the user's first repost.
        ''' Subsequent reposts will be incremented from this initial value.
        ''' </remarks>
        Private Shared Async Function InsertRepostCountAsync(connection As SQLiteConnection, username As String) As Task
            Const commandText = "INSERT INTO RepostedCounts (Username, RepostedCount) VALUES (@Username, 2)"
            Using command As New SQLiteCommand(commandText, connection)
                command.Parameters.AddWithValue("@Username", username)
                Await command.ExecuteNonQueryAsync()
            End Using
        End Function

        ''' <summary>
        ''' Retrieves the repost count for a specified username from the database.
        ''' </summary>
        ''' <returns>A task that represents the asynchronous operation. The task result contains the repost count if found; otherwise, 0.</returns>
        Friend Async Function GetRepostCountAsync() As Task(Of Integer)
            Try
                Return Await ExecuteRepostCountQueryAsync(_username)
            Catch ex As Exception
                Logger.WriteErrorToConsole($"Repost count retrieval failure: {_username}", ex)
                Return 0
            End Try
        End Function

        ''' <summary>
        ''' Executes the repost count query asynchronously.
        ''' </summary>
        ''' <param name="username">The username to get the repost count for.</param>
        ''' <returns>A task that represents the asynchronous operation. The task result contains the repost count if found; otherwise, 0.</returns>
        Private Shared Async Function ExecuteRepostCountQueryAsync(username As String) As Task(Of Integer)
            Using connection As New SQLiteConnection(ConnectionString)
                Await connection.OpenAsync()

                Const commandText = "SELECT RepostedCount FROM RepostedCounts WHERE Username = @Username"
                Using command As New SQLiteCommand(commandText, connection)
                    command.Parameters.AddWithValue("@Username", username)
                    Dim result = Await command.ExecuteScalarAsync()
                    Return ParseRepostCount(result)
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Parses the repost count from the query result.
        ''' </summary>
        ''' <param name="result">The result of the repost count query.</param>
        ''' <returns>The repost count if it can be parsed; otherwise, 0.</returns>
        Private Shared Function ParseRepostCount(result As Object) As Integer
            Dim repostCount As Integer
            If result IsNot Nothing AndAlso Integer.TryParse(result.ToString(), repostCount) Then
                Return repostCount
            Else
                Return 0
            End If
        End Function

        ''' <summary>
        ''' Checks if the database file exists. If not, creates the database.
        ''' </summary>
        ''' <returns>True if the database exists or was successfully created; otherwise, false.</returns>
        Private Shared Async Function CheckDatabaseExistenceAsync() As Task(Of Boolean)
            If Not File.Exists(GetDatabaseYouTubeUrlRepostedCountPath()) Then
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
                        command.CommandText = "CREATE TABLE IF NOT EXISTS RepostedCounts (Username TEXT PRIMARY KEY, RepostedCount INTEGER)"
                        Await command.ExecuteNonQueryAsync()
                    End Using

                    Await connection.CloseAsync()
                End Using

                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function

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
                    ' SQLite connections/commands are already safely closed via their "Using" blocks.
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

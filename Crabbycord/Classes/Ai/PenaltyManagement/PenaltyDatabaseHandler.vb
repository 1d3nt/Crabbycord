Imports Crabbycord.Classes.Ai.PenaltyManagement.Classes
Imports System.Globalization

Namespace Classes.Ai.PenaltyManagement

    ''' <summary>
    ''' Stores AI penalties by guild and member in SQLite.
    ''' </summary>
    Friend MustInherit Class PenaltyDatabaseHandler

        ''' <summary>
        ''' Specifies the SQLite connection for the penalty database.
        ''' </summary>
        Private Shared ReadOnly ConnectionString As String = $"Data Source={GetDatabasePenaltyPath};Version=3;"

        ''' <summary>
        ''' Serializes first use while the database and table are created.
        ''' </summary>
        Private Shared ReadOnly CreationLock As New SemaphoreSlim(1, 1)

        ''' <summary>
        ''' Indicates whether the table has been checked during this run.
        ''' </summary>
        Private Shared _initialized As Boolean

        ''' <summary>
        ''' Ensures an existing file also contains the required table.
        ''' </summary>
        ''' <returns>A task that completes when storage is ready.</returns>
        ''' <exception cref="SQLiteException">SQLite cannot initialize the database.</exception>
        Private Shared Async Function CheckDatabaseExistenceAsync() As Task
            Await CreationLock.WaitAsync().ConfigureAwait(False)
            Try
                If Not _initialized OrElse Not File.Exists(GetDatabasePenaltyPath) Then
                    Await CreateDatabaseAsync().ConfigureAwait(False)
                    _initialized = True
                End If
            Finally
                CreationLock.Release()
            End Try
        End Function

        ''' <summary>
        ''' Creates the penalty database and its table without replacing saved penalties.
        ''' </summary>
        ''' <returns>A task representing table creation.</returns>
        ''' <exception cref="SQLiteException">The file cannot be opened or the table cannot be created.</exception>
        Private Shared Async Function CreateDatabaseAsync() As Task
            Const sql As String = "CREATE TABLE IF NOT EXISTS AiPenalties (" &
                "GuildId TEXT NOT NULL, UserId TEXT NOT NULL, UserName TEXT NOT NULL, StrikeCount INTEGER NOT NULL, " &
                "FirstStrikeUtc TEXT NOT NULL, LastStrikeUtc TEXT NOT NULL, BlacklistExpiresUtc TEXT, " &
                "BlacklistRoleId TEXT, PenaltyStatus TEXT NOT NULL, PRIMARY KEY (GuildId, UserId))"

            Using connection As New SQLiteConnection(ConnectionString)
                Await connection.OpenAsync().ConfigureAwait(False)
                Using command As New SQLiteCommand(sql, connection)
                    Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Loads a member and optionally applies one atomic change.
        ''' </summary>
        ''' <remarks>
        ''' The callback performs only local calculations. Discord operations run after commit.
        ''' Returning Nothing from the callback removes the row.
        ''' </remarks>
        ''' <param name="guildId">The Discord guild ID.</param>
        ''' <param name="userId">The Discord member ID.</param>
        ''' <param name="change">The record transformation, or Nothing for a read.</param>
        ''' <returns>The resulting record, or Nothing if no row remains.</returns>
        ''' <exception cref="SQLiteException">The database operation failed.</exception>
        Friend Shared Async Function AccessAsync(guildId As ULong, userId As ULong,
                                                 Optional change As Func(Of PenaltyRecord, PenaltyRecord) = Nothing) As Task(Of PenaltyRecord)
            Await CheckDatabaseExistenceAsync().ConfigureAwait(False)

            Using connection As New SQLiteConnection(ConnectionString)
                Await connection.OpenAsync().ConfigureAwait(False)

                If change Is Nothing Then
                    Return Await ReadAsync(connection, Nothing, guildId, userId).ConfigureAwait(False)
                End If

                Using transaction As SQLiteTransaction = connection.BeginTransaction(Data.IsolationLevel.Serializable)
                    Dim current = Await ReadAsync(connection, transaction, guildId, userId).ConfigureAwait(False)
                    Dim updated = change(current)
                    Await WriteAsync(connection, transaction, guildId, userId, updated).ConfigureAwait(False)
                    transaction.Commit()
                    Return updated
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Reads one penalty using its composite key.
        ''' </summary>
        ''' <param name="connection">The open database connection.</param>
        ''' <param name="transaction">The current write transaction, if any.</param>
        ''' <param name="guildId">The Discord guild ID.</param>
        ''' <param name="userId">The Discord member ID.</param>
        ''' <returns>The saved penalty or Nothing when absent.</returns>
        ''' <exception cref="FormatException">A saved timestamp or role ID is invalid.</exception>
        Private Shared Async Function ReadAsync(connection As SQLiteConnection, transaction As SQLiteTransaction,
                                               guildId As ULong, userId As ULong) As Task(Of PenaltyRecord)
            Const sql As String = "SELECT UserName, StrikeCount, FirstStrikeUtc, LastStrikeUtc, BlacklistExpiresUtc, BlacklistRoleId, PenaltyStatus " &
                                  "FROM AiPenalties WHERE GuildId = @GuildId AND UserId = @UserId"
            Using command As New SQLiteCommand(sql, connection, transaction)
                command.Parameters.AddWithValue("@GuildId", guildId.ToString(CultureInfo.InvariantCulture))
                command.Parameters.AddWithValue("@UserId", userId.ToString(CultureInfo.InvariantCulture))

                Using reader = Await command.ExecuteReaderAsync().ConfigureAwait(False)
                    If Not Await reader.ReadAsync().ConfigureAwait(False) Then
                        Return Nothing
                    End If

                    Dim record As New PenaltyRecord With {
                        .GuildId = guildId,
                        .UserId = userId,
                        .UserName = reader.GetString(0),
                        .StrikeCount = Convert.ToInt32(reader.GetValue(1), CultureInfo.InvariantCulture),
                        .FirstStrikeUtc = DateTimeOffset.ParseExact(reader.GetString(2), "O", CultureInfo.InvariantCulture),
                        .LastStrikeUtc = DateTimeOffset.ParseExact(reader.GetString(3), "O", CultureInfo.InvariantCulture),
                        .PenaltyStatus = reader.GetString(6)
                    }

                    If Not reader.IsDBNull(4) Then
                        record.BlacklistExpiresUtc = DateTimeOffset.ParseExact(reader.GetString(4), "O", CultureInfo.InvariantCulture)
                    End If

                    If Not reader.IsDBNull(5) Then
                        record.BlacklistRoleId = ULong.Parse(reader.GetString(5), CultureInfo.InvariantCulture)
                    End If

                    Return record
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Saves or deletes a penalty within the caller's transaction.
        ''' </summary>
        ''' <param name="connection">The open SQLite connection.</param>
        ''' <param name="transaction">The transaction protecting the read and write.</param>
        ''' <param name="guildId">The Discord guild ID.</param>
        ''' <param name="userId">The Discord member ID.</param>
        ''' <param name="record">The penalty to save, or Nothing to delete it.</param>
        ''' <returns>A task representing the write.</returns>
        ''' <exception cref="SQLiteException">The row could not be written.</exception>
        Private Shared Async Function WriteAsync(connection As SQLiteConnection, transaction As SQLiteTransaction,
                                                guildId As ULong, userId As ULong, record As PenaltyRecord) As Task
            Const deleteSql As String = "DELETE FROM AiPenalties WHERE GuildId = @GuildId AND UserId = @UserId"
            Const saveSql As String = "INSERT OR REPLACE INTO AiPenalties " &
                "(GuildId, UserId, UserName, StrikeCount, FirstStrikeUtc, LastStrikeUtc, BlacklistExpiresUtc, BlacklistRoleId, PenaltyStatus) " &
                "VALUES (@GuildId, @UserId, @UserName, @StrikeCount, @First, @Last, @Expires, @Role, @Status)"

            Using command As New SQLiteCommand(If(record Is Nothing, deleteSql, saveSql), connection, transaction)
                command.Parameters.AddWithValue("@GuildId", guildId.ToString(CultureInfo.InvariantCulture))
                command.Parameters.AddWithValue("@UserId", userId.ToString(CultureInfo.InvariantCulture))

                If record IsNot Nothing Then
                    command.Parameters.AddWithValue("@UserName", record.UserName)
                    command.Parameters.AddWithValue("@StrikeCount", record.StrikeCount)
                    command.Parameters.AddWithValue("@First", record.FirstStrikeUtc.ToString("O", CultureInfo.InvariantCulture))
                    command.Parameters.AddWithValue("@Last", record.LastStrikeUtc.ToString("O", CultureInfo.InvariantCulture))
                    command.Parameters.AddWithValue("@Expires", If(CObj(record.BlacklistExpiresUtc?.ToString("O", CultureInfo.InvariantCulture)), DBNull.Value))
                    command.Parameters.AddWithValue("@Role", If(CObj(record.BlacklistRoleId?.ToString(CultureInfo.InvariantCulture)), DBNull.Value))
                    command.Parameters.AddWithValue("@Status", record.PenaltyStatus)
                End If

                Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
            End Using
        End Function

        ''' <summary>
        ''' Finds penalties needing a role change or expiry check in one guild.
        ''' </summary>
        ''' <param name="guildId">The available Discord guild.</param>
        ''' <returns>Member IDs to reconcile after closing the reader.</returns>
        ''' <exception cref="SQLiteException">The saved penalties could not be queried.</exception>
        Friend Shared Async Function GetPendingIdsAsync(guildId As ULong) As Task(Of List(Of ULong))
            Const sql As String = "SELECT UserId FROM AiPenalties WHERE GuildId = @GuildId AND BlacklistExpiresUtc IS NOT NULL " &
                                  "AND (PenaltyStatus NOT IN ('Active', 'External') OR BlacklistExpiresUtc <= @Now)"
            Dim ids As New List(Of ULong)
            Await CheckDatabaseExistenceAsync().ConfigureAwait(False)

            Using connection As New SQLiteConnection(ConnectionString)
                Await connection.OpenAsync().ConfigureAwait(False)
                Using command As New SQLiteCommand(sql, connection)
                    command.Parameters.AddWithValue("@GuildId", guildId.ToString(CultureInfo.InvariantCulture))
                    command.Parameters.AddWithValue("@Now", DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture))

                    Using reader = Await command.ExecuteReaderAsync().ConfigureAwait(False)
                        While Await reader.ReadAsync().ConfigureAwait(False)
                            ids.Add(ULong.Parse(reader.GetString(0), CultureInfo.InvariantCulture))
                        End While
                    End Using
                End Using
            End Using

            Return ids
        End Function
    End Class
End Namespace

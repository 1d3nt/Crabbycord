Imports System.Globalization
Imports Crabbycord.Classes.BotOutput.BirthdaysHandler.Classes

Namespace Classes.BotOutput.BirthdaysHandler

    ''' <summary>
    ''' Stores one birthday per Discord user and retrieves birthdays by month and day.
    ''' </summary>
    Friend MustInherit Class BirthdayDatabaseHandler

        ''' <summary>
        ''' Specifies the SQLite connection for the existing birthday records file.
        ''' </summary>
        Private Shared ReadOnly ConnectionString As String = $"Data Source={GetDatabaseBirthdayPath};Version=3;"

        ''' <summary>
        ''' Checks that the open database contains the Birthdays table.
        ''' </summary>
        ''' <param name="connection">The open birthday database connection.</param>
        ''' <returns>A task that completes when the table is available.</returns>
        ''' <exception cref="SQLiteException">SQLite could not open or update the birthday database.</exception>
        ''' <remarks>
        ''' Opening the SQLite connection creates a missing file. An existing file may still lack its table.
        ''' </remarks>
        Private Shared Async Function CheckDatabaseExistenceAsync(connection As SQLiteConnection) As Task
            Const sql = "SELECT 1 FROM sqlite_master WHERE type = 'table' AND name = 'Birthdays' COLLATE NOCASE"

            Using command As New SQLiteCommand(sql, connection)
                Dim result = Await command.ExecuteScalarAsync().ConfigureAwait(False)

                If result IsNot Nothing Then
                    Return
                End If
            End Using

            Await CreateDatabaseAsync(connection).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Initializes the birthday schema without changing existing records.
        ''' </summary>
        ''' <param name="connection">The open SQLite connection.</param>
        ''' <returns>A task representing table creation.</returns>
        ''' <exception cref="SQLiteException">SQLite could not open or update the birthday database.</exception>
        Private Shared Async Function CreateDatabaseAsync(connection As SQLiteConnection) As Task
            Const sql = "CREATE TABLE IF NOT EXISTS Birthdays (UserId TEXT NOT NULL PRIMARY KEY, UserName TEXT NOT NULL, BirthDate TEXT NOT NULL)"

            Using command As New SQLiteCommand(sql, connection)
                Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
            End Using
        End Function

        ''' <summary>
        ''' Saves a birthday only when the user has no existing record.
        ''' </summary>
        ''' <param name="userId">The Discord account ID.</param>
        ''' <param name="userName">The display name at registration.</param>
        ''' <param name="birthDate">The validated date of birth.</param>
        ''' <returns>True if inserted, or False if the user already has a birthday.</returns>
        ''' <exception cref="SQLiteException">SQLite could not open or update the birthday database.</exception>
        ''' <remarks>
        ''' The date is stored in invariant yyyy-MM-dd format for month and day queries.
        ''' </remarks>
        Friend Shared Async Function AddBirthdayAsync(userId As ULong, userName As String, birthDate As Date) As Task(Of Boolean)
            Const sql = "INSERT INTO Birthdays (UserId, UserName, BirthDate) VALUES (@UserId, @UserName, @BirthDate) ON CONFLICT(UserId) DO NOTHING"

            Using connection As New SQLiteConnection(ConnectionString)
                Await connection.OpenAsync().ConfigureAwait(False)
                Await CheckDatabaseExistenceAsync(connection).ConfigureAwait(False)

                Using command As New SQLiteCommand(sql, connection)
                    command.Parameters.AddWithValue("@UserId", userId.ToString(CultureInfo.InvariantCulture))
                    command.Parameters.AddWithValue("@UserName", userName)
                    command.Parameters.AddWithValue("@BirthDate", birthDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))

                    Return Await command.ExecuteNonQueryAsync().ConfigureAwait(False) = 1
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Deletes the birthday belonging to one Discord account.
        ''' </summary>
        ''' <param name="userId">The account whose record should be removed.</param>
        ''' <returns>True if a row was removed, otherwise False.</returns>
        ''' <exception cref="SQLiteException">SQLite could not open or update the birthday database.</exception>
        Friend Shared Async Function DeleteBirthdayAsync(userId As ULong) As Task(Of Boolean)
            Const sql = "DELETE FROM Birthdays WHERE UserId = @UserId"

            Using connection As New SQLiteConnection(ConnectionString)
                Await connection.OpenAsync().ConfigureAwait(False)
                Await CheckDatabaseExistenceAsync(connection).ConfigureAwait(False)

                Using command As New SQLiteCommand(sql, connection)
                    command.Parameters.AddWithValue("@UserId", userId.ToString(CultureInfo.InvariantCulture))

                    Return Await command.ExecuteNonQueryAsync().ConfigureAwait(False) = 1
                End Using
            End Using
        End Function

        ''' <summary>
        ''' Finds users whose saved birthday matches a calendar date.
        ''' </summary>
        ''' <param name="birthdayDate">The UK date whose month and day should match.</param>
        ''' <returns>Matching Discord user IDs ordered by saved name and ID.</returns>
        ''' <exception cref="SQLiteException">SQLite could not read the birthday database.</exception>
        ''' <exception cref="FormatException">A saved birthday or user ID is invalid.</exception>
        Friend Shared Async Function GetBirthdayUserIdsAsync(birthdayDate As Date) As Task(Of List(Of ULong))
            Const sql = "SELECT UserId FROM Birthdays WHERE substr(BirthDate, 6) = @MonthAndDay ORDER BY UserName, UserId"
            Dim userIds As New List(Of ULong)

            Using connection As New SQLiteConnection(ConnectionString)
                Await connection.OpenAsync().ConfigureAwait(False)
                Await CheckDatabaseExistenceAsync(connection).ConfigureAwait(False)

                Using command As New SQLiteCommand(sql, connection)
                    command.Parameters.AddWithValue("@MonthAndDay", birthdayDate.ToString("MM-dd", CultureInfo.InvariantCulture))

                    Using reader = Await command.ExecuteReaderAsync().ConfigureAwait(False)
                        While Await reader.ReadAsync().ConfigureAwait(False)
                            userIds.Add(ULong.Parse(reader.GetString(0), CultureInfo.InvariantCulture))
                        End While
                    End Using
                End Using
            End Using

            Return userIds
        End Function

        ''' <summary>
        ''' Reads the recurring birthday dates for all saved users.
        ''' </summary>
        ''' <returns>The user IDs, months and days used by the birthday list.</returns>
        ''' <exception cref="SQLiteException">SQLite could not read the birthday database.</exception>
        ''' <exception cref="FormatException">A saved birthday or user ID is invalid.</exception>
        Friend Shared Async Function GetBirthdayDatesAsync() As Task(Of List(Of BirthdayRecord))
            Const sql = "SELECT UserId, substr(BirthDate, 6, 2), substr(BirthDate, 9, 2) FROM Birthdays"
            Dim birthdays As New List(Of BirthdayRecord)

            Using connection As New SQLiteConnection(ConnectionString)
                Await connection.OpenAsync().ConfigureAwait(False)
                Await CheckDatabaseExistenceAsync(connection).ConfigureAwait(False)

                Using command As New SQLiteCommand(sql, connection)
                    Using reader = Await command.ExecuteReaderAsync().ConfigureAwait(False)
                        While Await reader.ReadAsync().ConfigureAwait(False)
                            birthdays.Add(New BirthdayRecord With {
                                .UserId = ULong.Parse(reader.GetString(0), CultureInfo.InvariantCulture),
                                .Month = Integer.Parse(reader.GetString(1), CultureInfo.InvariantCulture),
                                .Day = Integer.Parse(reader.GetString(2), CultureInfo.InvariantCulture)
                            })
                        End While
                    End Using
                End Using
            End Using

            Return birthdays
        End Function
    End Class
End Namespace

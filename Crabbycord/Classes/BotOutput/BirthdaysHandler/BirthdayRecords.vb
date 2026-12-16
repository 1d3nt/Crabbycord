Imports System.Globalization

Namespace Classes.BotOutput.BirthdaysHandler

    ''' <summary>
    ''' Stores one birthday per Discord user and retrieves birthdays by month and day.
    ''' </summary>
    Friend MustInherit Class BirthdayRecords

        Private Shared ReadOnly ConnectionString As String = $"Data Source={GetDatabaseBirthdayPath};Version=3;"

        Private Shared Async Function CreateTableAsync(connection As SQLiteConnection) As Task
            Const sql = "CREATE TABLE IF NOT EXISTS Birthdays (UserId TEXT NOT NULL PRIMARY KEY, UserName TEXT NOT NULL, BirthDate TEXT NOT NULL)"

            Using command As New SQLiteCommand(sql, connection)
                Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
            End Using
        End Function

        Friend Shared Async Function AddBirthdayAsync(userId As ULong, userName As String, birthDate As Date) As Task(Of Boolean)
            Const sql = "INSERT INTO Birthdays (UserId, UserName, BirthDate) VALUES (@UserId, @UserName, @BirthDate) ON CONFLICT(UserId) DO NOTHING"

            Using connection As New SQLiteConnection(ConnectionString)
                Await connection.OpenAsync().ConfigureAwait(False)
                Await CreateTableAsync(connection).ConfigureAwait(False)

                Using command As New SQLiteCommand(sql, connection)
                    command.Parameters.AddWithValue("@UserId", userId.ToString(CultureInfo.InvariantCulture))
                    command.Parameters.AddWithValue("@UserName", userName)
                    command.Parameters.AddWithValue("@BirthDate", birthDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
                    Return Await command.ExecuteNonQueryAsync().ConfigureAwait(False) = 1
                End Using
            End Using
        End Function

        Friend Shared Async Function DeleteBirthdayAsync(userId As ULong) As Task(Of Boolean)
            Const sql = "DELETE FROM Birthdays WHERE UserId = @UserId"

            Using connection As New SQLiteConnection(ConnectionString)
                Await connection.OpenAsync().ConfigureAwait(False)
                Await CreateTableAsync(connection).ConfigureAwait(False)

                Using command As New SQLiteCommand(sql, connection)
                    command.Parameters.AddWithValue("@UserId", userId.ToString(CultureInfo.InvariantCulture))
                    Return Await command.ExecuteNonQueryAsync().ConfigureAwait(False) = 1
                End Using
            End Using
        End Function

        Friend Shared Async Function GetBirthdayUserIdsAsync(birthdayDate As Date) As Task(Of List(Of ULong))
            Const sql = "SELECT UserId FROM Birthdays WHERE substr(BirthDate, 6) = @MonthAndDay ORDER BY UserName, UserId"
            Dim userIds As New List(Of ULong)

            Using connection As New SQLiteConnection(ConnectionString)
                Await connection.OpenAsync().ConfigureAwait(False)
                Await CreateTableAsync(connection).ConfigureAwait(False)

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
        ''' Reads the saved birthday month and day for each user.
        ''' </summary>
        ''' <returns>The user IDs and recurring birthday dates.</returns>
        Friend Shared Async Function GetBirthdayDatesAsync() As Task(Of List(Of (UserId As ULong, Month As Integer, Day As Integer)))
            Const sql = "SELECT UserId, substr(BirthDate, 6, 2), substr(BirthDate, 9, 2) FROM Birthdays"
            Dim birthdays As New List(Of (UserId As ULong, Month As Integer, Day As Integer))

            Using connection As New SQLiteConnection(ConnectionString)
                Await connection.OpenAsync().ConfigureAwait(False)
                Await CreateTableAsync(connection).ConfigureAwait(False)

                Using command As New SQLiteCommand(sql, connection)
                    Using reader = Await command.ExecuteReaderAsync().ConfigureAwait(False)
                        While Await reader.ReadAsync().ConfigureAwait(False)
                            birthdays.Add((ULong.Parse(reader.GetString(0), CultureInfo.InvariantCulture),
                                           Integer.Parse(reader.GetString(1), CultureInfo.InvariantCulture),
                                           Integer.Parse(reader.GetString(2), CultureInfo.InvariantCulture)))
                        End While
                    End Using
                End Using
            End Using

            Return birthdays
        End Function
    End Class
End Namespace

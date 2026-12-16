Imports Crabbycord.Classes.BotOutput.UserStatsHandler.Classes

Namespace Classes.BotOutput.UserStatsHandler

    ''' <summary>
    ''' Provides functionality for managing and storing user statistics.
    ''' </summary>
    ''' <remarks>
    ''' This class implements the <see cref="IDisposable"/> interface to ensure proper resource cleanup.
    ''' Use this class to handle user statistics storage operations safely and efficiently.
    ''' </remarks>
    Friend Class UserStatsStorageService
        Implements IDisposable

        ''' <summary>
        ''' Indicates whether the object has been disposed.
        ''' </summary>
        Private _isDisposed As Boolean

        ''' <summary>
        ''' Represents the connection string used for the SQLite database.
        ''' </summary>
        Private Shared ReadOnly ConnectionString As String = $"Data Source={GetDatabaseUserStatsPath};Version=3;"

        ''' <summary>
        ''' Represents the Discord interaction data associated with this instance.
        ''' </summary>
        Private ReadOnly _discordInteractionData As BotInteractionContext

        ''' <summary>
        ''' Initializes a new instance of the <see cref="UserStatsStorageService"/> class.
        ''' </summary>
        ''' <param name="interactionData">The Discord interaction data to be associated with this instance.</param>
        Public Sub New(interactionData As BotInteractionContext)
            _discordInteractionData = interactionData
        End Sub

        ''' <summary>
        ''' Asynchronously inserts or updates daily user messaging statistics in the database.
        ''' </summary>
        ''' <returns>
        ''' A task that represents the asynchronous operation.
        ''' </returns>
        ''' <remarks>
        ''' This method first verifies the existence of the statistics database. If the database is available, 
        ''' it generates a new <see cref="UserStatsHandler.Classes.UserStatsData"/> object holding the tracking metrics, logs or updates 
        ''' the data records accordingly, and proceeds with post-storage processing.
        ''' </remarks>
        Friend Async Function InsertMessageIntoDatabaseAsync() As Task
            Dim success = Await CheckDatabaseExistenceAsync()
            If success Then
                Dim stats = Await CreateStatsData()
                If stats IsNot Nothing Then
                    Await InsertMessageAsync(stats)
                Else
                    Const errorMessage = "Error: Could not create message data."
                    Dim discordChannel = _discordInteractionData.Channel
                    Await MessageSender.SendMessageToChannelAsync("UserStatsStorageService", discordChannel, errorMessage)
                End If
            End If
        End Function

        ''' <summary>
        ''' Checks if the database file exists. If not, creates the database.
        ''' </summary>
        ''' <returns>True if the database exists or was successfully created; otherwise, false.</returns>
        Private Shared Async Function CheckDatabaseExistenceAsync() As Task(Of Boolean)
            If Not File.Exists(GetDatabaseUserStatsPath) Then
                Dim success As Boolean = Await CreateDatabaseAsync()

                If Not success Then
                    Throw New Exception("Failed to create database.")
                End If
            End If

            Return True
        End Function

        ''' <summary>
        ''' Creates the user statistics database and the necessary metrics table if they do not exist.
        ''' </summary>
        ''' <returns>True if the database and table were successfully created; otherwise, false.</returns>
        Private Shared Async Function CreateDatabaseAsync() As Task(Of Boolean)
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync()

                    Using command As New SQLiteCommand(connection)
                        command.CommandText = "CREATE TABLE IF NOT EXISTS UserStats (" &
                                              "UserId TEXT, " &
                                              "Username TEXT, " &
                                              "WordCount INTEGER, " &
                                              "CharacterCount INTEGER, " &
                                              "MessageCount INTEGER, " &
                                              "Date TEXT, " &
                                              "PRIMARY KEY (UserId, Date))"
                        Await command.ExecuteNonQueryAsync()

                        command.CommandText = "PRAGMA table_info(UserStats);"
                        Dim columnExists = False
                        Using reader = Await command.ExecuteReaderAsync()
                            While Await reader.ReadAsync()
                                If reader("name").ToString() = "WeeklyKey" Then
                                    columnExists = True
                                    Exit While
                                End If
                            End While
                        End Using

                        If Not columnExists Then
                            command.CommandText = "ALTER TABLE UserStats ADD COLUMN WeeklyKey TEXT;"
                            Await command.ExecuteNonQueryAsync()

                            command.CommandText = "UPDATE UserStats SET WeeklyKey = Date WHERE WeeklyKey IS NULL;"
                            Await command.ExecuteNonQueryAsync()
                        End If
                    End Using

                    Await connection.CloseAsync()
                End Using

                Return True
            Catch ex As Exception
                Logger.WriteErrorToConsole("Database creation failure", ex)
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Generates the calculated user statistics data from the current interaction context.
        ''' </summary>
        ''' <returns>
        ''' A task that represents the asynchronous operation. The task result contains a 
        ''' <see cref="UserStatsData"/> object holding the metrics for the user's message.
        ''' </returns>
        Private Function CreateStatsData() As Task(Of UserStatsData)
            Dim messageContent As String = _discordInteractionData.Message
            Dim today As Date = Date.Today

            ' 1. Calculate today's real exact date string
            Dim todayDateString As String = today.ToString("dd MMM yyyy", Globalization.CultureInfo.InvariantCulture)

            ' 2. Calculate Monday's date string for weekly tracking groups
            Dim daysSinceMonday As Integer = If(today.DayOfWeek = DayOfWeek.Sunday, 6, today.DayOfWeek - DayOfWeek.Monday)
            Dim weekStartDate As String = today.AddDays(-daysSinceMonday).ToString("dd MMM yyyy", Globalization.CultureInfo.InvariantCulture)

            Dim statsData As UserStatsData = CreateUserStatsData(messageContent, todayDateString, weekStartDate)
            Return Task.FromResult(statsData)
        End Function

        ''' <summary>
        ''' Creates a new <see cref="UserStatsData"/> object populated with calculated message metrics and user information.
        ''' </summary>
        ''' <param name="messageContent">The raw content of the Discord message to be analyzed.</param>
        ''' <param name="targetDateString">The formatted date string representing the specific daily tracking date.</param>
        ''' <param name="weekStartDateString">The formatted date string representing the start of the tracking week.</param>
        ''' <returns>
        ''' A populated <see cref="UserStatsData"/> object containing the calculated stats ready for database storage.
        ''' </returns>
        Private Function CreateUserStatsData(messageContent As String, targetDateString As String, weekStartDateString As String) As UserStatsData
            Dim wordCount As Integer = CalculateWordCount(messageContent)
            Dim characterCount As Integer = If(messageContent IsNot Nothing, messageContent.Length, 0)

            Return New UserStatsData With {
                 .UserId = _discordInteractionData.Member.Id,
                 .Username = _discordInteractionData.Member.Username,
                 .WordCount = wordCount,
                 .CharacterCount = characterCount,
                 .MessageCount = 1,
                 .Date = targetDateString,        ' Individual Day Row Identifier
                 .WeeklyKey = weekStartDateString  ' Group Weekly Identifier
                }
        End Function

        ''' <summary>
        ''' Calculates the total number of words present within a given string.
        ''' </summary>
        ''' <param name="text">The string content to analyze.</param>
        ''' <returns>The total number of words parsed from the string.</returns>
        Private Shared Function CalculateWordCount(text As String) As Integer
            If String.IsNullOrWhiteSpace(text) Then
                Return 0
            End If

            Dim separators = New Char() {" "c, ControlChars.Tab, ControlChars.Cr, ControlChars.Lf}
            Dim words As String() = text.Split(separators, StringSplitOptions.RemoveEmptyEntries)
            Return words.Length
        End Function

        ''' <summary>
        ''' Asynchronously inserts a new user statistics record or updates an existing record's metrics.
        ''' </summary>
        ''' <param name="stats">The user statistics data containing the metrics to record.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Private Shared Async Function InsertMessageAsync(stats As UserStatsData) As Task
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync()

                    Const commandText = "INSERT INTO UserStats (UserId, Username, WordCount, CharacterCount, MessageCount, Date, WeeklyKey) " &
                                        "VALUES (@UserId, @Username, @WordCount, @CharacterCount, @MessageCount, @Date, @WeeklyKey) " &
                                        "ON CONFLICT(UserId, Date) DO UPDATE SET " &
                                        "Username = excluded.Username, " &
                                        "WordCount = WordCount + excluded.WordCount, " &
                                        "CharacterCount = CharacterCount + excluded.CharacterCount, " &
                                        "MessageCount = MessageCount + excluded.MessageCount, " &
                                        "WeeklyKey = excluded.WeeklyKey"

                    Using command As New SQLiteCommand(commandText, connection)
                        command.Parameters.AddWithValue("@UserId", stats.UserId.ToString())
                        command.Parameters.AddWithValue("@Username", stats.Username)
                        command.Parameters.AddWithValue("@WordCount", stats.WordCount)
                        command.Parameters.AddWithValue("@CharacterCount", stats.CharacterCount)
                        command.Parameters.AddWithValue("@MessageCount", stats.MessageCount)
                        command.Parameters.AddWithValue("@Date", stats.Date)
                        command.Parameters.AddWithValue("@WeeklyKey", stats.WeeklyKey)

                        Await command.ExecuteNonQueryAsync()
                        Await connection.CloseAsync()
                    End Using
                End Using
            Catch ex As Exception
                Logger.WriteErrorToConsole("User stats processing failure", ex)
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
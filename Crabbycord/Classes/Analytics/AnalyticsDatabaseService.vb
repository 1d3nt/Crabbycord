Imports Crabbycord.Classes.Analytics.Classes

Namespace Classes.Analytics

    ''' <summary>
    ''' Provides functionality for managing and storing user analytics statistics.
    ''' </summary>
    Friend Class AnalyticsDatabaseService
        Implements IDisposable

        ''' <summary>
        ''' Indicates whether the object has been disposed.
        ''' </summary>
        Private _isDisposed As Boolean

        ''' <summary>
        ''' Represents the connection string used for the Analytics SQLite database.
        ''' </summary>
        Private Shared ReadOnly ConnectionString As String = $"Data Source={GetDatabaseAnalyticsPath};Version=3;"

        ''' <summary>
        ''' Represents the Discord interaction data associated with this instance.
        ''' </summary>
        Private ReadOnly _discordInteractionData As BotInteractionContext

        ''' <summary>
        ''' Contains the set of User IDs excluded from being recorded in the LoserStats database.
        ''' </summary>
        Private Shared ReadOnly WhitelistedUserIds As New HashSet(Of String) From {
                "269363213878034432", ' gbung
                "403849489812684811"  ' me first (ident)
            }

        ''' <summary>
        ''' Initializes a new instance of the <see cref="AnalyticsDatabaseService"/> class.
        ''' </summary>
        ''' <param name="interactionData">The Discord interaction data to be associated with this instance.</param>
        Public Sub New(interactionData As BotInteractionContext)
            _discordInteractionData = interactionData
        End Sub

        ''' <summary>
        ''' Asynchronously inserts a collection of user link statistics into the database.
        ''' </summary>
        ''' <param name="linkStatsList">The list of <see cref="Classes.UserLinkStats"/> to be recorded.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Friend Async Function InsertLinkStatsIntoDatabaseAsync(linkStatsList As List(Of UserLinkStats)) As Task
            If linkStatsList Is Nothing OrElse linkStatsList.Count = 0 Then Return

            Dim success As Boolean = Await CheckDatabaseExistenceAsync().ConfigureAwait(False)
            If success Then
                Await InsertLinkStatsAsync(linkStatsList).ConfigureAwait(False)
            Else
                Const errorMessage = "Error: Could not verify analytics database existence for link stats."
                Dim discordChannel = _discordInteractionData.Channel
                Await MessageSender.SendMessageToChannelAsync("AnalyticsDatabaseService", discordChannel, errorMessage).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Asynchronously inserts a collection of user emoji statistics into the database.
        ''' </summary>
        ''' <param name="emojiStatsList">The list of <see cref="UserEmojiStats"/> to be recorded.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Friend Async Function InsertEmojiStatsIntoDatabaseAsync(emojiStatsList As List(Of UserEmojiStats)) As Task
            If emojiStatsList Is Nothing OrElse emojiStatsList.Count = 0 Then Return

            Dim success As Boolean = Await CheckDatabaseExistenceAsync().ConfigureAwait(False)
            If success Then
                Await InsertEmojiStatsAsync(emojiStatsList).ConfigureAwait(False)
            Else
                Const errorMessage = "Error: Could not verify analytics database existence for emoji stats."
                Dim discordChannel = _discordInteractionData.Channel
                Await MessageSender.SendMessageToChannelAsync("AnalyticsDatabaseService", discordChannel, errorMessage).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Asynchronously inserts a collection of user quote statistics into the database.
        ''' </summary>
        ''' <param name="quoteStatsList">The list of <see cref="UserQuoteStats"/> to be recorded.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Friend Async Function InsertQuoteStatsIntoDatabaseAsync(quoteStatsList As List(Of UserQuoteStats)) As Task
            If quoteStatsList Is Nothing OrElse quoteStatsList.Count = 0 Then Return

            Dim success As Boolean = Await CheckDatabaseExistenceAsync().ConfigureAwait(False)
            If success Then
                Await InsertQuoteStatsAsync(quoteStatsList).ConfigureAwait(False)
            Else
                Const errorMessage = "Error: Could not verify analytics database existence for quote stats."
                Dim discordChannel = _discordInteractionData.Channel
                Await MessageSender.SendMessageToChannelAsync("AnalyticsDatabaseService", discordChannel, errorMessage).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Asynchronously inserts a collection of user reaction statistics into the database.
        ''' </summary>
        ''' <param name="reactionStatsList">The list of <see cref="UserEmojiStats"/> reactions to be recorded.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Friend Async Function InsertReactionStatsIntoDatabaseAsync(reactionStatsList As List(Of UserEmojiStats)) As Task
            If reactionStatsList Is Nothing OrElse reactionStatsList.Count = 0 Then Return

            Dim success As Boolean = Await CheckDatabaseExistenceAsync().ConfigureAwait(False)
            If success Then
                Await InsertReactionStatsAsync(reactionStatsList).ConfigureAwait(False)
            Else
                Const errorMessage = "Error: Could not verify analytics database existence for reaction stats."
                Dim discordChannel = _discordInteractionData.Channel
                Await MessageSender.SendMessageToChannelAsync("AnalyticsDatabaseService", discordChannel, errorMessage).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Asynchronously inserts or updates user loser statistics in the database.
        ''' </summary>
        ''' <param name="loserStats">The <see cref="UserLoserStats"/> record to be recorded.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Friend Async Function InsertLoserStatsIntoDatabaseAsync(loserStats As UserLoserStats) As Task
            If loserStats Is Nothing Then Return

            If Await IsWhitelistedAndNotifyAsync(loserStats.UserId.ToString()).ConfigureAwait(False) Then
                Return
            End If

            Dim success As Boolean = Await CheckDatabaseExistenceAsync().ConfigureAwait(False)
            If success Then
                Await InsertLoserStatsAsync(loserStats).ConfigureAwait(False)
            Else
                Const errorMessage = "Error: Could not verify analytics database existence for loser stats."
                Dim discordChannel = _discordInteractionData.Channel
                Await MessageSender.SendMessageToChannelAsync("AnalyticsDatabaseService", discordChannel, errorMessage).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Checks if the database file exists. If not, creates the database and required tables.
        ''' </summary>
        Private Shared Async Function CheckDatabaseExistenceAsync() As Task(Of Boolean)
            If Not File.Exists(GetDatabaseAnalyticsPath) Then
                Dim success As Boolean = Await CreateDatabaseAsync().ConfigureAwait(False)
                If Not success Then
                    Throw New Exception("Failed to create analytics database.")
                End If
            End If
            Return True
        End Function

#Region " Whitelist Management "

        ''' <summary>
        ''' Checks whether a user is whitelisted, and sends a DM notification if they are excluded.
        ''' </summary>
        ''' <param name="userId">The Discord User ID to check.</param>
        ''' <returns>True if the user is whitelisted; otherwise, false.</returns>
        Private Async Function IsWhitelistedAndNotifyAsync(userId As String) As Task(Of Boolean)
            If Not WhitelistedUserIds.Contains(userId) Then
                Return False
            End If

            Try
                Dim user = _discordInteractionData.Member
                If user IsNot Nothing Then
                    Const dmMessage = "You were tagged for a loser count entry, but you're on the whitelist so it wasn't logged!"
                    Await _discordInteractionData.Member.SendMessageAsync(dmMessage).ConfigureAwait(False)
                End If
            Catch ex As Exception
                Logger.WriteErrorToConsole("Failed to send whitelist DM notice", ex)
            End Try

            Return True
        End Function
#End Region ' Whitelist Management

#Region " Delete / Modify Methods "

        ''' <summary>
        ''' Asynchronously deletes a user entry from the LoserStats table by User ID.
        ''' </summary>
        ''' <param name="userId">The Discord User ID to remove.</param>
        ''' <returns>True if a record was deleted; otherwise, false.</returns>
        Friend Shared Async Function RemoveLoserFromDatabaseAsync(userId As String) As Task(Of Boolean)
            If String.IsNullOrWhiteSpace(userId) Then Return False

            Dim success As Boolean = Await CheckDatabaseExistenceAsync().ConfigureAwait(False)
            If Not success Then Return False

            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Const commandText = "DELETE FROM LoserStats WHERE UserId = @UserId;"

                    Using command As New SQLiteCommand(commandText, connection)
                        command.Parameters.AddWithValue("@UserId", userId)
                        Dim rowsAffected As Integer = Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                        Return rowsAffected > 0
                    End Using
                End Using
            Catch ex As Exception
                Logger.WriteErrorToConsole("Remove loser processing failure", ex)
                Return False
            End Try
        End Function
#End Region ' Delete / Modify Methods

#Region " Helper Insert Methods "

        ''' <summary>
        ''' Executes the database insertion query for the provided list of link statistics.
        ''' </summary>
        ''' <param name="linkStatsList">The list of <see cref="UserLinkStats"/> records to insert.</param>
        Private Shared Async Function InsertLinkStatsAsync(linkStatsList As List(Of UserLinkStats)) As Task
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Const commandText As String = "INSERT INTO LinkStats (UserId, Username, LinkUrl, CreatedAt) " &
                                                  "VALUES (@UserId, @Username, @LinkUrl, @CreatedAt)"

                    Using transaction = connection.BeginTransaction()
                        Using command As New SQLiteCommand(commandText, connection, transaction)
                            For Each stat In linkStatsList
                                command.Parameters.Clear()
                                command.Parameters.AddWithValue("@UserId", If(stat.UserId.ToString(), "0"))
                                command.Parameters.AddWithValue("@Username", If(stat.Username, "Unknown"))
                                command.Parameters.AddWithValue("@LinkUrl", If(stat.LinkUrl, ""))
                                command.Parameters.AddWithValue("@CreatedAt", If(stat.CreatedAt = DateTime.MinValue, DateTime.UtcNow, stat.CreatedAt).ToString("yyyy-MM-dd HH:mm:ss", Globalization.CultureInfo.InvariantCulture))

                                Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                            Next
                            transaction.Commit()
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                Logger.WriteErrorToConsole("Link stats processing failure", ex)
            End Try
        End Function

        ''' <summary>
        ''' Executes the database insertion query for the provided list of emoji statistics.
        ''' </summary>
        ''' <param name="emojiStatsList">The list of <see cref="UserEmojiStats"/> records to insert.</param>
        Private Shared Async Function InsertEmojiStatsAsync(emojiStatsList As List(Of UserEmojiStats)) As Task
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Const commandText As String = "INSERT INTO EmojiStats (UserId, Username, EmojiName, CreatedAt) " &
                                                  "VALUES (@UserId, @Username, @EmojiName, @CreatedAt)"

                    Using transaction = connection.BeginTransaction()
                        Using command As New SQLiteCommand(commandText, connection, transaction)
                            For Each stat In emojiStatsList
                                command.Parameters.Clear()
                                command.Parameters.AddWithValue("@UserId", stat.UserId.ToString())
                                command.Parameters.AddWithValue("@Username", stat.Username)
                                command.Parameters.AddWithValue("@EmojiName", stat.EmojiName)
                                command.Parameters.AddWithValue("@CreatedAt", stat.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss", Globalization.CultureInfo.InvariantCulture))

                                Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                            Next
                            transaction.Commit()
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                Logger.WriteErrorToConsole("Emoji stats processing failure", ex)
            End Try
        End Function

        ''' <summary>
        ''' Executes the database insertion query for the provided list of quote statistics.
        ''' </summary>
        ''' <param name="quoteStatsList">The list of <see cref="UserQuoteStats"/> records to insert.</param>
        Private Shared Async Function InsertQuoteStatsAsync(quoteStatsList As List(Of UserQuoteStats)) As Task
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Const commandText As String = "INSERT INTO QuoteStats (UserId, Username, QuoteText, CreatedAt) " &
                                                  "VALUES (@UserId, @Username, @QuoteText, @CreatedAt)"

                    Using transaction = connection.BeginTransaction()
                        Using command As New SQLiteCommand(commandText, connection, transaction)
                            For Each stat In quoteStatsList
                                command.Parameters.Clear()
                                command.Parameters.AddWithValue("@UserId", stat.UserId.ToString())
                                command.Parameters.AddWithValue("@Username", stat.Username)
                                command.Parameters.AddWithValue("@QuoteText", stat.QuoteText)
                                command.Parameters.AddWithValue("@CreatedAt", stat.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss", Globalization.CultureInfo.InvariantCulture))

                                Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                            Next
                            transaction.Commit()
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                Logger.WriteErrorToConsole("Quote stats processing failure", ex)
            End Try
        End Function

        ''' <summary>
        ''' Executes the database insertion query for the provided list of reaction statistics.
        ''' </summary>
        ''' <param name="reactionStatsList">The list of <see cref="UserEmojiStats"/> reaction records to insert.</param>
        Private Shared Async Function InsertReactionStatsAsync(reactionStatsList As List(Of UserEmojiStats)) As Task
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Const commandText As String = "INSERT INTO ReactionStats (UserId, Username, EmojiName, CreatedAt) " &
                                                  "VALUES (@UserId, @Username, @EmojiName, @CreatedAt)"

                    Using transaction = connection.BeginTransaction()
                        Using command As New SQLiteCommand(commandText, connection, transaction)
                            For Each stat In reactionStatsList
                                command.Parameters.Clear()
                                command.Parameters.AddWithValue("@UserId", stat.UserId.ToString())
                                command.Parameters.AddWithValue("@Username", stat.Username)
                                command.Parameters.AddWithValue("@EmojiName", stat.EmojiName)
                                command.Parameters.AddWithValue("@CreatedAt", If(stat.CreatedAt = DateTime.MinValue, DateTime.UtcNow, stat.CreatedAt).ToString("yyyy-MM-dd HH:mm:ss", Globalization.CultureInfo.InvariantCulture))

                                Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                            Next
                            transaction.Commit()
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                Logger.WriteErrorToConsole("Reaction stats processing failure", ex)
            End Try
        End Function

        ''' <summary>
        ''' Executes the database insertion or update query for a user's loser statistics counter.
        ''' </summary>
        ''' <param name="loserStats">The <see cref="UserLoserStats"/> record to insert or update.</param>
        Private Shared Async Function InsertLoserStatsAsync(loserStats As UserLoserStats) As Task
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Const commandText As String = "INSERT INTO LoserStats (UserId, Username, Count, CreatedAt) " &
                                                  "VALUES (@UserId, @Username, @Count, @CreatedAt) " &
                                                  "ON CONFLICT(UserId) DO UPDATE SET " &
                                                  "Username = excluded.Username, " &
                                                  "Count = Count + excluded.Count, " &
                                                  "CreatedAt = excluded.CreatedAt"

                    Using command As New SQLiteCommand(commandText, connection)
                        command.Parameters.AddWithValue("@UserId", loserStats.UserId.ToString())
                        command.Parameters.AddWithValue("@Username", loserStats.Username)
                        command.Parameters.AddWithValue("@Count", loserStats.Count)
                        command.Parameters.AddWithValue("@CreatedAt", loserStats.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss", Globalization.CultureInfo.InvariantCulture))

                        Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                    End Using
                End Using
            Catch ex As Exception
                Logger.WriteErrorToConsole("Loser stats processing failure", ex)
            End Try
        End Function
#End Region ' Helper Insert Methods

#Region " Database Initialization "

        ''' <summary>
        ''' Creates the analytics database tables if they do not exist.
        ''' </summary>
        ''' <returns>True if the database and tables were successfully created; otherwise, false.</returns>
        Private Shared Async Function CreateDatabaseAsync() As Task(Of Boolean)
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Using command As New SQLiteCommand(connection)
                        command.CommandText = "CREATE TABLE IF NOT EXISTS LinkStats (" &
                                              "Id INTEGER PRIMARY KEY AUTOINCREMENT, " &
                                              "UserId TEXT, " &
                                              "Username TEXT, " &
                                              "LinkUrl TEXT, " &
                                              "CreatedAt TEXT);"
                        Await command.ExecuteNonQueryAsync().ConfigureAwait(False)

                        command.CommandText = "CREATE TABLE IF NOT EXISTS EmojiStats (" &
                                              "Id INTEGER PRIMARY KEY AUTOINCREMENT, " &
                                              "UserId TEXT, " &
                                              "Username TEXT, " &
                                              "EmojiName TEXT, " &
                                              "CreatedAt TEXT);"
                        Await command.ExecuteNonQueryAsync().ConfigureAwait(False)

                        command.CommandText = "CREATE TABLE IF NOT EXISTS QuoteStats (" &
                                              "Id INTEGER PRIMARY KEY AUTOINCREMENT, " &
                                              "UserId TEXT, " &
                                              "Username TEXT, " &
                                              "QuoteText TEXT, " &
                                              "CreatedAt TEXT);"
                        Await command.ExecuteNonQueryAsync().ConfigureAwait(False)

                        command.CommandText = "CREATE TABLE IF NOT EXISTS ReactionStats (" &
                                              "Id INTEGER PRIMARY KEY AUTOINCREMENT, " &
                                              "UserId TEXT, " &
                                              "Username TEXT, " &
                                              "EmojiName TEXT, " &
                                              "CreatedAt TEXT);"
                        Await command.ExecuteNonQueryAsync().ConfigureAwait(False)

                        command.CommandText = "CREATE TABLE IF NOT EXISTS LoserStats (" &
                                              "UserId TEXT PRIMARY KEY, " &
                                              "Username TEXT, " &
                                              "Count INTEGER, " &
                                              "CreatedAt TEXT);"
                        Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                    End Using
                End Using

                Return True
            Catch ex As Exception
                Logger.WriteErrorToConsole("Analytics database creation failure", ex)
                Return False
            End Try
        End Function

#End Region ' Database Initialization 

#Region " IDisposable "
        Private Sub Dispose(disposing As Boolean)
            If Not _isDisposed Then
                If disposing Then
                    ' Managed resources cleanup if needed
                End If
            End If
            _isDisposed = True
        End Sub

        Public Sub Dispose() Implements IDisposable.Dispose
            Dispose(True)
        End Sub
#End Region ' IDisposable

    End Class
End Namespace
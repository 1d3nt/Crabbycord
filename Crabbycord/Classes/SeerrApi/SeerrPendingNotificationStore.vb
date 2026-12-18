Namespace Classes.SeerrApi

    ''' <summary>
    ''' Manages the SQLite database for pending Seerr completion notifications.
    ''' </summary>
    Friend MustInherit Class SeerrPendingNotificationStore

        ''' <summary>
        ''' Represents the connection string used for the SQLite database.
        ''' </summary>
        Private Shared ReadOnly ConnectionString As String = $"Data Source={GetDatabaseSeerrPendingNotificationsPath};Version=3;"

        ''' <summary>
        ''' Ensures that the database and the pending notifications table exist.
        ''' </summary>
        ''' <returns>True when the database and table are ready.</returns>
        ''' <exception cref="InvalidOperationException">The database or table could not be created.</exception>
        Friend Shared Async Function CheckDatabaseExistenceAsync() As Task(Of Boolean)
            Dim success As Boolean = Await CreateDatabaseAsync().ConfigureAwait(False)

            If Not success Then
                Throw New InvalidOperationException("Failed to initialise the Seerr pending notifications database.")
            End If

            Return True
        End Function

        ''' <summary>
        ''' Creates the database and the pending notifications table if they do not exist.
        ''' </summary>
        ''' <returns>True if the database and table are ready; otherwise, false.</returns>
        Private Shared Async Function CreateDatabaseAsync() As Task(Of Boolean)
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Using command As New SQLiteCommand(connection)
                        command.CommandText = "CREATE TABLE IF NOT EXISTS SeerrPendingNotifications (
                            RequestId INTEGER PRIMARY KEY,
                            DiscordUserId TEXT NOT NULL,
                            GuildId TEXT NOT NULL,
                            ChannelId TEXT NOT NULL,
                            StatusMessageId TEXT NOT NULL,
                            MediaId INTEGER NOT NULL,
                            MediaType TEXT NOT NULL,
                            Title TEXT NOT NULL,
                            Season INTEGER,
                            ServerId INTEGER,
                            DestinationName TEXT,
                            IsKids INTEGER NOT NULL,
                            CreatedAtUtc TEXT NOT NULL,
                            LastCheckedAtUtc TEXT,
                            NextCheckAtUtc TEXT,
                            LastError TEXT,
                            AvailableAtUtc TEXT,
                            NotifiedAtUtc TEXT,
                            NotificationMessageId TEXT
                        )"

                        Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                        Await connection.CloseAsync().ConfigureAwait(False)
                    End Using
                End Using

                Return True
            Catch ex As SQLiteException
                LogWithTimestamp($"Database creation failure for SeerrPendingNotifications table: {ex.Message}")
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Saves a pending Seerr completion notification if the request has not already been recorded.
        ''' </summary>
        ''' <param name="notification">The notification record to save.</param>
        ''' <returns>True if the record was inserted; false if the request already exists.</returns>
        ''' <exception cref="ArgumentNullException"><paramref name="notification"/> is <see langword="Nothing"/>.</exception>
        ''' <exception cref="InvalidOperationException">The database or table could not be initialised.</exception>
        ''' <exception cref="SQLiteException">The notification could not be saved.</exception>
        Friend Shared Async Function SavePendingNotificationAsync(notification As SeerrPendingNotification) As Task(Of Boolean)
            ArgumentNullException.ThrowIfNull(notification)

            Await CheckDatabaseExistenceAsync().ConfigureAwait(False)

            Const commandText As String = "INSERT INTO SeerrPendingNotifications (
                RequestId, DiscordUserId, GuildId, ChannelId, StatusMessageId, MediaId, MediaType, Title,
                Season, ServerId, DestinationName, IsKids, CreatedAtUtc, LastCheckedAtUtc, NextCheckAtUtc,
                LastError, AvailableAtUtc, NotifiedAtUtc, NotificationMessageId
            ) VALUES (
                @RequestId, @DiscordUserId, @GuildId, @ChannelId, @StatusMessageId, @MediaId, @MediaType, @Title,
                @Season, @ServerId, @DestinationName, @IsKids, @CreatedAtUtc, @LastCheckedAtUtc, @NextCheckAtUtc,
                @LastError, @AvailableAtUtc, @NotifiedAtUtc, @NotificationMessageId
            ) ON CONFLICT(RequestId) DO NOTHING"
            Dim culture = Globalization.CultureInfo.InvariantCulture

            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Using command As New SQLiteCommand(commandText, connection)
                        command.Parameters.AddWithValue("@RequestId", notification.RequestId)
                        command.Parameters.AddWithValue("@DiscordUserId", notification.DiscordUserId.ToString(culture))
                        command.Parameters.AddWithValue("@GuildId", notification.GuildId.ToString(culture))
                        command.Parameters.AddWithValue("@ChannelId", notification.ChannelId.ToString(culture))
                        command.Parameters.AddWithValue("@StatusMessageId", notification.StatusMessageId.ToString(culture))
                        command.Parameters.AddWithValue("@MediaId", notification.MediaId)
                        command.Parameters.AddWithValue("@MediaType", notification.MediaType)
                        command.Parameters.AddWithValue("@Title", notification.Title)
                        command.Parameters.AddWithValue("@Season", If(CType(notification.Season, Object), DBNull.Value))
                        command.Parameters.AddWithValue("@ServerId", If(CType(notification.ServerId, Object), DBNull.Value))
                        command.Parameters.AddWithValue("@DestinationName", If(CType(notification.DestinationName, Object), DBNull.Value))
                        command.Parameters.AddWithValue("@IsKids", If(notification.IsKids, 1, 0))
                        command.Parameters.AddWithValue("@CreatedAtUtc", notification.CreatedAtUtc.ToUniversalTime().ToString("O", culture))
                        command.Parameters.AddWithValue("@LastCheckedAtUtc", If(CType(notification.LastCheckedAtUtc?.ToUniversalTime().ToString("O", culture), Object), DBNull.Value))
                        command.Parameters.AddWithValue("@NextCheckAtUtc", If(CType(notification.NextCheckAtUtc?.ToUniversalTime().ToString("O", culture), Object), DBNull.Value))
                        command.Parameters.AddWithValue("@LastError", If(CType(notification.LastError, Object), DBNull.Value))
                        command.Parameters.AddWithValue("@AvailableAtUtc", If(CType(notification.AvailableAtUtc?.ToUniversalTime().ToString("O", culture), Object), DBNull.Value))
                        command.Parameters.AddWithValue("@NotifiedAtUtc", If(CType(notification.NotifiedAtUtc?.ToUniversalTime().ToString("O", culture), Object), DBNull.Value))
                        command.Parameters.AddWithValue("@NotificationMessageId", If(CType(notification.NotificationMessageId?.ToString(culture), Object), DBNull.Value))

                        Dim rowsAffected = Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                        Await connection.CloseAsync().ConfigureAwait(False)
                        Return rowsAffected = 1
                    End Using
                End Using
            Catch ex As SQLiteException
                LogWithTimestamp($"Failed to save the pending notification for Seerr request #{notification.RequestId}: {ex.Message}")
                Throw
            End Try
        End Function

        ''' <summary>
        ''' Loads Seerr completion notifications that have yet to be sent.
        ''' </summary>
        ''' <returns>The unfinished notifications in creation order, or an empty list if there are none.</returns>
        ''' <exception cref="InvalidOperationException">The database or table could not be initialised.</exception>
        ''' <exception cref="SQLiteException">The unfinished notifications could not be read.</exception>
        ''' <exception cref="FormatException">A stored Discord identifier or timestamp has an invalid format.</exception>
        ''' <exception cref="OverflowException">A stored Discord identifier is outside the supported range.</exception>
        Friend Shared Async Function LoadUnfinishedNotificationsAsync() As Task(Of List(Of SeerrPendingNotification))
            Await CheckDatabaseExistenceAsync().ConfigureAwait(False)

            Const commandText As String = "SELECT
                RequestId, DiscordUserId, GuildId, ChannelId, StatusMessageId, MediaId, MediaType, Title,
                Season, ServerId, DestinationName, IsKids, CreatedAtUtc, LastCheckedAtUtc, NextCheckAtUtc,
                LastError, AvailableAtUtc, NotificationMessageId
                FROM SeerrPendingNotifications
                WHERE NotifiedAtUtc IS NULL
                ORDER BY CreatedAtUtc, RequestId"
            Dim culture = Globalization.CultureInfo.InvariantCulture
            Dim notifications As New List(Of SeerrPendingNotification)

            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Using command As New SQLiteCommand(commandText, connection)
                        Using reader = Await command.ExecuteReaderAsync().ConfigureAwait(False)
                            While Await reader.ReadAsync().ConfigureAwait(False)
                                Dim notification As New SeerrPendingNotification With {
                                    .RequestId = reader.GetInt32(0),
                                    .DiscordUserId = ULong.Parse(reader.GetString(1), culture),
                                    .GuildId = ULong.Parse(reader.GetString(2), culture),
                                    .ChannelId = ULong.Parse(reader.GetString(3), culture),
                                    .StatusMessageId = ULong.Parse(reader.GetString(4), culture),
                                    .MediaId = reader.GetInt32(5),
                                    .MediaType = reader.GetString(6),
                                    .Title = reader.GetString(7),
                                    .Season = If(reader.IsDBNull(8), CType(Nothing, Integer?), reader.GetInt32(8)),
                                    .ServerId = If(reader.IsDBNull(9), CType(Nothing, Integer?), reader.GetInt32(9)),
                                    .DestinationName = If(reader.IsDBNull(10), Nothing, reader.GetString(10)),
                                    .IsKids = reader.GetInt32(11) <> 0,
                                    .CreatedAtUtc = DateTimeOffset.ParseExact(reader.GetString(12), "O", culture),
                                    .LastCheckedAtUtc = If(reader.IsDBNull(13), CType(Nothing, DateTimeOffset?), DateTimeOffset.ParseExact(reader.GetString(13), "O", culture)),
                                    .NextCheckAtUtc = If(reader.IsDBNull(14), CType(Nothing, DateTimeOffset?), DateTimeOffset.ParseExact(reader.GetString(14), "O", culture)),
                                    .LastError = If(reader.IsDBNull(15), Nothing, reader.GetString(15)),
                                    .AvailableAtUtc = If(reader.IsDBNull(16), CType(Nothing, DateTimeOffset?), DateTimeOffset.ParseExact(reader.GetString(16), "O", culture)),
                                    .NotificationMessageId = If(reader.IsDBNull(17), CType(Nothing, ULong?), ULong.Parse(reader.GetString(17), culture))
                                }
                                notifications.Add(notification)
                            End While
                        End Using
                    End Using

                    Await connection.CloseAsync().ConfigureAwait(False)
                End Using

                Return notifications
            Catch ex As SQLiteException
                LogWithTimestamp($"Failed to load unfinished Seerr notifications: {ex.Message}")
                Throw
            End Try
        End Function

        ''' <summary>
        ''' Records the result and next scheduled time of an availability check.
        ''' </summary>
        ''' <param name="requestId">The Seerr request identifier.</param>
        ''' <param name="lastCheckedAtUtc">The time of a successful check, or <see langword="Nothing"/> if the check failed.</param>
        ''' <param name="nextCheckAtUtc">The next scheduled check time, or <see langword="Nothing"/> to clear the schedule.</param>
        ''' <param name="lastError">The redacted check error, or <see langword="Nothing"/> to clear it.</param>
        ''' <returns>True if the unfinished notification was updated; otherwise, false.</returns>
        ''' <exception cref="InvalidOperationException">The database or table could not be initialised.</exception>
        ''' <exception cref="SQLiteException">The check result could not be saved.</exception>
        Friend Shared Async Function UpdateNotificationCheckAsync(requestId As Integer, lastCheckedAtUtc As DateTimeOffset?,
                                                                  nextCheckAtUtc As DateTimeOffset?, lastError As String) As Task(Of Boolean)
            Await CheckDatabaseExistenceAsync().ConfigureAwait(False)

            Const commandText As String = "UPDATE SeerrPendingNotifications
                SET LastCheckedAtUtc = COALESCE(@LastCheckedAtUtc, LastCheckedAtUtc),
                    NextCheckAtUtc = @NextCheckAtUtc,
                    LastError = @LastError
                WHERE RequestId = @RequestId AND AvailableAtUtc IS NULL AND NotifiedAtUtc IS NULL"
            Dim culture = Globalization.CultureInfo.InvariantCulture

            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Using command As New SQLiteCommand(commandText, connection)
                        command.Parameters.AddWithValue("@RequestId", requestId)
                        command.Parameters.AddWithValue("@LastCheckedAtUtc", If(CType(lastCheckedAtUtc?.ToUniversalTime().ToString("O", culture), Object), DBNull.Value))
                        command.Parameters.AddWithValue("@NextCheckAtUtc", If(CType(nextCheckAtUtc?.ToUniversalTime().ToString("O", culture), Object), DBNull.Value))
                        command.Parameters.AddWithValue("@LastError", If(CType(lastError, Object), DBNull.Value))

                        Dim rowsAffected = Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                        Await connection.CloseAsync().ConfigureAwait(False)
                        Return rowsAffected = 1
                    End Using
                End Using
            Catch ex As SQLiteException
                LogWithTimestamp($"Failed to save the notification check for Seerr request #{requestId}: {ex.Message}")
                Throw
            End Try
        End Function

        ''' <summary>
        ''' Records when the requested media became available.
        ''' </summary>
        ''' <param name="requestId">The Seerr request identifier.</param>
        ''' <param name="availableAtUtc">The time availability was confirmed.</param>
        ''' <returns>True if the pending record was updated; otherwise, false.</returns>
        ''' <exception cref="InvalidOperationException">The database could not be initialised.</exception>
        ''' <exception cref="SQLiteException">The update could not be saved.</exception>
        Friend Shared Async Function MarkNotificationAvailableAsync(requestId As Integer, availableAtUtc As DateTimeOffset) As Task(Of Boolean)
            Await CheckDatabaseExistenceAsync().ConfigureAwait(False)

            Const commandText As String = "UPDATE SeerrPendingNotifications
                SET AvailableAtUtc = @AvailableAtUtc, LastCheckedAtUtc = @AvailableAtUtc,
                    NextCheckAtUtc = NULL, LastError = NULL
                WHERE RequestId = @RequestId AND NotifiedAtUtc IS NULL AND AvailableAtUtc IS NULL"
            Dim culture = Globalization.CultureInfo.InvariantCulture

            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Using command As New SQLiteCommand(commandText, connection)
                        command.Parameters.AddWithValue("@RequestId", requestId)
                        command.Parameters.AddWithValue("@AvailableAtUtc", availableAtUtc.ToUniversalTime().ToString("O", culture))
                        Dim rowsAffected = Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                        Await connection.CloseAsync().ConfigureAwait(False)
                        Return rowsAffected = 1
                    End Using
                End Using
            Catch ex As SQLiteException
                LogWithTimestamp($"Failed to update notification for Seerr request #{requestId}: {ex.Message}")
                Throw
            End Try
        End Function

        ''' <summary>
        ''' Records successful delivery of the Discord notification.
        ''' </summary>
        ''' <param name="requestId">The Seerr request identifier.</param>
        ''' <param name="notifiedAtUtc">The time Discord accepted the notification.</param>
        ''' <param name="notificationMessageId">The identifier returned by Discord.</param>
        ''' <returns>True if the pending record was updated; otherwise, false.</returns>
        ''' <exception cref="InvalidOperationException">The database could not be initialised.</exception>
        ''' <exception cref="SQLiteException">The update could not be saved.</exception>
        Friend Shared Async Function MarkNotificationSentAsync(requestId As Integer, notifiedAtUtc As DateTimeOffset, notificationMessageId As ULong) As Task(Of Boolean)
            Await CheckDatabaseExistenceAsync().ConfigureAwait(False)

            Const commandText As String = "UPDATE SeerrPendingNotifications
                SET NotifiedAtUtc = @NotifiedAtUtc, NotificationMessageId = @NotificationMessageId,
                    NextCheckAtUtc = NULL, LastError = NULL
                WHERE RequestId = @RequestId AND NotifiedAtUtc IS NULL"
            Dim culture = Globalization.CultureInfo.InvariantCulture

            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Using command As New SQLiteCommand(commandText, connection)
                        command.Parameters.AddWithValue("@RequestId", requestId)
                        command.Parameters.AddWithValue("@NotifiedAtUtc", notifiedAtUtc.ToUniversalTime().ToString("O", culture))
                        command.Parameters.AddWithValue("@NotificationMessageId", notificationMessageId.ToString(culture))
                        Dim rowsAffected = Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                        Await connection.CloseAsync().ConfigureAwait(False)
                        Return rowsAffected = 1
                    End Using
                End Using
            Catch ex As SQLiteException
                LogWithTimestamp($"Failed to update notification for Seerr request #{requestId}: {ex.Message}")
                Throw
            End Try
        End Function


        ''' <summary>
        ''' Logs a message to the console with the standard time format.
        ''' </summary>
        ''' <param name="message">The message to log.</param>
        Private Shared Sub LogWithTimestamp(message As String)
            Logger.WriteLogToConsole(message)
        End Sub

        ''' <summary>
        ''' Removes only the unfinished notification for a confirmed Seerr deletion.
        ''' </summary>
        ''' <param name="requestId">The deleted request identifier.</param>
        ''' <returns>A task representing the database update.</returns>
        ''' <exception cref="SQLiteException">The notification record could not be removed.</exception>
        Friend Shared Async Function RemovePendingAsync(requestId As Integer) As Task
            Await CheckDatabaseExistenceAsync().ConfigureAwait(False)

            Const commandText As String = "DELETE FROM SeerrPendingNotifications
                WHERE RequestId = @RequestId AND NotifiedAtUtc IS NULL"

            Using connection As New SQLiteConnection(ConnectionString)
                Await connection.OpenAsync().ConfigureAwait(False)

                Using command As New SQLiteCommand(commandText, connection)
                    command.Parameters.AddWithValue("@RequestId", requestId)
                    Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                End Using
            End Using
        End Function
    End Class
End Namespace

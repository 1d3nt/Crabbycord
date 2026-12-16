Namespace Classes.SeerrApi

    ''' <summary>
    ''' Persists Discord users' daily Seerr request allowance and submission records.
    ''' </summary>
    ''' <remarks>
    ''' Five requests are allowed per Discord user across all guilds, films and TV seasons.
    ''' Days follow Europe/London. Reservations are committed before a POST is permitted.
    ''' Accepted, in-flight and uncertain submissions all consume a slot across restarts.
    ''' </remarks>
    Friend Class SeerrRequestQuotaStore

        ''' <summary>
        ''' The maximum number of submissions per Discord user per UK calendar day.
        ''' </summary>
        Friend Const DailyLimit As Integer = 5
        ''' <summary>
        ''' The Discord users authorised to request without a daily quota.
        ''' </summary>
        Private Shared ReadOnly ExemptUserIds As New HashSet(Of ULong) From {
            308197083037433857UL,
            403849489812684811UL
        }

        ''' <summary>
        ''' Determines whether a Discord user is exempt from the daily limit.
        ''' </summary>
        ''' <param name="discordUserId">The Discord user identifier.</param>
        ''' <returns>True only for the explicitly authorised owner identifiers.</returns>
        Friend Shared Function IsExempt(discordUserId As ULong) As Boolean
            Return ExemptUserIds.Contains(discordUserId)
        End Function

        ''' <summary>
        ''' The database connection string for this request ledger.
        ''' </summary>
        Private ReadOnly _connectionString As String

        ''' <summary>
        ''' The absolute path to the request ledger database.
        ''' </summary>
        Private ReadOnly _databasePath As String

        ''' <summary>
        ''' The UK time zone, including daylight-saving transitions.
        ''' </summary>
        Private Shared ReadOnly DayTimeZone As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("GMT Standard Time")

        ''' <summary>
        ''' Initializes the quota ledger in the existing Discord data directory.
        ''' </summary>
        Friend Sub New()
            Me.New(Path.Combine(AppConfig.GetDiscordDataPath, "seerr_requests.db"))
        End Sub

        ''' <summary>
        ''' Initializes the ledger at a supplied database path.
        ''' </summary>
        ''' <param name="databasePath">The database path, or an isolated path for testing.</param>
        Friend Sub New(databasePath As String)
            _databasePath = Path.GetFullPath(databasePath)
            _connectionString = New SQLiteConnectionStringBuilder With {
                .DataSource = _databasePath, .Version = 3, .DefaultTimeout = 15
            }.ToString()
        End Sub

        ''' <summary>
        ''' Gets the UK calendar date used to count a submission.
        ''' </summary>
        ''' <param name="nowUtc">The instant for which the quota day is required.</param>
        ''' <returns>The UK date in yyyy-MM-dd format.</returns>
        Friend Shared Function GetDayKey(nowUtc As DateTimeOffset) As String
            Return TimeZoneInfo.ConvertTime(nowUtc, DayTimeZone).ToString("yyyy-MM-dd", Globalization.CultureInfo.InvariantCulture)
        End Function

        ''' <summary>
        ''' Counts accepted, reserved and uncertain submissions for the user today.
        ''' </summary>
        ''' <param name="discordUserId">The Discord user identifier.</param>
        ''' <param name="nowUtc">An optional instant used for deterministic testing.</param>
        ''' <returns>The number of occupied slots for that UK calendar day.</returns>
        Friend Function GetUsedCount(discordUserId As ULong, Optional nowUtc As DateTimeOffset? = Nothing) As Integer
            Using connection = OpenConnection()
                Return CountSlots(connection, discordUserId, GetDayKey(If(nowUtc, DateTimeOffset.UtcNow)))
            End Using
        End Function

        ''' <summary>
        ''' Atomically reserves one of the user's five daily slots before submission.
        ''' </summary>
        ''' <param name="discordUserId">The Discord user identifier.</param>
        ''' <param name="result">The selected film or TV series.</param>
        ''' <param name="season">The requested TV season, or Nothing for a film.</param>
        ''' <param name="nowUtc">An optional instant used for deterministic testing.</param>
        ''' <returns>A reservation identifier, or Nothing when the allowance is exhausted.</returns>
        ''' <remarks>
        ''' SQLite's immediate transaction prevents concurrent processes bypassing the count.
        ''' </remarks>
        Friend Function TryReserve(discordUserId As ULong,
                                   result As MediaSearchResult,
                                   season As Integer?,
                                   Optional nowUtc As DateTimeOffset? = Nothing) As String
            If discordUserId = 0 Then
                Throw New ArgumentOutOfRangeException(NameOf(discordUserId))
            End If
            Dim instant = If(nowUtc, DateTimeOffset.UtcNow)
            Dim day = GetDayKey(instant)
            Using connection = OpenConnection()
                Using begin As New SQLiteCommand("BEGIN IMMEDIATE;", connection)
                    begin.ExecuteNonQuery()
                End Using
                Try
                    If Not IsExempt(discordUserId) AndAlso CountSlots(connection, discordUserId, day) >= DailyLimit Then
                        Using rollback As New SQLiteCommand("ROLLBACK;", connection)
                            rollback.ExecuteNonQuery()
                        End Using

                        Return Nothing
                    End If

                    Dim reservationId = Guid.NewGuid().ToString("N")
                    Const sql As String = "INSERT INTO SeerrRequestLedger (ReservationId, DiscordUserId, QuotaDay, MediaType, MediaId, Title, Season, SubmissionState, CreatedAtUtc) VALUES (@reservation, @user, @day, @type, @media, @title, @season, 'Reserved', @created);"
                    Using command As New SQLiteCommand(sql, connection)
                        command.Parameters.AddWithValue("@reservation", reservationId)
                        command.Parameters.AddWithValue("@user", discordUserId.ToString(Globalization.CultureInfo.InvariantCulture))
                        command.Parameters.AddWithValue("@day", day)
                        command.Parameters.AddWithValue("@type", result.MediaType)
                        command.Parameters.AddWithValue("@media", result.Id)
                        command.Parameters.AddWithValue("@title", If(If(result.MediaType = "movie", result.Title, result.Name), ""))
                        command.Parameters.AddWithValue("@season", If(season.HasValue, CType(season.Value, Object), DBNull.Value))
                        command.Parameters.AddWithValue("@created", instant.ToString("O", Globalization.CultureInfo.InvariantCulture))
                        command.ExecuteNonQuery()
                    End Using
                    Using commit As New SQLiteCommand("COMMIT;", connection)
                        commit.ExecuteNonQuery()
                    End Using

                    Return reservationId
                Catch
                    Try
                        Using rollback As New SQLiteCommand("ROLLBACK;", connection)
                            rollback.ExecuteNonQuery()
                        End Using
                    Catch
                        ' Disposing the connection also rolls back an uncommitted transaction.
                    End Try
                    Throw
                End Try
            End Using
        End Function

        ''' <summary>
        ''' Records an accepted Seerr request against its existing reservation.
        ''' </summary>
        ''' <param name="reservationId">The reservation to update.</param>
        ''' <param name="requestId">The accepted Seerr request identifier.</param>
        Friend Sub MarkAccepted(reservationId As String, requestId As Integer)
            UpdateReservation(reservationId, "Accepted", requestId)
        End Sub

        ''' <summary>
        ''' Keeps a slot counted when the server's submission outcome is uncertain.
        ''' </summary>
        ''' <param name="reservationId">The reservation to update.</param>
        Friend Sub MarkUncertain(reservationId As String)
            UpdateReservation(reservationId, "Uncertain", Nothing)
        End Sub

        ''' <summary>
        ''' Releases a reservation only after an explicit HTTP client-error rejection.
        ''' </summary>
        ''' <param name="reservationId">The reservation that was rejected before acceptance.</param>
        Friend Sub ReleaseRejected(reservationId As String)
            Using connection = OpenConnection()
                Using command As New SQLiteCommand("UPDATE SeerrRequestLedger SET SubmissionState = 'Rejected' WHERE ReservationId = @id AND SubmissionState = 'Reserved';", connection)
                    command.Parameters.AddWithValue("@id", reservationId)
                    command.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        ''' <summary>
        ''' Updates an occupied slot without removing its quota charge.
        ''' </summary>
        ''' <param name="reservationId">The reservation to update.</param>
        ''' <param name="state">The recorded submission state.</param>
        ''' <param name="requestId">The accepted request ID, if supplied.</param>
        Private Sub UpdateReservation(reservationId As String, state As String, requestId As Integer?)
            Using connection = OpenConnection()
                Using command As New SQLiteCommand("UPDATE SeerrRequestLedger SET SubmissionState = @state, SeerrRequestId = @request WHERE ReservationId = @id AND SubmissionState = 'Reserved';", connection)
                    command.Parameters.AddWithValue("@id", reservationId)
                    command.Parameters.AddWithValue("@state", state)
                    command.Parameters.AddWithValue("@request", If(requestId.HasValue, CType(requestId.Value, Object), DBNull.Value))
                    command.ExecuteNonQuery()
                End Using
            End Using
        End Sub

        ''' <summary>
        ''' Counts occupied slots using the supplied database connection.
        ''' </summary>
        ''' <param name="connection">The open SQLite connection.</param>
        ''' <param name="discordUserId">The Discord user identifier.</param>
        ''' <param name="day">The UK calendar date to count.</param>
        ''' <returns>The occupied request count.</returns>
        Private Shared Function CountSlots(connection As SQLiteConnection, discordUserId As ULong, day As String) As Integer
            Using command As New SQLiteCommand("SELECT COUNT(*) FROM SeerrRequestLedger WHERE DiscordUserId = @user AND QuotaDay = @day AND SubmissionState IN ('Reserved', 'Accepted', 'Uncertain');", connection)
                command.Parameters.AddWithValue("@user", discordUserId.ToString(Globalization.CultureInfo.InvariantCulture))
                command.Parameters.AddWithValue("@day", day)
                Return Convert.ToInt32(command.ExecuteScalar(), Globalization.CultureInfo.InvariantCulture)
            End Using
        End Function

        ''' <summary>
        ''' Opens the request database and creates only this feature's schema if absent.
        ''' </summary>
        ''' <returns>An open SQLite connection owned by the caller.</returns>
        ''' <remarks>
        ''' Any database failure propagates and prevents submission rather than allowing a bypass.
        ''' </remarks>
        Private Function OpenConnection() As SQLiteConnection
            Directory.CreateDirectory(Path.GetDirectoryName(_databasePath))
            Dim connection As New SQLiteConnection(_connectionString)
            Try
                connection.Open()
                Const schema As String = "CREATE TABLE IF NOT EXISTS SeerrRequestLedger (ReservationId TEXT PRIMARY KEY, DiscordUserId TEXT NOT NULL, QuotaDay TEXT NOT NULL, MediaType TEXT NOT NULL, MediaId INTEGER NOT NULL, Title TEXT NOT NULL, Season INTEGER, SubmissionState TEXT NOT NULL, CreatedAtUtc TEXT NOT NULL, SeerrRequestId INTEGER); CREATE INDEX IF NOT EXISTS IX_SeerrRequestLedger_UserDay ON SeerrRequestLedger (DiscordUserId, QuotaDay);"
                Using command As New SQLiteCommand(schema, connection)
                    command.ExecuteNonQuery()
                End Using

                Return connection
            Catch
                connection.Dispose()
                Throw
            End Try
        End Function
    End Class
End Namespace

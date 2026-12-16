Namespace Classes.Analytics

    ''' <summary>
    ''' Handles data retrieval and query execution from the Analytics SQLite database.
    ''' </summary>
    Friend Class AnalyticsRepository

        ''' <summary>
        ''' Connection string used to connect to the Analytics database.
        ''' </summary>
        Private Shared ReadOnly ConnectionString As String = $"Data Source={GetDatabaseAnalyticsPath()};Version=3;"

        ''' <summary>
        ''' Asynchronously retrieves analytics statistics aggregated into an AnalyticsSummaryDto instance.
        ''' </summary>
        ''' <param name="days">Optional number of past days to filter. Pass 0 for full lifetime history.</param>
        ''' <returns>A <see cref="Task(Of AnalyticsSummaryDto)"/> containing mapped category statistics.</returns>
        Public Shared Async Function GetAnalyticsSummaryAsync(Optional days As Integer = 0) As Task(Of AnalyticsSummaryDto)
            Dim dto As New AnalyticsSummaryDto()

            Try
                dto.TopLinks = Await GetLinkStatsAsync(days).ConfigureAwait(False)
                dto.TopEmojis = Await GetEmojiStatsAsync(days).ConfigureAwait(False)
                dto.TopQuotes = Await GetQuoteStatsAsync(days).ConfigureAwait(False)
                dto.TopReactions = Await GetReactionStatsAsync(days).ConfigureAwait(False)
                dto.TopLosers = Await GetLoserStatsAsync(days).ConfigureAwait(False)
            Catch ex As Exception
                Logger.WriteErrorToConsole("Failed to populate AnalyticsSummaryDto", ex)
            End Try

            Return dto
        End Function

        ''' <summary>
        ''' Asynchronously retrieves link sharing log records per user.
        ''' </summary>
        Private Shared Async Function GetLinkStatsAsync(Optional days As Integer = 0) As Task(Of List(Of UserLinkStats))
            Dim list As New List(Of UserLinkStats)()
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)
                    Dim query As String = GetNonGifLinkStatsQuery()
                    If days > 0 Then
                        query &= $" AND CreatedAt >= datetime('now', '-{days} days')"
                    End If

                    Using command As New SQLiteCommand(query, connection)
                        Using reader = CType(Await command.ExecuteReaderAsync().ConfigureAwait(False), SQLiteDataReader)
                            While Await reader.ReadAsync().ConfigureAwait(False)
                                list.Add(New UserLinkStats With {
                                    .Id = Convert.ToInt32(reader("Id")),
                                    .UserId = Convert.ToUInt64(reader("UserId")),
                                    .Username = reader("Username").ToString(),
                                    .LinkUrl = reader("LinkUrl").ToString(),
                                    .CreatedAt = Convert.ToDateTime(reader("CreatedAt"))
                                })
                            End While
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                Logger.WriteErrorToConsole("Failed to retrieve link stats", ex)
            End Try
            Return list
        End Function

        ''' <summary>
        ''' Builds the base SQL query for LinkStats excluding GIF host domains.
        ''' </summary>
        Private Shared Function GetNonGifLinkStatsQuery() As String
            Return "SELECT Id, UserId, Username, LinkUrl, CreatedAt FROM LinkStats " &
                   "WHERE LinkUrl NOT LIKE '%klipy.com%' " &
                   "AND LinkUrl NOT LIKE '%tenor.com%' " &
                   "AND LinkUrl NOT LIKE '%c.tenor.com%' " &
                   "AND LinkUrl NOT LIKE '%media.tenor.com%' " &
                   "AND LinkUrl NOT LIKE '%giphy.com%' " &
                   "AND LinkUrl NOT LIKE '%media.giphy.com%' " &
                   "AND LinkUrl NOT LIKE '%gph.is%' " &
                   "AND LinkUrl NOT LIKE '%redgifs.com%' " &
                   "AND LinkUrl NOT LIKE '%gfycat.com%' " &
                   "AND LinkUrl NOT LIKE '%.gif' " &
                   "AND LinkUrl NOT LIKE '%.gifv'"
        End Function

        ''' <summary>
        ''' Asynchronously retrieves individual emoji usage records.
        ''' </summary>
        Private Shared Async Function GetEmojiStatsAsync(Optional days As Integer = 0) As Task(Of List(Of UserEmojiStats))
            Dim list As New List(Of UserEmojiStats)()
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)
                    Dim query = "SELECT Id, UserId, Username, EmojiName, CreatedAt FROM EmojiStats"
                    If days > 0 Then
                        query &= $" WHERE CreatedAt >= datetime('now', '-{days} days')"
                    End If

                    Using command As New SQLiteCommand(query, connection)
                        Using reader = CType(Await command.ExecuteReaderAsync().ConfigureAwait(False), SQLiteDataReader)
                            While Await reader.ReadAsync().ConfigureAwait(False)
                                list.Add(New UserEmojiStats With {
                                    .Id = Convert.ToInt32(reader("Id")),
                                    .UserId = Convert.ToUInt64(reader("UserId")),
                                    .Username = reader("Username").ToString(),
                                    .EmojiName = reader("EmojiName").ToString(),
                                    .CreatedAt = Convert.ToDateTime(reader("CreatedAt"))
                                })
                            End While
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                Logger.WriteErrorToConsole("Failed to retrieve emoji stats", ex)
            End Try
            Return list
        End Function

        ''' <summary>
        ''' Asynchronously retrieves quote log records per user.
        ''' </summary>
        Private Shared Async Function GetQuoteStatsAsync(Optional days As Integer = 0) As Task(Of List(Of UserQuoteStats))
            Dim list As New List(Of UserQuoteStats)()
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)
                    Dim query = "SELECT Id, UserId, Username, QuoteText, CreatedAt FROM QuoteStats"
                    If days > 0 Then
                        query &= $" WHERE CreatedAt >= datetime('now', '-{days} days')"
                    End If

                    Using command As New SQLiteCommand(query, connection)
                        Using reader = CType(Await command.ExecuteReaderAsync().ConfigureAwait(False), SQLiteDataReader)
                            While Await reader.ReadAsync().ConfigureAwait(False)
                                list.Add(New UserQuoteStats With {
                                    .Id = Convert.ToInt32(reader("Id")),
                                    .UserId = Convert.ToUInt64(reader("UserId")),
                                    .Username = reader("Username").ToString(),
                                    .QuoteText = reader("QuoteText").ToString(),
                                    .CreatedAt = Convert.ToDateTime(reader("CreatedAt"))
                                })
                            End While
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                Logger.WriteErrorToConsole("Failed to retrieve quote stats", ex)
            End Try
            Return list
        End Function

        ''' <summary>
        ''' Asynchronously retrieves reaction emoji log records added to messages.
        ''' </summary>
        Private Shared Async Function GetReactionStatsAsync(Optional days As Integer = 0) As Task(Of List(Of UserEmojiStats))
            Dim list As New List(Of UserEmojiStats)()
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)
                    Dim query = "SELECT Id, UserId, Username, EmojiName, CreatedAt FROM ReactionStats"
                    If days > 0 Then
                        query &= $" WHERE CreatedAt >= datetime('now', '-{days} days')"
                    End If

                    Using command As New SQLiteCommand(query, connection)
                        Using reader = CType(Await command.ExecuteReaderAsync().ConfigureAwait(False), SQLiteDataReader)
                            While Await reader.ReadAsync().ConfigureAwait(False)
                                list.Add(New UserEmojiStats With {
                                    .Id = Convert.ToInt32(reader("Id")),
                                    .UserId = Convert.ToUInt64(reader("UserId")),
                                    .Username = reader("Username").ToString(),
                                    .EmojiName = reader("EmojiName").ToString(),
                                    .CreatedAt = Convert.ToDateTime(reader("CreatedAt"))
                                })
                            End While
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                Logger.WriteErrorToConsole("Failed to retrieve reaction stats", ex)
            End Try
            Return list
        End Function

        ''' <summary>
        ''' Asynchronously retrieves self-reaction loser log records per user.
        ''' </summary>
        Private Shared Async Function GetLoserStatsAsync(Optional days As Integer = 0) As Task(Of List(Of UserLoserStats))
            Dim list As New List(Of UserLoserStats)()
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)
                    Dim query = "SELECT UserId, Username, Count, CreatedAt FROM LoserStats"
                    If days > 0 Then
                        query &= $" WHERE CreatedAt >= datetime('now', '-{days} days')"
                    End If

                    Using command As New SQLiteCommand(query, connection)
                        Using reader = DirectCast(Await command.ExecuteReaderAsync().ConfigureAwait(False), SQLiteDataReader)
                            While Await reader.ReadAsync().ConfigureAwait(False)
                                list.Add(New UserLoserStats With {
                                    .UserId = Convert.ToUInt64(reader("UserId")),
                                    .Username = reader("Username").ToString(),
                                    .Count = Convert.ToInt32(reader("Count")),
                                    .CreatedAt = Convert.ToDateTime(reader("CreatedAt"))
                                })
                            End While
                        End Using
                    End Using
                End Using
            Catch ex As Exception
                Logger.WriteErrorToConsole("Failed to retrieve loser stats", ex)
            End Try
            Return list
        End Function

    End Class
End Namespace
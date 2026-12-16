Imports System.Data.SQLite
Imports Crabbycord.Classes.BotOutput.UserStatsHandler.Classes

Namespace Classes.BotOutput.UserStatsHandler

    ''' <summary>
    ''' Provides functionality for retrieving user interaction statistics from the database.
    ''' </summary>
    Friend MustInherit Class UserStatsRetrievalService

        ''' <summary>
        ''' Represents the connection string used for the SQLite database.
        ''' </summary>
        Private Shared ReadOnly ConnectionString As String = $"Data Source={GetDatabaseUserStatsPath};Version=3;"

        ''' <summary>
        ''' Asynchronously retrieves the messaging statistics for all users tracked on a specific daily date.
        ''' </summary>
        Public Shared Async Function GetAllUserStatsAsync() As Task(Of BulkUserStatsResult)
            Dim result As New BulkUserStatsResult()
            ' FIX: Get today's actual date string instead of Monday's date
            Dim todayDateStr As String = Date.Today.ToString("dd MMM yyyy", Globalization.CultureInfo.InvariantCulture)

            Try
                Dim rawData = Await ExecuteDailyQueryAsync(todayDateStr).ConfigureAwait(false)
                MapRawDataToResult(rawData, result)
            Catch ex As Exception
                Logger.WriteErrorToConsole("Failed to retrieve bulk daily user stats data", ex)
            End Try
            Return result
        End Function

        ''' <summary>
        ''' Asynchronously retrieves and aggregates the cumulative messaging statistics for the rolling week.
        ''' </summary>
        Public Shared Async Function GetWeeklyUserStatsAsync() As Task(Of BulkUserStatsResult)
            Dim result As New BulkUserStatsResult()
            Dim weekStartDate As String = CalculateWeekStartDate()

            Try
                Dim rawData = Await ExecuteWeeklyAggregationQueryAsync(weekStartDate).ConfigureAwait(false)
                MapRawDataToResult(rawData, result)
            Catch ex As Exception
                Logger.WriteErrorToConsole("Failed to retrieve aggregated weekly user stats data", ex)
            End Try
            Return result
        End Function

        ''' <summary>
        ''' Calculates the start date of the current week (e.g., the most recent Monday).
        ''' </summary>
        Private Shared Function CalculateWeekStartDate() As String
            Dim today As Date = Date.Today
            Dim daysSinceMonday As Integer = If(today.DayOfWeek = DayOfWeek.Sunday, 6, today.DayOfWeek - DayOfWeek.Monday)
            Return today.AddDays(-daysSinceMonday).ToString("dd MMM yyyy", Globalization.CultureInfo.InvariantCulture)
        End Function

        ''' <summary>
        ''' Executes the standard single-date query for daily checks.
        ''' </summary>
        Private Shared Async Function ExecuteDailyQueryAsync(targetDate As String) As Task(Of List(Of Dictionary(Of String, Object)))
            Dim rawData As New List(Of Dictionary(Of String, Object))()

            Using connection As New SQLiteConnection(ConnectionString)
                Await connection.OpenAsync()
                Const commandText = "SELECT UserId, Username, WordCount, CharacterCount, MessageCount, Date " &
                                    "FROM UserStats " &
                                    "WHERE Date = @Date " &
                                    "ORDER BY WordCount DESC"
                Using command As New SQLiteCommand(commandText, connection)
                    command.Parameters.AddWithValue("@Date", targetDate)
                    Using reader = CType(Await command.ExecuteReaderAsync(), SQLiteDataReader)
                        While Await reader.ReadAsync()
                            Dim row As New Dictionary(Of String, Object) From {
                                {"UserId", reader("UserId")},
                                {"Username", reader("Username")},
                                {"WordCount", reader("WordCount")},
                                {"CharacterCount", reader("CharacterCount")},
                                {"MessageCount", reader("MessageCount")},
                                {"Date", reader("Date")}
                            }
                            rawData.Add(row)
                        End While
                    End Using
                End Using
                Await connection.CloseAsync()
            End Using
            Return rawData
        End Function

        ''' <summary>
        ''' Executes the aggregating SQL query to sum up all user statistics recorded since Monday using the WeeklyKey column.
        ''' </summary>
        Private Shared Async Function ExecuteWeeklyAggregationQueryAsync(weekStartDate As String) As Task(Of List(Of Dictionary(Of String, Object)))
            Dim rawData As New List(Of Dictionary(Of String, Object))()

            Using connection As New SQLiteConnection(ConnectionString)
                Await connection.OpenAsync()
                
                ' CLEANED FIX: Use the new WeeklyKey column instead of complex substrings
                Const commandText = "SELECT UserId, Username, " &
                                    "SUM(WordCount) as TotalWordCount, " &
                                    "SUM(CharacterCount) as TotalCharCount, " &
                                    "SUM(MessageCount) as TotalMessageCount " &
                                    "FROM UserStats " &
                                    "WHERE WeeklyKey = @WeekStartDate " &
                                    "GROUP BY UserId " &
                                    "ORDER BY TotalWordCount DESC"

                Using command As New SQLiteCommand(commandText, connection)
                    command.Parameters.AddWithValue("@WeekStartDate", weekStartDate)
                    Using reader = CType(Await command.ExecuteReaderAsync(), SQLiteDataReader)
                        While Await reader.ReadAsync()
                            Dim row As New Dictionary(Of String, Object) From {
                                {"UserId", reader("UserId")},
                                {"Username", reader("Username")},
                                {"WordCount", reader("TotalWordCount")},
                                {"CharacterCount", reader("TotalCharCount")},
                                {"MessageCount", reader("TotalMessageCount")},
                                {"Date", weekStartDate}
                            }
                            rawData.Add(row)
                        End While
                    End Using
                End Using
                Await connection.CloseAsync()
            End Using
            Return rawData
        End Function

        ''' <summary>
        ''' Maps raw data rows from the database to the BulkUserStatsResult collection object.
        ''' </summary>
        Private Shared Sub MapRawDataToResult(rawData As List(Of Dictionary(Of String, Object)), result As BulkUserStatsResult)
            For Each row In rawData
                Dim stats As New UserStatsData With {
                    .UserId = CULng(row("UserId")),
                    .Username = row("Username").ToString(),
                    .WordCount = Convert.ToInt32(row("WordCount")),
                    .CharacterCount = Convert.ToInt32(row("CharacterCount")),
                    .MessageCount = Convert.ToInt32(row("MessageCount")),
                    .Date = row("Date").ToString()
                }
                result.Rows.Add(stats)
            Next
        End Sub

        ''' <summary>
        ''' Loops through the weekly database results to map and build structured ranking entries with full medals.
        ''' </summary>
        Public Shared Sub AddWeeklyUserRankingsToEmbed(embedBuilder As DiscordEmbedBuilder, userStatsList As List(Of UserStatsData))
            Dim rankCounter As Integer = 1

            For Each stats As UserStatsData In userStatsList
                Dim userName As String = If(Not String.IsNullOrEmpty(stats.Username), stats.Username, "Unknown User")

                Dim words As String = stats.WordCount.ToString("N0")
                Dim messages As String = stats.MessageCount.ToString("N0")
                Dim chars As String = stats.CharacterCount.ToString("N0")

                Dim rankPrefix As String
                Select Case rankCounter
                    Case 1
                        rankPrefix = "🥇 "
                    Case 2
                        rankPrefix = "🥈 "
                    Case 3
                        rankPrefix = "🥉 "
                    Case Else
                        rankPrefix = $"{rankCounter}. "
                End Select

                Dim valueText As String = $"📝 Words: {words}  |  💬 Messages: {messages}  |  🔤 Chars: {chars}"

                DiscordEmbedHelper.AddFieldToEmbed(embedBuilder, $"{rankPrefix}{userName}", valueText, False)
                rankCounter += 1

                If rankCounter > 10 Then Exit For
            Next
        End Sub
    End Class
End Namespace
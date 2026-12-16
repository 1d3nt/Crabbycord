Namespace Classes.BotOutput

    ''' <summary>
    ''' Logic class for generating YouTube repost leaderboard.
    ''' </summary>
    Friend MustInherit Class LeaderboardLogic

        ''' <summary>
        ''' Generates the leaderboard content based on the SQLite database.
        ''' </summary>
        ''' <param name="topN">Optional argument to specify the number of top results to return. Default is 3. Pass -1 to return all results.</param>
        ''' <returns>A <see cref="DiscordEmbedBuilder"/> representing the leaderboard content.</returns>
        ''' <remarks>
        ''' This method cannot be marked as static because it may need to interact with instance-level data or behavior in the future.
        ''' The <see cref="SuppressMessageAttribute"/> is used to suppress the CA1822 warning, which suggests marking members as static 
        ''' when they do not access instance data. This suppression is applied to preserve flexibility in method design.
        ''' </remarks>
        <SuppressMessage("CodeQuality", "CA1822:Mark members as static", Justification:="Not marking this method as static to preserve flexibility for future instance-level interactions.")>
        Friend Shared Async Function GenerateLeaderboardAsync(Optional topN As Integer = 3) As Task(Of DiscordEmbedBuilder)
            Dim repostCounts As Dictionary(Of String, Integer) = Await GetLinkCountsAsync()
            Dim totalEntries = repostCounts.Count

            If topN = -1 OrElse topN > totalEntries Then
                topN = totalEntries
            End If

            Dim sortedLeaderboard As IEnumerable(Of KeyValuePair(Of String, Integer)) = repostCounts.OrderByDescending(Function(kv) kv.Value).Take(topN)

            Return Await CreateLeaderboardEmbedAsync(sortedLeaderboard)
        End Function

        ''' <summary>
        ''' Reads from the SQLite database and returns a dictionary with the count of video links posted by each user.
        ''' </summary>
        ''' <returns>A dictionary where the key is the username and the value is the number of links they have posted.</returns>
        Private Shared Async Function GetLinkCountsAsync() As Task(Of Dictionary(Of String, Integer))
            Dim linkCounts As New Dictionary(Of String, Integer)

            Try
                Dim connectionString As String = $"Data Source={GetDatabaseYouTubeLinksPath};Version=3;"
                Using connection As New SQLiteConnection(connectionString)
                    Await connection.OpenAsync()

                    Const commandText = "SELECT Username, COUNT(*) as LinkCount FROM YouTubeLinks GROUP BY Username"
                    Using command As New SQLiteCommand(commandText, connection)
                        Using reader = Await command.ExecuteReaderAsync()
                            While Await reader.ReadAsync()
                                Dim username As String = reader.GetString(reader.GetOrdinal("Username"))
                                Dim linkCount As Integer = reader.GetInt32(reader.GetOrdinal("LinkCount"))
                                linkCounts(username) = linkCount
                            End While
                        End Using
                    End Using

                    Await connection.CloseAsync()
                End Using
            Catch ex As Exception
                Debug.WriteLine($"Error accessing database or processing data: {ex.Message}")
            End Try

            Return linkCounts
        End Function

        ''' <summary>
        ''' Creates a Discord embed builder with the leaderboard content.
        ''' </summary>
        ''' <param name="sortedLeaderboard">The sorted leaderboard data.</param>
        ''' <returns>A <see cref="DiscordEmbedBuilder"/> with the leaderboard content.</returns>
        Private Shared Async Function CreateLeaderboardEmbedAsync(sortedLeaderboard As IEnumerable(Of KeyValuePair(Of String, Integer))) As Task(Of DiscordEmbedBuilder)
            Dim embed As New DiscordEmbedBuilder With {
                .Title = "YouTube Content Leaderboard",
                .Color = GetDefaultDiscordColor
            }

            Dim totalContentCount = Await GetTotalContentCountAsync()
            embed.Footer = New DiscordEmbedBuilder.EmbedFooter() With {
                .Text = $"Total content: {totalContentCount}"
            }

            Dim leaderboardContent As New StringBuilder()
            Dim rank = 1
            For Each entry In sortedLeaderboard
                leaderboardContent.AppendLine($"{rank}. **{entry.Key}**: {entry.Value} Link(s)")
                rank += 1
            Next

            embed.Description = leaderboardContent.ToString()
            Return embed
        End Function

        ''' <summary>
        ''' Gets the total count of content from the database.
        ''' </summary>
        ''' <returns>The total number of content entries.</returns>
        Private Shared Async Function GetTotalContentCountAsync() As Task(Of Integer)
            Dim count = 0
            Dim connectionString As String = $"Data Source={GetDatabaseYouTubeLinksPath};Version=3;"

            Try
                Using connection As New SQLiteConnection(connectionString)
                    Await connection.OpenAsync()

                    Const commandText As String = "SELECT COUNT(*) FROM YouTubeLinks"
                    Using command As New SQLiteCommand(commandText, connection)
                        count = Convert.ToInt32(Await command.ExecuteScalarAsync())
                    End Using

                    Await connection.CloseAsync()
                End Using
            Catch ex As Exception
                Debug.WriteLine($"Error accessing database for total count: {ex.Message}")
            End Try

            Return count
        End Function
    End Class
End Namespace

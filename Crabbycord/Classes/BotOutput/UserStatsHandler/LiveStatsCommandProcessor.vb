Imports Crabbycord.Classes.BotOutput.UserStatsHandler.Classes

Namespace Classes.BotOutput.UserStatsHandler

    ''' <summary>
    ''' Drives the retrieval of live DB stats and handles the coordination of the final Discord Embed object.
    ''' </summary>
    Friend MustInherit Class LiveStatsCommandProcessor

        ''' <summary>
        ''' Drives the retrieval of live DB stats and handles the coordination of the final Discord Embed object.
        ''' </summary>
        ''' <returns>A task that represents the asynchronous operation, containing the completed <see cref="DiscordEmbed"/>.</returns>
        Friend Shared Async Function GenerateLiveDailyEmbedAsync() As Task(Of DiscordEmbed)
            Dim embedBuilder As DiscordEmbedBuilder = LiveStatsEmbedCustomizer.CreateBaseDailyEmbed()
            Dim bulkResult As BulkUserStatsResult = Await UserStatsRetrievalService.GetAllUserStatsAsync()
            Dim currentStatsList As List(Of UserStatsData) = bulkResult.Rows

            If currentStatsList IsNot Nothing AndAlso currentStatsList.Count > 0 Then
                Dim rankCounter As Integer = 1

                For Each stats As UserStatsData In currentStatsList
                    Dim userName As String = If(Not String.IsNullOrEmpty(stats.Username), stats.Username, "Unknown User")
                
                    Dim words As String = stats.WordCount.ToString("N0")
                    Dim messages As String = stats.MessageCount.ToString("N0")
                    Dim chars As String = stats.CharacterCount.ToString("N0")

                    Dim rankPrefix As String = $"{rankCounter}. "
                    If rankCounter = 1 Then rankPrefix = "🥇 "
                    If rankCounter = 2 Then rankPrefix = "🥈 "
                    If rankCounter = 3 Then rankPrefix = "🥉 "

                    Dim valueText As String = $"📝 Words: {words}  |  💬 Messages: {messages}  |  🔤 Chars: {chars}"
                
                    DiscordEmbedHelper.AddFieldToEmbed(embedBuilder, $"{rankPrefix}{userName}", valueText, False)
                    rankCounter += 1

                    If rankCounter > 10 Then Exit For
                Next
            Else
                embedBuilder.WithDescription("No activity has been logged for today yet! Start chatting to claim the top spot.")
            End If

            Return embedBuilder.Build()
        End Function
    End Class
End NameSpace
Namespace Classes.Analytics

    ''' <summary>
    ''' Generates HTML markup for rendering the analytics dashboard.
    ''' </summary>
    Friend Class DashboardHtmlGenerator

        ''' <summary>
        ''' The maximum number of bar items displayed in ranking cards.
        ''' </summary>
        Private Const MaxBarItems As Integer = 15

        ''' <summary>
        ''' The maximum number of items displayed in the emoji usage table.
        ''' </summary>
        Private Const MaxEmojiItems As Integer = 15

        ''' <summary>
        ''' The maximum number of items displayed in the loser banner.
        ''' </summary>
        Private Const MaxLoserItems As Integer = 5

        ''' <summary>
        ''' Generates an HTML string containing a styled analytics dashboard from structured summary data.
        ''' </summary>
        ''' <param name="summary">The analytics summary DTO containing categorized statistical data.</param>
        ''' <param name="client">The Discord client context used to resolve emojis.</param>
        ''' <returns>A complete HTML document string ready for rendering.</returns>
        Friend Shared Function GenerateHtmlString(summary As AnalyticsSummaryDto, client As BaseDiscordClient) As String
            Dim links = summary.TopLinks _
                    .GroupBy(Function(x) x.Username) _
                    .Select(Function(g) (g.Key, g.Count())) _
                    .OrderByDescending(Function(x) x.Count) _
                    .ToList()

            Dim quotes = summary.TopQuotes _
                    .GroupBy(Function(x) x.Username) _
                    .Select(Function(g) (g.Key, g.Count())) _
                    .OrderByDescending(Function(x) x.Count) _
                    .ToList()

            Dim emojiReactions = summary.TopEmojis _
                    .GroupBy(Function(x) x.EmojiName) _
                    .Select(Function(g)
                                Dim parsed = ParseEmoji(g.Key, client)
                                Return (parsed.HtmlRepresentation, parsed.DisplayName, g.Count())
                            End Function) _
                    .OrderByDescending(Function(x) x.Count) _
                    .ToList()

            Dim losers = summary.TopLosers _
                    .Select(Function(x) (x.Username, x.Count)) _
                    .OrderByDescending(Function(x) x.Count) _
                    .ToList()

            Return $"<!DOCTYPE html>
                    <html>
                    <head>
                        <meta charset='UTF-8'>
                        <style>{GetStyleSheet()}</style>
                    </head>
                    <body>
                        <div class='dashboard-top'>
                            {BuildBarCard("Links Shared", links, "bar-fill-blue", MaxBarItems, "card-col-sm")}
                            {BuildBarCard("Total Quotes", quotes, "bar-fill-green", MaxBarItems, "card-col-sm")}
                            {BuildEmojiTableCard("Emoji Reactions", emojiReactions, MaxEmojiItems, "card-col-lg")}
                        </div>
                        {BuildLoserBanner("🤡 Loser Counter (Self-Reactions)", losers, MaxLoserItems)}
                    </body>
                    </html>"
        End Function

''' <summary>
        ''' Returns the embedded CSS stylesheet for formatting the dashboard HTML document.
        ''' </summary>
        Private Shared Function GetStyleSheet() As String
            Return "* { box-sizing: border-box; margin: 0; padding: 0; font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; }" &
                   "body { background-color: #f4f5f7; padding: 20px; display: inline-block; width: max-content; }" &
                   ".dashboard-top { display: flex; gap: 20px; margin-bottom: 20px; }" &
                   ".card-col-sm { width: 300px; background: #ffffff; border-radius: 12px; padding: 20px; box-shadow: 0 4px 12px rgba(0,0,0,0.05); border: 1px solid #e1e4e8; }" &
                   ".card-col-lg { width: 340px; background: #ffffff; border-radius: 12px; padding: 20px; box-shadow: 0 4px 12px rgba(0,0,0,0.05); border: 1px solid #e1e4e8; }" &
                   ".card-title { font-size: 20px; font-weight: 700; color: #1a1a1a; margin-bottom: 20px; }" &
                   ".bar-row { margin-bottom: 12px; }" &
                   ".bar-label { font-size: 13px; font-weight: 600; color: #4a5568; margin-bottom: 4px; white-space: nowrap; overflow: hidden; text-overflow: ellipsis; }" &
                   ".bar-container { display: flex; align-items: center; gap: 10px; width: 100%; }" &
                   ".bar-track { background: #edf2f7; height: 22px; border-radius: 11px; overflow: hidden; flex-grow: 1; min-width: 0; }" &
                   ".bar-fill-blue { background: #3182ce; height: 100%; border-radius: 11px; }" &
                   ".bar-fill-green { background: #38a169; height: 100%; border-radius: 11px; }" &
                   ".bar-value { font-size: 13px; font-weight: bold; color: #2d3748; min-width: 35px; text-align: right; flex-shrink: 0; }" &
                   ".emoji-table { width: 100%; border-collapse: collapse; }" &
                   ".emoji-table th { font-size: 12px; color: #718096; padding-bottom: 8px; border-bottom: 2px solid #edf2f7; }" &
                   ".emoji-table td { padding: 8px 0; border-bottom: 1px solid #edf2f7; font-size: 14px; color: #2d3748; }" &
                   ".emoji-icon { font-size: 18px; width: 40px; }" &
                   ".loser-banner { width: 980px; background: #ffffff; border-radius: 12px; padding: 20px; box-shadow: 0 4px 12px rgba(0,0,0,0.05); border: 1px solid #feb2b2; display: block; }" &
                   ".loser-banner .card-title { color: #c53030; }"
        End Function

        ''' <summary>
        ''' Builds an HTML card containing a horizontal bar chart for user statistics.
        ''' </summary>
        Private Shared Function BuildBarCard(title As String, data As List(Of (Username As String, Count As Integer)), fillClass As String, maxItems As Integer, cardClass As String) As String
            If data.Count = 0 Then
                Return $"<div class='{cardClass}'><div class='card-title'>{title}</div><div class='bar-label' style='color:#a0aec0;'>No data recorded.</div></div>"
            End If

            Dim maxVal = If(data.Max(Function(x) x.Count) = 0, 1, data.Max(Function(x) x.Count))

            Dim rows = String.Join(String.Empty, data.Take(maxItems).Select(Function(item)
                                                                                Dim pct As Integer = Math.Max(3, CInt((item.Count / maxVal) * 100))
                                                                                Return $"<div class='bar-row'>
                            <div class='bar-label'><span>{item.Username}</span></div>
                            <div class='bar-container'>
                                <div class='bar-track'><div class='{fillClass}' style='width: {pct}%;'></div></div>
                                <span class='bar-value'>{item.Count:N0}</span>
                            </div>
                          </div>"
                                                                            End Function))

            Return $"<div class='{cardClass}'><div class='card-title'>{title}</div>{rows}</div>"
        End Function

        ''' <summary>
        ''' Builds an HTML table card for displaying emoji usage statistics.
        ''' </summary>
        Private Shared Function BuildEmojiTableCard(title As String, data As List(Of (Emoji As String, Name As String, Count As Integer)), maxItems As Integer, cardClass As String) As String
            Dim tableBody As String

            If data.Count = 0 Then
                tableBody = "<tr><td colspan='3' style='color:#a0aec0; padding:12px 0;'>No emoji data recorded.</td></tr>"
            Else
                tableBody = String.Join(String.Empty, data.Take(maxItems).Select(Function(item)
                                                                                     Return $"<tr>
                                <td class='emoji-icon'>{item.Emoji}</td>
                                <td>{item.Name}</td>
                                <td style='text-align: right; font-weight: bold;'>{item.Count:N0}</td>
                             </tr>"
                                                                                 End Function))
            End If

            Return $"<div class='{cardClass}'>
                        <div class='card-title'>{title}</div>
                        <table class='emoji-table'>
                            <thead>
                                <tr>
                                    <th style='width: 40px; text-align: left;'>Emoji</th>
                                    <th style='text-align: left;'>Emoji Name</th>
                                    <th style='text-align: right;'>Total Reactions</th>
                                </tr>
                            </thead>
                            <tbody>{tableBody}</tbody>
                        </table>
                     </div>"
        End Function

        ''' <summary>
        ''' Builds a prominent banner card highlighting "loser" statistics.
        ''' </summary>
        Private Shared Function BuildLoserBanner(title As String, data As List(Of (Username As String, Count As Integer)), maxItems As Integer) As String
            Dim content As String

            If data.Count = 0 Then
                content = "<div style='color:#a0aec0; font-size: 13px;'>No data recorded.</div>"
            Else
                Dim rows = String.Join(String.Empty, data.Take(maxItems).Select(Function(item)
                                                                                    Return $"<tr>
                                <td style='padding: 8px 0; font-size: 14px; font-weight: 600; color: #4a5568; border-bottom: 1px solid #edf2f7;'>{item.Username}</td>
                                <td style='padding: 8px 0; font-size: 14px; font-weight: bold; color: #c53030; text-align: right; border-bottom: 1px solid #edf2f7;'>{item.Count:N0}</td>
                             </tr>"
                                                                                End Function))

                content = $"<table style='width: 100%; border-collapse: collapse;'><tbody>{rows}</tbody></table>"
            End If

            Return $"<div class='loser-banner'>
                        <div class='card-title'>{title}</div>
                        {content}
                     </div>"
        End Function

        ''' <summary>
        ''' Parses a stored emoji identifier (custom string, colon name, or ID) into HTML markup and a clean display name.
        ''' </summary>
        ''' <param name="rawEmoji">The raw emoji string stored in the database.</param>
        ''' <param name="client">The Discord client context used to resolve emojis.</param>
        ''' <returns>A tuple containing the HTML representation and display name.</returns>
        Private Shared Function ParseEmoji(rawEmoji As String, client As BaseDiscordClient) As (HtmlRepresentation As String, DisplayName As String)
            If String.IsNullOrWhiteSpace(rawEmoji) Then
                Return ("❓", "Unknown")
            End If

            ' 1. Custom Discord Emoji: <:name:id> or <a:name:id> -> Render as <img> tag using Discord's CDN
            Dim match As Match = Regex.Match(rawEmoji, "<(a)?:(?<name>\w+):(?<id>\d+)>")
            If match.Success Then
                Dim emojiId As String = match.Groups("id").Value
                Dim emojiName As String = match.Groups("name").Value
                Dim isAnimated As Boolean = match.Groups("1").Value = "a"
                Dim ext As String = If(isAnimated, "gif", "png")

                Dim imgUrl As String = $"https://cdn.discordapp.com/emojis/{emojiId}.{ext}"
                Dim htmlTag As String = $"<img src='{imgUrl}' style='width: 20px; height: 20px; vertical-align: middle;' />"
                
                Return (htmlTag, $":{emojiName}:")
            End If

            ' 2. Standard named emoji: :muscle: -> Look up actual Unicode character directly using BaseDiscordClient
            Try
                If client IsNot Nothing Then
                    Dim dEmoji = DiscordEmoji.FromName(client, rawEmoji, False)
                    If dEmoji IsNot Nothing Then
                        Return (dEmoji.Name, rawEmoji)
                    End If
                End If
            Catch
                ' Fallback if lookup fails
            End Try

            ' 3. Unicode character or raw fallback
            Return (rawEmoji, rawEmoji)
        End Function
    End Class
End Namespace
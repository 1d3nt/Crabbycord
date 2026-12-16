Imports Crabbycord.Classes.Analytics.Classes

Namespace Classes.Analytics

    ''' <summary>
    ''' Processes raw Discord events to extract and route analytics metrics.
    ''' </summary>
    Friend Class AnalyticsProcessor

        ''' <summary>
        ''' Regex pattern to match http/https URLs and bare www. domain links.
        ''' </summary>
        Private Const UrlPattern As String = "(?:https?://|www\.)[^\s<>""']+"

        ''' <summary>
        ''' Regex pattern to match custom Discord emojis (<c>&lt;:name:id&gt;</c> or <c>&lt;a:name:id&gt;</c>) and standard Unicode emojis.
        ''' </summary>
        Private Const EmojiPattern As String = "<a?:[a-zA-Z0-9_]+:[0-9]+>"

        ''' <summary>
        ''' Processes incoming messages by extracting links, emojis, and native replies/quotes into analytics models.
        ''' </summary>
        ''' <param name="e">The <see cref="MessageCreateEventArgs"/> instance containing message context.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        Friend Shared Async Function ProcessMessageAsync(sender As DiscordClient, e As MessageCreateEventArgs) As Task
            If String.IsNullOrWhiteSpace(e.Message.Content) Then
                Exit Function
            End If

            Dim context As New BotInteractionContext With {
                        .Channel = e.Channel,
                        .Member = TryCast(e.Author, DiscordMember),
                        .Message = e.Message.Content
                    }

            Using dbService As New AnalyticsDatabaseService(context)
                Dim linkStatsList As List(Of UserLinkStats) = ExtractLinkStats(e)
                If linkStatsList.Count > 0 Then
                    Await dbService.InsertLinkStatsIntoDatabaseAsync(linkStatsList).ConfigureAwait(False)
                End If

                Dim emojiStatsList As List(Of UserEmojiStats) = ExtractEmojiStats(sender, e)
                If emojiStatsList.Count > 0 Then
                    Await dbService.InsertEmojiStatsIntoDatabaseAsync(emojiStatsList).ConfigureAwait(False)
                End If

                Dim quoteStatsList As List(Of UserQuoteStats) = ExtractQuoteStats(e)
                If quoteStatsList.Count > 0 Then
                    Await dbService.InsertQuoteStatsIntoDatabaseAsync(quoteStatsList).ConfigureAwait(False)
                End If
            End Using
        End Function

        ''' <summary>
        ''' Processes added reactions to detect self-reactions (Loser Counter).
        ''' </summary>
        Friend Shared Async Function ProcessReactionAsync(e As MessageReactionAddEventArgs) As Task
            If e.User Is Nothing OrElse e.Message Is Nothing Then Return

            Dim member As DiscordMember = Await BotInstance.GetDiscordMemberAsync(e.User.Id).ConfigureAwait(False)
            If member Is Nothing Then Return

            Dim context As New BotInteractionContext With {
                        .Channel = e.Channel,
                        .Member = member,
                        .Message = e.Message.Content
                    }

            Using dbService As New AnalyticsDatabaseService(context)
                Dim reactionEmojiStatsList As List(Of UserEmojiStats) = ExtractReactionEmojiStats(e)
                If reactionEmojiStatsList.Count > 0 Then
                    Await dbService.InsertReactionStatsIntoDatabaseAsync(reactionEmojiStatsList).ConfigureAwait(False)
                End If

                Dim message = Await e.Channel.GetMessageAsync(e.Message.Id).ConfigureAwait(False)
                If message?.Author Is Nothing Then Return

                If e.User.Id = message.Author.Id Then
                    Dim loserStats As New UserLoserStats With {
                                .UserId = e.User.Id,
                                .Username = e.User.Username,
                                .Count = 1,
                                .CreatedAt = DateTime.UtcNow
                            }
                    Await dbService.InsertLoserStatsIntoDatabaseAsync(loserStats).ConfigureAwait(False)
                End If
            End Using
        End Function

#Region " Extraction Helpers "

        ''' <summary>
        ''' Extracts all link URLs from a message content and maps them to <see cref="UserLinkStats"/> models.
        ''' </summary>
        Private Shared Function ExtractLinkStats(e As MessageCreateEventArgs) As List(Of UserLinkStats)
            Dim urlRegex = Instance.GetRegex(UrlPattern, RegexOptions.IgnoreCase)

            If urlRegex Is Nothing Then
                Return New List(Of UserLinkStats)()
            End If

            Return urlRegex.Matches(e.Message.Content).
                Cast(Of Match)().
                Select(Function(match) New UserLinkStats With {
                            .UserId = e.Author.Id,
                            .Username = e.Author.Username,
                            .LinkUrl = match.Value
                          }).
                ToList()
        End Function

#Region " Emoji Extraction "

        ''' <summary>
        ''' Extracts all custom and standard emojis from a message.
        ''' </summary>
        ''' <remarks>
        ''' This overload extracts both custom and standard Unicode emojis:
        ''' - Custom emojis in the form &lt;:name:id&gt; and &lt;a:name:id&gt; are extracted by ExtractCustomEmojis(messageText, userId, username).
        ''' - Standard Unicode emojis are extracted using DSharpPlus by ExtractStandardEmojis(sender, messageText, userId, username).
        ''' </remarks>
        ''' <param name="sender">The Discord client used for DSharpPlus emoji parsing.</param>
        ''' <param name="e">The <see cref="MessageCreateEventArgs"/> containing the message and author.</param>
        ''' <returns>A list of <see cref="UserEmojiStats"/> representing emojis found in the message.</returns>
        Private Shared Function ExtractEmojiStats(sender As DiscordClient, e As MessageCreateEventArgs) As List(Of UserEmojiStats)
            Dim emojiStats As New List(Of UserEmojiStats)()
            Dim messageText As String = e.Message.Content
            Dim userId As ULong = e.Author.Id
            Dim username As String = e.Author.Username

            emojiStats.AddRange(ExtractCustomEmojis(messageText, userId, username))
            emojiStats.AddRange(ExtractStandardEmojis(sender, messageText, userId, username))

            Return emojiStats
        End Function

        ''' <summary>
        ''' Helper: Extracts raw custom Discord emoji tags (&lt;:name:id&gt; or &lt;a:name:id&gt;).
        ''' </summary>
        ''' <remarks>
        ''' This overload accepts raw message text and user identity. It finds custom emoji tags that
        ''' match the <see cref="EmojiPattern"/> and maps each match to a <see cref="UserEmojiStats"/>.
        ''' Other overloads may accept a <see cref="MessageCreateEventArgs"/> or a pre-parsed token list.
        ''' </remarks>
        ''' <param name="messageText">Raw message content to search for custom emoji tags.</param>
        ''' <param name="userId">The ID of the user who sent the message.</param>
        ''' <param name="username">The username of the user who sent the message.</param>
        ''' <returns>A list of <see cref="UserEmojiStats"/> representing each custom emoji tag found.</returns>
        Private Shared Function ExtractCustomEmojis(messageText As String, userId As ULong, username As String) As List(Of UserEmojiStats)
            Dim customEmojiRegex = Instance.GetRegex(EmojiPattern)

            If customEmojiRegex Is Nothing Then
                Return New List(Of UserEmojiStats)()
            End If

            Return customEmojiRegex.Matches(messageText).
                Cast(Of Match)().
                Select(Function(match) New UserEmojiStats With {
                            .UserId = userId,
                            .Username = username,
                            .EmojiName = match.Value
                          }).
                ToList()
        End Function

        ''' <summary>
        ''' Helper: Extracts standard Unicode emojis using native DSharpPlus parsing.
        ''' </summary>
        ''' <remarks>
        ''' This overload scans the provided raw message text for Unicode emoji code points.
        ''' It advances by surrogate pairs when necessary, validates each candidate using the
        ''' DSharpPlus.Entities.DiscordEmoji type, and resolves a DSharpPlus.Entities.DiscordEmoji
        ''' instance via its FromUnicode method to obtain a normalized emoji name.
        ''' Other overloads may accept <see cref="MessageCreateEventArgs"/> or a tokenized input.
        ''' </remarks>
        ''' <param name="sender">The Discord client used for resolving Unicode emojis to DSharpPlus objects.</param>
        ''' <param name="messageText">Raw message content to scan for Unicode emoji characters.</param>
        ''' <param name="userId">The ID of the user who sent the message.</param>
        ''' <param name="username">The username of the user who sent the message.</param>
        ''' <returns>A list of <see cref="UserEmojiStats"/> representing each standard emoji found.</returns>
        Private Shared Function ExtractStandardEmojis(sender As DiscordClient, messageText As String, userId As ULong, username As String) As List(Of UserEmojiStats)
            Dim results As New List(Of UserEmojiStats)()
            Dim charIndex = 0

            While charIndex < messageText.Length
                Dim stepSize = If(Char.IsSurrogatePair(messageText, charIndex), 2, 1)
                Dim candidate = messageText.Substring(charIndex, stepSize)

                If DiscordEmoji.IsValidUnicode(candidate) Then
                    Dim discordEmojiObj = DiscordEmoji.FromUnicode(sender, candidate)
                    Dim emojiName As String = discordEmojiObj.GetDiscordName()

                    results.Add(New UserEmojiStats With {
                                    .UserId = userId,
                                    .Username = username,
                                    .EmojiName = emojiName,
                                    .CreatedAt = DateTime.UtcNow
                                   })
                    charIndex += stepSize
                Else
                    charIndex += 1
                End If
            End While

            Return results
        End Function
#End Region ' Emoji Extraction

#Region " Quote/reply Extraction "

        ''' <summary>
        ''' Extracts quotes from both native Discord replies and manual markdown blockquotes.
        ''' </summary>
        ''' <remarks>
        ''' This method aggregates quote metrics from two sources:
        ''' - Native Discord replies: detected and converted to <see cref="UserQuoteStats"/> by <c>ExtractReplyQuote(e)</c> when a referenced message exists.
        ''' - Manual markdown blockquotes: lines or blocks beginning with '>' or '>>>' are parsed by <c>ExtractMarkdownQuotes(e)</c>.
        ''' </remarks>
        ''' <param name="e">The <see cref="MessageCreateEventArgs"/> containing the message and author.</param>
        ''' <returns>A list of <see cref="UserQuoteStats"/> representing all quotes found in the message.</returns>
        Private Shared Function ExtractQuoteStats(e As MessageCreateEventArgs) As List(Of UserQuoteStats)
            Dim quoteStats As New List(Of UserQuoteStats)()

            quoteStats.AddRange(ExtractReplyQuote(e))
            quoteStats.AddRange(ExtractMarkdownQuotes(e))

            Return quoteStats
        End Function

        ''' <summary>
        ''' Helper: Extracts a quote from a native Discord reply using DSharpPlus properties.
        ''' </summary>
        ''' <remarks>
        ''' When a message is a native Discord reply, DSharpPlus populates <c>e.Message.ReferencedMessage</c>.
        ''' This method reads the referenced message (if present), normalizes empty content to the
        ''' placeholder "[No Text / Embed / Attachment]", and returns a single-item list containing
        ''' a <see cref="UserQuoteStats"/> for the reply. An empty list is returned when no referenced
        ''' message exists. The list return type is used so the result can be concatenated with other
        ''' quote sources by callers of this helper.
        ''' </remarks>
        ''' <param name="e">The <see cref="MessageCreateEventArgs"/> containing the message context.</param>
        ''' <returns>
        ''' A list containing the replied quote as a <see cref="UserQuoteStats"/>, or an empty list if
        ''' the message is not a native reply.
        ''' </returns>
        Private Shared Function ExtractReplyQuote(e As MessageCreateEventArgs) As List(Of UserQuoteStats)
            Dim results As New List(Of UserQuoteStats)()

            If e.Message.ReferencedMessage IsNot Nothing Then
                Dim targetMessage = e.Message.ReferencedMessage
                Dim quoteContent = If(String.IsNullOrWhiteSpace(targetMessage.Content), "[No Text / Embed / Attachment]", targetMessage.Content)

                results.Add(New UserQuoteStats With {
                    .UserId = e.Author.Id,
                    .Username = e.Author.Username,
                    .QuoteText = quoteContent
                })
            End If

            Return results
        End Function

        ''' <summary>
        ''' Helper: Extracts manual markdown blockquotes (&gt; or &gt;&gt;&gt;) from the message content.
        ''' </summary>
        ''' <remarks>
        ''' This helper scans the raw message content for lines that begin with the markdown blockquote
        ''' tokens '>' or '>>>'. It splits the message into lines, trims leading whitespace, and
        ''' identifies lines that start with '>' as blockquotes. Leading '>' characters and a
        ''' following single space are removed to produce the cleaned quote text. Empty or whitespace-only
        ''' quote lines are ignored. The resulting quotes are mapped to <see cref="UserQuoteStats"/> so
        ''' they can be aggregated with other quote sources.
        ''' </remarks>
        ''' <param name="e">The <see cref="MessageCreateEventArgs"/> containing the message and author.</param>
        ''' <returns>A list of <see cref="UserQuoteStats"/> representing manual markdown blockquotes found in the message.</returns>
        Private Shared Function ExtractMarkdownQuotes(e As MessageCreateEventArgs) As List(Of UserQuoteStats)
            Dim content As String = e.Message.Content

            If String.IsNullOrWhiteSpace(content) OrElse Not content.Contains(">"c) Then
                Return New List(Of UserQuoteStats)()
            End If

            Dim lines = content.Split({vbCrLf, vbLf}, StringSplitOptions.RemoveEmptyEntries)

            Return (From line In lines
                    Let trimmedLine = line.TrimStart()
                    Where trimmedLine.StartsWith(">"c)
                    Let cleanQuote = trimmedLine.TrimStart(">"c, " "c)
                    Where Not String.IsNullOrWhiteSpace(cleanQuote)
                    Select New UserQuoteStats With {
                            .UserId = e.Author.Id,
                            .Username = e.Author.Username,
                            .QuoteText = cleanQuote
                        }).ToList()
        End Function

#End Region ' Quote/reply Extraction

#Region " Message Reactions "

        ''' <summary>
        ''' Extracts emoji analytics from a reaction add event and returns a list of <see cref="UserEmojiStats"/>.
        ''' </summary>
        ''' <param name="e">The <see cref="MessageReactionAddEventArgs"/> containing reaction and user information.</param>
        ''' <returns>A list of <see cref="UserEmojiStats"/> representing the reaction emoji(s) and the reacting user.</returns>
        Private Shared Function ExtractReactionEmojiStats(e As MessageReactionAddEventArgs) As List(Of UserEmojiStats)
            Dim emojiStats As List(Of UserEmojiStats) = ExtractReactionEmoji(e.Emoji, e.User.Id, e.User.Username)
            Return emojiStats
        End Function

        ''' <summary>
        ''' Creates a <see cref="UserEmojiStats"/> for a single reaction emoji.
        ''' </summary>
        ''' <param name="emoji">The <see cref="DiscordEmoji"/> that was added as a reaction.</param>
        ''' <param name="userId">The ID of the user who added the reaction.</param>
        ''' <param name="username">The username of the user who added the reaction.</param>
        ''' <returns>A list containing a single <see cref="UserEmojiStats"/> for the provided emoji and user.</returns>
        ''' <remarks>
        ''' Custom guild emojis have Id &gt; 0 (use <c>GetDiscordName()</c>),
        ''' Unicode emojis have Id = 0 (use <c>Name</c>).
        ''' </remarks>
        Private Shared Function ExtractReactionEmoji(emoji As DiscordEmoji, userId As ULong, username As String) As List(Of UserEmojiStats)
            Dim formattedEmoji As String

            If emoji.Id > 0 Then
                ' Custom Guild Emoji (local or Nitro): construct full Discord tag
                Dim prefix As String = If(emoji.IsAnimated, "<a:", "<:")
                formattedEmoji = $"{prefix}{emoji.Name}:{emoji.Id}>"
            Else
                ' Standard Unicode Emoji: use GetDiscordName() to get the shortcode (e.g. :sunglasses:)
                formattedEmoji = emoji.GetDiscordName()
            End If

            Return New List(Of UserEmojiStats) From {
                New UserEmojiStats With {
                        .UserId = userId,
                        .Username = username,
                        .EmojiName = formattedEmoji
                    }
                }
        End Function
#End Region ' Extraction Helpers

#End Region ' Extraction Helpers

    End Class
End Namespace
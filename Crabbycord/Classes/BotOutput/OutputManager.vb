Imports Crabbycord.Classes.BotResponses
Imports Crabbycord.Classes.BotResponses.Memes
Imports Crabbycord.Classes.BotOutput.UserStatsHandler
Imports Crabbycord.Classes.BotOutput.TellServiceHandler
Imports Crabbycord.Classes.BotOutput.DiscordLinkHandlers.YouTubeLinkManagement

Namespace Classes.BotOutput

    ''' <summary>
    ''' This class is responsible for managing the output of the bot. It includes methods for handling
    ''' bot messages, displaying information on deleted messages, and various utility methods for 
    ''' processing messages. It uses regular expressions to match patterns in the messages and 
    ''' dispatches the appropriate response or action based on the matched pattern.
    ''' </summary>
    Friend MustInherit Class OutputManager

        ''' <summary>
        ''' The Tenor GIF URL for the Rednex "Old Pop in an Oak" trigger.
        ''' </summary>
        Private Const RednexGifUrl As String = "https://tenor.com/view/rednex-old-pop-in-an-oak-gif-21063881"

        ''' <summary>
        ''' The Tenor GIF URL for the Ricky Berwick "I love crackers" response.
        ''' </summary>
        Private Const CrackersResponseGifUrl As String = "https://c.tenor.com/duktlz53wg0AAAAC/i-love-crackers-ricky-berwick.gif"

#Region " Regular Expressions Constants "

        '''' <summary>
        '''' The command api pattern.
        '''' </summary>
        Private Const CommandPattern As String = "(?<=^\bcrabby ).*$"

        ''' <summary>
        ''' The Bot mention regular expression pattern.
        ''' </summary>
        Private Const MentionedPattern As String = "(?=\b(crabby|crabz|crab|krabby|krab)\b)"

        ''' <summary>
        ''' The greetings regular expression pattern.
        ''' </summary>
        Private Const GreetingPattern As String = "(?=\b(hello|hi|hey|howdy|boo|allo)\b)"

        ''' <summary>
        ''' The YouTube regular expression pattern.
        ''' </summary>
        ''' <![CDATA[^(https?\:\/\/)?(www\.)?(youtube\.com|youtu\.?be)\/.+$</example>]]>
        Private Const YoutubePattern As String = "(?:https?:\/\/)?(?:www\.)?(?:youtube\.com\/(?:[^\/]+\/.+\/|(?:v|e(?:mbed)?)\/|.*[?&]v=)|youtu\.be\/|youtube\.com\/shorts\/|youtube\.com\/live\/)([^""&?\/\s]{11})"

        ''' <summary>
        ''' The rage emojis mention regular expression pattern.
        ''' </summary>
        Private Const RageEmojisPattern As String = "(?=.*\b(:rage:|angry|mad|fuck off|cunt|bamboo\b))"

        ''' <summary>
        ''' The heart emojis mention regular expression pattern.
        ''' </summary>
        ''' <![CDATA[(?=.*(<3|:heart:|love|smitten))]]>
        Private Const HeartEmojisPattern As String = "(?=.*\b(<3|:heart:|love|smitten|loves)\b)"

        ''' <summary>
        ''' The user summon regular expression pattern.
        ''' </summary>
        Private Const SummonPattern As String = "(?<=^\bsummon ).*$"

        ''' <summary>
        ''' The tell user or role regular expression pattern.
        ''' </summary>
        Private Const TellUserPattern As String = "^tell\s+<@!?[&]?\d{17,20}>(.*)$"

        ''' <summary>
        ''' The emoji user regular expression pattern.
        ''' </summary>
        Private Const EmojiUserPattern As String = "(?<=^\bemoji ).*$"

        ''' <summary>
        ''' The meme starts with regular expression pattern.
        ''' </summary>
        Private Const StartsWithPattern As String = "^\.[a-z]+"

        ''' <summary>
        ''' The leaving message with regular expression pattern.
        ''' </summary>
        Private Const LeavingMessagePattern As String = "(?=.*\b(does|leaves|departs|sleeps|night|bed|sleepy)\b)"

#End Region ' Regular Expressions Constants

        ''' <summary>
        ''' Responsible for handling all bot messages to the appropriate channels.
        ''' </summary>
        ''' <param name="e">Represents arguments for MessageCreateEventArgs event.</param>
        ''' <remarks>
        ''' The SupportedOSPlatform attribute is used only for the <see cref="DisplayMemeIfExists"/> legacy class.
        ''' </remarks>
        Friend Shared Async Sub MessageCreateManager(e As MessageCreateEventArgs)
            Try
                If e.Author.IsBot Then
                    Exit Sub
                End If

                Dim discordMessage = e.Message
                Dim channel = e.Channel
                Dim content = e.Message.Content
                Dim member = Await BotInstance.GetDiscordMemberAsync(e.Author.Id).ConfigureAwait(False)

                Await HandleUserStatsTracker(channel, member, content).ConfigureAwait(False)

                Select Case True
                    Case Instance.GetRegex(TellUserPattern, RegexOptions.IgnoreCase).IsMatch(content) : Await HandleTellUserMessageAsync(channel, member, content).ConfigureAwait(False) : Exit Sub
                    Case discordMessage.Content = RednexGifUrl : Await channel.SendMessageAsync(CrackersResponseGifUrl).ConfigureAwait(False)
                    Case Instance.GetRegex(YoutubePattern, RegexOptions.IgnoreCase).IsMatch(content) : Await YouTubeLinkFactory.HandleYouTubeLinkAsync(discordMessage, channel, member).ConfigureAwait(False): Exit Sub
                    Case Instance.GetRegex(SummonPattern, RegexOptions.IgnoreCase).IsMatch(content) : Await SummonMessageHandler.Summoned(New BotInteractionContext With {.Member = member, .Channel = channel, .Message = SummonBuilder(content)}).ConfigureAwait(False) : Exit Sub
                    Case Instance.GetRegex(EmojiUserPattern, RegexOptions.IgnoreCase).IsMatch(content) : Await EmojiUser.CreateEmojiUserMessage(channel, member, content).ConfigureAwait(False): Exit Sub
                    Case Instance.GetRegex(StartsWithPattern, RegexOptions.IgnoreCase).IsMatch(content) : DisplayMemeIfExists.Display(discordMessage, channel, member, Instance.GetRegex(StartsWithPattern, RegexOptions.IgnoreCase).Match(content).Value) : Exit Sub
                            Case Instance.GetRegex(CommandPattern, RegexOptions.IgnoreCase).IsMatch(content)
                                CommandFactory.DispatchCommand(New BotInteractionContext With {
                                    .Member = member,
                                    .Channel = channel,
                                    .Message = ExtractCommand(content),
                                    .ReplyText = discordMessage.ReferencedMessage?.Content
                                })
                                Exit Sub
                End Select

                If CBool(BotRandom.Instance.Next(0, ResponseExecutionProbability)) Then
                    Select Case True
                        Case Instance.GetRegex(MentionedPattern, RegexOptions.IgnoreCase).IsMatch(content) : BotMentionedHandler.RespondToBotMentionAsync(channel, discordMessage.Content)
                        Case Instance.GetRegex(GreetingPattern, RegexOptions.IgnoreCase).IsMatch(content) : BotGreetingsMessagesHandler.GreetingsMentionedAsync(channel)
                        Case Instance.GetRegex(RageEmojisPattern, RegexOptions.IgnoreCase).IsMatch(content) : RageMentionHandler.Mentioned(channel, member.DisplayName)
                        Case Instance.GetRegex(HeartEmojisPattern, RegexOptions.IgnoreCase).IsMatch(content) : HeartMentionHandler.RespondToMentionAsync(channel, content, member.DisplayName)
                        Case Instance.GetRegex(LeavingMessagePattern, RegexOptions.IgnoreCase).IsMatch(content) : LeavingMessageHandler.MentionedAsync(channel, member.DisplayName)
                    End Select
                End If
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("OutputManager", "MessageCreateManager", e.Channel, e.Message.Content, ex)
            End Try
        End Sub

        ''' <summary>
        ''' Handles user messaging statistics processing, isolating the storage service lifecycle inside a using statement.
        ''' </summary>
        ''' <param name="channel">The Discord channel where the message was sent.</param>
        ''' <param name="member">The Discord member who sent the message.</param>
        ''' <param name="content">The content of the message.</param>
        Private Shared Async Function HandleUserStatsTracker(channel As DiscordChannel, member As DiscordMember, content As String) As Task
            Dim interactionData As New BotInteractionContext With {
                    .Channel = channel,
                    .Member = member,
                    .Message = content ' Passing the content variable to the .Message property
                    }

            Using statsService As New UserStatsStorageService(interactionData)
                Await statsService.InsertMessageIntoDatabaseAsync().ConfigureAwait(false)
            End Using
        End Function

        ''' <summary>
        ''' Handles the tell user or role message functionality.
        ''' </summary>
        ''' <param name="channel">The Discord channel where the message was sent.</param>
        ''' <param name="member">The Discord member who sent the message.</param>
        ''' <param name="message">The content of the message.</param>
        Private Shared Async Function HandleTellUserMessageAsync(channel As DiscordChannel, member As DiscordMember, message As String) As Task
            If Not member.IsBotBlackList() Then
                Dim interactionData As New BotInteractionContext With {
                            .Channel = channel,
                            .Member = member,
                            .Message = message
                        }

                Using tellMessageService As New TellMessageStorageService(interactionData)
                    Await tellMessageService.InsertMessageIntoDatabase().ConfigureAwait(False)
                End Using
            End If
        End Function
        ''' <summary>
        ''' Displays information on the deleted message in the Discord channel.
        ''' </summary>
        ''' <param name="e">Represents arguments for the MessageDeleteEventArgs event.</param>
        ''' <remarks>
        ''' This method checks whether the bot has deleted the message using the SharedResources.BotIsDeletingMessage flag.
        ''' If the bot was responsible for the deletion, it sends a confirmation message to the channel and resets the flag.
        ''' If another user or administrator deleted the message, the method retrieves the member's display name
        ''' who deleted the message and calls another method to handle this notification.
        ''' </remarks>
        Friend Shared Async Sub HandleMessageDeletion(e As MessageDeleteEventArgs)
            If Not SharedResources.BotIsDeletingMessage Then
                Dim member = Await BotInstance.GetDiscordMemberAsync(e.Message.Author.Id).ConfigureAwait(false)
                Await MessageDeletedHandler.MentionedAsync(e.Channel, member).ConfigureAwait(false)
            End If

            SharedResources.BotIsDeletingMessage = False
        End Sub

        ''' <summary>
        ''' Builds a copy of this string to uppercase when a string has been summoned. 
        ''' </summary>
        ''' <param name="message">Gets the message's content.</param>
        ''' <returns>The uppercase equivalent of the current string.</returns>
        Private Shared Function SummonBuilder(message As String) As String
            Dim content As String = message
            Return Instance.GetRegex(SummonPattern, RegexOptions.IgnoreCase).Match(content).Value.ToUpper()
        End Function

        ''' <summary>
        ''' Extracts the command for the command factory.
        ''' </summary>
        ''' <param name="message">Gets the message's content.</param>
        ''' <returns>The string minus the first word.</returns>
        Private Shared Function ExtractCommand(message As String) As String
            Dim content As String = message
            Return Instance.GetRegex(CommandPattern, RegexOptions.IgnoreCase).Match(content).Value
        End Function
    End Class
End Namespace


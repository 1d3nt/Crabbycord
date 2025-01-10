Imports Crabbycord.Classes.BotOutput.DiscordLinkHandlers.YouTubeLinkManagement
Imports Crabbycord.Classes.BotOutput.TellServiceHandler
Imports Crabbycord.Classes.BotResponses
Imports Crabbycord.Classes.BotResponses.Memes


Namespace Classes.BotOutput

    ''' <summary>
    ''' This class is responsible for managing the output of the bot. It includes methods for handling
    ''' bot messages, displaying information on deleted messages, and various utility methods for 
    ''' processing messages. It uses regular expressions to match patterns in the messages and 
    ''' dispatches the appropriate response or action based on the matched pattern.
    ''' </summary>
    Friend MustInherit Class OutputManager

#Region "Regular Expressions"

        ''' <summary>
        ''' Represents a pseudo-random number generator, which is an algorithm that produces a sequence of numbers that meet certain statistical requirements for randomness.
        ''' </summary>
        Private Shared ReadOnly Rng As New Random

        ''' <summary>
        ''' The command api pattern.
        ''' </summary>
        Private Const CommandPattern As String = "(?<=^\bcrabby ).*$"

        ''' <summary>
        ''' The command match instance.
        ''' </summary>
        Private Shared ReadOnly CommandMatch As New Regex(CommandPattern, RegexOptions.IgnoreCase Or RegexOptions.Compiled)

        ''' <summary>
        ''' The Bot mention regular expression pattern.
        ''' </summary>
        Private Const MentionedPattern As String = "(?=\b(crabby|crabz|crab|krabby|krab)\b)"

        ''' <summary>
        ''' The Bot mention regular expression instance.
        ''' </summary>
        Private Shared ReadOnly MentionedMatch As New Regex(MentionedPattern, RegexOptions.IgnoreCase Or RegexOptions.Compiled)

        ''' <summary>
        ''' The greetings regular expression pattern.
        ''' </summary>
        Private Const GreetingPattern As String = "(?=\b(hello|hi|hey|howdy|boo|allo)\b)"

        ''' <summary>
        ''' The greetings regular expression instance.
        ''' </summary>
        Private Shared ReadOnly GreetingMatch As New Regex(GreetingPattern, RegexOptions.IgnoreCase Or RegexOptions.Compiled)

        ''' <summary>
        ''' The YouTube regular expression pattern.
        ''' </summary>
        ''' <![CDATA[^(https?\:\/\/)?(www\.)?(youtube\.com|youtu\.?be)\/.+$</example>]]>
        Private Const YoutubePattern As String = "(?:https?:\/\/)?(?:www\.)?(?:youtube\.com\/(?:[^\/]+\/.+\/|(?:v|e(?:mbed)?)\/|.*[?&]v=)|youtu\.be\/|youtube\.com\/shorts\/|youtube\.com\/live\/)([^""&?\/\s]{11})"

        ''' <summary>
        ''' The YouTube regular expression instance.
        ''' </summary>
        Private Shared ReadOnly YoutubeMatch As New Regex(YoutubePattern, RegexOptions.IgnoreCase Or RegexOptions.Compiled)

        ''' <summary>
        ''' The rage emojis mention regular expression pattern.
        ''' </summary>
        Private Const RageEmojisPattern As String = "(?=.*\b(:rage:|angry|mad|fuck off|cunt|bamboo\b))"

        ''' <summary>
        ''' The rage emojis mention regular expression instance.
        ''' </summary>
        Private Shared ReadOnly RageEmojisMatch As New Regex(RageEmojisPattern, RegexOptions.IgnoreCase Or RegexOptions.Compiled)

        ''' <summary>
        ''' The heart emojis mention regular expression pattern.
        ''' </summary>
        ''' <![CDATA[(?=.*(<3|:heart:|love|smitten))]]>
        Private Const HeartEmojisPattern As String = "(?=.*\b(<3|:heart:|love|smitten|loves)\b)"

        ''' <summary>
        ''' The heart mention regular expression instance.
        ''' </summary>
        Private Shared ReadOnly HeartEmojisMatch As New Regex(HeartEmojisPattern, RegexOptions.IgnoreCase Or RegexOptions.Compiled)

        ''' <summary>
        ''' The user summon regular expression pattern.
        ''' </summary>
        Private Const SummonPattern As String = "(?<=^\bsummon ).*$"

        ''' <summary>
        ''' The user summon regular expression instance.
        ''' </summary>
        Private Shared ReadOnly SummonMatch As New Regex(SummonPattern, RegexOptions.IgnoreCase Or RegexOptions.Compiled)

        ''' <summary>
        ''' The tell user regular expression pattern.
        ''' </summary>
        Private Const TellUserPattern As String = "^tell <@\d{18}>(.*)$"

        ''' <summary>
        ''' The user tell regular expression instance.
        ''' </summary>
        Private Shared ReadOnly TellUserMatch As New Regex(TellUserPattern, RegexOptions.IgnoreCase Or RegexOptions.Compiled)

        ''' <summary>
        ''' The emoji user regular expression pattern.
        ''' </summary>
        Private Const EmojiUserPattern As String = "(?<=^\bemoji ).*$"

        ''' <summary>
        ''' The emoji user regular expression instance.
        ''' </summary>
        Private Shared ReadOnly EmojiUserMatch As New Regex(EmojiUserPattern, RegexOptions.IgnoreCase Or RegexOptions.Compiled)

        ''' <summary>
        ''' The meme starts with regular expression pattern.
        ''' </summary>
        Private Const StartsWithPattern As String = "^\.[a-z]+"

        ''' <summary>
        ''' The user summon regular expression instance.
        ''' </summary>
        Private Shared ReadOnly StartsWithMatch As New Regex(StartsWithPattern, RegexOptions.IgnoreCase Or RegexOptions.Compiled)

        ''' <summary>
        ''' The leaving message with regular expression pattern.
        ''' </summary>
        Private Const LeavingMessagePattern As String = "(?=.*\b(does|leaves|departs|sleeps|night|bed|sleepy)\b)"

        ''' <summary>
        ''' The leaving message regular expression instance.
        ''' </summary>
        Private Shared ReadOnly LeavingMessageMatch As New Regex(LeavingMessagePattern, RegexOptions.IgnoreCase Or RegexOptions.Compiled)
#End Region ' Regular Expressions

        ''' <summary>
        ''' Responsible for handling all bot messages to the appropriate channels.
        ''' </summary>
        ''' <param name="e">Represents arguments for MessageCreateEventArgs event.</param>
        ''' <remarks>
        ''' The SupportedOSPlatform attribute is used only for the <see cref="DisplayMemeIfExists"/> legacy class.
        ''' </remarks>
        Friend Shared Async Sub MessageCreateManager(e As MessageCreateEventArgs)
            Try
                Dim discordMessage = e.Message
                Dim channel = e.Channel
                Dim content = e.Message.Content
                Dim member = BotInstance.GetDiscordMemberAsync(e.Author.Id).Result

                Select Case True
                    Case TellUserMatch.IsMatch(content) : HandleTellUserMessage(channel, member, content) : Exit Sub
                    Case discordMessage.Content = "https://tenor.com/view/rednex-old-pop-in-an-oak-gif-21063881" : Await channel.SendMessageAsync("https://c.tenor.com/duktlz53wg0AAAAC/i-love-crackers-ricky-berwick.gif")
                    Case YoutubeMatch.IsMatch(content) : YouTubeLinkFactory.HandleYouTubeLinkAsync(discordMessage, channel, member) : Exit Sub
                    Case SummonMatch.IsMatch(content) : SummonMessageHandler.Summoned(channel, SummonBuilder(content)) : Exit Sub
                    Case EmojiUserMatch.IsMatch(content) : Await EmojiUser.CreateEmojiUserMessage(channel, member, content) : Exit Sub
                    Case StartsWithMatch.IsMatch(content) : DisplayMemeIfExists.Display(discordMessage, channel, member, StartsWithMatch.Match(content).Value) : Exit Sub
                    Case CommandMatch.IsMatch(content) : CommandFactory.DispatchCommand(New DiscordInteractionData With {.Member = member, .Channel = channel, .Message = ExtractCommand(content)}) : Exit Sub
                End Select

                If CBool(Rng.Next(0, ResponseExecutionProbability)) Then
                    Select Case True
                        Case MentionedMatch.IsMatch(content) : BotMentionedHandler.RespondToBotMentionAsync(channel, discordMessage.Content)
                        Case GreetingMatch.IsMatch(content) : BotGreetingsMessagesHandler.GreetingsMentionedAsync(channel)
                        Case RageEmojisMatch.IsMatch(content) : RageMentionHandler.Mentioned(channel, member.DisplayName)
                        Case HeartEmojisMatch.IsMatch(content) : HeartMentionHandler.RespondToMentionAsync(channel, content, member.DisplayName)
                        Case LeavingMessageMatch.IsMatch(content) : LeavingMessageHandler.MentionedAsync(channel, member.DisplayName)
                    End Select
                End If
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("OutputManager", "MessageCreateManager", e.Channel, e.Message.Content, ex)
            End Try
        End Sub

        ''' <summary>
        ''' Handles the tell user message functionality, integrating both the old and new implementations.
        ''' </summary>
        ''' <param name="channel">The Discord channel where the message was sent.</param>
        ''' <param name="member">The Discord member who sent the message.</param>
        ''' <param name="content">The content of the message.</param>
        Private Shared Async Sub HandleTellUserMessage(channel As DiscordChannel, member As DiscordMember, content As String)
            If Not member.IsBotBlackList() Then
                Dim interactionData As New DiscordInteractionData With {
                        .Member = member,
                        .Channel = channel,
                        .Message = content
                        }

                Dim tellMessageService As New TellMessageStorageService(interactionData)
                Await tellMessageService.InsertMessageIntoDatabase()

                tellMessageService.Dispose()
            End If
        End Sub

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
                Dim member = Await BotInstance.GetDiscordMemberAsync(e.Message.Author.Id)
                Await MessageDeletedHandler.MentionedAsync(e.Channel, member)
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
            Return SummonMatch.Match(content).Value.ToUpper()
        End Function

        ''' <summary>
        ''' Extracts the command for the command factory.
        ''' </summary>
        ''' <param name="message">Gets the message's content.</param>
        ''' <returns>The string minus the first word.</returns>
        Private Shared Function ExtractCommand(message As String) As String
            Dim content As String = message
            Return CommandMatch.Match(content).Value
        End Function
    End Class
End Namespace


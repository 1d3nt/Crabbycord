Namespace Classes.BotResponses

    ''' <summary>
    ''' The SummonMessageHandler class is responsible for managing the bot's responses when a summon command is issued in a Discord channel.
    ''' It creates a summon message with the specified string and sends it to the channel.
    ''' </summary>
    ''' <remarks>
    ''' This class includes methods to handle summon commands, create a summon message, 
    ''' and send the message to the Discord channel. 
    ''' It is crucial for managing the bot's interactions with users in the Discord server.
    ''' </remarks>
    Friend MustInherit Class SummonMessageHandler

        ''' <summary>
        ''' Regular expression pattern used to match a target user at the start of a message string.
        ''' Captures either a Discord user/role mention (extracting the numeric ID) or a plain username word.
        ''' </summary>
        ''' <remarks>
        ''' Matches strings starting with standard Discord mention formats (<c>&lt;@ID&gt;</c>, <c>&lt;@!ID&gt;</c>, <c>&lt;@&amp;ID&gt;</c>)
        ''' where the ID is 17 to 20 digits long, or matches a single word token representing a raw username.
        ''' </remarks>
        Private Const UserMentionPattern As String = "^(?<target><@!?[&]?(?<id>\d{17,20})>|\w+)"

''' <summary>
        ''' Sends a message to the channel and directly to the target member as a DM if the invoking user is not blacklisted.
        ''' </summary>
        ''' <param name="context">The bot interaction context containing the channel, message, and invoking member.</param>
        Friend Shared Async Function Summoned(context As BotInteractionContext) As Task
            If context Is Nothing OrElse (context.Member IsNot Nothing AndAlso context.Member.IsBotBlackList()) Then
                Exit Function
            End If

            Dim channel As DiscordChannel = context.Channel
            Dim message As String = context.Message
            Dim summonMessage = CreateSummonMessage(message)

            Await MessageSender.SendMessageToChannelAsync("SummonMessageHandler", channel, summonMessage).ConfigureAwait(False)

            Dim regex = Instance.GetRegex(UserMentionPattern, RegexOptions.IgnoreCase)
            Dim match = regex.Match(message)

            If match.Success Then
                Dim cleanedName As String = String.Empty

                If match.Groups("id").Success Then
                    cleanedName = StripMessageContent(match.Groups("id").Value)
                ElseIf match.Groups("target").Success Then
                    cleanedName = StripMessageContent(match.Groups("target").Value)
                End If

                Dim userId As ULong
                If ULong.TryParse(cleanedName, userId) Then
                    Dim targetMember As DiscordMember = Await BotInstance.GetDiscordMemberAsync(userId).ConfigureAwait(False)

                    If targetMember IsNot Nothing Then
                        Await SimulateDelayedResponse().ConfigureAwait(False)

                        Try
                            Await targetMember.SendMessageAsync(summonMessage).ConfigureAwait(False)
                        Catch ex As Exception
                            Logger.WriteErrorToConsole($"Failed to send summon DM to member: {targetMember.Username}", ex)
                        End Try
                    End If
                End If
            End If
        End Function

        ''' <summary>
        ''' Cleans and strips unwanted formatting or prefixes from the raw message text.
        ''' </summary>
        Private Shared Function StripMessageContent(rawText As String) As String
            If String.IsNullOrWhiteSpace(rawText) Then Return String.Empty

            Dim cleanedText As String = rawText.Trim()

            cleanedText = cleanedText.Replace("*", "").Replace("_", "").Replace("`", "")
            cleanedText = cleanedText.Replace("@everyone", "everyone").Replace("@here", "here")

            Return cleanedText
        End Function

        ''' <summary>
        ''' Creates a summon message with the specified string.
        ''' </summary>
        ''' <param name="message">The message to be included in the summon message.</param>
        ''' <returns>Returns a string representing the summon message.</returns>
        Private Shared Function CreateSummonMessage(message As String) As String
            Return $"{message} {message} {message} {message} {message} {message} COME TO ME"
        End Function
    End Class
End Namespace
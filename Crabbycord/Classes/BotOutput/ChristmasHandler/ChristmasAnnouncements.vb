Imports Crabbycord.Classes.BotCommands.UtilityCommands.DiscordChannelTopics

Namespace Classes.BotOutput.ChristmasHandler

    ''' <summary>
    ''' Delivers Christmas greetings and changed countdown announcements.
    ''' </summary>
    Friend MustInherit Class ChristmasAnnouncements

        ''' <summary>
        ''' Posts the Christmas morning greeting in the default text channel.
        ''' </summary>
        ''' <param name="channel">The channel receiving the announcement.</param>
        ''' <returns>A task representing delivery of the greeting.</returns>
        ''' <exception cref="DSharpPlus.Exceptions.UnauthorizedException">Crabby cannot post in the channel.</exception>
        Friend Shared Function AnnounceAsync(channel As DiscordChannel) As Task
            Dim embed As New DiscordEmbedBuilder()
            embed.WithColor(New DiscordColor("#B91C32"))
            embed.WithTitle("🎁 A Christmas message from Crabby 🦀")
            embed.WithDescription("I checked the naughty list twice. Somehow you lot still got presents." & vbLf & vbLf &
                                  "Hope your day is full of good company, terrible cracker jokes and enough roast potatoes to start an argument. 🥔" & vbLf & vbLf &
                                  "**Happy Christmas, everyone!** 🎄❤️")
            embed.WithFooter("25 December 2026 • Save me a mince pie.")

            Dim message As New DiscordMessageBuilder()
            message.WithContent("# 🎄 🎅 HAPPY CHRISTMAS, EVERYONE! 🎅 🎄")
            message.AddEmbed(embed)
            Return channel.SendMessageAsync(message)
        End Function

        ''' <summary>
        ''' Announces a newly applied Christmas countdown or Christmas Day greeting.
        ''' </summary>
        ''' <param name="channel">The channel whose topic Discord accepted.</param>
        ''' <param name="previousTopic">The topic before the edit.</param>
        ''' <param name="updatedTopic">The topic after the edit.</param>
        ''' <returns>A task representing delivery when the Christmas line has changed.</returns>
        ''' <remarks>
        ''' Only the seasonal line is compared and included in the announcement.
        ''' </remarks>
        Friend Shared Async Function AnnounceChangeAsync(channel As DiscordChannel, previousTopic As String, updatedTopic As String) As Task
            If Not updatedTopic.StartsWith(ChristmasTopic.Prefix, StringComparison.Ordinal) Then
                Return
            End If

            Dim header = updatedTopic.Split(ChrW(10))(0)
            If String.Equals(previousTopic.Split(ChrW(10))(0), header, StringComparison.Ordinal) Then
                Return
            End If

            Try
                Dim announcement = TopicFormatter.GetFormattedTopic(BotInstance.MClient.CurrentUser.Mention, channel, header)
                Await channel.SendMessageAsync(announcement).ConfigureAwait(False)
            Catch ex As Exception
                Logger.WriteErrorToConsole("The Christmas topic was updated but its announcement failed.", ex)
            End Try
        End Function
    End Class
End Namespace

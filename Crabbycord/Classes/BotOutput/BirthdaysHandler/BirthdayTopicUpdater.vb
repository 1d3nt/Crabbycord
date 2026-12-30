Imports Crabbycord.Classes.BotOutput.ChristmasHandler
Imports Crabbycord.Classes.BotCommands.UtilityCommands.DiscordChannelTopics

Namespace Classes.BotOutput.BirthdaysHandler

    ''' <summary>
    ''' Applies changed birthday topics and triggers seasonal change notifications.
    ''' </summary>
    Friend MustInherit Class BirthdayTopicUpdater

        ''' <summary>
        ''' Applies birthday and seasonal changes in one channel edit.
        ''' </summary>
        ''' <param name="channel">The default guild text channel.</param>
        ''' <param name="members">Members celebrating a birthday today.</param>
        ''' <param name="refresh">True to refresh the countdown on startup or at 7 a.m. UK time.</param>
        ''' <returns>A task representing the topic update.</returns>
        ''' <exception cref="UnauthorizedException">Discord refused the channel edit.</exception>
        Friend Shared Async Function UpdateBirthdayTopicAsync(channel As DiscordChannel, members As List(Of DiscordMember),
                                                              Optional refresh As Boolean = True) As Task
            Dim currentTopic = If(channel.Topic, String.Empty)
            Dim localNow = TimeZoneInfo.ConvertTimeFromUtc(Date.UtcNow, BirthdayDateCalculator.UkTimeZone)
            Dim newTopic = BirthdayTopicFormatter.Compose(currentTopic, members, localNow, refresh)

            If newTopic <> currentTopic Then
                Await TopicChanger.SetChannelTopicAsync(channel, newTopic).ConfigureAwait(False)
                Await ChristmasAnnouncements.AnnounceChangeAsync(channel, currentTopic, newTopic).ConfigureAwait(False)
                Logger.WriteLogToConsole($"Channel topic updated in #{channel.Name} ({channel.Id}) for {members.Count} member(s).")
            End If
        End Function
    End Class
End Namespace

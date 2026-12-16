Namespace Classes.BotCommands.UtilityCommands.DiscordChannelTopics

    ''' <summary>
    ''' Responsible for formatting dates and topics.
    ''' </summary>
    Friend MustInherit Class TopicFormatter

        ''' <summary>
        ''' Gets the current date and formats it to a specific format and culture.
        ''' </summary>
        ''' <returns>A string representing the current date in "dd/MMM/yyyy" format and "en-US" culture.</returns>
        Friend Shared Function GetFormattedDate() As String
            Dim currentDate As Date = Date.Now
            Dim cultureInfo As Globalization.CultureInfo = Globalization.CultureInfo.CreateSpecificCulture("en-US")
            Dim formattedDate As String = currentDate.ToString("dd/MMM/yyyy", cultureInfo)
            Return formattedDate
        End Function

        ''' <summary>
        ''' Formats the channel topic with user information.
        ''' </summary>
        ''' <param name="user">The user who changed the topic.</param>
        ''' <param name="channel">The Discord channel where the topic was changed.</param>
        ''' <param name="topic">The new topic set for the channel.</param>
        ''' <returns>A formatted string representing the topic change.</returns>
        Friend Shared Function GetFormattedTopic(user As String, channel As DiscordChannel, topic As String) As String
            Return $"{user} changed the topic of **#{channel.Name}** to: **{topic}**"
        End Function
    End Class
End Namespace

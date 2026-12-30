Imports Crabbycord.Classes.BotOutput.ChristmasHandler

Namespace Classes.BotOutput.BirthdaysHandler

    ''' <summary>
    ''' Builds channel topics while preserving complete birthday mentions.
    ''' </summary>
    Friend MustInherit Class BirthdayTopicFormatter

        ''' <summary>
        ''' Identifies the current birthday line.
        ''' </summary>
        Private Const BirthdayTopicPrefix As String = "🎂 Happy birthday, "

        ''' <summary>
        ''' Identifies the previous birthday format during topic refreshes.
        ''' </summary>
        Private Const LegacyBirthdayTopicPrefix As String = "🎂 Birthdays today: "

        ''' <summary>
        ''' Combines the ordinary topic, seasonal header and birthday greeting.
        ''' </summary>
        ''' <param name="currentTopic">The existing channel topic.</param>
        ''' <param name="members">The members celebrating today.</param>
        ''' <param name="localNow">The current UK date and time.</param>
        ''' <param name="refresh">Whether to refresh the seasonal countdown.</param>
        ''' <returns>The composed topic with only complete mentions that fit the available space.</returns>
        Friend Shared Function Compose(currentTopic As String, members As List(Of DiscordMember),
                                       localNow As Date, refresh As Boolean) As String
            Dim lines = ChristmasTopic.WithoutHeader(currentTopic).Split(ChrW(10)).ToList()

            If lines.Last().StartsWith(BirthdayTopicPrefix, StringComparison.Ordinal) OrElse
               lines.Last().StartsWith(LegacyBirthdayTopicPrefix, StringComparison.Ordinal) Then
                lines.RemoveAt(lines.Count - 1)
            End If

            Dim newTopic = String.Join(vbLf, lines)

            newTopic = ChristmasTopic.Compose(newTopic, currentTopic, localNow, refresh)

            If members.Count > 0 Then
                Const suffix As String = "! Crabby demands cake."
                Dim separator = If(newTopic.Length = 0, String.Empty, vbLf)
                Dim availableLength = 1024 - newTopic.Length - separator.Length
                Dim birthdayLine As New StringBuilder(BirthdayTopicPrefix)

                For Each member In members
                    Dim mention = member.Mention
                    Dim delimiter = If(birthdayLine.Length = BirthdayTopicPrefix.Length, String.Empty, ", ")

                    If birthdayLine.Length + delimiter.Length + mention.Length + suffix.Length > availableLength Then
                        Exit For
                    End If

                    birthdayLine.Append(delimiter).Append(mention)
                Next

                If birthdayLine.Length > BirthdayTopicPrefix.Length Then
                    newTopic &= separator & birthdayLine.Append(suffix).ToString()
                End If
            End If

            Return newTopic
        End Function
    End Class
End Namespace

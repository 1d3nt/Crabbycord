Namespace Classes.BotOutput.ChristmasHandler

    ''' <summary>
    ''' Selects the seasonal topic before birthday greetings are added.
    ''' </summary>
    Friend NotInheritable Class ChristmasTopic

        ''' <summary>
        ''' Identifies the line owned by the Christmas countdown.
        ''' </summary>
        Friend Const Prefix As String = "🎄 🦀 🎅 "

        ''' <summary>
        ''' Prevents construction of the shared topic formatter.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Removes the previous countdown before the birthday line is calculated.
        ''' </summary>
        ''' <param name="topic">The current Discord channel topic.</param>
        ''' <returns>The topic with its seasonal header removed.</returns>
        Friend Shared Function WithoutHeader(topic As String) As String
            If Not topic.StartsWith(Prefix, StringComparison.Ordinal) Then
                Return topic
            End If

            Dim boundary = topic.IndexOf(ChrW(10))
            If boundary < 0 Then
                Return String.Empty
            End If

            Return topic.Remove(0, boundary + 1)
        End Function

        ''' <summary>
        ''' Replaces the ordinary topic with the countdown or Christmas greeting.
        ''' </summary>
        ''' <param name="topic">The ordinary topic without birthday or Christmas lines.</param>
        ''' <param name="currentTopic">The unmodified topic read from Discord.</param>
        ''' <param name="localNow">The current UK date and time.</param>
        ''' <param name="refresh">True on startup and at 7 a.m. UK time.</param>
        ''' <returns>The base topic for the birthday formatter.</returns>
        ''' <remarks>
        ''' Ordinary midnight birthday updates preserve the countdown until 7 a.m. UK time.
        ''' Christmas Day and Boxing Day take effect at midnight.
        ''' </remarks>
        Friend Shared Function Compose(topic As String, currentTopic As String, localNow As Date, refresh As Boolean) As String
            Dim days = (ChristmasSchedule.ChristmasDay - localNow.Date).Days
            If days < 0 OrElse days > 7 Then
                Return topic
            End If

            Dim header As String
            If days = 0 Then
                header = Prefix & "HAPPY CHRISTMAS, EVERYONE! 🎁 ❄️ 🥳 🎄"
            ElseIf Not refresh Then
                If Not currentTopic.StartsWith(Prefix, StringComparison.Ordinal) Then
                    Return topic
                End If

                header = currentTopic.Split(ChrW(10))(0)
            ElseIf days = 1 Then
                header = Prefix & "1 day until Christmas! 🛷 It's Christmas Eve! 🎁"
            Else
                header = Prefix & $"{days} days until Christmas! ❄️ 🎁 🔔"
            End If

            If days > 0 AndAlso refresh AndAlso localNow.Hour >= ChristmasSchedule.CountdownHour Then
                header &= " 🍪"
            End If

            Return header
        End Function
    End Class
End Namespace

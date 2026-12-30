Namespace Classes.BotOutput.ChristmasHandler

    ''' <summary>
    ''' Adds the temporary December 2026 events to the existing UK schedule.
    ''' </summary>
    ''' <remarks>
    ''' The countdown and greeting apply only to Christmas 2026.
    ''' </remarks>
    Friend NotInheritable Class ChristmasSchedule

        ''' <summary>
        ''' Specifies the daily Christmas countdown hour in UK local time.
        ''' </summary>
        Friend Const CountdownHour As Integer = 7

        ''' <summary>
        ''' Gets the local date of the one-off Christmas celebration.
        ''' </summary>
        ''' <value>Christmas Day 2026 in UK local time.</value>
        Friend Shared ReadOnly Property ChristmasDay As Date = New Date(2026, 12, 25)

        ''' <summary>
        ''' Prevents construction of the shared schedule.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Selects the next scheduled event without displacing earlier birthday events.
        ''' </summary>
        ''' <param name="localNow">The current UK time.</param>
        ''' <param name="nextRun">The next birthday event in UK time.</param>
        ''' <returns>The earliest upcoming event in UK time.</returns>
        Friend Shared Function NextEvent(localNow As Date, nextRun As Date) As Date
            If localNow.Date < ChristmasDay.AddDays(-7) OrElse localNow.Date > ChristmasDay Then
                Return nextRun
            End If

            Dim due = localNow.Date.AddHours(If(localNow.Date = ChristmasDay, 9, CountdownHour))
            If due > localNow AndAlso due < nextRun Then
                Return due
            End If

            Return nextRun
        End Function
    End Class
End Namespace

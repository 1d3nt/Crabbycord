Namespace Classes.BotOutput.BirthdaysHandler

    ''' <summary>
    ''' Calculates UK calendar dates for birthday lists and scheduled events.
    ''' </summary>
    Friend MustInherit Class BirthdayDateCalculator

        ''' <summary>
        ''' Defines the UK time zone including daylight saving changes.
        ''' </summary>
        Friend Shared ReadOnly UkTimeZone As TimeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById("GMT Standard Time")

        ''' <summary>
        ''' Finds the next date that matches a saved birthday, including leap days.
        ''' </summary>
        ''' <param name="today">The current UK date.</param>
        ''' <param name="month">The birthday month.</param>
        ''' <param name="day">The birthday day.</param>
        ''' <returns>The next matching date, including today.</returns>
        ''' <exception cref="ArgumentOutOfRangeException">The date is invalid or has no future occurrence in range.</exception>
        Friend Shared Function GetNextBirthday(today As Date, month As Integer, day As Integer) As Date
            If day < 1 OrElse day > Date.DaysInMonth(2000, month) Then
                Throw New ArgumentOutOfRangeException(NameOf(day))
            End If

            Dim year = today.Year

            While year <= Date.MaxValue.Year
                If day <= Date.DaysInMonth(year, month) Then
                    Dim candidate As New Date(year, month, day)

                    If candidate >= today Then
                        Return candidate
                    End If
                End If

                year += 1
            End While

            Throw New ArgumentOutOfRangeException(NameOf(day), "The birthday does not occur in the supported date range.")
        End Function
    End Class
End Namespace

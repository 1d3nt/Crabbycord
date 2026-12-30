Namespace Classes.BotOutput.BirthdaysHandler.Classes

    ''' <summary>
    ''' Represents the recurring part of a saved birthday without exposing the birth year.
    ''' </summary>
    Friend Class BirthdayRecord

        ''' <summary>
        ''' Gets or sets the Discord user ID.
        ''' </summary>
        ''' <value>The Discord account identifier.</value>
        Friend Property UserId As ULong

        ''' <summary>
        ''' Gets or sets the birth month.
        ''' </summary>
        ''' <value>The month from 1 through 12.</value>
        Friend Property Month As Integer

        ''' <summary>
        ''' Gets or sets the day of birth.
        ''' </summary>
        ''' <value>The day within the saved month.</value>
        Friend Property Day As Integer
    End Class
End Namespace

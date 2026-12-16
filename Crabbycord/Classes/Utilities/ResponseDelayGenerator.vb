Namespace Classes.Utilities

    ''' <summary>
    ''' Provides functionality to generate random response delays.
    ''' </summary>
    Friend MustInherit Class ResponseDelayGenerator

        ''' <summary>
        ''' Represents a pseudo-random number generator.
        ''' </summary>
        Private Shared ReadOnly RandomGenerator As New Random

        ''' <summary>
        ''' Predefined set of delay values.
        ''' </summary>
        Private Shared ReadOnly DelayValues As Integer() = {500, 750, 1000, 1500, 1750, 2000}

        ''' <summary>
        ''' Generates a random time delay for the next message response.
        ''' </summary>
        ''' <returns>An integer representing the time delay in milliseconds.</returns>
        Friend Shared Function Generate() As Integer
            Return DelayValues.OrderBy(Function(value) RandomGenerator.Next()).First()
        End Function
    End Class
End Namespace

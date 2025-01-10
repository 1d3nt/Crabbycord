Namespace Classes.Utilities

    ''' <summary>
    ''' Represents a utility class for generating weighted random numbers.
    ''' </summary>
    Friend Class WeightedRandom

        ''' <summary>
        ''' Represents a pseudo-random number generator, which is an algorithm that produces a sequence of numbers that meet certain statistical requirements for randomness.
        ''' </summary>
        Private Shared ReadOnly Rng As New Random

        ''' <summary>
        ''' Generates a random integer within the range of 1 to 10 and checks if it is within the range of 1 to 3 using a regular expression.
        ''' </summary>
        ''' <remarks>
        ''' The regular expression usage is intentionally designed to be less performant to slow the bot's calculations/response time down.
        ''' </remarks>
        ''' <returns>True if the generated number is between 1 and 3; otherwise, false.</returns>
        Friend Shared Function IsNumberBetweenOneAndThree() As Boolean
            Dim number = Enumerable.Range(1, 10).OrderBy(Function(r) Rng.NextDouble()).First()
            Return New Regex("^([1-3])$").IsMatch(number.ToString())
        End Function
    End Class
End Namespace

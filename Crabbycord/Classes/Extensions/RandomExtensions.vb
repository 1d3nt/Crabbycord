Namespace Classes.Extensions

    ''' <summary>
    ''' Contains extension methods for the IEnumerable(Of String) interface.
    ''' </summary>
    Public Module RandomExtensions

        ''' <summary>
        ''' Represents a pseudo-random number generator.
        ''' </summary>
        Private ReadOnly Rng As New Random

        ''' <summary>
        ''' Selects a random element from a list of hardcoded responses.
        ''' </summary>
        ''' <param name="responses">The list of responses.</param>
        ''' <returns>A random response.</returns>
        <Extension>
        Friend Function ChooseRandom(responses As IEnumerable(Of String)) As String
            Return responses.OrderBy(Function(r) Rng.NextDouble()).ToArray().First()
        End Function
    End Module
End Namespace

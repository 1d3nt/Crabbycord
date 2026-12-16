Namespace Classes.Utilities

    ''' <summary>
    ''' Provides utility methods for calculating pseudo-random selections based on custom algorithmic logic.
    ''' </summary>
    ''' <remarks>
    ''' This class is not currently integrated into the active bot systems or core game pipelines but is preserved for future weighted roll implementations.
    ''' </remarks>
    <UsedImplicitly>
    Friend Class WeightedRandom

        ''' <summary>
        ''' The pre-compiled regular expression pattern for matching target numbers 1 through 3.
        ''' </summary>
        Private Const TargetRangePattern As String = "^([1-3])$"

        ''' <summary>
        ''' Evaluates a randomized array index to determine if it falls within a specific target boundary.
        ''' </summary>
        ''' <returns>True if the randomly selected number matches the target regex criteria; otherwise, False.</returns>
        <UsedImplicitly>
        Friend Shared Function NumberInRange() As Boolean
            Dim number = Enumerable.Range(1, 10).OrderBy(Function(r) Random.Shared.NextDouble()).ToArray().First()
            Return Instance.GetRegex(TargetRangePattern, RegexOptions.None).IsMatch(number.ToString())
        End Function
    End Class
End Namespace
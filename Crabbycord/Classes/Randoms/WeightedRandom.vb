Imports System.Text.RegularExpressions

Namespace Classes.Randoms

    ''' <summary>
    '''     <copyright file="WeightedRandom.vb" company="SimpleCoders">
    '''          Copyright (c) Simple Coders. All rights reserved.  
    '''     </copyright>                                                                
    ''' </summary>
    Friend Class WeightedRandom

        '' <summary>
        '' Represents a pseudo-random number generator, which is an algorithm that produces a sequence of numbers that meet certain statistical requirements for
        '' randomness.
        '' </summary>
        Private Shared ReadOnly Rng As New Random

        ''' <summary>
        ''' Generates a sequence of integral numbers within a specified range using a random floating-point number which indicates whether the regular
        ''' expression finds a match in the weighted input string.
        ''' </summary>
        Friend Shared Function NumberInRange() As Boolean
            Dim number = Enumerable.Range(1, 10).OrderBy(Function(r) Rng.NextDouble()).ToArray().First()
            Return New Regex("^([1-3])$").IsMatch(number.ToString())
        End Function
    End Class
End Namespace


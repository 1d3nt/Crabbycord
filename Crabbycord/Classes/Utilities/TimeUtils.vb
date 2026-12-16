Namespace Classes.Utilities

    ''' <summary>
    ''' Provides shared, reusable time and threading-related helper methods.
    ''' </summary>
    Public Module TimeUtils

        ''' <summary>
        ''' Asynchronously pauses execution for a specified duration.
        ''' </summary>
        ''' <param name="milliseconds">The number of milliseconds to delay the task.</param>
        ''' <returns>A task that represents the asynchronous delay operation.</returns>
        ''' <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="milliseconds"/> is less than -1.</exception>
        Public Async Function DelayAsync(milliseconds As Integer) As Task
            If milliseconds < -1 Then
                Throw New ArgumentOutOfRangeException(NameOf(milliseconds), "Delay time must be -1 (infinite) or greater than or equal to 0.")
            End If

            Await Task.Delay(milliseconds).ConfigureAwait(False)
        End Function

    End Module
End Namespace
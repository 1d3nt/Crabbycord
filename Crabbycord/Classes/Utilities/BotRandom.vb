Namespace Classes.Utilities

    ''' <summary>
    ''' Provides a single, centralized, project-wide <see cref="Random"/> instance.
    ''' This class is implemented as a thread-safe singleton.
    ''' </summary>
    Public NotInheritable Class BotRandom

        ''' <summary>
        ''' The thread-safe, lazy-initialized backing field for the shared <see cref="Random"/> instance.
        ''' Using Random.Shared ensures thread safety across concurrent Discord gateway events.
        ''' </summary>
        Private Shared ReadOnly LazyInstance As New Lazy(Of Random)(
            Function()
                Return Random.Shared
            End Function, 
            LazyThreadSafetyMode.ExecutionAndPublication)

        ''' <summary>
        ''' Gets the shared, thread-safe project-wide <see cref="Random"/> instance.
        ''' </summary>
        Friend Shared ReadOnly Property Instance As Random
            Get
                Return LazyInstance.Value
            End Get
        End Property

        ''' <summary>
        ''' Private constructor to prevent external instantiation.
        ''' </summary>
        Private Sub New()
            ' Intentional blank constructor
        End Sub

    End Class
End Namespace
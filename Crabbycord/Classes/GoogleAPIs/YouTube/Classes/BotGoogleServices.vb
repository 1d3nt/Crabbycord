Namespace Classes.GoogleAPIs.YouTube.Classes

    ''' <summary>
    ''' Provides a single, centralized, project-wide <see cref="GoogleServices"/> instance,
    ''' safely initialized using the validated bot secrets.
    ''' This class is implemented as a thread-safe singleton.
    ''' </summary>
    Public NotInheritable Class BotGoogleServices

        ''' <summary>
        ''' The thread-safe, lazy-initialized backing field for the shared <see cref="GoogleServices"/> instance.
        ''' This grabs the validated API key from our AppConfig configuration object.
        ''' </summary>
        Private Shared ReadOnly LazyInstance As New Lazy(Of GoogleServices)(
            Function()
                Return New GoogleServices()
            End Function, 
            LazyThreadSafetyMode.ExecutionAndPublication)

        ''' <summary>
        ''' Gets the shared, thread-safe project-wide <see cref="GoogleServices"/> instance.
        ''' </summary>
        Friend Shared ReadOnly Property Instance As GoogleServices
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
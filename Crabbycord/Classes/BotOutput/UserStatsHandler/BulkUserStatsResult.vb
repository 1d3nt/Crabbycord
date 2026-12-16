Imports Crabbycord.Classes.BotOutput.UserStatsHandler.Classes

Namespace Classes.BotOutput.UserStatsHandler

    ''' <summary>
    ''' Provides functionality for retrieving user statistics.
    ''' </summary>
    ''' <remarks>
    ''' This class implements the <see cref="IDisposable"/> interface to ensure proper resource cleanup.
    ''' Use this class to handle operations related to retrieving user statistics safely and efficiently.
    ''' </remarks>
    Friend Class BulkUserStatsResult

        ''' <summary>
        ''' Gets or sets the list of individual user statistics records.
        ''' </summary>
        Public Property Rows As List(Of UserStatsData)

        ''' <summary>
        ''' Initializes a new instance of the <see cref="BulkUserStatsResult"/> class.
        ''' </summary>
        ''' <remarks>
        ''' The constructor initializes the <see cref="Rows"/> property as an empty list of <see cref="UserStatsData"/>.
        ''' </remarks>
        Public Sub New()
            Rows = New List(Of UserStatsData)()
        End Sub
    End Class
End Namespace
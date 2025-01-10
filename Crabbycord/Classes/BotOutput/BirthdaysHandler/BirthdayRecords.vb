Namespace Classes.BotOutput.BirthdaysHandler

    ''' <summary>
    ''' Manages birthday records and interactions with the SQLite database.
    ''' </summary>
    Friend Class BirthdayRecords
        Implements IDisposable

        ''' <summary>
        ''' Indicates whether the object has been disposed.
        ''' </summary>
        Private _isDisposed As Boolean

        ''' <summary>
        ''' Represents the connection string used for the SQLite database.
        ''' </summary>
        Private Shared ReadOnly ConnectionString As String = $"Data Source={GetDatabaseBirthdayPath};Version=3;"

        ''' <summary>
        ''' Constructor for initializing the BirthdayRecords handler.
        ''' </summary>
        Public Sub New()
        End Sub

#Region " IDisposable "

        ''' <summary>
        ''' Releases all resources used by the current object.
        ''' </summary>
        Public Sub Dispose() Implements IDisposable.Dispose
            Dispose(True)
            GC.SuppressFinalize(Me)
        End Sub

        ''' <summary>
        ''' Disposes the managed resources.
        ''' </summary>
        ''' <param name="disposing">A boolean value indicating whether to dispose managed resources.</param>
        Private Sub Dispose(disposing As Boolean)
            If disposing AndAlso Not _isDisposed Then
                _isDisposed = True
            End If
        End Sub
    End Class
#End Region ' IDisposable

End Namespace

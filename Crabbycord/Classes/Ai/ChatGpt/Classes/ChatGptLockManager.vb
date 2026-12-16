Namespace Classes.Ai.ChatGpt.Classes

    ''' <summary>
    ''' Provides a centralized, thread-safe global lock mechanism to prevent concurrent ChatGPT requests across the bot.
    ''' </summary>
    Friend Class ChatGptLockManager

        ''' <summary>
        ''' The lock object used to synchronize access to the global lock.
        ''' </summary>
        Private Shared ReadOnly LockObject As New Object()

        ''' <summary>
        ''' Indicates whether a request is currently in flight.
        ''' </summary>
        Private Shared _isRequestInFlight As Boolean = False

        ''' <summary>
        ''' Tries to acquire the global processing lock. Returns True if successful, or False if a request is already running.
        ''' </summary>
        ''' <returns>
        ''' True if the lock was successfully acquired; otherwise, False.
        ''' </returns>
        Friend Shared Function TryAcquireLock() As Boolean
            SyncLock LockObject
                If _isRequestInFlight Then
                    Return False
                End If
                _isRequestInFlight = True
                Return True
            End SyncLock
        End Function
        ''' <summary>
        ''' Releases the global processing lock, allowing the next request to proceed.
        ''' </summary>
        Friend Shared Sub ReleaseLock()
            SyncLock LockObject
                _isRequestInFlight = False
            End SyncLock
        End Sub
    End Class
End Namespace

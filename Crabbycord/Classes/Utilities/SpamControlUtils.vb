Namespace Classes.Utilities

    ''' <summary>
    ''' Provides shared helper utilities for handling rate-limiting and command pacing states.
    ''' </summary>
    Friend MustInherit Class SpamControlUtils

        ''' <summary>
        ''' Instantiates and starts a SpamProtection instance for a calling class.
        ''' </summary>
        ''' <param name="spamField">The local SpamProtection variable from the calling class passed ByRef.</param>
        ''' <param name="intervalMs">The interval in milliseconds.</param>
        ''' <param name="callback">The event handler method in the calling class that handles cleanup.</param>
        Friend Shared Sub InitializeSpamProtection(ByRef spamField As SpamProtection, intervalMs As Integer, callback As EventHandler)
            If spamField IsNot Nothing Then
                spamField.Dispose()
            End If

            spamField = New SpamProtection(intervalMs)
            AddHandler spamField.TimeStamp, callback
            spamField.StartProtection()
        End Sub

        ''' <summary>
        ''' Evaluates the active rate-limiting configuration to determine if commands must pause execution.
        ''' </summary>
        ''' <param name="spamProtection">The active spam protection instance to check.</param>
        ''' <returns>
        ''' A cooldown warning message if a pause is required; otherwise, <c>Nothing</c>.
        ''' </returns>
        Friend Shared Function GetCooldownMessage(spamProtection As SpamProtection) As String
            If spamProtection IsNot Nothing Then
                Return "The bot is temporarily limiting requests to ensure proper handling of high activity. Please slow down and try again shortly."
            End If
            Return Nothing
        End Function
    End Class
End Namespace
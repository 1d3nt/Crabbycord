Namespace Classes.BotOutput.UserStatsHandler

    ''' <summary>
    ''' Displays Discord typing while a leaderboard is being prepared.
    ''' </summary>
    ''' <remarks>
    ''' Each report owns its refresh loop. A typing failure must not block the report.
    ''' </remarks>
    Friend NotInheritable Class UserStatsTyping
        Implements IDisposable

        ''' <summary>
        ''' Cancels pending refreshes when the report finishes.
        ''' </summary>
        Private ReadOnly _stopSource As New CancellationTokenSource()

        ''' <summary>
        ''' Tracks the refresh operation until cancellation.
        ''' </summary>
        Private ReadOnly _refresh As Task

        ''' <summary>
        ''' Starts typing immediately in the report destination.
        ''' </summary>
        ''' <param name="channel">The channel receiving the leaderboard.</param>
        ''' <exception cref="ArgumentNullException">The destination channel is Nothing.</exception>
        Friend Sub New(channel As DiscordChannel)
            ArgumentNullException.ThrowIfNull(channel)
            _refresh = RefreshAsync(channel, _stopSource.Token)
        End Sub

        ''' <summary>
        ''' Refreshes typing every seven seconds until the report scope ends.
        ''' </summary>
        ''' <param name="channel">The report destination.</param>
        ''' <param name="token">Signals completion or failure of the report.</param>
        ''' <returns>A task that completes when refreshes stop.</returns>
        Private Shared Async Function RefreshAsync(channel As DiscordChannel, token As CancellationToken) As Task
            Try
                While Not token.IsCancellationRequested
                    Await channel.TriggerTypingAsync().ConfigureAwait(False)
                    Await Task.Delay(TimeSpan.FromSeconds(7), token).ConfigureAwait(False)
                End While
            Catch ex As OperationCanceledException When token.IsCancellationRequested
                Return
            Catch ex As Exception
                Logger.WriteLogToConsole($"[Stats] Typing unavailable ({ex.GetType().Name}).")
            End Try
        End Function

        ''' <summary>
        ''' Stops further typing requests and releases the cancellation source.
        ''' </summary>
        Public Sub Dispose() Implements IDisposable.Dispose
            If _stopSource.IsCancellationRequested Then Return
            _stopSource.Cancel()
            _stopSource.Dispose()
        End Sub

    End Class
End Namespace

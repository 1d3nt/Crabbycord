Imports System.Timers

Namespace Classes.BotWatcher.Classes

    ''' <summary>
    ''' Timer class that raises an event at regular intervals, typically shorter than a minute.
    ''' </summary>
    Public Class MinuteTimer
        Implements IDisposable

        ''' <summary>
        ''' Indicates whether the current instance has been disposed.
        ''' </summary>
        Private _isDisposed As Boolean

        ''' <summary>
        ''' Timer object for internal use.
        ''' </summary>
        Private ReadOnly _timer As Timer

        ''' <summary>
        ''' Occurs when a minute has elapsed.
        ''' </summary>
        Friend Event MinuteElapsed As EventHandler

        ''' <summary>
        ''' Creates a new instance of the <see cref="MinuteTimer" /> class.
        ''' </summary>
        Public Sub New()
            _timer = New Timer With {
                .Interval = 30000
            }
            AddHandler _timer.Elapsed, AddressOf OnMinuteElapsedHandler
        End Sub

        ''' <summary>
        ''' Starts the minute timer.
        ''' </summary>
        Friend Sub Start()
            _timer.Start()
        End Sub

        ''' <summary>
        ''' Stops the minute timer.
        ''' </summary>
        Friend Sub [Stop]()
            _timer.Stop()
        End Sub

        ''' <summary>
        ''' Returns the timer interval in a human-readable format.
        ''' </summary>
        ''' <returns>A string representing the interval in a more human-readable format.</returns>
        Private Function GetFormattedInterval() As String
            Dim interval = _timer.Interval
            Dim minutes = Math.Floor(interval / 60000)
            Dim seconds = Math.Floor((interval Mod 60000) / 1000)
            Const tolerance As Double = 0.0000000001

            Dim minuteLabel = If(Math.Abs(minutes - 1) < tolerance, "minute", "minutes")
            Dim secondLabel = If(Math.Abs(seconds - 1) < tolerance, "second", "seconds")

            Return $"{minutes} {minuteLabel} and {seconds} {secondLabel}"
        End Function


        ''' <summary>
        ''' Gets the formatted timer interval.
        ''' </summary>
        ''' <returns>A string representing the interval in a more human-readable format.</returns>
        Friend Function GetTimerInterval() As String
            Return GetFormattedInterval()
        End Function


        ''' <summary>
        ''' Raises the <see cref="MinuteElapsed" /> event.
        ''' </summary>
        ''' <param name="e">
        ''' Contains the data for the event.
        ''' </param>
        ''' <remarks>
        ''' The event will be raised on the thread on which the current instance was created.
        ''' </remarks>
        Protected Overridable Sub OnMinutesElapsed(e As EventArgs)
            RaiseEvent MinuteElapsed(Me, e)
        End Sub

        ''' <summary>
        ''' Event handler for the Elapsed event of the internal timer.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">An ElapsedEventArgs object that contains event data.</param>
        Private Sub OnMinuteElapsedHandler(sender As Object, e As ElapsedEventArgs)
            OnMinutesElapsed(New EventArgs())
        End Sub

        ''' <summary>
        ''' Releases all resources used by the object.
        ''' </summary>
        ''' <param name="disposing">
        ''' <b>true</b> to release both managed and unmanaged resources; <b>false</b> to release only unmanaged resources.
        ''' </param>
        Private Sub Dispose(disposing As Boolean)
            If Not _isDisposed Then
                If disposing Then
                    RemoveHandler _timer.Elapsed, AddressOf OnMinuteElapsedHandler

                    _timer.Stop()
                    _timer.Dispose()

                    GC.Collect()
                End If
            End If

            _isDisposed = True
        End Sub

        ''' <summary>
        ''' Releases all resources used by the object.
        ''' </summary>
        ''' <remarks>
        ''' This method should be called when the object is no longer needed.
        ''' </remarks>
        Public Sub Dispose() Implements IDisposable.Dispose
            Dispose(True)
            GC.SuppressFinalize(Me)
        End Sub
    End Class
End Namespace

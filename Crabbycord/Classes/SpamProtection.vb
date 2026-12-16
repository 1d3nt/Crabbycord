Imports System.Timers

Namespace Classes

    ''' <summary>
    ''' Provides mechanisms for detecting and preventing message spamming within the application.
    ''' </summary>
    Public NotInheritable Class SpamProtection
        Implements IDisposable

        ''' <summary>
        ''' Indicates whether the current instance has been disposed.
        ''' </summary>
        Private _mIsDisposed As Boolean

        ''' <summary>
        ''' An instance of the timer.
        ''' </summary>
        Private _mTimer As Timer

        ''' <summary>
        ''' Occurs when the time raises its time elapsed event.
        ''' </summary>
        Public Event TimeStamp As EventHandler

        ''' <summary>
        ''' Raises the <see cref="TimeStamp" /> event.
        ''' </summary>
        ''' <param name="e">Contains the data for the event.</param>
        ''' <remarks>
        ''' The event will be raised on a ThreadPool thread.
        ''' </remarks>
        Private Sub OnTimeStamp(e As EventArgs)
            RaiseEvent TimeStamp(Me, e)
        End Sub

        ''' <summary>
        ''' Creates a new instance of the <see cref="SpamProtection" /> class.
        ''' </summary>
        ''' <param name="timerLengthSeconds">Initializes a new instance of the Timer class, setting the Interval property in seconds.</param>
        Friend Sub New(timerLengthSeconds As Integer)
            _mTimer = New Timer(timerLengthSeconds * 1000.0) With {
                .AutoReset = False
            }
        End Sub

        ''' <summary>
        ''' Starts the protection of flooding the bot with too many commands in a set period of time.
        ''' </summary>
        Friend Sub StartProtection()
            If _mIsDisposed Then Exit Sub

            RemoveHandler _mTimer.Elapsed, AddressOf HandleTimer
            AddHandler _mTimer.Elapsed, AddressOf HandleTimer
            _mTimer.Start()
        End Sub

        ''' <summary>
        ''' Calls the protected event OnTimeStamp.
        ''' </summary>
        ''' <param name="sender">The sender object.</param>
        ''' <param name="e">The EventArgs</param>
        Private Sub HandleTimer(sender As Object, e As ElapsedEventArgs)
            _mTimer.Stop()
            OnTimeStamp(EventArgs.Empty)
        End Sub

        ''' <summary>
        ''' Releases all resources used by the object.
        ''' </summary>
        ''' <param name="disposing">
        ''' <b>true</b> to release managed resources; <b>false</b> otherwise.
        ''' </param>
        Private Sub Dispose(disposing As Boolean)
            If Not _mIsDisposed Then
                If disposing Then
                    If _mTimer IsNot Nothing Then
                        RemoveHandler _mTimer.Elapsed, AddressOf HandleTimer
                        _mTimer.Stop()
                        _mTimer.Dispose()
                        _mTimer = Nothing
                    End If
                End If
                _mIsDisposed = True
            End If
        End Sub

        ''' <summary>
        ''' Releases all resources used by the object.
        ''' </summary>
        Public Sub Dispose() Implements IDisposable.Dispose
            Dispose(True)
        End Sub
    End Class

End Namespace
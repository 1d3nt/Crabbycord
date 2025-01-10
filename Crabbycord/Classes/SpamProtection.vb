Imports System.Timers

Namespace Classes

    ''' <summary>
    '''     <copyright file="SpamProtection.vb" company="SimpleCoders">
    '''          Copyright (c) Simple Coders. All rights reserved.  
    '''     </copyright>                                                                
    ''' </summary>
    Public NotInheritable Class SpamProtection
        Implements IDisposable

        ''' <summary>
        '''     Indicates whether the current instance has been disposed.
        ''' </summary>
        Private _mIsDisposed As Boolean

        ''' <summary>
        '''     An instance of the timer.
        ''' </summary>
        Private _mTimer As Timer

        ''' <summary>
        '''     Occurs when the time raises it's time elapsed event.
        ''' </summary>
        Public Event TimeStamp As EventHandler

        ''' <summary>
        '''     Raises the <see cref="TimeStamp" /> event.
        ''' </summary>
        ''' <param name="e">
        '''     Contains the data for the event.
        ''' </param>
        ''' <remarks>
        '''     The event will be raised on the thread on which the current instance was created.
        ''' </remarks>
        Private Sub OnTimeStamp(e As EventArgs)
            RaiseEvent TimeStamp(Me, e)
        End Sub

        ''' <summary>
        '''     Creates a new instance of the <see cref="SpamProtection" /> class.
        ''' </summary>
        ''' <param name="timerLength">Initializes a new instance of the Timer class, setting the Interval property to the specified period.</param>
        Friend Sub New(timerLength As Integer)
            _mTimer = New Timer(timerLength * 60)
        End Sub

        ''' <summary>
        ''' Starts the protection of flooding the bot with to many commands in a set period of time.
        ''' </summary>
        Friend Sub StartProtection()
            AddHandler _mTimer.Elapsed, AddressOf HandleTimer
            _mTimer.Start()
        End Sub

        ''' <summary>
        '''     Calls the protected event OnTimeStamp.
        ''' </summary>
        ''' <param name="sender">The sender object.</param>
        ''' <param name="e">The EventArgs</param>
        Private Sub HandleTimer(sender As Object, e As EventArgs)
            _mTimer.Stop()
            OnTimeStamp(EventArgs.Empty)
        End Sub

        ''' <summary>
        '''     Releases all resources used by the object.
        ''' </summary>m
        ''' <param name="disposing">
        '''     <b>true</b> to release both managed and unmanaged resources; <b>false</b> to release only unmanaged resources.
        ''' </param>
        Private Sub Dispose(disposing As Boolean)
            If Not _mIsDisposed Then
                If disposing Then
                    RemoveHandler _mTimer.Elapsed, AddressOf HandleTimer

                    _mTimer.Stop()
                    _mTimer.Dispose()
                    _mTimer = Nothing

                    GC.Collect()
                End If
            End If

            _mIsDisposed = True
        End Sub

        ''' <summary>
        '''     Releases all resources used by the object.
        ''' </summary>
        ''' <remarks>
        '''     This method should be called when the object is no longer needed.
        ''' </remarks>
        Public Sub Dispose() Implements IDisposable.Dispose
            ' Do not change this code. Put cleanup code in Dispose(ByVal disposing As Boolean) above.
            Dispose(True)
        End Sub
    End Class
End Namespace

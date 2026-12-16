Imports Crabbycord.Classes.Registry.Interfaces
Imports Microsoft.Win32

Namespace Classes.Registry

    ''' <summary>
    ''' Provides access to a registry key and implements <see cref="Classes.Registry.Interfaces.IRegistryKey"/> and <see cref="IDisposable"/>.
    ''' </summary>
    Friend Class MicrosoftRegistryKey
        Implements IRegistryKey, IDisposable

        ''' <summary>
        ''' The root registry key.
        ''' </summary>
        Private ReadOnly _root As RegistryKey

        ''' <summary>
        ''' Indicates whether the object has been disposed.
        ''' </summary>
        Private _isDisposed As Boolean

        ''' <summary>
        ''' Initializes a new instance of the <see cref="MicrosoftRegistryKey"/> class.
        ''' </summary>
        ''' <param name="root">The root registry key.</param>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="root"/> is null.</exception>
        Friend Sub New(root As RegistryKey)
            ArgumentNullException.ThrowIfNull(root)
            _root = root
        End Sub

        ''' <summary>
        ''' Deletes the specified value from the registry key.
        ''' </summary>
        ''' <param name="valueName">The name of the value to delete.</param>
        Public Sub DeleteValue(valueName As String) Implements IRegistryKey.DeleteValue
            _root.DeleteValue(valueName, False)
        End Sub

        ''' <summary>
        ''' Releases all resources used by the <see cref="MicrosoftRegistryKey"/>.
        ''' </summary>
        
        Public Sub Dispose() Implements IDisposable.Dispose
            Dispose(True)
            GC.SuppressFinalize(Me)
        End Sub

        ''' <summary>
        ''' Sets the specified value in the registry key.
        ''' </summary>
        ''' <param name="valueName">The name of the value to set.</param>
        ''' <param name="value">The value to set.</param>
        Public Sub SetValue(valueName As String, value As Object) Implements IRegistryKey.SetValue
            _root.SetValue(valueName, value, RegistryValueKind.String)
        End Sub

        ''' <summary>
        ''' Disposes the managed resources.
        ''' </summary>
        ''' <param name="disposing">A boolean value indicating whether to dispose managed resources.</param>
        Private Sub Dispose(disposing As Boolean)
            If disposing AndAlso Not _isDisposed Then
                _isDisposed = True
                _root.Close()
            End If
        End Sub

        ''' <summary>
        ''' Throws an <see cref="ObjectDisposedException"/> if the object has been disposed.
        ''' </summary>
        ''' <exception cref="ObjectDisposedException">Thrown when the object has been disposed.</exception>
        Private Sub ThrowIfDisposed()
            ObjectDisposedException.ThrowIf(_isDisposed, NameOf(MicrosoftRegistryKey))
        End Sub

        ''' <summary>
        ''' Gets the value associated with the specified name in the registry key.
        ''' </summary>
        ''' <param name="valueName">The name of the value to retrieve.</param>
        ''' <param name="defaultValue">The value to return if the specified name does not exist.</param>
        ''' <returns>The value associated with the specified name, or the default value if the name does not exist.</returns>
        Public Function GetValue(valueName As String, defaultValue As Object) As Object Implements IRegistryKey.GetValue
            ThrowIfDisposed()
            Return _root.GetValue(valueName, defaultValue)
        End Function
    End Class
End Namespace

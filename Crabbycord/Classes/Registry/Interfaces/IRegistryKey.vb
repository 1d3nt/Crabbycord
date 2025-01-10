Namespace Classes.Registry.Interfaces

    ''' <summary>
    ''' Provides an interface for manipulating registry key values.
    ''' Inherits from <see cref="IDisposable"/>.
    ''' </summary>
    Public Interface IRegistryKey
        Inherits IDisposable

        ''' <summary>
        ''' Deletes a specified value from the registry key.
        ''' </summary>
        ''' <param name="valueName">The name of the value to delete.</param>
        Sub DeleteValue(valueName As String)

        ''' <summary>
        ''' Retrieves the value associated with the specified name from the registry key.
        ''' </summary>
        ''' <param name="valueName">The name of the value to retrieve.</param>
        ''' <param name="defaultValue">The value to return if the specified value does not exist.</param>
        ''' <returns>The value associated with the specified name, or the default value if the name does not exist.</returns>
        Function GetValue(valueName As String, defaultValue As Object) As Object

        ''' <summary>
        ''' Sets the specified value in the registry key.
        ''' </summary>
        ''' <param name="valueName">The name of the value to set.</param>
        ''' <param name="value">The value to set.</param>
        Sub SetValue(valueName As String, value As Object)
    End Interface
End Namespace

Imports Crabbycord.Classes.Registry.RegistryAccess

Namespace Classes.Registry.Interfaces

    ''' <summary>
    ''' Provides an interface for creating and opening subkeys in the registry hive.
    ''' </summary>
    Public Interface IRegistryHive

        ''' <summary>
        ''' Creates a new subkey or opens an existing subkey in the registry hive.
        ''' </summary>
        ''' <param name="keyName">The name or path of the subkey to create.</param>
        ''' <returns>An instance of <see cref="IRegistryKey"/> representing the created subkey.</returns>
        Function CreateSubKey(keyName As String) As IRegistryKey

        ''' <summary>
        ''' Opens a subkey in the registry hive with the specified access mode.
        ''' </summary>
        ''' <param name="keyName">The name or path of the subkey to open.</param>
        ''' <param name="accessMode">The access mode to open the subkey with.</param>
        ''' <returns>An instance of <see cref="IRegistryKey"/> representing the opened subkey.</returns>
        Function OpenSubKey(keyName As String,  accessMode As RegistryMode) As IRegistryKey
    End Interface
End Namespace

Imports Microsoft.Win32
Imports Crabbycord.Classes.Registry.Interfaces
Imports Crabbycord.Classes.Registry.RegistryAccess

Namespace Classes.Registry

    ''' <summary>
    ''' Represents a registry hive and provides access to the real registry.
    ''' </summary>
    Friend Class MicrosoftRegistryHive
        Implements IRegistryHive

        ''' <summary>
        ''' The base registry key for the hive.
        ''' </summary>
        ''' <remarks>
        ''' This field represents the base registry key for the Windows registry hive of the current user.
        ''' It is initialized to the current user's registry hive using Registry.CurrentUser from the
        ''' Microsoft.Win32 namespace.
        ''' 
        ''' The usage of this field is platform-specific and supported only on Windows platforms. Attempting
        ''' to access this field on other platforms may lead to runtime exceptions or undefined behavior.
        ''' </remarks>
        Private Shared ReadOnly Hive As RegistryKey = Microsoft.Win32.Registry.CurrentUser


        ''' <summary>
        ''' Creates a new subkey or opens an existing subkey in the registry hive.
        ''' </summary>
        ''' <param name="keyName">The name or path of the subkey to create.</param>
        ''' <returns>An instance of <see cref="IRegistryKey"/> representing the created subkey.</returns>
        Friend Function CreateSubKey(keyName As String) As IRegistryKey Implements IRegistryHive.CreateSubKey
            Dim registryKey As RegistryKey = Hive.CreateSubKey(keyName)
            Return New MicrosoftRegistryKey(registryKey)
        End Function

        ''' <summary>
        ''' Opens a subkey in the registry hive with the specified access mode.
        ''' </summary>
        ''' <param name="keyName">The name or path of the subkey to open.</param>
        ''' <param name="accessMode">The access mode to open the subkey with.</param>
        ''' <returns>An instance of <see cref="IRegistryKey"/> representing the opened subkey.</returns>
        Friend Function OpenSubKey(keyName As String, accessMode As RegistryMode) As IRegistryKey Implements IRegistryHive.OpenSubKey
            Dim writable As Boolean = (accessMode = RegistryMode.ReadWrite)
            Dim key As RegistryKey = Hive.OpenSubKey(keyName, writable)
            Dim abstractKey As MicrosoftRegistryKey = Nothing
            If key IsNot Nothing Then
                abstractKey = New MicrosoftRegistryKey(key)
            End If

            Return abstractKey
        End Function
    End Class
End Namespace

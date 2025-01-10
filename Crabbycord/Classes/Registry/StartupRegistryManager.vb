Imports Crabbycord.Classes.Registry.Interfaces
Imports Crabbycord.Classes.Registry.RegistryAccess

Namespace Classes.Registry

    ''' <summary>
    ''' Controls access to the Windows auto-run registry key.
    ''' </summary>
    Friend Class StartupRegistryManager

        ''' <summary>
        ''' The registry key for auto-run programs.
        ''' </summary>
        Private Const AutoRunKey As String = "Software\Microsoft\Windows\CurrentVersion\Run"

        ''' <summary>
        ''' The name of the registry value for the application.
        ''' </summary>
        Private Const ValueName As String = "Crabbycord"

        ''' <summary>
        ''' Gets or sets the registry hive to use.
        ''' </summary>
        Private Property Hive As IRegistryHive

        ''' <summary>
        ''' Initializes a new instance of the <see cref="StartupRegistryManager"/> class.
        ''' </summary>
        Friend Sub New()
            Hive = New MicrosoftRegistryHive()
        End Sub

        ''' <summary>
        ''' Sets up the currently running executable to start with Windows.
        ''' </summary>
        Friend Sub InstallStartupKey()
            Dim currentPath As String = GetSetting(ValueName)
            Dim applicationPath = Environment.ProcessPath

            If currentPath Is Nothing OrElse Not currentPath.Equals(applicationPath, StringComparison.OrdinalIgnoreCase) Then
                Using key As IRegistryKey = GetStartupKey()
                    key.SetValue(ValueName, applicationPath)
                End Using
            End If
        End Sub

        ''' <summary>
        ''' Removes the application from Windows startup.
        ''' </summary>
        Friend Sub UninstallStartupKey()
            Using key As IRegistryKey = GetStartupKey()
                key.DeleteValue(ValueName)
            End Using
        End Sub

        ''' <summary>
        ''' Gets a reference to the startup registry key. If the key does not exist, it is created.
        ''' </summary>
        ''' <returns>An <see cref="IRegistryKey"/> instance representing the startup key.</returns>
        Private Function GetStartupKey() As IRegistryKey
            Dim key As IRegistryKey = If(Hive.OpenSubKey(AutoRunKey, RegistryMode.ReadWrite), Hive.CreateSubKey(AutoRunKey))
            Return key
        End Function
    End Class
End Namespace

Imports Crabbycord.Classes.Registry.Interfaces
Imports Crabbycord.Classes.Registry.RegistryAccess

Namespace Classes.Registry

    ''' <summary>
    ''' Provides methods for managing application settings in the registry.
    ''' </summary>
    Friend Module ApplicationRegistryManager

        ''' <summary>
        ''' The default registry key for the application.
        ''' </summary>
        Private Const DefaultApplicationRegistryKey As String = "Software\Crabbycord"

        ''' <summary>
        ''' Represents the registry hive that will be used.
        ''' </summary>
        Private _hive As IRegistryHive

        ''' <summary>
        ''' Gets or sets the registry hive used for accessing the registry.
        ''' </summary>
        ''' <value>An instance of <see cref="IRegistryHive"/> representing the registry hive.</value>
        Friend Property Hive As IRegistryHive
            Get
                Return If(_hive, New MicrosoftRegistryHive())
            End Get
            <UsedImplicitly>
            Set
                _hive = Value
            End Set
        End Property

        ''' <summary>
        ''' Gets the application's settings registry key.
        ''' </summary>
        ''' <value>The registry key path for the application's settings.</value>
        Private ReadOnly Property SettingsKey As String = DefaultApplicationRegistryKey

        ''' <summary>
        ''' Returns the value of the setting with the specified name. If the setting does not exist, returns Nothing.
        ''' </summary>
        ''' <param name="settingName">The name of the setting to retrieve.</param>
        ''' <returns>The value of the setting, or Nothing if the setting does not exist.</returns>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="settingName"/> is null.</exception>
        ''' <exception cref="ArgumentException">Thrown when <paramref name="settingName"/> is invalid.</exception>
        Friend Function GetSetting(settingName As String) As String
            ArgumentNullException.ThrowIfNull(settingName)

            If IsInvalidName(settingName) Then
                Throw New ArgumentException("The setting name is invalid.", NameOf(settingName))
            End If

            Dim value As String = Nothing
            Using key As IRegistryKey = GetRegistryKey(RegistryMode.Read)
                Dim rawValue As Object = key.GetValue(settingName, Nothing)
                If rawValue IsNot Nothing Then
                    value = rawValue.ToString()
                End If
            End Using

            Return value
        End Function

        ''' <summary>
        ''' Sets the setting with the specified name. If the setting does not exist, it is created.
        ''' </summary>
        ''' <param name="settingName">The name of the setting to set.</param>
        ''' <param name="value">The value to set.</param>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="settingName"/> is null.</exception>
        ''' <exception cref="ArgumentException">Thrown when <paramref name="settingName"/> is invalid.</exception>
        ''' <remarks>
        ''' This method is included to provide functionality for setting application settings 
        ''' in the Windows registry. Even though this class is not currently used, it is kept 
        ''' to maintain completeness and may be utilized in future developments where 
        ''' registry-based settings management is required.
        ''' </remarks>
        <UsedImplicitly>
        Friend Sub SetSetting(settingName As String, value As String)
            ArgumentNullException.ThrowIfNull(settingName)

            If IsInvalidName(settingName) Then
                Throw New ArgumentException("The setting name is invalid.", NameOf(settingName))
            End If

            Using key As IRegistryKey = GetRegistryKey(RegistryMode.ReadWrite)
                key.SetValue(settingName, value)
            End Using
        End Sub

        ''' <summary>
        ''' Creates the application settings registry key and returns it.
        ''' </summary>
        ''' <returns>An instance of <see cref="IRegistryKey"/> representing the created registry key.</returns>
        ''' <exception cref="InvalidOperationException">Thrown when the registry key could not be created.</exception>
        Private Function CreateSettingsKey() As IRegistryKey
            Dim key As IRegistryKey = Hive.CreateSubKey(SettingsKey)

            If key Is Nothing Then
                Throw New InvalidOperationException("Could not create application settings registry key.")
            End If

            Return key
        End Function

        ''' <summary>
        ''' Gets a reference to the application settings registry key. If the key does not exist, it is created.
        ''' </summary>
        ''' <param name="accessMode">The access mode for the registry key.</param>
        ''' <returns>An instance of <see cref="IRegistryKey"/> representing the registry key.</returns>
        ''' <exception cref="InvalidOperationException">Thrown when the registry key could not be created.</exception>
        Private Function GetRegistryKey(accessMode As RegistryMode) As IRegistryKey
            Dim key As IRegistryKey = If(Hive.OpenSubKey(SettingsKey, accessMode), CreateSettingsKey())
            Return key
        End Function

        ''' <summary>
        ''' Determines whether the specified setting name is invalid.
        ''' </summary>
        ''' <param name="settingName">The setting name to check.</param>
        ''' <returns><c>True</c> if the setting name is invalid; otherwise, <c>False</c>.</returns>
        Private Function IsInvalidName(settingName As String) As Boolean
            Return settingName.Contains("/"c) OrElse settingName.Contains("\"c)
        End Function
    End Module
End Namespace

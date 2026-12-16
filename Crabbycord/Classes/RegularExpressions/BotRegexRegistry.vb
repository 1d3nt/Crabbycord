Imports System.Collections.Concurrent
Imports System.Text.RegularExpressions

Namespace Classes.RegularExpressions

    ''' <summary>
    ''' Provides a centralized, thread-safe registry to cache and reuse pre-compiled <see cref="Regex"/> instances 
    ''' across the entire application without hardcoding specific patterns.
    ''' </summary>
    Public NotInheritable Class BotRegexRegistry

        ''' <summary>
        ''' Thread-safe cache to store compiled Regex instances by their pattern string and options.
        ''' </summary>
        Private ReadOnly _regexCache As New ConcurrentDictionary(Of String, Regex)()

        ''' <summary>
        ''' Gets or creates a pre-compiled, thread-safe <see cref="Regex"/> instance for the specified pattern.
        ''' </summary>
        ''' <param name="pattern">The regular expression pattern to compile.</param>
        ''' <param name="options">Optional regex options. <see cref="RegexOptions.Compiled"/> is automatically applied.</param>
        Public Function GetRegex(pattern As String, Optional options As RegexOptions = RegexOptions.None) As Regex
            If String.IsNullOrEmpty(pattern) Then
                Throw New ArgumentNullException(NameOf(pattern))
            End If

            Dim finalOptions = options Or RegexOptions.Compiled
            Dim cacheKey = $"{CInt(finalOptions)}_{pattern}"

            Return _regexCache.GetOrAdd(cacheKey, Function() New Regex(pattern, finalOptions))
        End Function

        ''' <summary>
        ''' Lazy-initialized singleton instance holder for <see cref="BotRegexRegistry"/>.
        ''' Uses <see cref="Lazy(Of T)"/> to ensure thread-safe, one-time initialization.
        ''' </summary>
        Private Shared ReadOnly LazyInstance As New Lazy(Of BotRegexRegistry)(
            Function()
                Return New BotRegexRegistry()
            End Function,
            LazyThreadSafetyMode.ExecutionAndPublication)


        ''' <summary>
        ''' Gets the shared singleton instance of <see cref="BotRegexRegistry"/>.
        ''' </summary>
        ''' <remarks>
        ''' Access this property to obtain the registry and reuse compiled regular expressions across threads.
        ''' </remarks>
        Friend Shared ReadOnly Property Instance As BotRegexRegistry
            Get
                Return LazyInstance.Value
            End Get
        End Property

        ''' <summary>
        ''' Initializes a new instance of the <see cref="BotRegexRegistry"/> class.
        ''' This constructor is private to enforce the singleton pattern; call <see cref="Instance"/> to access the shared registry.
        ''' </summary>
        Private Sub New()
            ' Intentional blank constructor
        End Sub
    End Class
End Namespace
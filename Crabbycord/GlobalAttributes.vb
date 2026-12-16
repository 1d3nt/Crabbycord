' <summary>
' Specifies that the entire assembly is intended to run on Windows 10 and later versions.
' </summary>
' <remarks>
' This attribute ensures that all classes and methods within this assembly are marked as supported 
' on Windows 10 and later versions. It helps in maintaining compatibility with modern Windows features 
' and API levels.
' </remarks>
' <seealso href="https://learn.microsoft.com/en-us/dotnet/api/system.runtime.versioning.supportedosplatformattribute">Microsoft Learn Documentation</seealso>
<Assembly: SupportedOSPlatform("Windows10.0")>

' <summary>
' Suppresses name-of-operator warnings (CA1507) globally across the assembly.
' </summary>
' <remarks>
' Bypasses strict property string matching requirements because OpenAI JSON contracts expect 
' snake_case/camelCase strings while the VB.NET properties are mapped in PascalCase.
' </remarks>
<Assembly: SuppressMessage("MicrosoftCodeAnalysisCorrectness", "CA1507", Justification:="OpenAI JSON contracts require lowercase field names; VB.NET uses PascalCase for properties.")>
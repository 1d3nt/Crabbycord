Namespace Classes.BotCommands.UtilityCommands.LegacyMemes

    ''' <summary>
    ''' Represents a class for explaining Discord memes.
    ''' </summary>
    ''' <remarks>
    ''' This class provides functionality to retrieve information about the last meme used.
    ''' <para>This class is not actively maintained and is provided as is.</para>
    ''' <para>Note: This class does not adhere to the Single Responsibility Principle (SRP) as it will be deleted soon.</para>
    ''' </remarks>
    Friend MustInherit Class ExplainDiscordMeme

        ''' <summary>
        ''' Gets the information of the last meme used.
        ''' </summary>
        ''' <returns>A string containing information about the last meme used, or an error message if not found.</returns>
        Friend Shared Function GetLastMemeUsed() As String
            If String.IsNullOrEmpty(UserCommands.LastMeme) Then
                Return "Cache is empty like your mother."
            End If

            Dim memeLine = GetMemeLine(UserCommands.LastMeme)
            Return If(memeLine IsNot Nothing, ParseMemeLine(memeLine), "*The entry was not found so clearly ain't my fault.*")
        End Function

        ''' <summary>
        ''' Retrieves the line from the meme file that corresponds to the specified meme.
        ''' </summary>
        ''' <param name="meme">The meme to search for.</param>
        ''' <returns>The line from the meme file if found; otherwise, Nothing.</returns>
        Private Shared Function GetMemeLine(meme As String) As String
            Dim memes = File.ReadAllLines(GetMemesPath)
            Return memes.FirstOrDefault(Function(s) s.StartsWith($".{meme}"))
        End Function

        ''' <summary>
        ''' Parses the meme line to extract relevant information.
        ''' </summary>
        ''' <param name="line">The line from the meme file.</param>
        ''' <returns>A string containing formatted information about the meme.</returns>
        Private Shared Function ParseMemeLine(line As String) As String
            Dim parts = line.Split(SeparatorValue, StringSplitOptions.RemoveEmptyEntries)
            Return $"The entry **{parts(0)}** was added by **{parts(2)}** on **{parts(3)}**"
        End Function
    End Class
End Namespace

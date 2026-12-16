Namespace Classes.BotCommands.UtilityCommands.LegacyMemes

    ''' <summary>
    ''' Represents a class for adding Discord memes.
    ''' </summary>
    ''' <remarks>
    ''' This class allows users to save links to images as memes. It provides functionality to check permissions,
    ''' create meme entries, and process remaining text after a command.
    ''' <para>This class is not actively maintained and is provided as is.</para>
    ''' <para>Note: This class does not adhere to the Single Responsibility Principle (SRP) as it will be deleted soon.</para>
    ''' </remarks>
    Friend MustInherit Class AddDiscordMeme

        ''' <summary>
        ''' Represents the separator used for splitting strings.
        ''' </summary>
        ''' <remarks>
        ''' This field holds an array containing a single space character, which is used as the separator
        ''' when splitting strings using the String.Split method with the StringSplitOptions.RemoveEmptyEntries option.
        ''' </remarks>
        Private Shared ReadOnly Separator As String() = New String() {" "}

        ''' <summary>
        ''' Saves a link to an image that can be associated with a user saved meme.
        ''' </summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <param name="remainingText">The link the image is hosted from.</param>
        ''' <returns>A string message indicating the result of the meme creation.</returns>
        Friend Shared Function AddMeme(commandContext As CommandContext, remainingText As String) As String
            Dim text As String() = GetRemainingText(remainingText)
            Dim entry As String = CreateMemeEntry(commandContext, text)
            Dim output As String
            If HasPermission(commandContext) Then
                output = SaveMemeEntry(entry)
            Else
                output = GeneratePermissionErrorMessage(commandContext)
            End If
            Return output
        End Function

        ''' <summary>
        ''' Checks if there is text after the command.
        ''' </summary>
        ''' <param name="remainingText">The link the image is hosted from.</param>
        ''' <returns>An array of strings containing the remaining text split by the separator.</returns>
        Private Shared Function GetRemainingText(remainingText As String) As String()
            If String.IsNullOrEmpty(remainingText) Then
                Return Array.Empty(Of String)()
            End If
            Return remainingText.Split(Separator, StringSplitOptions.RemoveEmptyEntries)
        End Function

        ''' <summary>
        ''' Creates a meme entry string.
        ''' </summary>
        ''' <param name="commandContext">The command context.</param>
        ''' <param name="text">The text array containing meme details.</param>
        ''' <returns>A string representing the meme entry.</returns>
        Private Shared Function CreateMemeEntry(commandContext As CommandContext, text As String()) As String
            Return $".{text(0)}|{text(1)}|{commandContext.User.Username}|{Date.Now:d}"
        End Function

        ''' <summary>
        ''' Checks if the user has permission to add a meme.
        ''' </summary>
        ''' <param name="commandContext">The command context.</param>
        ''' <returns>True if the user has permission; otherwise, False.</returns>
        Private Shared Function HasPermission(commandContext As CommandContext) As Boolean
            Return commandContext.IsBotCreatorOrGuildOwner() OrElse commandContext.IsLimitedPowerMember()
        End Function

        ''' <summary>
        ''' Saves the meme entry to the file.
        ''' </summary>
        ''' <param name="entry">The meme entry string.</param>
        ''' <returns>A string message indicating the result of the save operation.</returns>
        Private Shared Function SaveMemeEntry(entry As String) As String
            Try
                Using sw As StreamWriter = File.AppendText(GetMemesPath)
                    sw.WriteLine(entry)
                End Using
                Return "Meme saved successfully."
            Catch ex As Exception
                Return ex.Message
            End Try
        End Function

        ''' <summary>
        ''' Generates an error message for insufficient permissions.
        ''' </summary>
        ''' <param name="commandContext">The command context.</param>
        ''' <returns>A string message indicating the user does not have permission.</returns>
        Private Shared Function GeneratePermissionErrorMessage(commandContext As CommandContext) As String
            Return $"Look at {commandContext.User.Username} thinking their mummy gave them big boy permissions!"
        End Function
    End Class
End Namespace

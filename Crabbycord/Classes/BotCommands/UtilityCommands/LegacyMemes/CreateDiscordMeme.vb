Namespace Classes.BotCommands.UtilityCommands.LegacyMemes

    ''' <summary>
    ''' Represents a class for creating Discord memes using the ImageFlip API.
    ''' </summary>
    ''' <remarks>
    ''' This class allows users to request memes using the ImageFlip API. It provides functionality to validate meme requests,
    ''' start spam protection, and handle meme creation requests asynchronously.
    ''' <para>This class is not actively maintained and is provided as is.</para>
    ''' <para>Note: This class does not adhere to the Single Responsibility Principle (SRP) as it will be deleted soon.</para>
    ''' </remarks>
    Friend Class CreateDiscordMeme

        ''' <summary>
        ''' The image flip text regular expression pattern.
        ''' </summary>
        Private Const ImageFlipTextPattern As String = "([0-9]+)(?: \$1([^\$2]+))?(?: \$2([\w+ '!?#]+))?$"

        ''' <summary>
        ''' The image flip text regular expression instance.
        ''' </summary>
        Private Shared ReadOnly ImageFlipTextMatch As New Regex(ImageFlipTextPattern, RegexOptions.IgnoreCase Or RegexOptions.Compiled)

        ''' <summary>
        ''' Represents the instance of spam protection for the ImageFlip API.
        ''' </summary>
        Private Shared WithEvents _spamProtection As SpamProtection

        ''' <summary>
        ''' Requests an image from the ImageFlip API.
        ''' </summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <param name="remainingText">The text containing the meme ID and optional top and bottom text.</param>
        ''' <returns>A task representing the asynchronous operation, with a result of the meme URL or an error message.</returns>
        Friend Shared Async Function RequestImage(commandContext As CommandContext, remainingText As String) As Task(Of String)
            Dim message As String
            Dim match = ImageFlipTextMatch.Match(remainingText)
            Dim id = match.Groups(1).Value
            Dim topText = match.Groups(2).Value
            Dim bottomText = match.Groups(3).Value
            Dim validation = ValidateInformation(commandContext, id)

            If validation Is Nothing Then
                StartSpamProtection()
                Dim apiKey = AppConfig.BotConfiguration.ImgflipApiKeyUnmaintained
                Dim imageFlip As New ImageFlapApi(apiKey, id, If(String.IsNullOrEmpty(topText), " ", topText), If(String.IsNullOrEmpty(bottomText), " ", bottomText))
                Dim results = Await imageFlip.TryCreateImage()
                message = If(String.IsNullOrEmpty(results.ErrorMessage), results.Data.Url, results.ErrorMessage)
            Else
                message = validation
                Await SimulateDelayedResponse()
            End If

            Return message
        End Function

        ''' <summary>
        ''' Starts the spam protection mechanism.
        ''' </summary>
        Private Shared Sub StartSpamProtection()
            _spamProtection = New SpamProtection(1000)
            _spamProtection.StartProtection()
        End Sub

        ''' <summary>
        ''' Handles the TimeStamp event of the spam protection mechanism.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">The event data.</param>
        Private Shared Sub ConnectedTimeStamp(sender As Object, e As EventArgs) Handles _spamProtection.TimeStamp
            _spamProtection.Dispose()
            _spamProtection = Nothing
        End Sub

        ''' <summary>
        ''' Validates the information for the meme request.
        ''' </summary>
        ''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''' <param name="id">The image ID.</param>
        ''' <returns>A validation message if validation fails, otherwise null.</returns>
        Private Shared Function ValidateInformation(commandContext As CommandContext, id As String) As String
            If _spamProtection IsNot Nothing Then
                Return $"Stop trying to spam memes {commandContext.User.Username} ya fucking bellend!"
            End If
            If Not Integer.TryParse(id, Nothing) Then
                Return $"An ID is made up of numbers. This clearly is not numbers {commandContext.User.Username} ya fucking twat!"
            End If
            Return Nothing
        End Function
    End Class
End Namespace

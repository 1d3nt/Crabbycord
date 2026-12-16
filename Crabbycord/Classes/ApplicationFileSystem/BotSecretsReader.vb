Namespace Classes.ApplicationFileSystem

    ''' <summary>
    ''' Provides functionality to read bot secrets from a JSON file.
    ''' </summary>
    ''' <remarks>
    ''' This class allows reading bot secrets from a JSON file containing various API keys and configurations.
    ''' </remarks>
    Friend MustInherit Class BotSecretsReader

        ''' <summary>
        ''' Asynchronously reads bot secrets from the JSON file.
        ''' </summary>
        ''' <returns>The bot secrets if read successfully, otherwise null.</returns>
        ''' <remarks>
        ''' This method reads bot secrets from the specified JSON file and deserializes them into a <see cref="BotConfiguration"/> object.
        ''' </remarks>
        Friend Shared Async Function GetBotSecrets() As Task(Of BotConfiguration)
            Dim botSecrets = GetBotSecretsFileName
            Dim secrets As BotConfiguration

            Try
                Dim json As String = Await File.ReadAllTextAsync(botSecrets).ConfigureAwait(false)
                secrets = JsonConvert.DeserializeObject(Of BotConfiguration)(json)
            Catch ex As Exception
                Throw New NotImplementedException(ex.Message)
            End Try

            Return secrets
        End Function
    End Class
End Namespace

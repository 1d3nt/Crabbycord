Namespace Classes.PlexApiHandler

    ''' <summary>
    ''' Provides shared communication logic for the Tautulli API.
    ''' </summary>
    Friend MustInherit Class TautulliApiHelper

        ''' <summary>
        ''' Executes a command against the Tautulli API using the shared client singleton.
        ''' </summary>
        Friend Shared Async Function FetchDataAsync(baseUrl As String, apiKey As String, cmd As String) As Task(Of JObject)
            Try
                Dim url = $"{baseUrl}/api/v2?apikey={apiKey}&cmd={cmd}"
                Dim response = Await BotHttpClient.Instance.GetStringAsync(url).ConfigureAwait(False)
                Return JObject.Parse(response)
            Catch ex As Exception
                Logger.WriteErrorToConsole($"[TAUTULLI-ERROR] Failed to fetch data for command '{cmd}': {ex.Message}", ex)
                Return Nothing
            End Try
        End Function
    End Class
End Namespace
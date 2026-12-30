Namespace Classes.PlexApiHandler

    ''' <summary>
    ''' Retrieves and validates Tautulli API responses.
    ''' </summary>
    ''' <remarks>
    ''' Diagnostics omit request URLs, keys and response bodies.
    ''' </remarks>
    Friend MustInherit Class TautulliApiHelper

        ''' <summary>
        ''' Requests a Tautulli report and checks its API result.
        ''' </summary>
        ''' <param name="baseUrl">Configured Tautulli endpoint.</param>
        ''' <param name="apiKey">Private Tautulli credential.</param>
        ''' <param name="cmd">Report command and its fixed parameters.</param>
        ''' <returns>A task returning the successful envelope or Nothing on failure.</returns>
        Friend Shared Async Function FetchDataAsync(baseUrl As String, apiKey As String, cmd As String) As Task(Of JObject)
            Try
                Dim url = $"{baseUrl.TrimEnd("/"c)}/api/v2?apikey={Uri.EscapeDataString(apiKey)}&cmd={cmd}"
                Using response = Await BotHttpClient.Instance.GetAsync(url).ConfigureAwait(False)
                    If Not response.IsSuccessStatusCode Then
                        Logger.WriteLogToConsole($"[TAUTULLI] {cmd} failed (HTTP {CInt(response.StatusCode)}).")
                        Return Nothing
                    End If
                    Dim content = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)
                    Dim data = JObject.Parse(content)
                    If String.Equals(data.SelectToken("response.result")?.ToString(), "success", StringComparison.OrdinalIgnoreCase) Then
                        Return data
                    End If
                    Logger.WriteLogToConsole($"[TAUTULLI] {cmd} returned an unsuccessful API result.")
                End Using
            Catch ex As Exception
                Logger.WriteLogToConsole($"[TAUTULLI] {cmd} failed ({ex.GetType().Name}).")
            End Try
            Return Nothing
        End Function

        ''' <summary>
        ''' Extracts the requested report and validates the fields displayed in Discord.
        ''' </summary>
        ''' <param name="data">The API envelope or Nothing after a failed request.</param>
        ''' <param name="statId">The requested home statistic, or Nothing for recent movies.</param>
        ''' <returns>Up to ten rows, an empty array for no results, or Nothing for an invalid response.</returns>
        ''' <remarks>
        ''' Home statistics can arrive as a single section or a list of sections.
        ''' </remarks>
        Friend Shared Function ReadRows(data As JObject, statId As String) As JArray
            If data Is Nothing Then Return Nothing
            Dim payload = data.SelectToken("response.data")
            Dim section = TryCast(payload, JObject)
            Dim sections = TryCast(payload, JArray)
            If statId IsNot Nothing AndAlso sections IsNot Nothing Then
                section = sections.OfType(Of JObject)().FirstOrDefault(
                    Function(item) String.Equals(item("stat_id")?.ToString(), statId, StringComparison.OrdinalIgnoreCase))
            End If
            If section Is Nothing Then Return Nothing
            If statId IsNot Nothing AndAlso section("stat_id") IsNot Nothing AndAlso
                Not String.Equals(section("stat_id").ToString(), statId, StringComparison.OrdinalIgnoreCase) Then Return Nothing

            Dim rows = TryCast(section(If(statId Is Nothing, "recently_added", "rows")), JArray)
            If rows Is Nothing Then Return Nothing
            Dim result As New JArray()
            For Each entry As JToken In rows.Take(10)
                Dim row = TryCast(entry, JObject)
                If row Is Nothing OrElse String.IsNullOrWhiteSpace(row("title")?.ToString()) Then Return Nothing
                If statId IsNot Nothing Then
                    Dim plays As Long
                    If Not Long.TryParse(row("total_plays")?.ToString(), plays) OrElse plays < 0 Then Return Nothing
                End If
                result.Add(row)
            Next
            Return result
        End Function

    End Class
End Namespace

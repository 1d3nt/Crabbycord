Namespace Classes.SeerrApi

    ''' <summary>
    ''' Builds bounded, credential-redacted diagnostics for failed Seerr HTTP calls.
    ''' </summary>
    Friend Class SeerrHttpDiagnostics

        ''' <summary>
        ''' Describes the failed response without logging request headers or credentials.
        ''' </summary>
        ''' <param name="response">The failed HTTP response.</param>
        ''' <param name="body">The body already read from that response.</param>
        ''' <param name="apiKey">The active key to remove if echoed in an error.</param>
        ''' <returns>A bounded diagnostic containing status, server, media type and an error summary.</returns>
        Friend Shared Function Describe(response As HttpResponseMessage, body As String, apiKey As String) As String
            Dim mediaType = If(response.Content.Headers.ContentType?.MediaType, "unknown")
            Dim server = response.Headers.Server.ToString()
            Dim host = response.RequestMessage?.RequestUri?.Host
            Dim summary As String = "No recognised error message in response body."
            Dim errorObject As JObject = Nothing
            Try
                errorObject = JObject.Parse(body)
            Catch ex As JsonException
                ' HTML and plain text errors are summarised below rather than dumped.
            End Try

            If errorObject IsNot Nothing Then
                Dim parts As New List(Of String)
                For Each field In New String() {"message", "error", "detail", "title"}
                    Dim value = errorObject(field)
                    If value IsNot Nothing AndAlso value.Type = JTokenType.String Then parts.Add($"{field}: {value.Value(Of String)()}")
                Next
                If parts.Count > 0 Then summary = String.Join("; ", parts)
            ElseIf Not String.IsNullOrWhiteSpace(body) Then
                Dim title = System.Text.RegularExpressions.Regex.Match(body, "<title[^>]*>(.*?)</title>", System.Text.RegularExpressions.RegexOptions.IgnoreCase Or System.Text.RegularExpressions.RegexOptions.Singleline)
                If title.Success Then summary = "HTML title: " & System.Net.WebUtility.HtmlDecode(title.Groups(1).Value)
                If body.Contains("cf-chl", StringComparison.OrdinalIgnoreCase) OrElse body.Contains("Just a moment", StringComparison.OrdinalIgnoreCase) Then summary &= "; response contains browser-challenge markers."
                If body.Contains("invalid api key", StringComparison.OrdinalIgnoreCase) Then summary &= "; response reports an invalid API key."
                If body.Contains("access denied", StringComparison.OrdinalIgnoreCase) Then summary &= "; response reports access denied."
                If body.Contains("forbidden", StringComparison.OrdinalIgnoreCase) Then summary &= "; response reports forbidden."
            Else
                summary = "Empty response body."
            End If

            Dim diagnostic = $"HTTP {CInt(response.StatusCode)}; host={host}; content-type={mediaType}; server={server}; body-length={If(body, "").Length}; API key supplied={Not String.IsNullOrWhiteSpace(apiKey)}; {summary}"
            If Not String.IsNullOrWhiteSpace(apiKey) Then diagnostic = diagnostic.Replace(apiKey, "[REDACTED]", StringComparison.Ordinal)
            diagnostic = System.Text.RegularExpressions.Regex.Replace(diagnostic, "[A-Za-z0-9+/=_-]{24,}", "[REDACTED]")
            diagnostic = diagnostic.Replace(ControlChars.Cr, " "c).Replace(ControlChars.Lf, " "c)
            If diagnostic.Length > 1500 Then diagnostic = diagnostic.AsSpan(0, 1500).ToString()
            Return diagnostic
        End Function
    End Class
End Namespace

Imports System.Globalization

Namespace Classes.Transcript

    Friend Class LogTranscriptService

        ''' <summary>
        ''' Regex pattern string matching structured message log entries.
        ''' Matches format: [Timestamp INF] Message -!- [Guild (#Channel, User#ID)]: Message Content
        ''' </summary>
        Private Const LogMessagePattern As String = "^\[(?<Timestamp>\d{2} \w{3} \d{4} \d{2}:\d{2}) INF\] Message\s+-!- \[(?<Guild>[^#]+)\(#(?<Channel>[^,]+),\s*(?<User>[^#]+)#(?<UserId>\d+)\)\]:(?<Content>.*)$"

        ''' <summary>
        ''' Compiled Regex instance for parsing channel chat messages from log lines.
        ''' </summary>
        Private Shared ReadOnly MessageRegex As New Regex(LogMessagePattern, RegexOptions.Compiled)

        ''' <summary>
        ''' Entry point for fetching a safety-budgeted chat transcript.
        ''' Integrates log retrieval and context-window truncation.
        ''' </summary>
        ''' <param name="targetChannel">The name of the channel to pull context from (without #).</param>
        ''' <param name="minutesBack">Sliding window in minutes (default: 15).</param>
        ''' <param name="targetUsers">Optional array of usernames to filter down to specific interactions.</param>

        Friend Shared Function GetFormattedTranscript(targetChannel As String, Optional minutesBack As Integer = 15, Optional targetUsers As String() = Nothing) As String
            Dim rawTranscript As String = GetRecentTranscript(targetChannel, minutesBack, targetUsers)
            Return TruncateToTokenBudget(rawTranscript)
        End Function

        ''' <summary>
        ''' Parses log files and extracts channel chat messages within the specified time window.
        ''' </summary>
        Private Shared Function GetRecentTranscript(targetChannel As String, minutesBack As Integer, targetUsers As String()) As String
            Dim logDirectory As String = GetLogsPath()
            Dim logDirInfo As New DirectoryInfo(logDirectory)

            If Not logDirInfo.Exists Then
                Return String.Empty
            End If

            Dim latestLogFile As FileInfo = logDirInfo.EnumerateFiles("bot_activity_log_*.log") _
                .OrderByDescending(Function(f) f.LastWriteTime) _
                .FirstOrDefault()

            If latestLogFile Is Nothing Then
                Return String.Empty
            End If

            Dim cutoffTime As DateTime = DateTime.UtcNow.AddMinutes(-minutesBack)
            Dim extractedMessages As New List(Of String)()

            Using fs As New FileStream(latestLogFile.FullName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite)
                Using reader As New StreamReader(fs)
                    While Not reader.EndOfStream
                        Dim line As String = reader.ReadLine()
                        Dim match As Match = MessageRegex.Match(line)

                        If match.Success Then
                            Dim channel As String = match.Groups("Channel").Value.Trim()

                            If channel.Equals(targetChannel, StringComparison.OrdinalIgnoreCase) Then
                                Dim timeStr As String = match.Groups("Timestamp").Value
                                Dim parsedTime As DateTime

                                If DateTime.TryParseExact(timeStr, "dd MMM yyyy HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, parsedTime) Then
                                    If parsedTime >= cutoffTime Then
                                        Dim user As String = match.Groups("User").Value.Trim()

                                        If targetUsers IsNot Nothing AndAlso targetUsers.Length > 0 Then
                                            Dim matchesUser As Boolean = targetUsers.Any(Function(u) u.Equals(user, StringComparison.OrdinalIgnoreCase))
                                            If Not matchesUser Then Continue While
                                        End If

                                        Dim content As String = match.Groups("Content").Value.Trim()
                                        extractedMessages.Add($"[{parsedTime:HH:mm}] {user}: {content}")
                                    End If
                                End If
                            End If
                        End If
                    End While
                End Using
            End Using

            Return String.Join(Environment.NewLine, extractedMessages)
        End Function

        ''' <summary>
        ''' Manages input size limits independently. Trims oldest chat lines first if over threshold.
        ''' </summary>
        ''' <param name="transcript">Raw extracted transcript text.</param>
        ''' <param name="maxChars">Maximum character limit (Default: 12,000 chars / ~3,000 tokens to respect 4096 MaxTokenLimit).</param>
        Private Shared Function TruncateToTokenBudget(transcript As String, Optional maxChars As Integer = 12000) As String
            If String.IsNullOrWhiteSpace(transcript) OrElse transcript.Length <= maxChars Then
                Return transcript
            End If

            Dim trimmedText As String = transcript.Substring(transcript.Length - maxChars)
            Dim firstLineBreak As Integer = trimmedText.IndexOf(Environment.NewLine, StringComparison.Ordinal)

            If firstLineBreak > -1 Then
                trimmedText = trimmedText.Substring(firstLineBreak + Environment.NewLine.Length)
            End If

            Return trimmedText
        End Function

    End Class

End Namespace
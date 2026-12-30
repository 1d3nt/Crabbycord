Imports System.Collections.Concurrent

Namespace Classes.Ai.PenaltyManagement

    ''' <summary>
    ''' Resumes unfinished role operations and expires saved AI penalties.
    ''' </summary>
    Friend MustInherit Class PenaltyMonitor

        ''' <summary>
        ''' Tracks the latest available guild instance for each running monitor.
        ''' </summary>
        Private Shared ReadOnly Guilds As New ConcurrentDictionary(Of ULong, DiscordGuild)()

        ''' <summary>
        ''' Starts one monitor per guild and refreshes its Discord reference on reconnect.
        ''' </summary>
        ''' <param name="guild">The guild supplied by the availability event.</param>
        Friend Shared Sub Start(guild As DiscordGuild)
            If Guilds.TryAdd(guild.Id, guild) Then
                Dim monitoringTask As Task = RunAsync(guild.Id)
            Else
                Guilds(guild.Id) = guild
            End If
        End Sub

        ''' <summary>
        ''' Checks outstanding grants and removals immediately and every fifteen seconds.
        ''' </summary>
        ''' <param name="guildId">The guild to monitor.</param>
        ''' <returns>The long-running monitoring task.</returns>
        Private Shared Async Function RunAsync(guildId As ULong) As Task
            Do
                Try
                    Dim ids = Await PenaltyDatabaseHandler.GetPendingIdsAsync(guildId).ConfigureAwait(False)
                    For Each userId In ids
                        Try
                            Await PenaltyHandler.RecoverAsync(Guilds(guildId), userId).ConfigureAwait(False)
                        Catch ex As Exception
                            Logger.WriteErrorToConsole($"Could not reconcile AI penalty for {guildId}/{userId}.", ex)
                        End Try
                    Next
                Catch ex As Exception
                    Logger.WriteErrorToConsole($"Could not load AI penalties for guild {guildId}.", ex)
                End Try

                Await Task.Delay(TimeSpan.FromSeconds(15)).ConfigureAwait(False)
            Loop
        End Function
    End Class
End Namespace

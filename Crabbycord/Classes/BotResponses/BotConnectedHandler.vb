Namespace Classes.BotResponses

    ''' <summary>
    ''' The BotConnectedHandler class is responsible for managing the bot's reconnection to the Discord server.
    ''' Upon reconnection, it sends a latency ping message to a private debug channel.
    ''' </summary>
    ''' <remarks>
    ''' This class includes methods to handle reconnection, retrieve the debug text channel, 
    ''' get the client ping, create a reconnection message, and send the message to the Discord channel.
    ''' It is crucial for monitoring the bot's connection status and performance.
    ''' </remarks>
    Friend MustInherit Class BotConnectedHandler

        ''' <summary>
        ''' Sends a message to the designated channel indicating reconnection and latency.
        ''' </summary>
        Friend Shared Async Function HandleReconnectionAsync() As Task
            Try
                Dim channel = GetDebugTextChannel()

                If channel IsNot Nothing Then
                    Dim latency = GetClientPing()
                    Dim message = CreateReconnectionMessage(latency)
                    
                    Await MessageSender.SendMessageToChannelAsync("BotConnectedHandler", channel, message)
                End If
            Catch ex As Exception
                Logger.WriteErrorToConsole($"[Reconnection Log Failure]: Exhausted retries or encountered critical error: {ex.Message}")
            End Try
        End Function

        ''' <summary>
        ''' Retrieves the debug text channel from the bot instance.
        ''' </summary>
        ''' <returns>The debug text channel as a DiscordChannel object.</returns>
        Private Shared Function GetDebugTextChannel() As DiscordChannel
            Return BotInstance.GetDebugTextChannel()
        End Function

        ''' <summary>
        ''' Retrieves the client ping from the bot instance.
        ''' </summary>
        ''' <returns>The client ping as an integer.</returns>
        Private Shared Function GetClientPing() As Integer
            Return BotInstance.MClient.Ping
        End Function

        ''' <summary>
        ''' Creates a reconnection message with the given latency.
        ''' </summary>
        ''' <param name="latency">The latency to the Discord API server in milliseconds.</param>
        ''' <returns>The reconnection message as a string.</returns>
        Private Shared Function CreateReconnectionMessage(latency As Integer) As String
            Return $"Reconnected: **{BotNameValue}** latency to the Discord API server: {latency} milliseconds."
        End Function
    End Class
End Namespace

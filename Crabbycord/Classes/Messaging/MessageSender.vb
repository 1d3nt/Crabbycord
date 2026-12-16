Namespace Classes.Messaging

    ''' <summary>
    ''' Provides functionality for sending messages to Discord channels while ensuring message safety and proper error handling.
    ''' </summary>
    ''' <remarks>
    ''' This class includes methods for sending messages asynchronously, ensuring message length does not exceed Discord's 
    ''' character limit, and handling exceptions using the <see cref="ErrorUtils"/> utility.
    ''' </remarks>
    Friend MustInherit Class MessageSender

        ''' <summary>
        ''' The regular expression pattern to truncate a string to a maximum of 1997 characters.
        ''' </summary>
        Private Const TruncatePattern As String = "^(.{1997}).*$"

        ''' <summary>
        ''' Sends a message to the specified Discord channel with retries and error handling.
        ''' </summary>
        ''' <param name="className">The name of the class where the method is invoked.</param>
        ''' <param name="discordChannel">The Discord channel to which the message will be sent.</param>
        ''' <param name="message">The message to send to the channel.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        Friend Shared Async Function SendMessageToChannelAsync(className As String, discordChannel As DiscordChannel, message As String) As Task
            If Not IsValidMessage(discordChannel, message) Then
                Logger.WriteErrorToConsole($"[Validation Error]: Invalid channel or message in {className}.")
                Return
            End If

            Dim safeMessage As String = EnsureSafeMessageLength(message)

            Await ExecuteWithRetryAsync(
                Async Function()
                    Try
                        Await discordChannel.SendMessageAsync(safeMessage).ConfigureAwait(False)
                    Catch ex As Exception
                        Dim isNetworkError As Boolean = ex.Message.Contains("sending the request") OrElse
                                                        ex.Message.Contains("performing an operation on channel")

                        If ex.InnerException IsNot Nothing AndAlso ex.InnerException.Message IsNot Nothing Then
                            If ex.InnerException.Message.Contains("sending the request") Then
                                isNetworkError = True
                            End If
                        End If

                        If isNetworkError Then
                            Throw
                        Else
                            ErrorUtils.HandleExceptionMessage(className, "SendMessageToChannelAsync", discordChannel, safeMessage, ex)
                        End If
                    End Try
                End Function,
                3,
                1000
                ).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Validates the Discord channel and message.
        ''' </summary>
        ''' <param name="discordChannel">The Discord channel to validate.</param>
        ''' <param name="message">The message to validate.</param>
        ''' <returns>True if the channel and message are valid; otherwise, False.</returns>
        Private Shared Function IsValidMessage(discordChannel As DiscordChannel, message As String) As Boolean
            Return discordChannel IsNot Nothing AndAlso Not String.IsNullOrWhiteSpace(message)
        End Function

        ''' <summary>
        ''' Executes an asynchronous action with retry logic and exponential backoff.
        ''' </summary>
        ''' <param name="action">The asynchronous action to execute.</param>
        ''' <param name="maxRetries">The maximum number of retry attempts.</param>
        ''' <param name="initialDelayMilliseconds">The initial delay in milliseconds between retries.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        Private Shared Async Function ExecuteWithRetryAsync(action As Func(Of Task), maxRetries As Integer, initialDelayMilliseconds As Integer) As Task
            Dim attempt = 1
            Dim delayMilliseconds As Integer = initialDelayMilliseconds

            While attempt <= maxRetries
                Dim success = False

                Try
                    Await action().ConfigureAwait(False)
                    success = True
                Catch ex As Exception When attempt < maxRetries
                    Logger.WriteErrorToConsole($"[Retry Attempt]: Failed attempt {attempt}/{maxRetries}. Retrying in {delayMilliseconds}ms...")
                Catch ex As Exception
                    Dim discordChannel = BotInstance.GetDebugTextChannel()
                    Dim safeMessage = $"[Retry Exhausted]: Failed all {maxRetries} attempts."

                    Logger.WriteErrorToConsole(safeMessage)
                    ErrorUtils.HandleExceptionMessage("MessageSender", NameOf(ExecuteWithRetryAsync), discordChannel, safeMessage, ex)
                End Try

                If success Then
                    Exit While
                End If

                Await DelayAsync(delayMilliseconds).ConfigureAwait(False)
                delayMilliseconds *= 2
                attempt += 1
            End While
        End Function

        ''' <summary>
        ''' Asynchronously sends a list of messages to the specified Discord channelSendMessageToChannelAsync
        ''' </summary>
        ''' <param name="className">The name of the class where the error occurred.</param>
        ''' <param name="discordChannel">The Discord channel where the messages will be sent.</param>
        ''' <param name="messages">The list of messages to be sent.</param>
        ''' <returns>Returns a Task representing the asynchronous operation of sending messages.</returns>
        Friend Shared Async Function SendMessagesToChannelAsync(className As String, discordChannel As DiscordChannel, messages As IEnumerable(Of String)) As Task
            If discordChannel Is Nothing OrElse messages Is Nothing Then
                Exit Function
            End If

            For Each message In messages
                If Not String.IsNullOrWhiteSpace(message) Then
                    Dim safeMessage As String = EnsureSafeMessageLength(message)

                    Try
                        Await discordChannel.SendMessageAsync(safeMessage).ConfigureAwait(False)
                    Catch ex As Exception
                        ErrorUtils.HandleExceptionMessage(className, "SendMessagesToChannelAsync", discordChannel, safeMessage, ex)
                    End Try
                End If
            Next
        End Function

        ''' <summary>
        ''' Asynchronously sends a direct message to a specific Discord member.
        ''' </summary>
        ''' <param name="className">The name of the class where the method is invoked.</param>
        ''' <param name="member">The target Discord member to receive the DM.</param>
        ''' <param name="message">The message to send.</param>
        ''' <returns>True if the message was successfully sent; otherwise, false.</returns>
        Friend Shared Async Function SendDirectMessageAsync(className As String, member As DiscordMember, message As String) As Task(Of Boolean)
            If member Is Nothing OrElse String.IsNullOrWhiteSpace(message) Then
                Logger.WriteErrorToConsole($"[Validation Error]: Invalid member or message in {className}.")
                Return False
            End If

            Dim safeMessage = EnsureSafeMessageLength(message)

            Try
                Await member.SendMessageAsync(safeMessage).ConfigureAwait(False)
                Return True
            Catch ex As UnauthorizedException
                Logger.WriteErrorToConsole($"[DM Failed]: User '{member.Username}' ({member.Id}) has DMs disabled or blocked the bot.")
                Return False
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage(className, NameOf(SendDirectMessageAsync), Nothing, $"Target User: {member.Username}", ex)
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Asynchronously sends an embed message to the specified Discord channel and handles any exceptions that occur.
        ''' </summary>
        ''' <param name="className">The name of the class where the method is invoked.</param>
        ''' <param name="discordChannel">The Discord channel to which the embed message will be sent.</param>
        ''' <param name="embed">The embed object to be sent to the channel.</param>
        ''' <returns>
        ''' A <see cref="Task"/> representing the asynchronous operation of sending the embed message.
        ''' </returns>
        ''' <remarks>
        ''' If an exception occurs during the operation, it is logged and handled using <see cref="ErrorUtils.HandleExceptionMessage"/>.
        ''' <para/>
        ''' Note: This utility helper is preserved for future standardized rich embed formatting rollouts across active modules.
        ''' </remarks>
        <UsedImplicitly>
        Friend Shared Async Function SendEmbedToChannelAsync(className As String, discordChannel As DiscordChannel, embed As DiscordEmbed) As Task
            If discordChannel Is Nothing OrElse embed Is Nothing Then
                Exit Function
            End If

            Try
                Await discordChannel.SendMessageAsync(embed:=embed).ConfigureAwait(False)
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage(className, NameOf(SendEmbedToChannelAsync), discordChannel, "Embed content", ex)
            End Try
        End Function

        ''' <summary>
        ''' Ensures that the provided message does not exceed Discord's 2000-character limit.
        ''' </summary>
        ''' <param name="message">The message to be validated and truncated if necessary.</param>
        ''' <returns>
        ''' A string that is guaranteed to be within the 2000-character limit.
        ''' </returns>
        ''' <remarks>
        ''' If the message exceeds the limit, it will be truncated to fit within the allowed length.
        ''' </remarks>
        Private Shared Function EnsureSafeMessageLength(message As String) As String
            If message.Length <= 2000 Then
                Return message
            End If

            Return Instance.GetRegex(TruncatePattern, RegexOptions.None).Replace(message, "$1...")
        End Function
    End Class
End Namespace

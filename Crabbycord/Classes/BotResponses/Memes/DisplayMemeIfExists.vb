Namespace Classes.BotResponses.Memes

    ''' <summary>
    ''' This class handles the display of memes if they exist in the database based on specific triggers.
    ''' Note: This is a legacy class and will not be rewritten.
    ''' </summary>
    Friend MustInherit Class DisplayMemeIfExists

        ''' <summary>
        ''' The new meme mention regular expression pattern.
        ''' </summary>
        Private Const MemePattern As String = "^((?!\.meme).)*$"

        ''' <summary>
        ''' Displays a meme in the Discord channel using a webhook.
        ''' </summary>
        ''' <param name="discordMessage">The Discord message to delete after displaying the meme.</param>
        ''' <param name="discordChannel">The Discord channel where the meme will be displayed.</param>
        ''' <param name="discordMember">The Discord member whose avatar and username will be used for the webhook.</param>
        ''' <param name="startsWith">The trigger that starts the meme display process.</param>
        Friend Shared Async Sub Display(discordMessage As DiscordMessage, discordChannel As DiscordChannel, discordMember As DiscordMember, startsWith As String)
            Dim trigger = startsWith

            If Instance.GetRegex(MemePattern, RegexOptions.IgnoreCase).IsMatch(trigger) Then

                Dim path = QuickFixGetMemesPath()
                Dim pattern = $"^\{trigger}\|.+$"
                Dim rx = Instance.GetRegex(pattern, RegexOptions.IgnoreCase)
                Dim query = File.ReadAllLines(path).FirstOrDefault(Function(m) rx.IsMatch(m))

                If query IsNot Nothing Then
                    Dim image = query.Split(SeparatorValue, StringSplitOptions.RemoveEmptyEntries)(1)
                    Dim createdWebhook As DiscordWebhook = Nothing

                    Try
                        Await discordChannel.DeleteMessageAsync(discordMessage).ConfigureAwait(False)

                        Dim randomSuffix = Guid.NewGuid().ToString().Substring(0, 8)
                        Dim webhookName = $"mywebhook{randomSuffix}"
                        createdWebhook = Await discordChannel.CreateWebhookAsync(webhookName).ConfigureAwait(False)

                        Dim webhookBuilder = New DiscordWebhookBuilder() _
                            .WithAvatarUrl(discordMember.AvatarUrl) _
                            .WithUsername(discordMember.DisplayName) _
                            .WithContent(image)

                        BotInstance.SendDebugMessage($"Webhook created: {webhookBuilder.Username()}")

                        Await createdWebhook.ExecuteAsync(webhookBuilder).ConfigureAwait(false)
                        Await DelayAsync(10000).ConfigureAwait(False)
                        UserCommands.LastMeme = trigger.Substring(1)

                    Catch ex As Exception

                    Finally
                        If createdWebhook IsNot Nothing Then
                            Dim unused = CleanupWebhookAsync(createdWebhook)
                        End If
                    End Try
                End If
            End If
        End Sub

        ''' <summary>
        ''' Quick fix to resolve the modern flat output pathing for the legacy memes file.
        ''' </summary>
        Private Shared Function QuickFixGetMemesPath() As String
            Dim originalPath As String = GetMemesPath()
            
            If Not File.Exists(originalPath) Then
                Dim appDir As String = AppDomain.CurrentDomain.BaseDirectory
                Dim flatPath As String = Path.Combine(appDir, "memes.txt")
                
                If File.Exists(flatPath) Then
                    Return flatPath
                End If
            End If
            
            Return originalPath
        End Function

        ''' <summary>
        ''' Asynchronously deletes a Discord webhook.
        ''' </summary>
        ''' <param name="webhook">The Discord webhook to delete.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Private Shared Async Function CleanupWebhookAsync(webhook As DiscordWebhook) As Task
            Try
                Await webhook.DeleteAsync().ConfigureAwait(False)
            Catch ex As Exception
                Logger.WriteErrorToConsole("Webhook deletion failure", ex)
            End Try
        End Function
    End Class
End Namespace

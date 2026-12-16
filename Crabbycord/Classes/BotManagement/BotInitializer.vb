Imports Crabbycord.Classes.GoogleAPIs.YouTube.VideoAnnouncements
Imports Crabbycord.Classes.ProcessManagement

Namespace Classes.BotManagement

    ''' <summary>
    ''' Handles the initialization and startup of the bot.
    ''' </summary>
    Friend MustInherit Class BotInitializer

        ''' <summary>
        ''' Error code used for application exit.
        ''' </summary>
        Private Const ErrorCode As Integer = 1

        ''' <summary>
        ''' The manager for handling YouTube video subscriptions.
        ''' </summary>
        Private Shared _subscriptionManager As SubscriptionManager

        ''' <summary>
        ''' Begins the bot initialization process asynchronously, retrying up to ten times in case of failure.
        ''' </summary>
        ''' <param name="args">The command-line arguments passed to the application.</param>
        Public Shared Sub BeginBotInitializationAsync(args As String())
            Const maxAttempts = 10
            Dim currentAttempt = 0
            CheckForWatchdogArgument(args)
            While currentAttempt < maxAttempts
                Try
                    InitializeAndStartBotAsync().GetAwaiter().GetResult()
                Catch e As IOException
                    Logger.WriteLogToConsole($"An I/O error occurred: {e.Message}")
                Catch e As UnauthorizedAccessException
                    Logger.WriteLogToConsole($"Access error occurred: {e.Message}")
                Catch e As Exception
                    Logger.WriteLogToConsole($"An unexpected error occurred: {e.Message}")
                Finally
                    currentAttempt += 1
                    If currentAttempt < maxAttempts Then
                        Logger.WriteLogToConsole($"Crabby is determined to initialize the bot after encountering an unhandled exception! Attempt {currentAttempt} of {maxAttempts}.")
                        Task.Delay(TimeSpan.FromSeconds(10)).GetAwaiter().GetResult()
                    End If
                End Try
            End While

            Logger.WriteLogToConsole("Bot initialization failed after maximum attempts. Crabby is furious and giving up.")
            ProcessManager.StopMonitoringProcesses()
        End Sub

        ''' <summary>
        ''' Checks if the application was started with the --watchdog argument and performs the associated action if present.
        ''' </summary>
        ''' <param name="args">The command-line arguments passed to the program.</param>
        Private Shared Sub CheckForWatchdogArgument(args As String())
            If args.Length > 0 AndAlso args.Contains("--watchdog") Then
                Logger.WriteLogToConsole("Argh! Crabby crashed again! The watchdog had to swoop in and save the day.")
                BotStartedByWatcher = True
            End If
        End Sub

        ''' <summary>
        ''' Asynchronously initializes and starts the bot.
        ''' </summary>
        Private Shared Async Function InitializeAndStartBotAsync() As Task
            InitializeConfiguration()

            Dim secretsLoaded = Await BotSecretsValidator.HasLoadedBotSecrets().ConfigureAwait(False)
            If Not secretsLoaded Then
                HandleSecretsNotLoadedError()
                Return
            End If

            Await SetupServices().ConfigureAwait(False)
            Await StartBotAsync().ConfigureAwait(False)
        End Function

#Region " InitializeConfiguration "

        ''' <summary>
        ''' Initializes the configuration settings.
        ''' </summary>
        Private Shared Sub InitializeConfiguration()
            ErrorHandler.SetupGlobalExceptionHandler()
            SetupApplicationStartup()
            ApplicationDeployment()
        End Sub

        ''' <summary>
        ''' Sets up the application to start with Windows.
        ''' </summary>
        Private Shared Sub SetupApplicationStartup()
            ' ReSharper disable once InactivePreprocessorBranch
#If Not DEBUG Then
            Dim manager As New Registry.StartupRegistryManager()
            If manager IsNot Nothing Then
                manager.InstallStartupKey()
                Logger.WriteLogToConsole("Application setup to start with Windows.")
            Else
                Logger.WriteLogToConsole("Error: Failed to initialize StartupRegistryManager.")
            End If
#End If
        End Sub

        ''' <summary>
        ''' Deploys necessary files and directories for the application.
        ''' </summary>
        Private Shared Sub ApplicationDeployment()
            ApplicationSetupManager.InitializeApplication()
            AddHandler AppDomain.CurrentDomain.ProcessExit, AddressOf ProcessExitHandler
        End Sub

        ''' <summary>
        ''' Handles the process exit event when the application is shutting down.
        ''' </summary>
        ''' <param name="sender">The source of the event.</param>
        ''' <param name="e">An EventArgs object that contains the event data.</param>
        Private Shared Sub ProcessExitHandler(sender As Object, e As EventArgs)
            Logger.WriteLogToConsole("Looks like someone isn't minding their own business and shutting me down!")
        End Sub
#End Region ' InitializeConfiguration

#Region " Services "

        '''' <summary>
        '''' Sets up the necessary services for the bot.
        '''' </summary>
        'Private Shared Async Function SetupServices() As Task
        '    ProcessManager.DeployProcessesBasedOnBuildConfiguration()
        '    InitializeUserCommands()
        '    _subscriptionManager = New SubscriptionManager()
        '    Await Task.Run(Async Function()
        '                      Await _subscriptionManager.StartSubscriptionAsync()
        '                   End Function).ConfigureAwait(False)
        'End Function

        ''' <summary>
        ''' Sets up the necessary services for the bot.
        ''' </summary>
        Private Shared Function SetupServices() As Task
            ProcessManager.DeployProcessesBasedOnBuildConfiguration()
            InitializeUserCommands()
            _subscriptionManager = New SubscriptionManager()

            ' Call ignores the returned Task cleanly in VB.NET
           Call Task.Run(AddressOf _subscriptionManager.StartSubscriptionAsync)
          ' SAMMMY
            Return Task.CompletedTask
        End Function

        ''' <summary>
        ''' Initialize UserCommands and subscribe to its events.
        ''' </summary>
        Private Shared Sub InitializeUserCommands()
            AddHandler AdminCommands.UnsubscribeFromAllChannels, AddressOf HandleUnsubscribeFromAllChannels
        End Sub

        ''' <summary>
        ''' Handles the UnsubscribeRequested event.
        ''' </summary>
        Friend Shared Async Sub HandleUnsubscribeFromAllChannels(sender As Object, e As EventArgs)
            If _subscriptionManager IsNot Nothing Then
                Await _subscriptionManager.UnsubscribeFromAllChannelsAsync().ConfigureAwait(False)
            End If
        End Sub

        ''' <summary>
        ''' Unsubscribes from a single YouTube channel by its ID.
        ''' </summary>
        ''' <param name="channelId">The ID of the YouTube channel to unsubscribe from.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Friend Shared Async Function HandleUnsubscribeFromChannelAsync(channelId As String) As Task
            If _subscriptionManager IsNot Nothing Then
                Await _subscriptionManager.UnsubscribeFromChannelAsync(channelId).ConfigureAwait(False)
            Else
                Dim channel = GetDefaultTextChannel()
                Dim messageToSend As String = $"{StandardTimeFormat} Subscription manager is not initialized. Cannot unsubscribe from channel with ID: {channelId}"
                Await MessageSender.SendMessageToChannelAsync("BotInitializer", channel, messageToSend).ConfigureAwait(False)
            End If
        End Function

        ''' <summary>
        ''' Retrieves the default text channel.
        ''' </summary>
        ''' <returns>The default text channel.</returns>
        Private Shared Function GetDefaultTextChannel() As DiscordChannel
            Return BotInstance.GetDefaultTextChannel()
        End Function

#End Region ' Services

#Region " StartBot "

        ''' <summary>
        ''' Starts the bot.
        ''' </summary>
        Private Shared Async Function StartBotAsync() As Task
            Await InitiateAndStartBot().ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Initiates and starts the bot.
        ''' </summary>
        Private Shared Async Function InitiateAndStartBot() As Task
            BotInstance.InitiateBot()
            Await BotInstance.StartAsync().ConfigureAwait(False)
            Const indefiniteDelay As Integer = -1
            Await Task.Delay(indefiniteDelay).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Handles the error when bot secrets are not loaded.
        ''' </summary>
        Private Shared Sub HandleSecretsNotLoadedError()
            Logger.WriteErrorToConsole(MainModule_InitializeAndStartBotAsync_)
            Logger.WriteLogToConsole(MainModule_InitializeAndStartBotAsync_Go_on__check_it_manuall)
            Logger.WriteLogToConsole(MainModule_InitializeAndStartBotAsync_Press_any_key_to_quit_)

            Logger.ReadConsoleLine()

            Environment.Exit(ErrorCode)
        End Sub
#End Region ' StartBot

    End Class
End Namespace

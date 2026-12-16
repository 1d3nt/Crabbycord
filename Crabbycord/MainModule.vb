''' <summary>
''' Author: Sam (ident)
''' Twitter: https://twitter.com/1d3nt (Suspended after being hacked!)
''' GitHub: https://github.com/1d3nt
''' Email: ident@simplecoders.com
''' VBForums: https://www.vbforums.com/member.php?113656-ident
''' ORCID: https://orcid.org/0009-0007-1363-3308
''' Date: Started around 2024
''' Version: 1.0.0
''' License: Creative Commons Attribution 4.0 International (CC BY 4.0) - See LICENSE.md for details
''' My mallory x
''' First words said to Discord on 11/12/2019 05:34:
''' "Nom you are depriving some poor village of its idiot!"
''' 
''' Description: A rude and unhelpful bot with access to ChatGPT, designed to deliver snarky and sarcastic responses to users.
''' </summary>
''' <remarks>
''' Entry point for the Crabby Discord bot.
''' Welcome to the world of Crabby! 🦀🌟 This is where the crustacean crusade commences!
''' </remarks>
Friend Class MainModule

    ''' <summary>
    ''' Entry point of the application. This method initializes and starts the bot asynchronously.
    ''' If an exception occurs during bot initialization, it retries a maximum of ten times before giving up.
    ''' 
    ''' This method now directly calls <see cref="Classes.BotManagement.BotInitializer.BeginBotInitializationAsync"/> 
    ''' to start the bot initialization process. It handles exceptions by logging them and retrying up to a maximum of 
    ''' ten attempts, with a delay between retries. This approach helps ensure that initialization issues are addressed
    ''' without manual exception unwrapping.
    ''' </summary>
    <UsedImplicitly>
    Public Shared Sub Main(args As String())
        CenterConsoleWindow()
        BotManagement.BotInitializer.BeginBotInitializationAsync(args)
    End Sub
End Class

' ==============================================================================
' REFACTOR NOTE / MONITORING NOTICE:
' Updated 'SetupServices', 'DeployApplicationWatcher', and 'DeployNgrokAndWatcher'
' from 'Await Task.Run(Async Function...)' to non-blocking 'Call Task.Run(...)'.
' Original implementations have been commented out below for reference.
' 
' TODO / MONITOR: Keep an eye on startup logs and watcher threads to ensure:
'  1. Ngrok and CrabbyWatcher continue running stably in the background.
'  2. YouTube push notification callback triggers without blocking startup.
'  3. Revert to commented-out blocks if thread synchronization issues arise.
' ==============================================================================
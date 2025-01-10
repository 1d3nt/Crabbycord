''' <summary>
''' Author: Sam (ident)
''' Twitter: <see href="https://twitter.com/1d3nt">https://twitter.com/1d3nt</see>
''' GitHub: <see href="https://github.com/1d3nt">https://github.com/1d3nt</see>
''' Email: <see href="mailto:ident@simplecoders.com">ident@simplecoders.com</see>
''' VBForums: <see href="https://www.vbforums.com/member.php?113656-ident">https://www.vbforums.com/member.php?113656-ident</see>
''' ORCID: <see href="https://orcid.org/0009-0007-1363-3308">https://orcid.org/0009-0007-1363-3308</see>
''' 
''' First words said to Discord on 11/12/2019 05:34:
''' "Nom you are depriving some poor village of its idiot!"
''' 
''' Description: A rude and unhelpful bot with access to ChatGPT, designed to deliver snarky and sarcastic responses to users.
''' </summary>
''' 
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
    ''' <remarks>
    ''' The <see cref="Main"/> method is marked with <see cref="UsedImplicitlyAttribute"/> to suppress ReSharper's unused member 
    ''' warning since it is the entry point and used implicitly by the runtime.
    ''' </remarks>
    <UsedImplicitly>
    Public Shared Sub Main(args As String())
        Classes.BotManagement.BotInitializer.BeginBotInitializationAsync(args)
    End Sub
End Class

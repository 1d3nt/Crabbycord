Namespace Classes.BotResponses.Messages

    ''' <summary>
    ''' Contains a set of greeting messages utilized by the bot.
    ''' </summary>
    ''' <remarks>
    ''' This collection of greeting messages is used by the bot to generate responses when greeting users.
    ''' It includes various types of greetings to ensure a friendly and engaging interaction with the users.
    ''' </remarks>

    Friend MustInherit Class BotGreetingsMessages

        ''' <summary>
        ''' Gets an array of greeting messages that the bot can reply with.
        ''' </summary>
        Friend Shared ReadOnly Property HelloMessagesValues As String() =
            {
                "We press on!",
                "WHAT?!",
                "Speak your peace!",
                "I will listen... for now.",
                "Hmm?",
                "Yes?",
                "Get on with it.",
                "You need something?",
                "Hey there!",
                "Ya got my attention.",
                "How are ya?",
                "Talk to me.",
                "'Lo!",
                "Well met.",
                "What's on your mind?",
                "Great tae meet ya.",
                "What can I do fer ya?",
                "Aye?",
                "Hello."
            }
    End Class
End Namespace

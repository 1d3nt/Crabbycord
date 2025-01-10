Namespace Classes.BotResponses.Messages

    ''' <summary>
    ''' Provides a collection of YouTube response messages.
    ''' </summary>
    ''' <remarks>
    ''' This class contains predefined messages intended for responses related to YouTube interactions.
    ''' </remarks>
    Friend MustInherit Class YoutubeMessages

        ''' <summary>
        ''' An array of YouTube response messages.
        ''' </summary>
        ''' <remarks>
        ''' These messages cover various responses related to YouTube interactions and comments.
        ''' </remarks>
        Friend Shared ReadOnly Property YoutubeMessagesValues As String() =
            {
                "Locked in {0}",
                "Just dropped yeh?",
                "<:beale:337627721909665806>",
                "At your age?",
                "FUCKING YES {0}",
                "meh",
                "What the f**k is this shit {0}? I'm outta here.",
                "This is stupid {0}.",
                "/ignore",
                "mmmm, okay.",
                "Haha! OK",
                "is this you?",
                "So you're really a 18 yr old girl right?",
                "You're a freak.",
                "I gotta keep {0} on a list or something",
                "fr fr {0}"
            }
    End Class
End Namespace

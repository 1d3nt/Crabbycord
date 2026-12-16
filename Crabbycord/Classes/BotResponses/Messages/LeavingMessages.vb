Namespace Classes.BotResponses.Messages

    ''' <summary>
    ''' Contains a collection of leaving-themed messages.
    ''' </summary>
    ''' <remarks>
    ''' This class provides predefined messages intended for use when someone is leaving or not participating.
    ''' </remarks>
    Friend MustInherit Class LeavingMessages

        ''' <summary>
        ''' An array of leaving responses.
        ''' </summary>
        ''' <remarks>
        ''' These messages are humorous or expressive reactions related to someone leaving or refusing to participate.
        ''' </remarks>
        Friend Shared ReadOnly Property LeavingMessagesValues As String() =
            {
                "*looks enviously at {0} where's my invite?*",
                "*chains himself to the railings and refuses to participate*",
                "*thinks that's totally over-rated*",
                "pah!, have a horrid time",
                "been there, done that, and i fucked {0}'s mother too"
            }
    End Class
End Namespace

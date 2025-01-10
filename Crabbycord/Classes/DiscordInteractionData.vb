Namespace Classes

    ''' <summary>
    ''' Represents data related to a Discord interaction, including the member, channel, and message.
    ''' </summary>
    Friend Class DiscordInteractionData

        ''' <summary>
        ''' Gets or sets the Discord channel where the interaction occurred.
        ''' </summary>
        Friend Property Channel As DiscordChannel

        ''' <summary>
        ''' Gets or sets the Discord member involved in the interaction.
        ''' </summary>
        Friend Property Member As DiscordMember

        ''' <summary>
        ''' Gets or sets the message associated with the interaction.
        ''' </summary>
        Friend Property Message As String
    End Class
End Namespace

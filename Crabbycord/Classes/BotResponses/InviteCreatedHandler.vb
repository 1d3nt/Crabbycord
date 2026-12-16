Namespace Classes.BotResponses

    ''' <summary>
    ''' The InviteCreatedHandler class is responsible for managing the bot's responses when an invitation is created in a Discord channel.
    ''' It checks the inviter and if they are not the bot creator or guild owner, a message is sent to the channel.
    ''' </summary>
    ''' <remarks>
    ''' This class includes methods to handle invite creation, retrieve the inviter from the bot instance, 
    ''' generate a message for invite creation, and send the message to the Discord channel. 
    ''' It is crucial for managing the bot's interactions with users in the Discord server.
    ''' </remarks>
    Friend MustInherit Class InviteCreatedHandler

        ''' <summary>
        ''' Responds to the creation of a Discord invite.
        ''' </summary>
        ''' <param name="args">The arguments associated with the invite creation event.</param>
        Friend Shared Async Sub HandleInviteCreated(args As InviteCreateEventArgs)
            Dim channel = args.Channel
            Dim inviterId = args.Invite.Inviter.Id
            Dim inviter = RetrieveInviterFromBotInstance(inviterId)
            Dim message = GenerateInviteCreatedMessage(inviter)

            If Not inviter.IsBotCreatorOrGuildOwner() Then
                Await MessageSender.SendMessageToChannelAsync("InviteCreatedHandler", channel, message)
            End If
        End Sub

        ''' <summary>
        ''' Retrieves the inviter member from the bot instance.
        ''' </summary>
        ''' <param name="inviterId">The ID of the inviter.</param>
        ''' <returns>The inviter member.</returns>
        Private Shared Function RetrieveInviterFromBotInstance(inviterId As ULong) As DiscordMember
            Return BotInstance.GetDiscordMemberAsync(inviterId).Result
        End Function

        ''' <summary>
        ''' Generates a message to be sent when an invitation is created.
        ''' </summary>
        ''' <param name="inviter">The inviter member.</param>
        ''' <returns>The generated message.</returns>
        ''' <remarks>
        ''' This method is marked with the JetBrains' <b>UsedImplicitly</b> attribute to suppress 
        ''' the SuggestBaseTypeForParameter warning from ReSharper. The warning suggests 
        ''' using DiscordUser instead of DiscordMember, but DiscordMember is explicitly 
        ''' required for the functionality of this method.
        ''' </remarks>
        Private Shared Function GenerateInviteCreatedMessage(inviter As DiscordMember) As String
            Return $"Oh look, **{inviter.Mention}** thinks they're clever making invites!"
        End Function
    End Class
End Namespace

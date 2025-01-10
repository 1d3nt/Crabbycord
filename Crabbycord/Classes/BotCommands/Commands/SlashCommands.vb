Imports Crabbycord.Classes.BotCommands.UtilityCommands.DiscordChannelTopics
Imports Crabbycord.Classes.ChatGpt
Imports DSharpPlus.CommandsNext.Attributes

Namespace Classes.BotCommands.Commands

    ''' <summary>
    ''' Represents a collection of slash commands for the bot.
    ''' This class extends the <see cref="ApplicationCommandModule"/> class to facilitate the organization and execution of slash commands seamlessly.
    ''' Slash commands, denoted by the "<see cref="SlashCommandAttribute"/>", can be defined within this class to provide streamlined interactions for users.
    '''</summary>
    Public Class SlashCommands
        Inherits ApplicationCommandModule

        ''' <summary>
        ''' Initiates a conversation with the ChatGPT model using a slash command.
        ''' </summary>
        ''' <param name="interactionContext">Represents the context in which the slash command is executed.</param>
        ''' <param name="question">The question or input provided by the user to ChatGPT.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        ''' <remarks>
        ''' This method defines a slash command named "ChatGPT" that allows users to initiate a conversation with the ChatGPT model.
        ''' The method takes the interaction context, which contains information about the user and the context in which the command was executed,
        ''' as well as the question provided by the user to ChatGPT.
        ''' If the interaction context indicates that the bot is not blacklisted, the method proceeds to handle the user's question.
        ''' </remarks>
        <UsedImplicitly>
        <SlashCommand("ChatGPT", "Initiates a conversation with the ChatGPT model.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking slash commands.")>
        Public Async Function ChatCompletionCreateRequest(interactionContext As InteractionContext, <[Option]("question", "Specifies the user's question for ChatGPT.")> question As String) As Task
            If Not interactionContext.IsBotBlackList() Then
                Dim chatGptInteractionHandler = New ChatGptInteractionHandler(interactionContext)
                ChatGPTInteractionHandler.DisplaySlashInteractionResponse(question)

                Await Task.CompletedTask
            End If
        End Function

        ''' <summary>
        ''' Initiates the generation of an image using the DALL-E model.
        ''' </summary>
        ''' <param name="interactionContext">The context of the interaction.</param>
        ''' <param name="prompt">The prompt for generating the image.</param>
        ''' <returns></returns>
        <UsedImplicitly>
        <SlashCommand("DalleArt", "Initiates the generation of an image using the DALL-E model.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function ImageCompletionCreateRequest(interactionContext As InteractionContext, <[Option]("prompt", "Specifies the prompt for generating the image.")> prompt As String) As Task
            If interactionContext.IsBotCreatorOrGuildOwner() OrElse interactionContext.IsLimitedPowerMember() Then
                Dim chatGptInteractionHandler = New ChatGptInteractionHandler(interactionContext)
                chatGPTInteractionHandler.DisplaySlashImageInteractionResponse(prompt)

                Await Task.CompletedTask
            End If
        End Function

        ''' <summary>
        ''' Sets the topic of the channel in which the slash command was triggered.
        ''' </summary>
        ''' <param name="interactionContext">Represents the context in which the slash command is executed.</param>
        ''' <param name="newTopic">The new topic to set for the channel.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <SlashCommand("Topic", "Sets the topic of the channel.")>
        <Cooldown(2, 180, CooldownBucketType.Guild)>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking slash commands.")>
        Public Async Function SetChannelTopic(interactionContext As InteractionContext, <[Option]("newTopic", "The new topic to set for the channel.")> newTopic As String) As Task
            If Not interactionContext.IsBotBlackList() Then
                Dim topicChanger = New TopicChanger(interactionContext)
                topicChanger.SlashChangeChannelTopic(newTopic)

                Await Task.CompletedTask
            End If
        End Function

        ''' <summary>
        ''' Sets the Discord activity.
        ''' </summary>
        ''' <param name="interactionContext">Represents the context in which the slash command is executed.</param>
        ''' <param name="activityDetails">The details of the activity.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        <UsedImplicitly>
        <SlashCommand("SetActivity", "Sets the Discord activity.")>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        Public Async Function SetActivity(interactionContext As InteractionContext, <[Option]("activityDetails", "The details of crabby's activity.")> activityDetails As String) As Task
            Const type = ActivityType.Playing

            If Not interactionContext.IsBotBlackList() Then
                Dim discordClient = BotInstance.MClient

                If Not String.IsNullOrEmpty(activityDetails) AndAlso discordClient IsNot Nothing Then
                    Dim activityManager As New DiscordActivityManager(interactionContext, type, activityDetails, discordClient)
                    Await activityManager.UpdateActivity()
                End If
            End If
        End Function
    End Class
End Namespace
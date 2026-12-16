Imports DSharpPlus.Net.Models

Namespace Classes.BotCommands.UtilityCommands.DiscordChannelTopics

    ''' <summary>
    ''' Responsible for changing the topic of a Discord channel.
    ''' </summary>
    Friend Class TopicChanger

        ''' <summary>
        ''' Represents the context in which a command is executed.
        ''' </summary>
        Private ReadOnly _commandContext As CommandContext

        ''' <summary>
        ''' Represents the context in which a slash command is executed.
        ''' </summary>
        Private ReadOnly _interactionContext As InteractionContext

        ''' <summary>
        ''' Represents the last exception that occurred during the processing of channel topic changes.
        ''' </summary>
        Private Shared _lastException As Exception

        ''' <summary>
        ''' Initializes a new instance of the <see cref="TopicChanger"/> class with a command context.
        ''' </summary>
        ''' <param name="commandContext">The command context.</param>
        Friend Sub New(commandContext As CommandContext)
            _commandContext = commandContext
        End Sub

        ''' <summary>
        ''' Initializes a new instance of the <see cref="TopicChanger"/> class with an interaction context.
        ''' </summary>
        ''' <param name="interactionContext">The interaction context.</param>
        Friend Sub New(interactionContext As InteractionContext)
            _interactionContext = interactionContext
        End Sub

        ''' <summary>
        ''' Changes the topic of a channel and sends a response based on the provided new topic in a command context.
        ''' </summary>
        ''' <param name="newTopic">The new topic message.</param>
        Friend Async Sub ChangeChannelTopic(newTopic As String)
            Dim context = _commandContext
            If Await ChangeChannelTopicInternal(context.Channel, context.Member, newTopic).ConfigureAwait(false) Then
                Dim responseBuilder = TopicFormatter.GetFormattedTopic(context.Member.Mention, context.Channel, newTopic)
                Await context.RespondAsync(responseBuilder).ConfigureAwait(false)
            Else
                Await SendTopicChangeFailureMessageAsync(context.Channel, context.Member).ConfigureAwait(false) 
            End If
        End Sub

        ''' <summary>
        ''' Changes the topic of a channel and sends a response based on the provided new topic in an interaction context.
        ''' </summary>
        ''' <param name="newTopic">The new topic message.</param>
        Friend Async Sub SlashChangeChannelTopic(newTopic As String)
            Dim context = _interactionContext
            If Await ChangeChannelTopicInternal(context.Channel, context.Member, newTopic).ConfigureAwait(false)  Then
                Dim responseBuilder = New DiscordInteractionResponseBuilder With {.Content = TopicFormatter.GetFormattedTopic(context.Member.Mention, context.Channel, newTopic)}
                Await context.CreateResponseAsync(InteractionResponseType.ChannelMessageWithSource, responseBuilder).ConfigureAwait(false)
            Else
                Await SendTopicChangeFailureMessageAsync(context.Channel, context.Member).ConfigureAwait(false)
            End If
        End Sub

        ''' <summary>
        ''' Changes the topic of a channel internally and returns a boolean indicating if the operation was successful.
        ''' </summary>
        ''' <param name="channel">The channel whose topic is to be changed.</param>
        ''' <param name="member">The member requesting the change.</param>
        ''' <param name="newTopic">The new topic message.</param>
        ''' <returns>True if the operation was successful, otherwise False.</returns>
        Private Shared Async Function ChangeChannelTopicInternal(channel As DiscordChannel, member As DiscordMember, newTopic As String) As Task(Of Boolean)
            Dim topic As String = newTopic
            If Validator.CheckMemberAndChannel(member, channel) Then
                If channel IsNot Nothing AndAlso channel.Type = ChannelType.Text Then
                    Try
                        Dim modify As Action(Of ChannelEditModel) = Sub(c)
                            c.Topic = $"[{TopicFormatter.GetFormattedDate()} {member.Mention}] {topic}"
                        End Sub
                        Await channel.ModifyAsync(modify).ConfigureAwait(False)
                        Return True
                    Catch ex As Exception
                        ErrorUtils.HandleExceptionMessage("TopicChanger", "ChangeChannelTopicInternal", channel, $"An error occurred while processing the ChangeChannelTopic: {topic}", ex)
                        _lastException = ex
                    End Try
                End If
            End If
            Return False
        End Function

        ''' <summary>
        ''' Sends a failure message indicating that changing the topic of a channel failed.
        ''' </summary>
        ''' <param name="channel">The channel where the failure message will be sent.</param>
        ''' <param name="member">The member requesting the topic change.</param>
        Private Shared Async Function SendTopicChangeFailureMessageAsync(channel As DiscordChannel, member As DiscordMember) As Task
            Dim failureMessage = "Failed to change the topic."
            Dim exception = _lastException
            If exception IsNot Nothing AndAlso TypeOf exception Is BadRequestException Then
                failureMessage = "Failed to change the topic due to invalid request. Please check your input."
            ElseIf exception IsNot Nothing Then
                failureMessage = $"Failed to change the topic. Reason: {exception.Message}"
            End If
            Await MessageSender.SendMessageToChannelAsync("TopicChanger", channel, $"{member.Mention} {failureMessage}").ConfigureAwait(false)
        End Function
    End Class
End Namespace

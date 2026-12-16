Imports DSharpPlus.SlashCommands

Namespace Classes

    ''' <summary>
    ''' Helper class for setting Discord activity.
    ''' </summary>
    Public Class DiscordActivityManager

        ''' <summary>
        ''' The type of activity.
        ''' </summary>
        Private ReadOnly _activityType As ActivityType

        ''' <summary>
        ''' The details of the activity.
        ''' </summary>
        Private ReadOnly _activityDetails As String

        ''' <summary>
        ''' The Discord client instance.
        ''' </summary>
        Private ReadOnly _discordClient As DiscordClient

        ''' <summary>
        '''     The interaction context of the command. Passed to the constructor during initialization.
        ''' </summary>
        Private ReadOnly _interactionContext As InteractionContext

        ''' <summary>
        ''' Initializes a new instance of the DiscordActivityManager class.
        ''' </summary>
        ''' <param name="interactionContext">The interaction context.</param> 
        ''' <param name="activityType">The type of activity.</param>
        ''' <param name="activityDetails">The details of the activity.</param>
        ''' <param name="discordClient">The Discord client instance.</param>
        Friend Sub New(interactionContext As InteractionContext, activityType As ActivityType, activityDetails As String, discordClient As DiscordClient)
            _interactionContext = interactionContext
            _activityType = activityType
            _activityDetails = activityDetails
            _discordClient = discordClient
        End Sub

        ''' <summary>
        ''' Updates the Discord activity asynchronously.
        ''' </summary>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        Friend Async Function UpdateActivity() As Task
            If ValidateActivityAndUpdateStatus() Then
                Dim activity = CreatePlayingActivity()
                Dim responseBuilder = CreateResponseBuilder()

                Await UpdateStatusAsync(activity)
                Await CreateResponseAsync(responseBuilder)
            End If
        End Function

        ''' <summary>
        ''' Validates the activity details and Discord client, and updates the activity status if valid.
        ''' </summary>
        ''' <returns>True if the activity details are valid and the Discord client is initialized; otherwise, False.</returns>
        Private Function ValidateActivityAndUpdateStatus() As Boolean
            If String.IsNullOrEmpty(_activityDetails) Then
#Disable Warning LocalizableElement
                Logger.WriteLogToConsole("Warning: Activity details are empty. Skipping activity update.")

                Return False
            End If
            If _discordClient Is Nothing Then
                Logger.WriteLogToConsole("Warning: Discord client is not initialized. Skipping activity update.")
#Enable Warning LocalizableElement
                Return False
            End If
            Return True
        End Function

        ''' <summary>
        ''' Creates a Discord interaction response builder for updating the activity status.
        ''' </summary>
        ''' <returns>A DiscordInteractionResponseBuilder instance.</returns>
        Private Function CreateResponseBuilder() As DiscordInteractionResponseBuilder
            Return New DiscordInteractionResponseBuilder With {.Content = GenerateActivityUpdateResponse()}
        End Function

        ''' <summary>
        ''' Asynchronously updates the Discord client's status with the provided activity.
        ''' </summary>
        ''' <param name="activity">The Discord activity to set.</param>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        Private Async Function UpdateStatusAsync(activity As DiscordActivity) As Task
            Await _discordClient.UpdateStatusAsync(activity)
        End Function

        ''' <summary>
        ''' Asynchronously creates a response using the provided interaction response builder.
        ''' </summary>
        ''' <param name="responseBuilder">The Discord interaction response builder.</param>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        Private Async Function CreateResponseAsync(responseBuilder As DiscordInteractionResponseBuilder) As Task
            Await _interactionContext.CreateResponseAsync(InteractionResponseType.ChannelMessageWithSource, responseBuilder)
        End Function


        ''' <summary>
        ''' Creates a new Discord activity with the specified settings.
        ''' </summary>
        ''' <returns>A new instance of the DiscordActivity class.</returns>
        Private Function CreatePlayingActivity() As DiscordActivity
            Return New DiscordActivity(_activityDetails, _activityType)
        End Function

        ''' <summary>
        ''' Generates a formatted response for updating the activity.
        ''' </summary>
        ''' <returns>The formatted response message.</returns>
        Private Function GenerateActivityUpdateResponse() As String
            Return $"{_interactionContext.Member.Mention} updated my activity to '**{_activityDetails}**'"
        End Function
    End Class
End Namespace

Imports System.Threading
Imports DSharpPlus.Interactivity.EventHandling

Namespace Classes.BotOutput

    ''' <summary>
    ''' The <see cref="FourTwenty"/> class represents a timer-based mechanism for sending periodic announcements for 4:20 events.
    ''' </summary>
    Friend Class FourTwenty

        ''' <summary>
        ''' Represents the hour at which the 4:20 announcement is scheduled.
        ''' </summary>
        Private Const AnnouncementHour As Integer = 16

        ''' <summary>
        ''' Represents the minute at which the 4:20 announcement is scheduled.
        ''' </summary>
        Private Const AnnouncementMinute As Integer = 20

        ''' <summary>
        ''' Represents the second at which the 4:20 announcement is scheduled.
        ''' </summary>
        Private Const AnnouncementSecond As Integer = 0

        ''' <summary>
        ''' Represents the method that handles calls from a Timer.
        ''' </summary>
        Private Shared _announcementTimerCallback As TimerCallback

        ''' <summary>
        ''' Represents an instant in time, currently expressed at the 16:20 degenerate time.
        ''' </summary>
        Private Shared _announcementDate As New Date(Date.Now.Year, Date.Now.Month, Date.Now.Day, AnnouncementHour, AnnouncementMinute, AnnouncementSecond)

        ' ReSharper disable once NotAccessedField.Local
        ''' <summary>
        ''' Provides a mechanism for executing a method on a thread pool thread at specified intervals.
        ''' </summary>
#Disable Warning IDE0052
        Private Shared _fourTwentyAnnouncement As Timer
#Enable Warning IDE0052

        ''' <summary>
        ''' let's just get this shamefulness over with :beale:
        ''' </summary>
        Friend Shared Sub Start()
            If _fourTwentyAnnouncement IsNot Nothing Then
                exit sub
            End If

            _announcementTimerCallback = New TimerCallback(AddressOf ProcessTimerEvent)

            Dim dueTime As TimeSpan
            If Date.Now < _announcementDate Then
                dueTime = _announcementDate - Date.Now
            Else
                _announcementDate = _announcementDate.AddDays(1)
                dueTime = _announcementDate - Date.Now
            End If

            _fourTwentyAnnouncement = New Timer(_announcementTimerCallback, Nothing, dueTime, TimeSpan.FromHours(24))
        End Sub

        ''' <summary>
        ''' Handles the callback delegate for the 4:20 announcement.
        ''' </summary>
        ''' <param name="obj">An object representing the timer event.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        Private Shared Async Function ProcessTimerEvent(obj As Object) As Task
            Dim channel = GetDefaultTextChannel()
            Dim query = ChooseRandomFourTwentyMessage()
            Dim message = Await SendMessageAsync(channel, $"@here {query}")
            Dim reactions = Await CollectReactionsAsync(message, TimeSpan.FromSeconds(60))
            Dim users = GetUsersWhoReactedWithSpliff(reactions)
            Dim messageToSend = GetMessageToSend(users.singleReactions, users.multipleReactions)

            Await SendMessageAsync(channel, messageToSend)
        End Function

        ''' <summary>
        ''' Retrieves the default text channel.
        ''' </summary>
        ''' <returns>The default text channel.</returns>
        Private Shared Function GetDefaultTextChannel() As DiscordChannel
            Return BotInstance.GetDefaultTextChannel()
        End Function

        ''' <summary>
        ''' Chooses a random 4:20 message from predefined options.
        ''' </summary>
        ''' <returns>The randomly chosen message.</returns>
        Private Shared Function ChooseRandomFourTwentyMessage() As String
            Return BotResponses.Messages.FourTwentyMessages.FourTwentyMessagesValues.ChooseRandom()
        End Function

        ''' <summary>
        ''' Sends a message to the specified channel asynchronously.
        ''' </summary>
        ''' <param name="channel">The channel to send the message to.</param>
        ''' <param name="message">The message to send.</param>
        ''' <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
        Private Shared Async Function SendMessageAsync(channel As DiscordChannel, message As String) As Task(Of DiscordMessage)
            Return Await channel.SendMessageAsync(message)
        End Function

        ''' <summary>
        ''' Collects reactions on a message for a specified duration asynchronously.
        ''' </summary>
        ''' <param name="message">The message to collect reactions on.</param>
        ''' <param name="duration">The duration to collect reactions for.</param>
        ''' <returns>A collection of reactions.</returns>
        Private Shared Async Function CollectReactionsAsync(message As DiscordMessage, duration As TimeSpan) As Task(Of IReadOnlyCollection(Of Reaction))
            Dim interactivity = BotInstance.MClient.GetInteractivity()
            Return Await interactivity.CollectReactionsAsync(message, duration)
        End Function

        ''' <summary>
        ''' Retrieves the usernames of users who reacted with the "spliff" emoji.
        ''' </summary>
        ''' <param name="reactions">The reactions to analyze.</param>
        ''' <returns>A tuple containing two lists: the first list contains users who reacted only once, and the second list contains users who reacted multiple times.</returns>
        Private Shared Function GetUsersWhoReactedWithSpliff(reactions As IEnumerable(Of Reaction)) As (singleReactions As List(Of DiscordMember), multipleReactions As List(Of DiscordMember))
            Dim distinctUsers = reactions.
                    Where(Function(reaction) reaction.Emoji.Name = "spliff").
                    SelectMany(Function(reaction) reaction.Users).
                    Select(Function(user) BotInstance.GetDiscordMemberAsync(user.Id).Result).
                    Distinct().
                    ToList() 

            Dim singleReactions = distinctUsers
            Dim multipleReactions = (From user In distinctUsers Where reactions.Count(Function(reaction) reaction.Users.Contains(user)) > 1).ToList()

            Return (singleReactions, multipleReactions)
        End Function

        ''' <summary>
        ''' Determines the appropriate message to send based on the users who reacted.
        ''' </summary>
        ''' <param name="singleReactions">The list of users who reacted only once.</param>
        ''' <param name="multipleReactions">The list of users who reacted multiple times.</param>
        ''' <returns>The message to send.</returns>
        Private Shared Function GetMessageToSend(singleReactions As IReadOnlyList(Of DiscordMember), multipleReactions As IReadOnlyCollection(Of DiscordMember)) As String
            Dim mainMessage As String
            Dim additionalMessage As String

            Select Case singleReactions.Count
                Case > 1
                    Dim singleReactionsString = String.Join(", ", singleReactions.Select(Function(m) m.Mention))
                    mainMessage = $"@here Yes, Yes {singleReactionsString} are all in with me!"
                Case 1
                    mainMessage = $"Looks like it's just me and **{singleReactions(0).Mention}**!"
                Case Else
                    mainMessage = $"No one is in the **4.20** today!"
            End Select

            If multipleReactions.Count > 0 Then
                Dim multipleReactionsString = String.Join(", ", multipleReactions.Select(Function(m) m.Mention))
                additionalMessage = $"{Environment.NewLine}{Environment.NewLine}Btw {multipleReactionsString}, do you think you're clever spamming more than One emoji, huh?"
            Else
                additionalMessage = String.Empty
            End If

            Return $"{mainMessage} {additionalMessage}"
        End Function
    End Class
End Namespace

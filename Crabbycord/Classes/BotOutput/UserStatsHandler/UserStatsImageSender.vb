Imports Crabbycord.Classes.BotOutput.UserStatsHandler.Classes
Imports Crabbycord.Classes.Utilities.HtmlUtilities

Namespace Classes.BotOutput.UserStatsHandler

    ''' <summary>
    ''' Publishes a rendered activity leaderboard to Discord.
    ''' </summary>
    ''' <remarks>
    ''' The caller selects the channel, reporting period and ranked data.
    ''' </remarks>
    Friend NotInheritable Class UserStatsImageSender

        ''' <summary>
        ''' Sets the leaderboard layout width in CSS pixels.
        ''' </summary>
        Private Const ViewportWidth As Integer = 1114

        ''' <summary>
        ''' Provides a short initial viewport so small reports fit their content.
        ''' </summary>
        Private Const ViewportHeight As Integer = 320

        ''' <summary>
        ''' Prevents instantiation of the shared sender.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Renders and uploads the selected report as a PNG attachment.
        ''' </summary>
        ''' <param name="channel">The destination text channel.</param>
        ''' <param name="rows">Ranked members for the selected period.</param>
        ''' <param name="isWeekly">True for weekly rankings, False for daily rankings.</param>
        ''' <param name="isLive">True for an on-demand report, False for a scheduled announcement.</param>
        ''' <returns>A task that completes when Discord finishes receiving the message.</returns>
        ''' <remarks>
        ''' The image stream remains open until the upload completes. Failures propagate to the timer.
        ''' </remarks>
        ''' <exception cref="ArgumentNullException">The channel or rankings are Nothing.</exception>
        ''' <exception cref="ArgumentException">There are no rankings or a displayed entry is Nothing.</exception>
        Friend Shared Async Function SendAsync(channel As DiscordChannel,
                                               rows As IReadOnlyList(Of UserStatsData),
                                               isWeekly As Boolean, Optional isLive As Boolean = False) As Task
            ArgumentNullException.ThrowIfNull(channel)
            Dim html = UserStatsHtmlGenerator.GenerateHtml(rows, isWeekly, isLive, channel.Guild)
            Dim fileName = If(isWeekly, "weekly-user-stats.png", "daily-user-stats.png")

            Using imageStream = Await HtmlImageRenderer.RenderAsync(html, ViewportWidth, ViewportHeight).ConfigureAwait(False)
                Dim message As New DiscordMessageBuilder()
                message.AddFile(fileName, imageStream)
                Await channel.SendMessageAsync(message).ConfigureAwait(False)
            End Using
        End Function

    End Class

End Namespace

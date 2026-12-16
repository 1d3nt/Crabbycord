Namespace Classes.BotOutput.UserStatsHandler

    ''' <summary>
    ''' Provides customization and styling logic for user-invoked live statistics embeds.
    ''' </summary>
    Friend MustInherit Class LiveStatsEmbedCustomizer

        ''' <summary>
        ''' Sets up titles, dynamic footer metadata, and color branding specifically for the user-invoked command card.
        ''' </summary>
        ''' <returns>A configured <see cref="DiscordEmbedBuilder"/> instance containing the base presentation layout.</returns>
        Friend Shared Function CreateBaseDailyEmbed() As DiscordEmbedBuilder
            Dim builder As New DiscordEmbedBuilder() With {
                        .Title = "📊 Live User Activity Standings",
                        .Color = New DiscordColor("#7289DA"),
                        .Timestamp = DateTimeOffset.Now
                    }

            builder.WithFooter(text:="Real-time data update • Final daily showcase posts at 8:00 PM")

            Return builder
        End Function

    End Class
End NameSpace
Imports Crabbycord.Classes.BotCommands.UtilityCommands.ServiceStatus.DiscordServiceStatus.Classes

Namespace Classes.BotCommands.UtilityCommands.ServiceStatus.DiscordServiceStatus

    ''' <summary>
    ''' Responsible for building the Discord embed representation for the Discord status.
    ''' </summary>
    Friend Class DiscordStatusEmbedBuilder

        ''' <summary>
        ''' The URL of the Discord logo to use in the embed.
        ''' </summary>
        Private ReadOnly _discordLogoUrl As String

        ''' <summary>
        ''' A dictionary mapping status indicators to their descriptions.
        ''' </summary>
        Private ReadOnly _statusDescriptions As Dictionary(Of StatusIndicator, String)

        ''' <summary>
        ''' A dictionary mapping status indicators to their embed colors.
        ''' </summary>
        Private ReadOnly _statusColors As Dictionary(Of StatusIndicator, DiscordColor)

        ''' <summary>
        ''' Initializes a new instance of the <see cref="DiscordStatusEmbedBuilder"/> class.
        ''' </summary>
        ''' <param name="discordLogoUrl">The URL of the Discord logo to use in the embed.</param>
        ''' <param name="statusDescriptions">A dictionary mapping status indicators to their descriptions.</param>
        ''' <param name="statusColors">A dictionary mapping status indicators to their embed colors.</param>
        Friend Sub New(discordLogoUrl As String, statusDescriptions As Dictionary(Of StatusIndicator, String), statusColors As Dictionary(Of StatusIndicator, DiscordColor))
            _discordLogoUrl = discordLogoUrl
            _statusDescriptions = statusDescriptions
            _statusColors = statusColors
        End Sub

        ''' <summary>
        ''' Builds a Discord embed representation for displaying the Discord status.
        ''' </summary>
        ''' <param name="statusResponse">The DiscordStatusResponse object containing the status information.</param>
        ''' <returns>A DiscordEmbedBuilder object configured with the Discord status details.</returns>
        Friend Function BuildStatusEmbed(statusResponse As DiscordStatusResponse) As DiscordEmbedBuilder
            Dim statusIndicator As StatusIndicator
            If Not [Enum].TryParse(statusResponse.Status.Indicator, True, statusIndicator) Then
                Return BuildErrorEmbed()
            End If
            Return BuildStatusEmbed(statusIndicator, statusResponse)
        End Function

        ''' <summary>
        ''' Builds a Discord embed representation for displaying the Discord status.
        ''' </summary>
        ''' <param name="statusIndicator">The <see cref="StatusIndicator"/> representing the current status.</param>
        ''' <param name="statusResponse">The <see cref="DiscordStatusResponse"/> object containing the status information.</param>
        ''' <returns>A <see cref="DiscordEmbedBuilder"/> object configured with the Discord status details.</returns>
        Private Function BuildStatusEmbed(statusIndicator As StatusIndicator, statusResponse As DiscordStatusResponse) As DiscordEmbedBuilder
            Dim embedBuilder = InitializeEmbedBuilder(statusIndicator, statusResponse)
            AddStatusFieldsToEmbed(embedBuilder, statusIndicator, statusResponse)
            Return embedBuilder
        End Function

        ''' <summary>
        ''' Initializes the <see cref="DiscordEmbedBuilder"/> with basic information.
        ''' </summary>
        ''' <param name="statusIndicator">The <see cref="StatusIndicator"/> for the status.</param>
        ''' <param name="statusResponse">The <see cref="DiscordStatusResponse"/> object containing the status information.</param>
        ''' <returns>An initialized <see cref="DiscordEmbedBuilder"/>.</returns>
        Private Function InitializeEmbedBuilder(statusIndicator As StatusIndicator, statusResponse As DiscordStatusResponse) As DiscordEmbedBuilder
            Dim embedColor = GetEmbedColor(statusIndicator)
            Return New DiscordEmbedBuilder With {
                    .Color = embedColor,
                    .Title = "Discord Status",
                    .Description = $"{statusResponse.Status.Description}",
                    .Thumbnail = New DiscordEmbedBuilder.EmbedThumbnail() With {.Url = _discordLogoUrl},
                    .Footer = New DiscordEmbedBuilder.EmbedFooter() With {.Text = String.Empty}
                }
        End Function

        ''' <summary>
        ''' Adds status-related fields to the provided <see cref="DiscordEmbedBuilder"/> instance.
        ''' </summary>
        ''' <param name="embedBuilder">The <see cref="DiscordEmbedBuilder"/> instance to which status fields will be added.</param>
        ''' <param name="statusIndicator">The <see cref="StatusIndicator"/> representing the current status.</param>
        ''' <param name="statusResponse">The <see cref="DiscordStatusResponse"/> object containing the status information.</param>
        Private Sub AddStatusFieldsToEmbed(embedBuilder As DiscordEmbedBuilder, statusIndicator As StatusIndicator, statusResponse As DiscordStatusResponse)
            Dim statusFields = New Dictionary(Of String, String) From {
                        {"Indicator", statusIndicator.ToString()},
                        {"Description", GetDescription(statusIndicator)},
                        {"Latency", $"{BotInstance.MClient.Ping} ms"}
                    }
            AddFieldsToEmbed(embedBuilder, statusFields)
            If statusResponse.Page IsNot Nothing Then
                AddPageFieldsToEmbed(embedBuilder, statusResponse.Page)
            End If
        End Sub

        ''' <summary>
        ''' Adds page-related fields to the provided <see cref="DiscordEmbedBuilder"/> instance.
        ''' </summary>
        ''' <param name="embedBuilder">The <see cref="DiscordEmbedBuilder"/> instance to which page fields will be added.</param>
        ''' <param name="page">The <see cref="Page"/> object containing page information.</param>
        Private Shared Sub AddPageFieldsToEmbed(embedBuilder As DiscordEmbedBuilder, page As Page)
            Dim pageFields = New Dictionary(Of String, String) From {
                        {"Page ID", page.Id},
                        {"Page Name", page.Name},
                        {"Page URL", page.Url}
                    }
            If page.UpdatedAt <> Date.MinValue Then
                pageFields.Add("Page Last Updated", page.UpdatedAt.ToString("f"))
            End If
            AddFieldsToEmbed(embedBuilder, pageFields)
        End Sub

        ''' <summary>
        ''' Adds fields to the provided <see cref="DiscordEmbedBuilder"/> instance.
        ''' </summary>
        ''' <param name="embedBuilder">The <see cref="DiscordEmbedBuilder"/> instance to which fields will be added.</param>
        ''' <param name="fields">A dictionary where the key is the field name and the value is the field content.</param>
        Private Shared Sub AddFieldsToEmbed(embedBuilder As DiscordEmbedBuilder, fields As Dictionary(Of String, String))
            For Each field In fields
                DiscordEmbedHelper.AddFieldToEmbed(embedBuilder, field.Key, field.Value)
            Next
        End Sub

        ''' <summary>
        ''' Builds an error embed indicating an unknown status indicator.
        ''' </summary>
        ''' <returns>A <see cref="DiscordEmbedBuilder"/> object configured as an error embed.</returns>
        Private Shared Function BuildErrorEmbed() As DiscordEmbedBuilder
            Dim errorEmbed = New DiscordEmbedBuilder With {
                .Color = DiscordColor.Purple,
                .Title = "Error",
                .Description = "Unknown status indicator"
            }
            Return errorEmbed
        End Function

        ''' <summary>
        ''' Retrieves the description associated with a given <see cref="StatusIndicator"/>.
        ''' </summary>
        ''' <param name="indicator">The <see cref="StatusIndicator"/> whose description is to be retrieved.</param>
        ''' <returns>The description corresponding to the <see cref="StatusIndicator"/>. If no description is found, returns "Unknown status".</returns>
        Private Function GetDescription(indicator As StatusIndicator) As String
            Dim description As String = Nothing
            If _statusDescriptions.TryGetValue(indicator, description) Then
                Return description
            Else
                Return "Unknown status"
            End If
        End Function

        ''' <summary>
        ''' Retrieves the embed color associated with a given <see cref="StatusIndicator"/>.
        ''' </summary>
        ''' <param name="indicator">The <see cref="StatusIndicator"/> whose embed color is to be retrieved.</param>
        ''' <returns>The <see cref="DiscordColor"/> corresponding to the <see cref="StatusIndicator"/>. If no color is found, returns <see cref="DiscordColor.Purple"/>.</returns>
        Private Function GetEmbedColor(indicator As StatusIndicator) As DiscordColor
            Dim value As DiscordColor = Nothing
            Return If(_statusColors.TryGetValue(indicator, value), value, DiscordColor.Purple)
        End Function
    End Class
End Namespace

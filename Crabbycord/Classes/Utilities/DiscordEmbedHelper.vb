Namespace Classes.Utilities

    ''' <summary>
    ''' Provides utility methods for Discord embed operations.
    ''' </summary>
    Friend MustInherit Class DiscordEmbedHelper

        ''' <summary>
        ''' Adds a field to the provided Discord embed builder.
        ''' </summary>
        ''' <param name="embedBuilder">The Discord embed builder to which the field will be added.</param>
        ''' <param name="fieldName">The name of the field to add.</param>
        ''' <param name="fieldValue">The value of the field to add.</param>
        ''' <exception cref="ArgumentNullException">Thrown when the embedBuilder is null.</exception>
        Friend Shared Sub AddFieldToEmbed(embedBuilder As DiscordEmbedBuilder, fieldName As String, fieldValue As String, Optional isInline As Boolean = True)
            ValidateEmbedBuilder(embedBuilder)
            fieldName = AssignDefaultIfNullOrEmpty(fieldName)
            fieldValue = AssignDefaultIfNullOrEmpty(fieldValue)

            If fieldValue.Length > 1024 Then
                fieldValue = String.Concat(fieldValue.AsSpan(0, 1021).ToArray(), "...")
            End If

            Try
                embedBuilder.AddField(fieldName, fieldValue, isInline)
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("DiscordEmbedHelper", "AddFieldToEmbed", Nothing, "An error occurred while adding a field to the embed.", ex)
            End Try
        End Sub

        ''' <summary>
        ''' Constructs an embed for a Discord object.
        ''' </summary>
        ''' <param name="title">The title of the embed.</param>
        ''' <param name="footerText">The text of the footer.</param>
        ''' <param name="color">The color of the embed (optional).</param>
        ''' <param name="timestamp">The timestamp of the embed (optional).</param>
        ''' <param name="imageUrl">The URL of the large image to include in the embed (optional).</param>
        ''' <param name="thumbnailUrl">The URL of the small thumbnail icon to include in the embed (optional).</param>
        ''' <param name="commandContext">Represents a context in which a command is executed (optional).</param>
        ''' <param name="discordMember">Represents a Discord guild member (optional).</param>
        ''' <param name="discordUser">Represents a Discord user (optional).</param>
        ''' <returns>A DiscordEmbedBuilder object representing the constructed embed.</returns>
        ''' <exception cref="ArgumentNullException">Thrown when the title or footerText is null.</exception>
        Friend Shared Function BuildEmbed(title As String, footerText As String, Optional color As DiscordColor? = Nothing, Optional timestamp As DateTimeOffset? = Nothing, Optional imageUrl As String = Nothing, Optional thumbnailUrl As String = Nothing, Optional commandContext As CommandContext = Nothing, Optional discordMember As DiscordMember = Nothing, Optional discordUser As DiscordUser = Nothing) As DiscordEmbedBuilder
            If title Is Nothing Then Throw New ArgumentNullException(NameOf(title), "The title cannot be null.")
            If footerText Is Nothing Then Throw New ArgumentNullException(NameOf(footerText), "The footer text cannot be null.")

            Dim embedColor = If(color, GetDefaultDiscordColor())
            Dim embedBuilder = New DiscordEmbedBuilder With {
                .Color = embedColor,
                .Title = title,
                .Footer = New DiscordEmbedBuilder.EmbedFooter() With {.Text = footerText}
            }

            If timestamp.HasValue Then
                embedBuilder.Timestamp = timestamp.Value
            ElseIf commandContext IsNot Nothing Then
                embedBuilder.Timestamp = commandContext.Message.CreationTimestamp
            End If

            If Not String.IsNullOrEmpty(imageUrl) Then
                embedBuilder.ImageUrl = imageUrl
            End If

            If Not String.IsNullOrEmpty(thumbnailUrl) Then
                embedBuilder.WithThumbnail(thumbnailUrl)
            ElseIf discordMember IsNot Nothing Then
                embedBuilder.WithThumbnail(discordMember.AvatarUrl)
            ElseIf discordUser IsNot Nothing Then
                embedBuilder.WithThumbnail(discordUser.AvatarUrl)
            End If

            Return embedBuilder
        End Function

        ''' <summary>
        ''' Validates the embed builder.
        ''' </summary>
        ''' <param name="embedBuilder">The embed builder to validate.</param>
        ''' <exception cref="ArgumentNullException">Thrown when the embedBuilder is null.</exception>
        Private Shared Sub ValidateEmbedBuilder(embedBuilder As DiscordEmbedBuilder)
            If embedBuilder Is Nothing Then
                Throw New ArgumentNullException(NameOf(embedBuilder), "The embed builder cannot be null.")
            End If
        End Sub

        ''' <summary>
        ''' Assigns a default value if the input string is null or empty.
        ''' </summary>
        ''' <param name="input">The input string to check.</param>
        ''' <returns>The input string if it's not null or empty; otherwise, "N/A".</returns>
        Private Shared Function AssignDefaultIfNullOrEmpty(input As String) As String
            Return If(String.IsNullOrEmpty(input), "N/A", input)
        End Function
    End Class
End Namespace

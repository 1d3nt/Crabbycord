Imports OpenWeatherAPI

Namespace Classes.OpenWeatherApi

    ''' <summary>
    ''' Provides functionality for accessing weather information using the OpenWeather API.
    ''' </summary>
    ''' <remarks>
    ''' This class enables retrieval of comprehensive weather data such as temperature, wind, and humidity for a specified location.
    ''' </remarks>
    Friend MustInherit Class OpenWeather

        ''' <summary>
        ''' Dictionary to map wind direction enum values to human-readable strings.
        ''' </summary>
        Private Shared ReadOnly WindDirectionDescriptions As New Dictionary(Of Wind.DirectionEnum, String)() From {
                {Wind.DirectionEnum.North, "North"},
                {Wind.DirectionEnum.North_North_East, "North-North-East"},
                {Wind.DirectionEnum.North_East, "North-East"},
                {Wind.DirectionEnum.East_North_East, "East-North-East"},
                {Wind.DirectionEnum.East, "East"},
                {Wind.DirectionEnum.East_South_East, "East-South-East"},
                {Wind.DirectionEnum.South_East, "South-East"},
                {Wind.DirectionEnum.South_South_East, "South-South-East"},
                {Wind.DirectionEnum.South, "South"},
                {Wind.DirectionEnum.South_South_West, "South-South-West"},
                {Wind.DirectionEnum.South_West, "South-West"},
                {Wind.DirectionEnum.West_South_West, "West-South-West"},
                {Wind.DirectionEnum.West, "West"},
                {Wind.DirectionEnum.West_North_West, "West-North-West"},
                {Wind.DirectionEnum.North_West, "North-West"},
                {Wind.DirectionEnum.North_North_West, "North-North-West"}
            }

        ''' <summary>
        ''' Retrieves the current weather information for a specified location and sends it to a Discord channel using an embed.
        ''' </summary>
        ''' <param name="discordInteractionData">The Discord interaction data containing information about the member, channel, and message.</param>
        Friend Shared Async Sub DisplayWeatherAsync(discordInteractionData As DiscordInteractionData)
            Dim interactionData = discordInteractionData
            Dim channel = interactionData.Channel
            Dim message = interactionData.Message
            Dim apiKey = GetOpenWeatherApiKey()
            Dim client = New OpenWeatherApiClient(apiKey)
            Dim embed As DiscordEmbedBuilder

            Try
                Dim results = Await client.QueryAsync(message)
                embed = BuildWeatherEmbed("Weather Information", message, results)
            Catch ex As Exception
                embed = CreateErrorEmbed("Failed to retrieve weather data.")
            End Try

            Await SendMessageToChannelAsync(channel, embed.Build())
        End Sub

        ''' <summary>
        ''' Builds the initial Discord embed.
        ''' </summary>
        ''' <param name="title">The title of the embed.</param>
        ''' <param name="location">The location for which the weather information is retrieved.</param>
        ''' <param name="weatherPoster">The URL of the weather poster image.</param>
        ''' <returns>A DiscordEmbedBuilder object with the initial configuration.</returns>
        Private Shared Function BuildInitialEmbed(title As String, location As String, weatherPoster As String) As DiscordEmbedBuilder
            Return New DiscordEmbedBuilder() With {
                .Title = title,
                .Color = GetDefaultDiscordColor,
                .Thumbnail = New DiscordEmbedBuilder.EmbedThumbnail() With {.Url = weatherPoster},
                .Description = $"Weather information for **{location}**."
            }
        End Function

        ''' <summary>
        ''' Builds the fields dictionary with weather information.
        ''' </summary>
        ''' <param name="results">The weather results from the OpenWeather API.</param>
        ''' <returns>A dictionary of fields with key weather information.</returns>
        Private Shared Function BuildFieldsDictionary(results As QueryResponse) As Dictionary(Of String, String)
            Dim windSpeedMph As Double = ConvertFeetPerSecondToMilesPerHour(results.Wind.SpeedFeetPerSecond)
            Return New Dictionary(Of String, String) From {
                    {"Temperature", $"{results.Main.Temperature.CelsiusCurrent}°C"},
                    {"Humidity", $"{results.Main.Humidity}%"},
                    {"Wind Speed", $"{windSpeedMph} mph"},
                    {"Wind Direction", GetWindDirectionString(results.Wind.Direction)},
                    {"Pressure", $"{results.Main.Pressure} hPa"},
                    {"Cloudiness", $"{results.Clouds.All}%"}
                }
        End Function

        ''' <summary>
        ''' Adds fields to the Discord embed.
        ''' </summary>
        ''' <param name="embedBuilder">The DiscordEmbedBuilder object to which the fields will be added.</param>
        ''' <param name="fields">The fields to be added to the embed.</param>
        Private Shared Sub AddFieldsToEmbed(embedBuilder As DiscordEmbedBuilder, fields As Dictionary(Of String, String))
            For Each kvp As KeyValuePair(Of String, String) In fields
                DiscordEmbedHelper.AddFieldToEmbed(embedBuilder, kvp.Key, kvp.Value)
            Next
        End Sub

        ''' <summary>
        ''' Builds a Discord embed with comprehensive weather information.
        ''' </summary>
        ''' <param name="title">The title of the embed.</param>
        ''' <param name="location">The location for which the weather information is retrieved.</param>
        ''' <param name="results">The weather results from the OpenWeather API.</param>
        ''' <returns>A DiscordEmbedBuilder object configured with the weather information.</returns>
        Private Shared Function BuildWeatherEmbed(title As String, location As String, results As QueryResponse) As DiscordEmbedBuilder
            Dim weatherCondition As String = results.WeatherList.FirstOrDefault()?.Main
            Dim weatherPoster = GetWeatherPoster(weatherCondition)
            Dim embedBuilder = BuildInitialEmbed(title, location, weatherPoster)
            Dim fields = BuildFieldsDictionary(results)
            AddFieldsToEmbed(embedBuilder, fields)
            embedBuilder.Footer = New DiscordEmbedBuilder.EmbedFooter() With {.Text = "Data provided by OpenWeather"}
            Return embedBuilder
        End Function

        ''' <summary>
        ''' Converts a wind direction enum value to a human-readable string.
        ''' </summary>
        ''' <param name="direction">The wind direction enum value.</param>
        ''' <returns>A string representing the wind direction.</returns>
        Private Shared Function GetWindDirectionString(direction As Wind.DirectionEnum) As String
            Dim value As String = Nothing
            If WindDirectionDescriptions.TryGetValue(direction, value) Then
                Return value
            Else
                Return "Unknown Direction"
            End If
        End Function

        ''' <summary>
        ''' Returns the URL for the weather poster image based on the weather condition.
        ''' </summary>
        ''' <param name="condition">The weather condition as described in the weather data.</param>
        ''' <returns>The URL of the weather poster image.</returns>
        Private Shared Function GetWeatherPoster(condition As String) As String
            Dim weatherPosters = AppConfig.BotConfiguration.WeatherPosters
            Dim key As String = condition.ToLower()
            Dim value As String = Nothing
            If weatherPosters.TryGetValue(key, value) Then
                Return value
            Else
                Return weatherPosters("unknown")
            End If
        End Function

        ''' <summary>
        ''' Creates a DiscordEmbedBuilder with an error title and description.
        ''' </summary>
        ''' <param name="errorMessage">The description of the error.</param>
        ''' <returns>A DiscordEmbedBuilder with an error title and the provided description.</returns>
        Private Shared Function CreateErrorEmbed(errorMessage As String) As DiscordEmbedBuilder
            Return New DiscordEmbedBuilder() With {
                .Title = "Error",
                .Description = errorMessage,
                .Color = DiscordColor.Red
            }
        End Function

        ''' <summary>
        ''' Retrieves the OpenWeather API key from the bot configuration.
        ''' </summary>
        ''' <returns>The OpenWeather API key.</returns>
        ''' <remarks>
        ''' This method fetches the API key required to access the OpenWeather API from the bot configuration.
        ''' </remarks>
        Private Shared Function GetOpenWeatherApiKey() As String
            Return AppConfig.BotConfiguration.OpenWeatherApiKey
        End Function

        ''' <summary>
        ''' Asynchronously sends an embed message to the specified Discord channel.
        ''' </summary>
        ''' <param name="discordChannel">The Discord channel where the embed will be sent.</param>
        ''' <param name="embed">The embed to be sent.</param>
        ''' <returns>Returns a Task representing the asynchronous operation of sending an embed.</returns>
        Private Shared Async Function SendMessageToChannelAsync(discordChannel As DiscordChannel, embed As DiscordEmbed) As Task
            Try
                Await discordChannel.SendMessageAsync(embed:=embed)
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage("OpenWeather", "SendMessageToChannelAsync", discordChannel, embed.Title, ex)
            End Try
        End Function

        ''' <summary>
        ''' Converts wind speed from feet per second to miles per hour and rounds the result.
        ''' </summary>
        ''' <param name="speedFeetPerSecond">The wind speed in feet per second.</param>
        ''' <returns>The wind speed in miles per hour, rounded to two decimal places.</returns>
        Private Shared Function ConvertFeetPerSecondToMilesPerHour(speedFeetPerSecond As Double) As Double
            Const conversionFactor = 0.681818
            Dim speedMph As Double = speedFeetPerSecond * conversionFactor
            Return Math.Round(speedMph, 2)
        End Function

    End Class
End Namespace

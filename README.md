### **The Story of Crabby: From IRC to Discord**

Crabby’s journey began in 2002, when a developer named **Duncan (Grumble Munter)** created the basic bot code using **PircBot** (http://www.jibble.org/pircbot.php). **Tom** later took Duncan's code and refactored it to make it more easily extensible, transforming it into Crabby 🦀. The bot quickly became a popular addition to many IRC channels, thanks to its ability to evolve over time and offer clever responses.

#### **The Rebirth: Crabby on Discord**
In more recent years, the project was revived and reimagined for a new platform: **Discord**. The goal was to modernize Crabby and make it a feature-rich bot that could interact with Discord servers, bringing the same fun and utility it once provided on IRC.

The bot was rewritten using **VB.NET**, leveraging Discord's robust API to enhance its capabilities. With features like handling commands, providing weather updates, and integrating with APIs like ChatGPT and OpenWeather, Crabby quickly became a valuable tool for Discord communities.

#### **Crabby Today**
Today, Crabby continues to thrive as a modern Discord bot. It retains the core features that made it popular on IRC but is now powered by modern tools and technologies. Crabby's journey from IRC to Discord is a testament to how technology evolves, and how dedication and passion can bring an old project into the new age.

The ongoing development ensures that Crabby remains a helpful and engaging presence on Discord.

# Crabbycord

Crabbycord is a versatile Discord bot framework built with VB.NET, offering a range of features and utilities for creating and managing Discord bots. It provides seamless integration with various APIs, including ChatGTP, OpenWeather, and Google, allowing developers to build powerful bots tailored to their needs.

> **Note:** This release represents the current state of the project as it was developed over three years ago. It lacks modern software practices such as dependency injection and adherence to the single-responsibility principle. A complete rewrite is planned to address these issues and bring the project up to date with best practices.

## Features

- **ChatGTP Integration:** Utilize the power of OpenAI's GPT models to generate natural language responses within your Discord bot.
- **OpenWeather Integration:** Access real-time weather data and forecasts to provide weather information directly within your Discord server.
- **Google API Integration:** Integrate Google's APIs to perform various tasks such as search, translation, and more from within your Discord bot.

## Configuration

Before running the Crabbycord bot, you need to set up a `secrets.json` file to store your API keys and other sensitive information. Follow the instructions below to create and place this file.

### Step 1: Create `secrets.json`

```json
{
  "discord": {
    "servers": {
      "exampleServer1": {
        "token": "YOUR_DISCORD_BOT_TOKEN_1",
        "prefix": "."
      },
      "exampleServer2": {
        "token": "YOUR_DISCORD_BOT_TOKEN_2",
        "prefix": "."
      }
    }
  },
  "googleApiKey": "YOUR_GOOGLE_API_KEY",
  "chatGptApiKey": "YOUR_CHATGPT_API_KEY",
  "openWeatherApiKey": "YOUR_OPENWEATHER_API_KEY",
  "cuttlyApiKey": "YOUR_CUTTLY_API_KEY",
  "omdbApiKey": "YOUR_OMDB_API_KEY",
  "ngrokApiKey": "YOUR_NGROK_API_KEY",
  "DiscordLogoUrl": "YOUR_DISCORD_LOGO_URL",
  "imgflipApiKeyUnmaintained": "YOUR_IMG_FLIP_KEY",
  "twitchClientId": "YOUR_TWITCH_CLIENT_ID",
  "twitchApiKey": "YOUR_TWITCH_API_KEY",
  "WeatherPosters": {
    "clear": "URL_FOR_CLEAR_WEATHER_ICON",
    "clouds": "URL_FOR_CLOUDY_WEATHER_ICON",
    "rain": "URL_FOR_RAINY_WEATHER_ICON",
    "snow": "URL_FOR_SNOWY_WEATHER_ICON",
    "thunderstorm": "URL_FOR_THUNDERSTORM_ICON",
    "mist": "URL_FOR_MIST_ICON",
    "unknown": "URL_FOR_UNKNOWN_WEATHER_ICON"
  }
}
```
### Step 2: Place the File in the Correct Directory
Ensure that secrets.json is placed in the Secrets directory within your project's output path. For example, when the project is built, the file should be located at:

```
C:\Users\Owner\source\repos\Crabbycord\Crabbycord\bin\Debug\net8.0-windows7.0\Crabbycord\Secrets\secrets.json
```
The exact path may vary based on your project's configuration and build settings. Verify that the file is included in the build output and that its build action is set to "Embedded Resource" in the project properties.

## Credits

### DSharpPlus
- **Author**: [DSharpPlus Team](https://github.com/DSharpPlus)
- **GitHub Repository**: [DSharpPlus GitHub](https://github.com/DSharpPlus/DSharpPlus)
- **Description**: DSharpPlus is a powerful Discord library for .NET, providing a simple yet feature-rich interface for interacting with the Discord API.

### Betalgo
- **Author**: [Betalgo](https://github.com/betalgo)
- **GitHub Repository**: [Betalgo GitHub](https://github.com/betalgo)
- **Description**: Betalgo is a library for interacting with OpenAI's GPT-3 model, providing tools for generating natural language text based on prompts.

### Newtonsoft.Json
- **Author**: [James Newton-King](https://www.newtonsoft.com/)
- **GitHub Repository**: [Newtonsoft.Json GitHub](https://github.com/JamesNK/Newtonsoft.Json)
- **Description**: Newtonsoft.Json is a popular JSON framework for .NET, offering robust JSON serialization and deserialization capabilities.

### Google APIs for .NET
- **Author**: [Google](https://developers.google.com/)
- **GitHub Repository**: [Google APIs .NET GitHub](https://github.com/googleapis/google-api-dotnet-client)
- **Description**: Google APIs for .NET is a set of libraries for interacting with Google APIs, providing access to various Google services such as Google Drive, Google Sheets, and more.

### OpenWeatherMap API for C#
- **Author**: [Swiftyspiffy](https://github.com/swiftyspiffy)
- **GitHub Repository**: [OpenWeatherMap-API-CSharp GitHub](https://github.com/swiftyspiffy/OpenWeatherMap-API-CSharp)
- **Description**: OpenWeatherMap API for C# is a C# library for interacting with the OpenWeatherMap API, allowing developers to access weather data and forecasts programmatically.

## License

Creative Commons Attribution 4.0 International (CC BY 4.0)

For details, please see the [LICENSE](LICENSE) file.

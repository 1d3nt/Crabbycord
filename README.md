### **The Story of Crabby: From IRC to Discord**

Crabby’s journey began in 2002, when a developer named **Duncan (Grumble Munter)** created the basic bot code using **PircBot** (http://www.jibble.org/pircbot.php). **Tom** later took Duncan's code and refactored it to make it more easily extensible, transforming it into Crabby 🦀. The bot quickly became a popular addition to many IRC channels, thanks to its ability to evolve over time and offer clever responses.

#### **The Rebirth: Crabby on Discord**
In more recent years, the project was revived and reimagined for a new platform: **Discord**. The goal was to modernize Crabby and make it a feature-rich bot that could interact with Discord servers, bringing the same fun and utility it once provided on IRC.

The bot was rewritten using **VB.NET**, leveraging Discord's robust API to enhance its capabilities. With features like handling commands, providing weather updates, and integrating with APIs like ChatGPT and OpenWeather, Crabby quickly became a valuable tool for Discord communities.

#### **Crabby Today**
Today, Crabby continues to thrive as a modern Discord bot. It retains the core features that made it popular on IRC but is now powered by modern tools and technologies. Crabby's journey from IRC to Discord is a testament to how technology evolves, and how dedication and passion can bring an old project into the new age.

The ongoing development ensures that Crabby remains a helpful and engaging presence on Discord.

# Crabbycord

**A Discord bot with an IRC memory and a long-running interest in who posted that YouTube link first.**

![VB.NET](https://img.shields.io/badge/VB.NET-512BD4?style=flat-square) ![.NET 10](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square) ![Windows](https://img.shields.io/badge/Windows-0078D4?style=flat-square) ![DSharpPlus 4.5.3](https://img.shields.io/badge/DSharpPlus-4.5.3-5865F2?style=flat-square) ![SQLite 1.0.119](https://img.shields.io/badge/System.Data.SQLite-1.0.119-003B57?style=flat-square)

Crabby remembers birthdays, keeps score of repeat YouTube offenders and tells you when a film you requested is ready. You can ask a question in chat, look up a film, check what’s new on Plex or settle a dispute over who’s been talking the most this week.

[Commands](#commands) · [ChatGPT and Gemini](#chatgpt-and-gemini) · [Media requests](#media-requests) · [Birthdays](#birthdays) · [Running Crabby](#running-crabby) · [Databases](#databases) · [Source guide](#source-guide)

## Commands

Try these in Discord. The examples use the `.` prefix. The Seerr request command starts with Crabby’s name.

| In Discord | What Crabby does |
| --- | --- |
| `crabby request Hot Fuzz` | Searches Seerr and asks you to confirm the film and library. |
| `.recentlyadded` | Shows recent film additions to Plex. |
| `.topmovies` · `.toptv` | Ranks films and shows by play statistics. |
| `.birthday list` | Lists upcoming birthdays, nearest first. |
| `.whois @Sam` | Looks up a Discord member. |
| `.dailystats` · `.weeklystats` | Shows today’s activity or this week’s standings. |
| `.leaderboard` | Reveals who keeps reposting YouTube links. |
| `.analytics` | Renders the server analytics dashboard. |
| `.deal` | Finds the current top Steam deal. |
| `.ping` | Checks Crabby’s connection to Discord. |

Crabby also handles slash commands and responds to ordinary messages. The [command guide](https://simplecoders.com/crabbys-help.html) covers more examples, including weather, searches and chat triggers. For the latest prefix commands, see [UserCommands.vb](Crabbycord/Classes/BotCommands/Commands/UserCommands.vb).

## ChatGPT and Gemini

Admins can switch the default AI provider while Crabby is running. The provider switches are separate, so you can turn one integration off while keeping the other available.

| Admin command | Action |
| --- | --- |
| `.toggle-model` | Switch the default between ChatGPT and Google Gemini. |
| `.toggle-chatgpt` | Enable or disable ChatGPT. |
| `.toggle-gemini` | Enable or disable Gemini. |
| `.show-telemetry` | Post the latest AI telemetry report in the current channel. |

Crabby also supports web searches. Gemini uses `geminiApiKey` and YouTube uses `googleApiKey`.

## Media requests

**Seerr handles requests. Plex holds the library. Tautulli provides viewing statistics.**

Imagine requesting a series on Friday night. You type `crabby request Red Dwarf`, pick the matching series, choose **Adults** or **Kids**, select the season you want and confirm. You can leave Discord while Seerr works.

Crabby saves the pending notification locally. If the bot restarts overnight, it resumes checking the same request without submitting it again. When Seerr reports the requested media as available, Crabby tags you in Discord.

> **@Sam**  
> **Red Dwarf**  
> Ready to watch in Plex.  
> *Seerr request #42*

That example shows the notification format. Availability comes from Seerr. Crabby doesn’t independently test playback in Plex.

- Members need the **Seerr** role to submit requests.
- The standard allowance is **five requests per UK calendar day**. Configured owners are exempt.
- The quota and pending notifications live in separate databases. A new day resets the allowance while unfinished requests continue to be monitored.

### Managing film requests

The bot creator and guild owner can use `crabby delete <film>` to remove a Seerr request or `crabby -dr <film>` to delete it and submit a new request. Select the correct film if several match. Check the year, library and request number before pressing **Yes**. Only the initiating administrator can confirm, and the prompt expires after 60 seconds.

Deletion is permanent even if the replacement fails. Crabby checks the original non-4K Adults or Kids destination before requesting the film again with that library’s defaults. Deleting a Seerr request does not guarantee that Radarr will stop an active download.

Crabby updates the replacement embed when Seerr reports a change in status or download progress. The confirmation shows the old and new request numbers. The administrator who confirmed the replacement receives the completion notification.

## Birthdays

| Command | Result |
| --- | --- |
| `.birthday add 23/04/1990` | Save your birthday in day/month/year format. |
| `.birthday list` | Show upcoming birthdays for current server members, without years or pings. |
| `.birthday del` | Remove your birthday. |

Crabby waits for Discord to make the server available before checking the channel topic. It checks again at midnight UK time, preserving the ordinary topic and replacing or removing the birthday line.

> 🎂 Happy birthday, @Sam! Crabby demands cake.

The topic itself doesn’t send a ping. At **08:00 UK time**, Crabby posts a separate greeting that mentions **@everyone** and the birthday members. Check the destination channel and mention permissions before enabling this on a busy server.

The birthday list sorts 29 February birthdays by the next actual leap day.

## Running Crabby

Crabbycord is a Windows application written in VB.NET. The [project file](Crabbycord/Crabbycord.vbproj) targets `net10.0-windows7.0` and uses DSharpPlus 4.5.3. Install the **.NET 10 SDK** and use a Discord bot account for a server you manage.

> [!IMPORTANT]
> This build expects a full set of integration settings. Read the [configuration checks](Crabbycord/Classes/ApplicationFileSystem/BotConfiguration.vb) before starting. Disabling a feature in Discord doesn’t remove its startup configuration requirements.

### 1. Find the Secrets folder

Start in the folder containing `Crabbycord.exe`. Crabby reads **`Crabbycord\Secrets\secrets.json`** from there. A standard Release build looks like this inside the project folder.

```text
bin\Release\net10.0-windows7.0\
├── Crabbycord.exe
└── Crabbycord\
    ├── Secrets\
    │   └── secrets.json
    └── DiscordData\
```

For a Debug build, replace `Release` with `Debug`. If you deploy the application elsewhere, keep the same layout relative to the executable.

### 2. Set up secrets.json

The template below preserves the field names, capitalisation and nesting of the Release configuration. All values are blank. Fill in your own Discord tokens, command prefixes, keys and URLs before starting Crabby. Use `.` for the command examples in this guide.

- The [startup validator](Crabbycord/Classes/ApplicationFileSystem/BotSecretsValidator.vb) expects both `squatjuice` and `secondserver`. Changing these names also requires updating the corresponding server lookups.
- Keep the spelling `TautulliBaseUrlBaseUrl` and include `/api/v1` in `SeerrBaseUrl`.
- Google Custom Search is retained for historical reference. The validator still expects non-empty strings for `googleCustomSearchEngineId` and `googleCustomSearchApiKey`. You can enter `legacy` in both fields.

```json
{
  "discord": {
    "servers": {
      "squatjuice": {
        "token": "",
        "prefix": ""
      },
      "secondserver": {
        "token": "",
        "prefix": ""
      }
    }
  },
  "googleApiKey": "",
  "chatGptApiKey": "",
  "openWeatherApiKey": "",
  "cuttlyApiKey": "",
  "omdbApiKey": "",
  "ngrokApiKey": "",
  "discordLogoUrl": "",
  "imgflipApiKeyUnmaintained": "",
  "twitchClientId": "",
  "twitchApiKey": "",
  "PlexServerBaseUrl": "",
  "PlexApiKey": "",
  "TautulliBaseUrlBaseUrl": "",
  "TautulliApiKey": "",
  "googleCustomSearchEngineId": "",
  "googleCustomSearchApiKey": "",
  "geminiApiKey": "",
  "SeerrBaseUrl": "",
  "seerrApiKey": "",
  "weatherPosters": {
    "clear": "",
    "clouds": "",
    "rain": "",
    "snow": "",
    "thunderstorm": "",
    "mist": "",
    "unknown": ""
  }
}
```

#### Building from source

The [project file](Crabbycord/Crabbycord.vbproj) embeds `Resources\secrets.json` from the project folder. Save the completed template there privately before building. On startup, Crabby creates the runtime file shown above or replaces it if its text differs. An identical file stays untouched. Malformed or incomplete replacement settings fail startup validation before the existing file is replaced.

> [!WARNING]
> A rebuild can overwrite server-specific edits on the next launch. Update the private resource first and rebuild each configuration you use. Anyone with the compiled application can extract embedded credentials. Keep populated files and credential-bearing builds private.

Run these commands from the solution folder.

```powershell
dotnet restore .\Crabbycord\Crabbycord.vbproj
dotnet build .\Crabbycord\Crabbycord.vbproj -c Release --no-restore
```

### 3. Start and test

Review the server-specific channel, role and owner settings in [AppConfig.vb](Crabbycord/Classes/ApplicationFileSystem/AppConfig.vb) and the [Seerr quota store](Crabbycord/Classes/SeerrApi/SeerrRequestQuotaStore.vb). Give Crabby access to the channels it uses. Prefix commands need access to message content, and birthday topic edits need permission to manage the channel.

Release builds register Crabby for Windows startup. For a manual test without that registration, build with `-c Debug` using the correct private resource.

Start `Crabbycord.exe` and try `.ping` in a test channel. Then try `.birthday list` and `.recentlyadded` to check the local database and Plex connection separately.

### Updating an installation

Stop Crabby and back up the existing `Crabbycord` data folder. Copy the new Release program files, DLLs and runtime subfolders together. Preserve the destination’s `Crabbycord\Secrets` and `Crabbycord\DiscordData` folders, then restart the bot. The embedded settings take precedence on startup.

Keep **System.Data.SQLite pinned to 1.0.119** and deploy its matching native dependencies with the application.

## Databases

Crabby keeps ten SQLite files under `Crabbycord\DiscordData`. Back up the whole directory with the bot stopped. Treat these files as private server data.

| File | What it remembers |
| --- | --- |
| `birthday_records.db` | Member birthday registrations. |
| `tell_messages.db` | Messages waiting for delivery. |
| `last_spoke.db` | When members last spoke and their last recorded message. |
| `user_message_activity.db` | Member message activity by date. |
| `user_stats.db` | Member statistics. |
| `analytics.db` | Data for server analytics. |
| `youtube_links.db` | Previously shared YouTube links. |
| `youtube_url_reposted_count.db` | YouTube repost counts. |
| `seerr_requests.db` | Requests counted against daily allowances. |
| `seerr_pending_notifications.db` | Requests still waiting for an availability notification. |

## Source guide

| If you’re changing… | Start here |
| --- | --- |
| Member or admin commands | [User commands](Crabbycord/Classes/BotCommands/Commands/UserCommands.vb) · [Admin commands](Crabbycord/Classes/BotCommands/Commands/AdminCommands.vb) |
| ChatGPT or Gemini | [AI providers](Crabbycord/Classes/Ai) |
| Request submission and restart recovery | [Seerr client](Crabbycord/Classes/SeerrApi/SeerrRequestClient.vb) · [Notification monitor](Crabbycord/Classes/SeerrApi/SeerrNotificationMonitor.vb) |
| Birthday scheduling and lists | [Birthday handlers](Crabbycord/Classes/BotOutput/BirthdaysHandler) |
| File locations and settings | [Application file system](Crabbycord/Classes/ApplicationFileSystem) |

## Credits and licence

Crabby began with **Duncan (Grumble Munter)** and **Tom** on IRC. The Discord version uses [DSharpPlus](https://github.com/DSharpPlus/DSharpPlus), [Betalgo.Ranul.OpenAI](https://github.com/betalgo/openai), [Google APIs for .NET](https://github.com/googleapis/google-api-dotnet-client), [Newtonsoft.Json](https://github.com/JamesNK/Newtonsoft.Json) and [System.Data.SQLite](https://system.data.sqlite.org/).

Crabbycord is licensed under [Creative Commons Attribution 4.0 International (CC BY 4.0)](LICENSE).

Namespace Classes.TwitchApi.Classes

    ''' <summary>
    ''' Represents a game with various properties.
    ''' </summary>
    Public Class Game

        ''' <summary>
        ''' Gets or sets the unique identifier of the game.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("id")>
        Public Property Id As Integer

        ''' <summary>
        ''' Gets or sets the list of age ratings for the game.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("age_ratings")>
        Public Property AgeRatings As List(Of AgeRating)

        ''' <summary>
        ''' Gets or sets the cover image of the game.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("cover")>
        Public Property Cover As Cover

        ''' <summary>
        ''' Gets or sets the first release date of the game.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("first_release_date")>
        Public Property FirstReleaseDate As Long

        ''' <summary>
        ''' Gets or sets the list of game modes.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("game_modes")>
        Public Property GameModes As List(Of GameMode)

        ''' <summary>
        ''' Gets or sets the list of genres for the game.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("genres")>
        Public Property Genres As List(Of Genre)

        ''' <summary>
        ''' Gets or sets the list of companies involved in the game.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("involved_companies")>
        Public Property InvolvedCompanies As List(Of InvolvedCompany)

        ''' <summary>
        ''' Gets or sets the list of multiplayer modes.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("multiplayer_modes")>
        Public Property MultiplayerModes As List(Of MultiplayerMode)

        ''' <summary>
        ''' Gets or sets the name of the game.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("name")>
        Public Property Name As String

        ''' <summary>
        ''' Gets or sets the list of platforms the game is available on.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("platforms")>
        Public Property Platforms As List(Of Platform)

        ''' <summary>
        ''' Gets or sets the rating of the game.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("rating")>
        Public Property Rating As Double

        ''' <summary>
        ''' Gets or sets the list of screenshots for the game.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("screenshots")>
        Public Property Screenshots As List(Of Screenshot)

        ''' <summary>
        ''' Gets or sets the storyline of the game.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("storyline")>
        Public Property Storyline As String

        ''' <summary>
        ''' Gets or sets a brief summary of the game.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("summary")>
        Public Property Summary As String

        ''' <summary>
        ''' Gets or sets the list of themes related to the game.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("themes")>
        Public Property Themes As List(Of Theme)

        ''' <summary>
        ''' Gets or sets the total rating count for the game.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("total_rating_count")>
        Public Property TotalRatingCount As Integer

        ''' <summary>
        ''' Gets or sets the list of websites related to the game.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("websites")>
        Public Property Websites As List(Of Website)
    End Class

    ''' <summary>
    ''' Represents the age rating of a game.
    ''' </summary>
    Public Class AgeRating

        ''' <summary>
        ''' Gets or sets the unique identifier of the age rating.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("id")>
        Public Property Id As Integer

        ''' <summary>
        ''' Gets or sets the rating value.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("rating")>
        Public Property Rating As Integer
    End Class

    ''' <summary>
    ''' Represents the cover image of a game.
    ''' </summary>
    Public Class Cover

        ''' <summary>
        ''' Gets or sets the unique identifier of the cover image.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("id")>
        Public Property Id As Integer

        ''' <summary>
        ''' Gets or sets the URL of the cover image.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("url")>
        Public Property Url As String
    End Class

    ''' <summary>
    ''' Represents a game mode.
    ''' </summary>
    Public Class GameMode

        ''' <summary>
        ''' Gets or sets the unique identifier of the game mode.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("id")>
        Public Property Id As Integer

        ''' <summary>
        ''' Gets or sets the name of the game mode.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("name")>
        Public Property Name As String

        ''' <summary>
        ''' Gets or sets the slug of the game mode.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("slug")>
        Public Property Slug As String

        ''' <summary>
        ''' Gets or sets the URL for the game mode.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("url")>
        Public Property Url As String
    End Class

    ''' <summary>
    ''' Represents a genre of the game.
    ''' </summary>
    Public Class Genre

        ''' <summary>
        ''' Gets or sets the unique identifier of the genre.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("id")>
        Public Property Id As Integer

        ''' <summary>
        ''' Gets or sets the name of the genre.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("name")>
        Public Property Name As String
    End Class

    ''' <summary>
    ''' Represents a company involved in the game.
    ''' </summary>
    Public Class InvolvedCompany

        ''' <summary>
        ''' Gets or sets the unique identifier of the involved company.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("id")>
        Public Property Id As Integer

        ''' <summary>
        ''' Gets or sets the company information.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("company")>
        Public Property Company As Company
    End Class

    ''' <summary>
    ''' Represents a company.
    ''' </summary>
    Public Class Company

        ''' <summary>
        ''' Gets or sets the unique identifier of the company.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("id")>
        Public Property Id As Integer

        ''' <summary>
        ''' Gets or sets the name of the company.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("name")>
        Public Property Name As String
    End Class

    ''' <summary>
    ''' Represents a multiplayer mode of the game.
    ''' </summary>
    Public Class MultiplayerMode

        ''' <summary>
        ''' Gets or sets the unique identifier of the multiplayer mode.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("id")>
        Public Property Id As Integer

        ''' <summary>
        ''' Gets or sets a value indicating whether campaign co-op is supported.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("campaigncoop")>
        Public Property CampaignCoop As Boolean

        ''' <summary>
        ''' Gets or sets a value indicating whether drop-in is supported.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("dropin")>
        Public Property DropIn As Boolean

        ''' <summary>
        ''' Gets or sets the game identifier.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("game")>
        Public Property Game As Integer

        ''' <summary>
        ''' Gets or sets a value indicating whether local co-op is supported.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("lancoop")>
        Public Property LanCoop As Boolean

        ''' <summary>
        ''' Gets or sets a value indicating whether offline co-op is supported.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("offlinecoop")>
        Public Property OfflineCoop As Boolean

        ''' <summary>
        ''' Gets or sets a value indicating whether online co-op is supported.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("onlinecoop")>
        Public Property OnlineCoop As Boolean

        ''' <summary>
        ''' Gets or sets the platform identifier.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("platform")>
        Public Property Platform As Integer

        ''' <summary>
        ''' Gets or sets a value indicating whether split-screen is supported.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("splitscreen")>
        Public Property SplitScreen As Boolean
    End Class

    ''' <summary>
    ''' Represents a platform on which the game is available.
    ''' </summary>
    Public Class Platform

        ''' <summary>
        ''' Gets or sets the unique identifier of the platform.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("id")>
        Public Property Id As Integer

        ''' <summary>
        ''' Gets or sets the name of the platform.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("name")>
        Public Property Name As String
    End Class

    ''' <summary>
    ''' Represents a screenshot of the game.
    ''' </summary>
    Public Class Screenshot

        ''' <summary>
        ''' Gets or sets the unique identifier of the screenshot.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("id")>
        Public Property Id As Integer

        ''' <summary>
        ''' Gets or sets the URL of the screenshot.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("url")>
        Public Property Url As String
    End Class

    ''' <summary>
    ''' Represents a theme associated with the game.
    ''' </summary>
    Public Class Theme

        ''' <summary>
        ''' Gets or sets the unique identifier of the theme.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("id")>
        Public Property Id As Integer

        ''' <summary>
        ''' Gets or sets the name of the theme.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("name")>
        Public Property Name As String
    End Class

    ''' <summary>
    ''' Represents a website related to the game.
    ''' </summary>
    Public Class Website

        ''' <summary>
        ''' Gets or sets the unique identifier of the website.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("id")>
        Public Property Id As Integer

        ''' <summary>
        ''' Gets or sets the URL of the website.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("url")>
        Public Property Url As String

        ''' <summary>
        ''' Gets or sets the category of the website.
        ''' </summary>
        <SuppressMessage("Maintainability", "CA1507:Use nameof to express symbol names", Justification:="Using nameof breaks compatibility with JSON keys which are all lowercase in this context.")>
        <JsonProperty("category")>
        Public Property Category As String
    End Class
End Namespace

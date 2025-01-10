Imports Crabbycord.Classes.GoogleAPIs.YouTube.VideoAnnouncements.Models.Utilities

Namespace Classes.GoogleAPIs.YouTube.VideoAnnouncements.Models

    ''' <summary>
    ''' Represents a YouTube video with various properties and methods to parse XML data.
    ''' </summary>
    Public Class YouTubeVideo

        ''' <summary>
        ''' The namespace URI used for YouTube XML elements.
        ''' </summary>
        Private Const YouTubeXmlNamespaceUri As String = "http://www.youtube.com/xml/schemas/2015"

        ''' <summary>
        ''' Gets or sets the unique identifier of the video.
        ''' </summary>
        Public Property Id As String

        ''' <summary>
        ''' Gets or sets the title of the video.
        ''' </summary>
        Public Property Title As String

        ''' <summary>
        ''' Gets or sets the URL link to the video.
        ''' </summary>
        Public Property Link As String

        ''' <summary>
        ''' Gets or sets the author of the video.
        ''' </summary>
        Public Property Author As String

        ''' <summary>
        ''' Gets or sets the unique identifier of the channel that published the video.
        ''' </summary>
        Public Property ChannelId As String

        ''' <summary>
        ''' Gets or sets the URL of the channel that published the video.
        ''' </summary>
        Public Property ChannelUrl As String

        ''' <summary>
        ''' Gets or sets the date and time when the video was published.
        ''' </summary>
        Public Property Published As Date

        ''' <summary>
        ''' Gets or sets the date and time when the video was last updated.
        ''' </summary>
        Public Property Updated As Date

        ''' <summary>
        ''' Creates a <see cref="YouTubeVideo"/> instance from an XML string.
        ''' </summary>
        ''' <param name="xml">The XML string containing video information.</param>
        ''' <returns>A <see cref="YouTubeVideo"/> object populated with data from the XML, or <c>Nothing</c> if parsing fails.</returns>
        Public Shared Function FromXml(xml As String) As YouTubeVideo
            Try
                Dim document As XDocument = XDocument.Parse(xml)
                Dim entry As XElement = XmlUtilities.GetElement(document, "entry")
                Dim author As XElement = XmlUtilities.GetElement(entry, "author")
                Return CreateYouTubeVideoFromXmlElements(entry, author)
            Catch
                Return Nothing
            End Try
        End Function

        ''' <summary>
        ''' Creates a <see cref="YouTubeVideo"/> instance from XML elements.
        ''' </summary>
        ''' <param name="entry">The XML element containing video entry information.</param>
        ''' <param name="author">The XML element containing author information.</param>
        ''' <returns>A <see cref="YouTubeVideo"/> object populated with data from the XML elements.</returns>
        Private Shared Function CreateYouTubeVideoFromXmlElements(entry As XElement, author As XElement) As YouTubeVideo
            Return New YouTubeVideo With {
                    .Id = XmlUtilities.GetValue(entry, "videoId", YouTubeXmlNamespaceUri),
                    .ChannelId = XmlUtilities.GetValue(entry, "channelId", YouTubeXmlNamespaceUri),
                    .Title = XmlUtilities.GetValue(entry, "title"),
                    .Link = XmlUtilities.GetAttribute(entry, "link", "href"),
                    .Author = XmlUtilities.GetValue(author, "name"),
                    .ChannelUrl = XmlUtilities.GetValue(author, "uri"),
                    .Published = DateTime.Parse(XmlUtilities.GetValue(entry, "published")).ToUniversalTime(),
                    .Updated = DateTime.Parse(XmlUtilities.GetValue(entry, "updated")).ToUniversalTime()
                }
        End Function
    End Class
End Namespace

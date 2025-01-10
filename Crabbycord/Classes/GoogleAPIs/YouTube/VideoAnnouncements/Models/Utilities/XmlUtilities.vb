Namespace Classes.GoogleAPIs.YouTube.VideoAnnouncements.Models.Utilities

    ''' <summary>
    ''' Utility class for XML operations.
    ''' </summary>
    Friend NotInheritable Class XmlUtilities

        ''' <summary>
        ''' The namespace URI for XML elements related to YouTube data.
        ''' </summary>
        Private Const XmlNamespaceUri As String = "http://www.w3.org/2005/Atom"

        ''' <summary>
        ''' Retrieves an XML element from a parent container by name and namespace.
        ''' </summary>
        ''' <param name="parent">The parent container element.</param>
        ''' <param name="name">The name of the XML element to retrieve.</param>
        ''' <param name="xmlNamespace">The namespace of the XML element (optional).</param>
        ''' <returns>The <see cref="XElement"/> if found; otherwise, <c>Nothing</c>.</returns>
        Friend Shared Function GetElement(parent As XContainer, name As String, Optional xmlNamespace As String = XmlNamespaceUri) As XElement
            Return parent?.Descendants(XName.Get(name, xmlNamespace)).FirstOrDefault()
        End Function

        ''' <summary>
        ''' Retrieves the value of an XML element from a parent container.
        ''' </summary>
        ''' <param name="parent">The parent container element.</param>
        ''' <param name="name">The name of the XML element whose value is to be retrieved.</param>
        ''' <param name="xmlNamespace">The namespace of the XML element (optional).</param>
        ''' <returns>The value of the <see cref="XElement"/>.</returns>
        Friend Shared Function GetValue(parent As XContainer, name As String, Optional xmlNamespace As String = XmlNamespaceUri) As String
            Return GetElement(parent, name, xmlNamespace)?.Value
        End Function

        ''' <summary>
        ''' Retrieves the value of an attribute from an XML element.
        ''' </summary>
        ''' <param name="parent">The parent container element.</param>
        ''' <param name="name">The name of the XML element containing the attribute.</param>
        ''' <param name="attribute">The name of the attribute whose value is to be retrieved.</param>
        ''' <param name="xmlNamespace">The namespace of the XML element (optional).</param>
        ''' <returns>The value of the attribute if found; otherwise, <c>Nothing</c>.</returns>
        Friend Shared Function GetAttribute(parent As XContainer, name As String, attribute As String, Optional xmlNamespace As String = XmlNamespaceUri) As String
            Return GetElement(parent, name, xmlNamespace)?.Attribute(attribute)?.Value
        End Function
    End Class
End Namespace

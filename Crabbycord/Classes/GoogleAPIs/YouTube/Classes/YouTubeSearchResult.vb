Namespace Classes.GoogleAPIs.YouTube.Classes

    ''' <summary>
    '''     <copyright file="YouTube.vb" company="SimpleCoders">
    '''          Copyright (c) Simple Coders. All rights reserved.  
    '''     </copyright>                                                                
    ''' </summary>
    Friend Class YouTubeSearchResult

        ''' <summary>
        ''' Gets or sets the title of the search result.
        ''' </summary>
        Friend Property Title As String

        ''' <summary>
        ''' Gets or sets the video ID of the search result.
        ''' </summary>
        Friend Property ResourceId As String

        ''' <summary>
        ''' Gets or sets the URL of the search result.
        ''' </summary>
        Friend Property ResourceUrl As String 

        ''' <summary>
        ''' Gets or sets the thumbnail URL associated with the search result.
        ''' </summary>
        Friend Property Thumbnail As String

        ''' <summary>
        ''' Identifies what kind of resource this is. Value: the fixed string "YouTube#searchResult".
        ''' </summary>
        Friend Property ResourceType As String
    End Class
End Namespace
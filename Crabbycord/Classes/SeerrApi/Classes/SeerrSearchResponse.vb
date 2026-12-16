Namespace Classes.SeerrApi.Classes

    ''' <summary>
    ''' Represents a page of search results returned by the Seerr API.
    ''' </summary>
    Friend Class SeerrSearchResponse

        ''' <summary>
        ''' Gets or sets the current results page number.
        ''' </summary>
        ''' <value>
        ''' The page number returned by Seerr.
        ''' </value>
        <JsonProperty("page")>
        Friend Property Page As Integer

        ''' <summary>
        ''' Gets or sets the total number of results pages.
        ''' </summary>
        ''' <value>
        ''' The total page count returned by Seerr.
        ''' </value>
        <JsonProperty("totalPages")>
        Friend Property TotalPages As Integer

        ''' <summary>
        ''' Gets or sets the total number of results across all pages.
        ''' </summary>
        ''' <value>
        ''' The total result count, including any person results.
        ''' </value>
        <JsonProperty("totalResults")>
        Friend Property TotalResults As Integer

        ''' <summary>
        ''' Gets or sets the search results on the current page.
        ''' </summary>
        ''' <value>
        ''' The results returned by Seerr, initially an empty list.
        ''' </value>
        <JsonProperty("results")>
        Friend Property Results As New List(Of MediaSearchResult)
    End Class
End Namespace

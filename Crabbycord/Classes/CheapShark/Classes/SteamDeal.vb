Namespace Classes.CheapShark.Classes

    ''' <summary>
    ''' Represents a Steam deal retrieved from the CheapShark API.
    ''' </summary>
    Friend Class SteamDeal

        ''' <summary>
        ''' Gets or sets the title of the game associated with the deal.
        ''' </summary>
        <JsonProperty("title")>
        Friend Property Title As String

        ''' <summary>
        ''' Gets or sets the current sale price of the game.
        ''' </summary>
        <JsonProperty("salePrice")>
        Friend Property SalePrice As String

        ''' <summary>
        ''' Gets or sets the original price of the game before the discount.
        ''' </summary>
        <JsonProperty("normalPrice")>
        Friend Property NormalPrice As String

        ''' <summary>
        ''' Gets or sets the percentage of savings for the deal.
        ''' </summary>
        <JsonProperty("savings")>
        Friend Property Savings As String

        ''' <summary>
        ''' Gets or sets the URL of the thumbnail image for the game.
        ''' </summary>
        <JsonProperty("thumb")>
        Friend Property Thumb As String
    End Class
End Namespace
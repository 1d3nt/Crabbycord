Imports Crabbycord.Classes.CheapShark.Classes

Namespace Classes.CheapShark

    ''' <summary>
    ''' Provides functionality for retrieving Steam deal data from the CheapShark API.
    ''' </summary>
    Friend MustInherit Class SteamApiHandler

        ''' <summary>
        ''' The API endpoint used to retrieve the top Steam deal from CheapShark.
        ''' </summary>
        Private Const ApiUrl As String = "https://www.cheapshark.com/api/1.0/deals?storeID=1&pageSize=1"

        ''' <summary>
        ''' Retrieves the top Steam deal and constructs a <see cref="DiscordEmbedBuilder"/> containing the deal information.
        ''' </summary>
        ''' <returns>
        ''' A <see cref="Task(Of DiscordEmbedBuilder)"/> representing the asynchronous operation.
        ''' The result contains a populated embed if a deal is found; otherwise, <c>Nothing</c>.
        ''' </returns>
        Friend Shared Async Function RetrieveTopDeal() As Task(Of DiscordEmbedBuilder)
            ' Kept exactly as you have it, no parameters passed
            Dim deals = Await FetchDealsFromApi().ConfigureAwait(False)
            If deals Is Nothing OrElse deals.Count = 0 Then Return Nothing
            Dim deal = deals(0)
            Return BuildDealEmbed(deal)
        End Function

        ''' <summary>
        ''' Fetches deals from the CheapShark API with error handling.
        ''' </summary>
        ''' <returns>
        ''' A <see cref="Task(Of List(Of SteamDeal))"/> representing the asynchronous operation.
        ''' </returns>
        Private Shared Async Function FetchDealsFromApi() As Task(Of List(Of SteamDeal))
            Dim resultText As String

            Try
                Using request As New HttpRequestMessage(HttpMethod.Get, ApiUrl)
                    request.Headers.UserAgent.ParseAdd("CrabbycordBot/1.0 (Discord Bot App)")

                    Using response As HttpResponseMessage = Await BotHttpClient.Instance.SendAsync(request).ConfigureAwait(False)
                        response.EnsureSuccessStatusCode()
                        resultText = Await response.Content.ReadAsStringAsync().ConfigureAwait(False)
                    End Using
                End Using
            Catch ex As HttpRequestException
                ErrorUtils.HandleExceptionMessage(
                    "SteamApiHandler",
                    NameOf(FetchDealsFromApi),
                    Nothing,
                    $"HTTP connection failure accessing CheapShark API. URL: {ApiUrl}",
                    ex)
                Return New List(Of SteamDeal)()
            End Try

            Try
                If String.IsNullOrWhiteSpace(resultText) Then
                    Return New List(Of SteamDeal)()
                End If

                Return JsonConvert.DeserializeObject(Of List(Of SteamDeal))(resultText)
            Catch ex As JsonException
                ErrorUtils.HandleExceptionMessage(
                    "SteamApiHandler",
                    NameOf(FetchDealsFromApi),
                    Nothing,
                    "An error occurred while parsing the Steam API JSON data stream into data objects.",
                    ex)
                Return New List(Of SteamDeal)()
            Catch ex As Exception
                ErrorUtils.HandleExceptionMessage(
                    "SteamApiHandler",
                    NameOf(FetchDealsFromApi),
                    Nothing,
                    "An unexpected data mapping failure occurred.",
                    ex)
                Return New List(Of SteamDeal)()
            End Try
        End Function

        ''' <summary>
        ''' Builds a Discord embed for the given deal.
        ''' </summary>
        ''' <param name="deal">The deal to build the embed for.</param>
        ''' <returns>A <see cref="DiscordEmbedBuilder"/> containing the deal information.</returns>
        Private Shared Function BuildDealEmbed(deal As SteamDeal) As DiscordEmbedBuilder
            Dim embed = DiscordEmbedHelper.BuildEmbed(deal.Title, "Data provided by CheapShark")
            embed.WithThumbnail(deal.Thumb)
            DiscordEmbedHelper.AddFieldToEmbed(embed, "Sale Price:", $"${deal.SalePrice}")
            DiscordEmbedHelper.AddFieldToEmbed(embed, "Normal Price:", $"${deal.NormalPrice}")
            DiscordEmbedHelper.AddFieldToEmbed(embed, "Savings:", $"{Math.Round(CDbl(deal.Savings))}% OFF")
            Return embed
        End Function
    End Class
End Namespace

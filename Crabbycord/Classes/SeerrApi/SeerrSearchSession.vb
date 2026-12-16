Namespace Classes.SeerrApi

    ''' <summary>
    ''' Maintains the selected title and cached API pages for one search interaction.
    ''' </summary>
    Friend Class SeerrSearchSession

        ''' <summary>
        ''' The function used to retrieve a page from Seerr.
        ''' </summary>
        Private ReadOnly _fetchPage As Func(Of Integer, Task(Of SeerrSearchResponse))

        ''' <summary>
        ''' The API pages already retrieved for this interaction.
        ''' </summary>
        Private ReadOnly _pages As New Dictionary(Of Integer, SeerrSearchResponse)

        ''' <summary>
        ''' Gets the currently selected results page.
        ''' </summary>
        ''' <value>The page containing the selected title.</value>
        Friend Property CurrentResponse As SeerrSearchResponse

        ''' <summary>
        ''' Gets the selected title's zero-based index within its page.
        ''' </summary>
        ''' <value>The index of the selected film or TV series.</value>
        Friend Property SelectedIndex As Integer

        ''' <summary>
        ''' Gets whether an earlier title or API page can be visited.
        ''' </summary>
        ''' <value>True when backward navigation is possible.</value>
        Friend ReadOnly Property CanGoBack As Boolean
            Get
                Return SelectedIndex > 0 OrElse CurrentResponse.Page > 1
            End Get
        End Property

        ''' <summary>
        ''' Gets whether a later title or API page can be visited.
        ''' </summary>
        ''' <value>True when forward navigation is possible.</value>
        Friend ReadOnly Property CanGoNext As Boolean
            Get
                Return SelectedIndex < CurrentResponse.Results.Count - 1 OrElse CurrentResponse.Page < CurrentResponse.TotalPages
            End Get
        End Property

        ''' <summary>
        ''' Initializes browsing with the first retrieved page.
        ''' </summary>
        ''' <param name="firstPage">The initial filtered search response.</param>
        ''' <param name="fetchPage">The function used to retrieve further pages.</param>
        Friend Sub New(firstPage As SeerrSearchResponse, fetchPage As Func(Of Integer, Task(Of SeerrSearchResponse)))
            CurrentResponse = firstPage
            _fetchPage = fetchPage
            _pages.Add(firstPage.Page, firstPage)
        End Sub

        ''' <summary>
        ''' Moves to an adjacent title, retrieving further pages when necessary.
        ''' </summary>
        ''' <param name="direction">Minus one for Back, or one for Next.</param>
        ''' <param name="expiresAt">The time after which navigation must stop.</param>
        ''' <returns>True if another title was selected; otherwise, false.</returns>
        ''' <remarks>
        ''' Empty film/TV pages are skipped. Failed fetches preserve the previous selection.
        ''' </remarks>
        Friend Async Function MoveAsync(direction As Integer, expiresAt As DateTimeOffset) As Task(Of Boolean)
            If direction <> -1 AndAlso direction <> 1 Then
                Throw New ArgumentOutOfRangeException(NameOf(direction))
            End If
            If DateTimeOffset.UtcNow >= expiresAt Then
                Return False
            End If

            Dim targetIndex As Integer = SelectedIndex + direction
            If targetIndex >= 0 AndAlso targetIndex < CurrentResponse.Results.Count Then
                SelectedIndex = targetIndex
                Return True
            End If

            Dim targetPage As Integer = CurrentResponse.Page + direction
            While targetPage >= 1 AndAlso targetPage <= CurrentResponse.TotalPages
                If DateTimeOffset.UtcNow >= expiresAt Then
                    Return False
                End If

                Dim response As SeerrSearchResponse = Nothing
                If Not _pages.TryGetValue(targetPage, response) Then
                    response = Await _fetchPage(targetPage).ConfigureAwait(False)
                    _pages.Add(targetPage, response)
                End If

                If DateTimeOffset.UtcNow >= expiresAt Then
                    Return False
                End If
                If response.Results.Count > 0 Then
                    CurrentResponse = response
                    SelectedIndex = If(direction = 1, 0, response.Results.Count - 1)
                    Return True
                End If

                targetPage += direction
            End While

            Return False
        End Function
    End Class
End Namespace

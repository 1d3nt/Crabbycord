Namespace Classes.SeerrApi.Classes

    ''' <summary>
    ''' Associates a film with one specific request, including duplicate requests for the same title.
    ''' </summary>
    Friend Class SeerrFilmRequest

        ''' <summary>
        ''' Gets or sets the film returned by Seerr's catalogue search.
        ''' </summary>
        Friend Property Film As MediaSearchResult

        ''' <summary>
        ''' Gets or sets the existing request returned by Seerr.
        ''' </summary>
        Friend Property Request As JObject

        ''' <summary>
        ''' Gets the film title with the release year when known.
        ''' </summary>
        Friend ReadOnly Property DisplayTitle As String
            Get
                Dim title = If(Film.Title, If(Film.OriginalTitle, "Untitled film"))
                If String.IsNullOrWhiteSpace(Film.ReleaseDate) OrElse Film.ReleaseDate.Length < 4 Then
                    Return title
                End If

                Return $"{title} ({Film.ReleaseDate.Substring(0, 4)})"
            End Get
        End Property
    End Class
End Namespace

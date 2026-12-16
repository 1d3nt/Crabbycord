Imports System.Reflection

Namespace Classes.MovieInformation.Classes

    ''' <summary>
    ''' Represents data retrieved from the Open Movie Database (OMDb) API.
    ''' </summary>
    Public Class MovieData

        ''' <summary>
        ''' Represents the cached reflection information of the <see cref="MovieData"/> class properties.
        ''' </summary>
        ''' <remarks>
        ''' This field is shared across all instances of the <see cref="MovieData"/> class to store
        ''' reflection information obtained from <see cref="PropertyInfo"/> objects.
        ''' </remarks>
        Private Shared _propertyInfos As PropertyInfo() = Nothing

        ''' <summary>
        ''' The title of the movie.
        ''' </summary>
        ''' <remarks>Example: "The Shawshank Redemption"</remarks>
        Public Property Title() As String

        ''' <summary>
        ''' The year the movie was released.
        ''' </summary>
        ''' <remarks>Example: "1994"</remarks>
        Public Property Year() As String

        ''' <summary>
        ''' The movie's rating.
        ''' </summary>
        ''' <remarks>Example: "R"</remarks>
        Public Property Rated() As String

        ''' <summary>
        ''' The date the movie was released.
        ''' </summary>
        ''' <remarks>Example: "23 Sep 1994"</remarks>
        Public Property Released() As String

        ''' <summary>
        ''' The duration of the movie.
        ''' </summary>
        ''' <remarks>Example: "142 min"</remarks>
        Public Property Runtime() As String

        ''' <summary>
        ''' The genre(s) of the movie.
        ''' </summary>
        ''' <remarks>Example: "Drama"</remarks>
        Public Property Genre() As String

        ''' <summary>
        ''' The director(s) of the movie.
        ''' </summary>
        ''' <remarks>Example: "Frank Darabont"</remarks>
        Public Property Director() As String

        ''' <summary>
        ''' The writer(s) of the movie.
        ''' </summary>
        ''' <remarks>Example: "Stephen King (short story "Rita Hayworth and Shawshank Redemption"), Frank Darabont (screenplay)"</remarks>
        Public Property Writer() As String

        ''' <summary>
        ''' The actor(s) in the movie.
        ''' </summary>
        ''' <remarks>Example: "Tim Robbins, Morgan Freeman, Bob Gunton, William Sadler"</remarks>
        Public Property Actors() As String

        ''' <summary>
        ''' The plot summary of the movie.
        ''' </summary>
        ''' <remarks>Example: "Two imprisoned men bond over a number of years, finding solace and eventual redemption through acts of common decency."</remarks>
        Public Property Plot() As String

        ''' <summary>
        ''' The language(s) of the movie.
        ''' </summary>
        ''' <remarks>Example: "English"</remarks>
        Public Property Language() As String

        ''' <summary>
        ''' The country where the movie was produced.
        ''' </summary>
        ''' <remarks>Example: "USA"</remarks>
        Public Property Country() As String

        ''' <summary>
        ''' The awards won by the movie.
        ''' </summary>
        ''' <remarks>Example: "Nominated for 7 Oscars. Another 21 wins and 35 nominations."</remarks>
        Public Property Awards() As String

        ''' <summary>
        ''' The URL of the movie's poster.
        ''' </summary>
        ''' <remarks>Example: "https://example.com/poster.jpg"</remarks>
        Public Property Poster() As String

        ''' <summary>
        ''' The ratings received by the movie.
        ''' </summary>
        ''' <remarks>List of ratings from various sources.</remarks>
        Public Property Ratings() As List(Of Rating)

        ''' <summary>
        ''' The Meta score rating of the movie.
        ''' </summary>
        ''' <remarks>Example: "80"</remarks>
        Public Property MetaScore() As String

        ''' <summary>
        ''' The IMDb rating of the movie.
        ''' </summary>
        ''' <remarks>Example: "9.3"</remarks>
        Public Property ImdbRating() As String

        ''' <summary>
        ''' The number of votes on IMDb for the movie.
        ''' </summary>
        ''' <remarks>Example: "2,384,808"</remarks>
        Public Property ImdbVotes() As String

        ''' <summary>
        ''' The IMDb ID of the movie.
        ''' </summary>
        ''' <remarks>Example: "tt0111161"</remarks>
        Public Property ImdbId() As String

        ''' <summary>
        ''' The type of content (e.g., movie, series).
        ''' </summary>
        ''' <remarks>Example: "movie"</remarks>
        Public Property Type() As String

        ''' <summary>
        ''' The release date of the movie on DVD.
        ''' </summary>
        ''' <remarks>Example: "27 Jan 1998"</remarks>
        Public Property Dvd() As String

        ''' <summary>
        ''' The box office earnings of the movie.
        ''' </summary>
        ''' <remarks>Example: "$28,341,469"</remarks>
        Public Property BoxOffice() As String

        ''' <summary>
        ''' The production company of the movie.
        ''' </summary>
        ''' <remarks>Example: "Columbia Pictures"</remarks>
        Public Property Production() As String

        ''' <summary>
        ''' The website of the movie.
        ''' </summary>
        ''' <remarks>Example: "http://www.wbtv.com"</remarks>
        Public Property Website() As String

        ''' <summary>
        ''' The response from the API (e.g., "True" or "False").
        ''' </summary>
        ''' <remarks>Example: "True"</remarks>
        Public Property Response() As String

        ''' <summary>
        ''' Returns a string representation of the current instance by listing all property names and their values.
        ''' </summary>
        ''' <returns>A string representation of the current object.</returns>
        ''' <remarks>
        ''' This method is primarily used for debugging purposes to provide a detailed listing of all property names
        ''' and their corresponding values within the <see cref="MovieData"/> object.
        ''' </remarks>
        Public Overrides Function ToString() As String
            If _propertyInfos Is Nothing Then
                _propertyInfos = [GetType]().GetProperties()
            End If

            Dim sb As New StringBuilder()

            For Each info In _propertyInfos
                Dim value = info.GetValue(Me, Nothing)
                Dim displayValue As String

                If value Is Nothing Then
                    displayValue = "(null)"
                ElseIf String.IsNullOrWhiteSpace(value.ToString()) Then
                    displayValue = "(empty)"
                Else
                    displayValue = value.ToString()
                End If

                sb.AppendLine($"{info.Name}: {displayValue}")
            Next info

            Return sb.ToString()
        End Function
    End Class

    ''' <summary>
    ''' Represents a rating given to a movie by a specific source.
    ''' </summary>
    Public Class Rating

        ''' <summary>
        ''' The source of the rating (e.g., IMDb, Rotten Tomatoes).
        ''' </summary>
        ''' <remarks>Example: "Internet Movie Database"</remarks>
        Public Property Source() As String

        ''' <summary>
        ''' The value of the rating given by the source.
        ''' </summary>
        ''' <remarks>Example: "9.3/10"</remarks>
        Public Property Value() As String
    End Class
End Namespace

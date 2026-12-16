Namespace Classes.Utilities

    ''' <summary>
    ''' Responsible for deserializing JSON responses into specified types.
    ''' </summary>
    Friend MustInherit Class JsonResponseDeserializer

        ''' <summary>
        ''' Deserializes a JSON response into an object of the specified type.
        ''' </summary>
        ''' <typeparam name="T">The type of object to deserialize into.</typeparam>
        ''' <param name="jsonResponse">The JSON response from the API.</param>
        ''' <returns>
        ''' An object of type <typeparamref name="T"/> representing the deserialized JSON response, 
        ''' or throws an exception if the deserialization fails.
        ''' </returns>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="jsonResponse"/> is null.</exception>
        ''' <exception cref="ArgumentException">Thrown when <paramref name="jsonResponse"/> is empty.</exception>
        ''' <exception cref="JsonException">Thrown when deserialization fails due to invalid JSON.</exception>
        Friend Shared Function DeserializeResponse(Of T)(jsonResponse As String) As T
            ValidateJsonResponse(jsonResponse)
            Try
                Return JsonConvert.DeserializeObject(Of T)(jsonResponse)
            Catch ex As JsonException
                Throw New JsonException("Deserialization failed due to invalid JSON.", ex)
            End Try
        End Function

        ''' <summary>
        ''' Validates the JSON response to ensure it is not null or empty.
        ''' </summary>
        ''' <param name="jsonResponse">The JSON response to validate.</param>
        ''' <exception cref="ArgumentNullException">Thrown when <paramref name="jsonResponse"/> is null.</exception>
        ''' <exception cref="ArgumentException">Thrown when <paramref name="jsonResponse"/> is empty.</exception>
        Private Shared Sub ValidateJsonResponse(jsonResponse As String)
            If jsonResponse Is Nothing Then
                Throw New ArgumentNullException(NameOf(jsonResponse), "JSON response cannot be null.")
            End If
            If String.IsNullOrWhiteSpace(jsonResponse) Then
                Throw New ArgumentException("JSON response cannot be empty or whitespace.", NameOf(jsonResponse))
            End If
        End Sub
    End Class
End Namespace

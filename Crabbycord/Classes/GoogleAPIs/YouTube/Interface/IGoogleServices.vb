Namespace Classes.GoogleAPIs.YouTube.Interface

    ''' <summary>
    ''' Interface for accessing Google services, such as YouTube.
    ''' This interface is marked with <b>UsedImplicitly</b>  to indicate that it is used implicitly, 
    ''' even though it may not be directly referenced in the code.
    ''' </summary>
    ''' <remarks>
    ''' Implementations of this interface, such as <see cref="GoogleServices"/>, use this contract to provide 
    ''' functionality for interacting with the YouTube Data API.
    ''' </remarks>
    Friend Interface IGoogleServices

        ''' <summary>
        ''' Executes a search query on YouTube.
        ''' </summary>
        ''' <param name="query">The search query string.</param>
        ''' <returns>A task representing the asynchronous operation that returns a collection of search results matching the query.</returns>
        ''' <remarks>
        ''' This method performs a search on YouTube based on the provided query string. 
        ''' For more details, refer to the YouTube Data API documentation: <see href="https://developers.google.com/youtube/v3/docs/search">Search Documentation</see>.
        ''' </remarks>
        <UsedImplicitly>
        Function ExecuteSearch(query As String) As Task(Of  Data.SearchListResponse)

        ''' <summary>
        ''' Initializes and constructs a new YouTube service.
        ''' </summary>
        ''' <returns>The initialized YouTube service.</returns>
        ''' <remarks>
        ''' This method creates and initializes an instance of the <see cref="YouTubeService"/>. It sets up the service with necessary configuration 
        ''' such as API key and application name.
        ''' </remarks>
        <UsedImplicitly>
        Function InitializeService() As YouTubeService
    End Interface
End Namespace

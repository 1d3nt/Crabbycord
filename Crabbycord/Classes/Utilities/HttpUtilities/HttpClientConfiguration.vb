Imports System.Net.Http.Headers

Namespace Classes.Utilities.HttpUtilities

    ''' <summary>
    ''' Configures the HttpClient with necessary headers.
    ''' </summary>
    Friend Class HttpClientConfiguration

        ''' <summary>
        ''' A constant string representing a common user-agent header for web scraping or testing.
        ''' </summary>
        Private Const UserAgent As String = "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:128.0) Gecko/20100101 Firefox/128.0"

        ''' <summary>
        ''' Configures the HttpClient with the necessary headers.
        ''' </summary>
        ''' <param name="httpClient">The HttpClient to configure.</param>
        Friend Shared Sub Configure(httpClient As HttpClient)
            httpClient.DefaultRequestHeaders.Accept.Clear()
            httpClient.DefaultRequestHeaders.Accept.Add(New MediaTypeWithQualityHeaderValue("application/x-www-form-urlencoded"))
            httpClient.DefaultRequestHeaders.UserAgent.Clear()
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd(UserAgent)
        End Sub
    End Class
End Namespace

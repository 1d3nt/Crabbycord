Namespace Classes.CuttlyApi.Classes

    ''' <summary>
    ''' Represents the possible statuses returned by the Cutt.ly API.
    ''' </summary>
    Friend Enum CuttlyStatus
        ''' <summary>
        ''' The shortened link comes from the domain that shortens the link, i.e. the link has already been shortened.
        ''' </summary>
        SuccessFromShorteningDomain = 1

        ''' <summary>
        ''' The entered link is not a valid URL.
        ''' </summary>
        InvalidUrl = 2

        ''' <summary>
        ''' The preferred link name is already taken.
        ''' </summary>
        NameAlreadyTaken = 3

        ''' <summary>
        ''' Invalid API key.
        ''' </summary>
        InvalidApiKey = 4

        ''' <summary>
        ''' The link has not passed the validation. Includes invalid characters.
        ''' </summary>
        InvalidCharacters = 5

        ''' <summary>
        ''' The link provided is from a blocked domain.
        ''' </summary>
        BlockedDomain = 6

        ''' <summary>
        ''' OK - the link has been shortened.
        ''' </summary>
        Success = 7

        ''' <summary>
        ''' The user has reached the monthly link limit.
        ''' </summary>
        MonthlyLimitReached = 8

        ''' <summary>
        ''' Represents an unknown status.
        ''' </summary>
        Unknown = 9
    End Enum
End Namespace

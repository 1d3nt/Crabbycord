Imports Crabbycord.Classes.BotOutput.TellServiceHandler.Classes

Namespace Classes.BotOutput.TellServiceHandler

    ''' <summary>
    ''' Handles operations related to storing and retrieving "tell" messages in the SQLite database.
    ''' </summary>
    Friend Class TellMessageStorageService
        Implements IDisposable

        ''' <summary>
        ''' Indicates whether the object has been disposed.
        ''' </summary>
        Private _isDisposed As Boolean

        ''' <summary>
        ''' The tell user command message pattern.
        ''' </summary>
        Private Const TellUserMessagePattern As String = "([0-9]{18})\> ?(.*)"

        ''' <summary>
        ''' The compiled regex for the tell user message pattern with options compiled and ignore case.
        ''' </summary>
        Private Shared ReadOnly TellUserMessageMatch As New Regex(TellUserMessagePattern, RegexOptions.IgnoreCase Or RegexOptions.Compiled)

        ''' <summary>
        ''' Represents the connection string used for the SQLite database.
        ''' </summary>
        Private Shared ReadOnly ConnectionString As String = $"Data Source={GetDatabaseTellMessagesPath()};Version=3;"

        ''' <summary>
        ''' Represents the Discord interaction data associated with this instance.
        ''' </summary>
        Private ReadOnly _discordInteractionData As DiscordInteractionData

        ''' <summary>
        ''' Initializes a new instance of the <see cref="TellMessageStorageService"/> class.
        ''' </summary>
        ''' <param name="interactionData">The Discord interaction data to be associated with this instance.</param>
        Public Sub New(interactionData As DiscordInteractionData)
            _discordInteractionData = interactionData
        End Sub

        ''' <summary>
        ''' Asynchronously inserts a "tell" message into the database.
        ''' </summary>
        ''' <returns>
        ''' A task that represents the asynchronous operation.
        ''' </returns>
        ''' <remarks>
        ''' This method first checks if the database exists. If it does, it creates a new TellMessageData object with the necessary information,
        ''' inserts the message into the database, and finally sends a confirmation message to the Discord channel.
        ''' </remarks>
        Friend Async Function InsertMessageIntoDatabase() As Task
            Dim success = Await CheckDatabaseExistenceAsync()
            If success Then
                Dim messageData = Await CreateMessageData()
                If messageData IsNot Nothing Then
                    Await InsertMessageAsync(messageData)
                    Await SendConfirmationMessage()
                Else
                    Const errorMessage = "Error: Could not create message data."
                    Dim discordChannel = _discordInteractionData.Channel
                    Await MessageSender.SendMessageToChannelAsync("TellMessageStorageService", discordChannel, errorMessage )
                End If
            End If
        End Function

        ''' <summary>
        ''' Extracts the user message from the given message string.
        ''' </summary>
        ''' <param name="message">The message string to extract the user message from.</param>
        ''' <returns>The extracted user message.</returns>
        Private Shared Function ExtractUserMessage(message As String) As Match
            Return TellUserMessageMatch.Match(message)
        End Function

        ''' <summary>
        ''' Extracts the member ID from the given user message.
        ''' </summary>
        ''' <param name="userMessage">The user message to extract the member ID from.</param>
        ''' <returns>The extracted member ID, or Nothing if the member ID could not be parsed.</returns>
        Private Shared Function ExtractMemberId(userMessage As Match) As ULong?
            Dim memberIdString = userMessage.Groups(1).Value
            Dim memberId As ULong
            If ULong.TryParse(memberIdString, memberId) Then
                Return memberId
            End If
            Return Nothing
        End Function

        ''' <summary>
        ''' Creates a new TellMessageData object with the necessary information.
        ''' </summary>
        ''' <returns>
        ''' A TellMessageData object with the necessary information for inserting a message into the database, or Nothing if the member ID could not be parsed.
        ''' </returns>
        ''' <remarks>
        ''' This method uses the _discordInteractionData member to populate the properties of the TellMessageData object.
        ''' </remarks>
        Private Async Function CreateMessageData() As Task(Of TellMessageData)
            Dim message = _discordInteractionData.Message
            Dim userMessage = ExtractUserMessage(message)
            Dim memberId = ExtractMemberId(userMessage)
            If memberId.HasValue Then
                Dim discordMember = Await BotInstance.GetDiscordMemberAsync(memberId.Value)
                Return CreateTellMessageData(discordMember, userMessage)
            End If
            Return Nothing
        End Function

        ''' <summary>
        ''' Creates a new TellMessageData object with the necessary information.
        ''' </summary>
        ''' <param name="discordMember">The Discord member to use for creating the TellMessageData object.</param>
        ''' <param name="userMessage">The user message to use for creating the TellMessageData object.</param>
        ''' <returns>A new TellMessageData object with the necessary information.</returns>
        Private Function CreateTellMessageData(discordMember As DiscordMember, userMessage As Match) As TellMessageData
            Return New TellMessageData With {
                .Username = discordMember.Username,
                .UserId = discordMember.Id,
                .RequestDisplayName = _discordInteractionData.Member.DisplayName,
                .RequestUserId = _discordInteractionData.Member.Id,
                .Message = GetMessageContent(userMessage.Groups(2).Value),
                .Date = Date.Now.ToString("dd MMM yyyy HH:mm")
            }
        End Function

        ''' <summary>
        ''' Asynchronously sends a confirmation message to the Discord channel.
        ''' </summary>
        ''' <returns>
        ''' A task that represents the asynchronous operation of sending a message.
        ''' </returns>
        ''' <remarks>
        ''' This method constructs a confirmation message and sends it to the Discord channel associated with the _discordInteractionData member.
        ''' </remarks>
        Private Async Function SendConfirmationMessage() As Task
            Dim confirmationMessage As String = $"Ok {_discordInteractionData.Member.Mention}..."
            Dim discordChannel = _discordInteractionData.Channel
            Await MessageSender.SendMessageToChannelAsync("TellMessageStorageService", discordChannel, confirmationMessage )
        End Function

        ''' <summary>
        ''' Inserts a "tell" message into the database.
        ''' </summary>
        ''' <param name="message">The message to insert into the database.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Private Shared Async Function InsertMessageAsync(message As TellMessageData) As Task
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync()

                    Const commandText = "INSERT INTO TellMessages (Username, UserId, RequestDisplayName, RequestUserId, Message, Date) VALUES (@Username, @UserId, @RequestDisplayName, @RequestUserId, @Message, @Date)"
                    Using command As New SQLiteCommand(commandText, connection)
                        command.Parameters.AddWithValue("@Username", message.Username)
                        command.Parameters.AddWithValue("@UserId", message.UserId)
                        command.Parameters.AddWithValue("@RequestDisplayName", message.RequestDisplayName)
                        command.Parameters.AddWithValue("@RequestUserId", message.RequestUserId)
                        command.Parameters.AddWithValue("@Message", message.Message)
                        command.Parameters.AddWithValue("@Date", message.Date)

                        Await command.ExecuteNonQueryAsync()
                        Await connection.CloseAsync()
                    End Using
                End Using
            Catch ex As Exception
                Console.WriteLine($"Error inserting message: {ex.Message}")
            End Try
        End Function

        ''' <summary>
        ''' Checks if the database file exists. If not, creates the database.
        ''' </summary>
        ''' <returns>True if the database exists or was successfully created; otherwise, false.</returns>
        Private Shared Async Function CheckDatabaseExistenceAsync() As Task(Of Boolean)
            If Not File.Exists(GetDatabaseTellMessagesPath()) Then
                Dim success As Boolean = Await CreateDatabaseAsync()

                If Not success Then
                    Throw New Exception("Failed to create database.")
                End If
            End If

            Return True
        End Function

        ''' <summary>
        ''' Creates the database and the necessary table if they do not exist.
        ''' </summary>
        ''' <returns>True if the database and table were successfully created; otherwise, false.</returns>
        Private Shared Async Function CreateDatabaseAsync() As Task(Of Boolean)
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync()

                    Using command As New SQLiteCommand(connection)
                        command.CommandText = "CREATE TABLE IF NOT EXISTS TellMessages (Username TEXT, UserId TEXT, RequestDisplayName TEXT, RequestUserId TEXT, Message TEXT, Date TEXT)"
                        Await command.ExecuteNonQueryAsync()
                    End Using

                    Await connection.CloseAsync()
                End Using

                Return True
            Catch ex As Exception
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Checks the message content and returns a formatted message or a friendly note.
        ''' </summary>
        ''' <param name="messageContent">The content of the user message.</param>
        ''' <returns>A formatted message or a note indicating attachments are not supported.</returns>
        Private Shared Function GetMessageContent(messageContent As String) As String
            If String.IsNullOrEmpty(messageContent) Then
                Return "It seems like this was likely an attachment, and attachments are not supported."
            Else
                Return messageContent
            End If
        End Function

#Region " IDisposable "
        ''' <summary>
        ''' Releases all resources used by the object.
        ''' </summary>
        ''' <param name="disposing">
        ''' <b>true</b> to release both managed and unmanaged resources; <b>false</b> to release only unmanaged resources.
        ''' </param>
        Private Sub Dispose(disposing As Boolean)
            If Not _isDisposed Then
                If disposing Then
                    GC.Collect()
                    GC.WaitForPendingFinalizers()
                End If
            End If

            _isDisposed = True
        End Sub

        ''' <summary>
        ''' Releases all resources used by the object.
        ''' </summary>
        ''' <remarks>
        ''' This method should be called when the object is no longer needed.
        ''' </remarks>
        Public Sub Dispose() Implements IDisposable.Dispose
            Dispose(True)
        End Sub
    End Class
#End Region ' IDisposable 

End Namespace

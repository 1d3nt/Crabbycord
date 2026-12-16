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
        ''' The tell user or role command message pattern.
        ''' Group 1: The Target ID (User or Role)
        ''' Group 2: The Message payload
        ''' </summary>
        Private Const TellUserMessagePattern As String = "(?:<@!?[&]?([0-9]{17,20})>)\s*(.*)"

        ''' <summary>
        ''' Represents the connection string used for the SQLite database.
        ''' </summary>
        Private Shared ReadOnly ConnectionString As String = $"Data Source={GetDatabaseTellMessagesPath()};Version=3;"

        ''' <summary>
        ''' Represents the Discord interaction data associated with this instance.
        ''' </summary>
        Private ReadOnly _discordInteractionData As BotInteractionContext

        ''' <summary>
        ''' Initializes a new instance of the <see cref="TellMessageStorageService"/> class.
        ''' </summary>
        ''' <param name="interactionData">The Discord interaction data to be associated with this instance.</param>
        Public Sub New(interactionData As BotInteractionContext)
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
            Dim success = Await CheckDatabaseExistenceAsync().ConfigureAwait(False)
            If success Then
                Dim messageData = Await CreateMessageData().ConfigureAwait(False)
                If messageData IsNot Nothing Then
                    Await InsertMessageAsync(messageData).ConfigureAwait(False)
                    Await SendConfirmationMessage().ConfigureAwait(False)
                Else
                    Const errorMessage = "Error: Could not create message data."
                    Dim discordChannel = _discordInteractionData.Channel
                    Await MessageSender.SendMessageToChannelAsync("TellMessageStorageService", discordChannel, errorMessage ).ConfigureAwait(False)
                End If
            End If
        End Function

        ''' <summary>
        ''' Extracts the user message from the given message string.
        ''' </summary>
        ''' <param name="message">The message string to extract the user message from.</param>
        ''' <returns>The extracted user message.</returns>
        Private Shared Function ExtractUserMessage(message As String) As Match
            Return Instance.GetRegex(TellUserMessagePattern, RegexOptions.IgnoreCase).Match(message)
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
        ''' Creates a new TellMessageData object with the necessary information by attempting to resolve the target ID as a member or a role.
        ''' </summary>
        ''' <returns>
        ''' A TellMessageData object with the necessary information for inserting a message into the database, or Nothing if the target ID could not be parsed or found.
        ''' </returns>
        ''' <remarks>
        ''' This method uses the _discordInteractionData member to populate the properties of the TellMessageData object.
        ''' </remarks>
        Private Async Function CreateMessageData() As Task(Of TellMessageData)
            Dim message = _discordInteractionData.Message
            Dim userMessage = ExtractUserMessage(message)
            Dim targetId = ExtractMemberId(userMessage)

            If targetId.HasValue Then
                Dim guild = _discordInteractionData.Channel.Guild
                Dim rawMessageText = GetMessageContent(userMessage.Groups(2).Value)

                ' 1. Try resolving as a Discord Member
                Try
                    Dim discordMember = Await guild.GetMemberAsync(targetId.Value).ConfigureAwait(False)
                    If discordMember IsNot Nothing Then
                        Return CreateTellMessageData(discordMember.Username, discordMember.Id, rawMessageText)
                    End If
                Catch
                    ' Fall through if member lookup fails
                End Try

                ' 2. Try resolving as a Discord Role
                Dim discordRole = guild.GetRole(targetId.Value)
                If discordRole IsNot Nothing Then
                    Return CreateTellMessageData(discordRole.Name, discordRole.Id, rawMessageText)
                End If
            End If

            Return Nothing
        End Function

        ''' <summary>
        ''' Creates a new TellMessageData object with the necessary information.
        ''' </summary>
        ''' <param name="targetName">The username or role name to use for creating the TellMessageData object.</param>
        ''' <param name="targetId">The user ID or role ID to use for creating the TellMessageData object.</param>
        ''' <param name="messageContent">The message content to store.</param>
        ''' <returns>A new TellMessageData object with the necessary information.</returns>
        Private Function CreateTellMessageData(targetName As String, targetId As ULong, messageContent As String) As TellMessageData
            Return New TellMessageData With {
                .Username = targetName,
                .UserId = targetId,
                .RequestDisplayName = _discordInteractionData.Member.DisplayName,
                .RequestUserId = _discordInteractionData.Member.Id,
                .Message = messageContent,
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
            Await MessageSender.SendMessageToChannelAsync("TellMessageStorageService", discordChannel, confirmationMessage ).ConfigureAwait(False)
        End Function

        ''' <summary>
        ''' Inserts a "tell" message into the database.
        ''' </summary>
        ''' <param name="message">The message to insert into the database.</param>
        ''' <returns>A task representing the asynchronous operation.</returns>
        Private Shared Async Function InsertMessageAsync(message As TellMessageData) As Task
            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Const commandText = "INSERT INTO TellMessages (Username, UserId, RequestDisplayName, RequestUserId, Message, Date) VALUES (@Username, @UserId, @RequestDisplayName, @RequestUserId, @Message, @Date)"
                    Using command As New SQLiteCommand(commandText, connection)
                        command.Parameters.AddWithValue("@Username", message.Username)
                        command.Parameters.AddWithValue("@UserId", message.UserId)
                        command.Parameters.AddWithValue("@RequestDisplayName", message.RequestDisplayName)
                        command.Parameters.AddWithValue("@RequestUserId", message.RequestUserId)
                        command.Parameters.AddWithValue("@Message", message.Message)
                        command.Parameters.AddWithValue("@Date", message.Date)

                        Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                        Await connection.CloseAsync().ConfigureAwait(False)
                    End Using
                End Using
            Catch ex As Exception
                Logger.WriteErrorToConsole("Message insertion failure", ex)
            End Try
        End Function

        ''' <summary>
        ''' Checks if the database file exists. If not, creates the database.
        ''' </summary>
        ''' <returns>True if the database exists or was successfully created; otherwise, false.</returns>
        Private Shared Async Function CheckDatabaseExistenceAsync() As Task(Of Boolean)
            If Not File.Exists(GetDatabaseTellMessagesPath()) Then
                Dim success As Boolean = Await CreateDatabaseAsync().ConfigureAwait(False)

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
                    Await connection.OpenAsync().ConfigureAwait(False)

                    Using command As New SQLiteCommand(connection)
                        command.CommandText = "CREATE TABLE IF NOT EXISTS TellMessages (Username TEXT, UserId TEXT, RequestDisplayName TEXT, RequestUserId TEXT, Message TEXT, Date TEXT)"
                        Await command.ExecuteNonQueryAsync().ConfigureAwait(False)
                    End Using

                    Await connection.CloseAsync().ConfigureAwait(False)
                End Using

                Return True
            Catch ex As Exception
                Logger.WriteErrorToConsole("Database creation failure", ex)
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
                    ' Managed resources can be cleaned up here if needed.
                    ' SQLite objects are safely managed by their matching "Using" blocks.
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

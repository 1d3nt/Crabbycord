Imports Crabbycord.Classes.BotOutput.DiscordLinkHandlers.YouTubeLinkManagement.Classes

Namespace Classes.BotOutput.DiscordLinkHandlers.YouTubeLinkManagement

    ''' <summary>
    ''' Handles operations related to storing and retrieving YouTube links in the database.
    ''' </summary>
    Friend Class YouTubeLinkDatabaseHandler
        Implements IDisposable

        ''' <summary>
        ''' Indicates whether the object has been disposed.
        ''' </summary>
        Private _isDisposed As Boolean

        ''' <summary>
        ''' Represents the connection string used for the SQLite database.
        ''' </summary>
        Private Shared ReadOnly ConnectionString As String = $"Data Source={GetDatabaseYouTubeLinksPath};Version=3;"

        ''' <summary>
        ''' The <see cref="DiscordInteractionData"/> instance used by this class.
        ''' </summary>
        Private ReadOnly _interactionData As DiscordInteractionData

        ''' <summary>
        ''' The <see cref="YouTubeLinkRecord"/> instance used by this class.
        ''' </summary>
        Private ReadOnly _youTubeLinkRecord As YouTubeLinkRecord

        ''' <summary>
        ''' The instance of MessageHandler used for generating messages.
        ''' </summary>
        Private ReadOnly _messageHandler As MessageHandler

        ''' <summary>
        ''' Initializes a new instance of the <see cref="YouTubeLinkDatabaseHandler"/> class.
        ''' </summary>
        ''' <param name="youtubeLinkRecord">An instance of the <see cref="YouTubeLinkRecord"/> class.</param>
        ''' <param name="interactionData">An instance of <see cref="DiscordInteractionData"/> containing the member, channel, and message involved in the interaction.</param>
        Public Sub New(youTubeLinkRecord As YouTubeLinkRecord, interactionData As DiscordInteractionData)
            _youTubeLinkRecord = youTubeLinkRecord
            _interactionData = interactionData
            _messageHandler = New MessageHandler(_interactionData.Channel)
        End Sub

        ''' <summary>
        ''' Inserts a message into the database if it does not already exist.
        ''' </summary>
        ''' <remarks>
        ''' This method first checks if the database exists. If it does, it proceeds to insert the message into the database only if it is not already present.
        ''' </remarks>
        Friend Async Function InsertMessageIfNotExistsAsync() As Task
            Dim success = Await CheckDatabaseExistenceAsync()

            If success Then
                Dim record = Await CheckLinkExistsAsync()
                If record Is Nothing Then
                    Await HandleNewMessageInsertionAsync()
                Else
                    Await HandleRepeatedMessageAsync(record)
                End If
            End If
        End Function

        ''' <summary>
        ''' Handles the insertion of a new message into the database and performs additional checks.
        ''' </summary>
        ''' <remarks>
        ''' This method ensures that the YouTube URL is always inserted into the database, regardless of whether a response 
        ''' message is sent to the channel. The logic may feel flawed because the second condition 
        ''' (<see cref="String.Contains"/>) is evaluated even when <c>uploadTimeMessage</c> is empty. However, this is intentional, 
        ''' as the database insertion must occur in all cases. 
        ''' 
        ''' To improve clarity:
        ''' - Consider separating the logic for sending messages and inserting URLs into distinct methods.
        ''' - Clearly document the dependency on <c>uploadTimeMessage</c> for sending responses, while ensuring database insertion is unconditional.
        ''' </remarks>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        Private Async Function HandleNewMessageInsertionAsync() As Task
            Dim interactionData = _interactionData
            Dim videoId = _youTubeLinkRecord.VideoId
            Dim uploadTimeMessage As String = Await _messageHandler.GenerateUploadTimeMessageAsync(videoId, interactionData.Member)
            If Not String.IsNullOrEmpty(uploadTimeMessage) Then
                Await MessageSender.SendMessageToChannelAsync("YouTubeLinkDatabaseHandler", _interactionData.Channel, String.Format(uploadTimeMessage, interactionData.Member.DisplayName))
            Else
                Dim debugChannel = BotInstance.GetDebugTextChannel()
                Await MessageSender.SendMessageToChannelAsync("YouTubeLinkDatabaseHandler", debugChannel, $"We are still capturing every video ID temporarily, even though not outputting to the main channel: {videoId}")
            End If
            If Not uploadTimeMessage.Contains(String.Format(MessageHandler.FriendlyChannelErrorMessageFormatValue, videoId)) Then
                Await InsertLinkAsync()
            End If
        End Function

        ''' <summary>
        ''' Handles cases where the message is already present in the database.
        ''' </summary>
        ''' <param name="record">The record that was found to already exist in the database.</param>
        ''' <returns>A Task representing the asynchronous operation.</returns>
        Private Async Function HandleRepeatedMessageAsync(record As YouTubeLinkRecord) As Task
            Dim member = _interactionData.Member
            If record.Username.Equals(member.Username, StringComparison.OrdinalIgnoreCase) Then
                Await _messageHandler.HandleOwnerRepostAsync(member, record)
            Else
                Await _messageHandler.HandleNonOwnerRepostAsync(member, record)
            End If
        End Function

        ''' <summary>
        ''' Inserts the YouTube link represented by the global <see cref="_youtubeLinkRecord"/> into the database.
        ''' </summary>
        ''' <remarks>
        ''' This method adds a new record to the <see cref="YouTubeLinkRecord"/> table in the database. 
        ''' It uses the link details from the global <see cref="_youtubeLinkRecord"/> to populate the new record.
        ''' </remarks>
        Private Async Function InsertLinkAsync() As Task(Of Boolean)
            Const insertSql = "INSERT INTO YouTubeLinks (Username, Channel, Link, VideoId, Date, PreviousDiscordMessageUrl) VALUES (@Username, @Channel, @Link, @VideoId, @Date, @PreviousDiscordMessageUrl)"

            Dim record As YouTubeLinkRecord = _youTubeLinkRecord

            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync()

                    Using command As New SQLiteCommand(insertSql, connection)
                        command.Parameters.AddWithValue("@Username", record.Username)
                        command.Parameters.AddWithValue("@Channel", record.Channel)
                        command.Parameters.AddWithValue("@Link", record.Link)
                        command.Parameters.AddWithValue("@VideoId", record.VideoId)
                        command.Parameters.AddWithValue("@Date", record.DatePosted)
                        command.Parameters.AddWithValue("@PreviousDiscordMessageUrl", record.PreviousDiscordMessageUrl)

                        Await command.ExecuteNonQueryAsync()
                    End Using
                End Using

                Return True
            Catch ex As Exception
                Debug.WriteLine($"Error inserting link into database: {ex.Message}")
                Return False
            End Try
        End Function

        ''' <summary>
        ''' Checks if the YouTube link represented by the global <see cref="_youtubeLinkRecord"/> already exists in the database.
        ''' </summary>
        ''' <returns>
        ''' A task that represents the asynchronous operation. The task result contains an instance of <see cref="YouTubeLinkRecord"/> if the VideoId exists in the database; otherwise, <b>null</b>.
        ''' </returns>
        ''' <remarks>
        ''' This method queries the database to determine if the YouTube VideoId stored in <see cref="_youtubeLinkRecord"/> is already present.
        ''' It retrieves the entire record if found.
        ''' </remarks>
        Private Async Function CheckLinkExistsAsync() As Task(Of YouTubeLinkRecord)
            Const selectSql = "SELECT Username, Channel, Link, VideoId, Date, PreviousDiscordMessageUrl FROM YouTubeLinks WHERE VideoId = @VideoId"

            Try
                Using connection As New SQLiteConnection(ConnectionString)
                    Await connection.OpenAsync()

                    Using command As New SQLiteCommand(selectSql, connection)
                        command.Parameters.AddWithValue("@VideoId", _youTubeLinkRecord.VideoId)

                        Using reader = Await command.ExecuteReaderAsync()
                            If Await reader.ReadAsync() Then
                                Dim record As New YouTubeLinkRecord() With {
                                            .Username = reader("Username").ToString(),
                                            .Channel = reader("Channel").ToString(),
                                            .Link = reader("Link").ToString(),
                                            .VideoId = reader("VideoId").ToString(),
                                            .DatePosted = reader("Date").ToString(),
                                            .PreviousDiscordMessageUrl = reader("PreviousDiscordMessageUrl").ToString()
                                        }
                                Return record
                            End If
                        End Using
                    End Using
                End Using

                Return Nothing
            Catch ex As Exception
                Debug.WriteLine($"Error checking if VideoId exists: {ex.Message}")
                Return Nothing
            End Try
        End Function

        ''' <summary>
        ''' Checks if the database file exists.
        ''' </summary>
        ''' <returns>
        ''' A task that represents the asynchronous operation. The task result contains <b>true</b> if the database file exists; otherwise, <b>false</b>.
        ''' </returns>
        ''' <remarks>
        ''' This method is used to determine whether the database file is present before performing any database operations.
        ''' </remarks>
        Private Shared Async Function CheckDatabaseExistenceAsync() As Task(Of Boolean)
            If Not File.Exists(GetDatabaseYouTubeLinksPath()) Then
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
                        command.CommandText = "CREATE TABLE IF NOT EXISTS YouTubeLinks (Username TEXT, Channel TEXT, Link TEXT, VideoId TEXT, Date TEXT, PreviousDiscordMessageUrl TEXT)"
                        Await command.ExecuteNonQueryAsync()
                    End Using

                    Await connection.CloseAsync()
                End Using

                Return True
            Catch ex As Exception
                Debug.WriteLine($"Error creating database: {ex.Message}")
                Return False
            End Try
        End Function

#Region " IDisposable "

        ''' <summary>
        ''' Releases all resources used by the current object.
        ''' </summary>
        Public Sub Dispose() Implements IDisposable.Dispose
            Dispose(True)
            GC.SuppressFinalize(Me)
        End Sub

        ''' <summary>
        ''' Disposes the managed resources.
        ''' </summary>
        ''' <param name="disposing">A boolean value indicating whether to dispose managed resources.</param>
        Private Sub Dispose(disposing As Boolean)
            If disposing AndAlso Not _isDisposed Then
                _isDisposed = True
            End If
        End Sub
    End Class
#End Region ' IDisposable

End Namespace

Imports System.IO
Imports System.Linq
Imports System.Threading
Imports DSharpPlus.EventArgs
Imports DSharpPlus.Entities

Namespace Classes.BotResponses

    ''' <summary>
    ''' Provides functionality to manage emoji interactions for users.
    ''' </summary>
    Friend MustInherit Class EmojiUserManager

        ''' <summary>
        ''' Checks to see if there is a saved emoji for the user.
        ''' </summary>
        ''' <param name="e">Represents arguments for MessageCreateEventArgs event.</param>
        Friend Shared Sub CheckEmojiUser(e As MessageCreateEventArgs)
            Dim filePath As String = GetEmojiUserMessageData

            If Not File.Exists(filePath) Then
                Exit Sub
            End If

            Dim authorId = e.Author.Id
            Dim member = BotInstance.GetDiscordMemberAsync(authorId)

            Dim q = File.ReadAllLines(filePath)
            Dim message = q.Where(Function(n) n.StartsWith(CStr(member.Id))).FirstOrDefault()
            Dim removed = q.Where(Function(n) Not n.StartsWith(CStr(member.Id)))

            File.WriteAllLines(filePath, removed)

            If message IsNot Nothing Then
                Dim query = message.Split(SeparatorValue, StringSplitOptions.RemoveEmptyEntries)
                Dim output = $"Reaction Add: [|<@{query(2)}>|] [{query(3)}] {e.Message.Author.Username}: {e.Message.Content}"
                Dim chars = query(3).ToCharArray()

                For Each c In chars
                    Dim emojis As String

                    If c = " " Then
                        emojis = ":star:"
                    Else
                        emojis = $":regional_indicator_{c}:"
                    End If

                    e.Message.CreateReactionAsync(DiscordEmoji.FromName(BotInstance.MClient, emojis))
                    Thread.Sleep(750)
                Next

               BotInstance.SendDebugMessage(output)
            End If
        End Sub
    End Class
End Namespace
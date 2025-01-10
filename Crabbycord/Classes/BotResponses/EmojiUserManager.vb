Namespace Classes.BotResponses

    ''' <summary>
    '''     <copyright file="EmojiUserManager.vb" company="SimpleCoders">
    '''          Copyright (c) Simple Coders. All rights reserved.  
    '''     </copyright>                                                                
    ''' </summary>
    Friend Class EmojiUserManager

        ''' <summary>
        ''' Checks to see if there is a saved emoji for the user.
        ''' </summary>
        ''' <param name="e">Represents arguments for MessageCreateEventArgs event.</param>
        Friend Shared Sub CheckEmojiUser(e As MessageCreateEventArgs)
            Dim authorId = e.Author.Id
            Dim member = BotInstance.GetDiscordMemberAsync(authorId)

            Dim q = File.ReadAllLines(GetEmojiUserMessageData)
            Dim message = q.Where(Function(n) n.StartsWith(CStr(member.Id))).FirstOrDefault()
            Dim removed = q.Where(Function(n) Not n.StartsWith(CStr(member.Id)))

            File.WriteAllLines(GetEmojiUserMessageData, removed)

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
                    Threading.Thread.Sleep(750)
                Next

               BotInstance.SendDebugMessage(output)
            End If
        End Sub
    End Class
End Namespace

' TODO: only allow one queued item per user!


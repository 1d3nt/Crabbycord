Imports Crabbycord.Classes.BotOutput.RepostedLinksService.Classes

Namespace Classes.BotOutput.RepostedLinksService

    ''' <summary>
    ''' Service class responsible for populating reposted links information and generating images.
    ''' </summary>
    Friend Class YouTubeRepostedLinksService

        ''' <summary>
        ''' Retrieves a list of Discord member details that have reposted YouTube URLs.
        ''' </summary>
        ''' <returns>A list of <see cref="RepostedLinkInfo"/>.</returns>
        ''' <remarks>
        ''' Resharper suggests marking this method as static to improve performance and promote statelessness. 
        ''' However, the method relies on instance-specific state or behavior related to commands, so it remains 
        ''' non-static to maintain functionality within the intended context.
        ''' </remarks>
        <SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking methods.")>
        Friend Function PopulateRepostedLinks() As IEnumerable(Of RepostedLinkInfo)
            Dim filePath As String = GetYouTubeRepostedData()
            Dim repostedLinks As New List(Of RepostedLinkInfo)

            If File.Exists(filePath) Then
                repostedLinks = File.ReadAllLines(filePath) _
                    .Select(Function(line)
                                Dim parts = line.Split("|"c)
                                Return New RepostedLinkInfo With {
                                    .MemberName = parts(0),
                                    .MemberId = parts(1),
                                    .RepostedCount = parts(2)
                                }
                            End Function) _
                    .OrderByDescending(Function(info) CInt(info.RepostedCount)) _
                    .ToList()
            End If

            Return repostedLinks
        End Function

        '<SuppressMessage("Usage", "CA1416:Validate platform compatibility", Justification:="This method targets a specific platform where the compatibility validation is not applicable.")>
        'Friend Function CreateGraph() As Image
        '    Dim links = PopulateRepostedLinks()
        '    Dim names As String() = links.Select(Function(info) info.MemberName).ToArray()
        '    Dim counts As Integer() = links.Select(Function(info) Integer.Parse(info.RepostedCount)).ToArray()

        '    ' Create a bitmap
        '    Dim width As Integer = 1000
        '    Dim height As Integer = 400
        '    Dim bmp As New Bitmap(width, height)

        '    Using g As Graphics = Graphics.FromImage(bmp)
        '        Dim font As New Font("Arial", 12, FontStyle.Bold) ' Use bold font
        '        g.Clear(Color.White)

        '        ' Calculate max value
        '        Dim maxValue As Integer = counts.Max()

        '        ' Draw bars
        '        Dim barWidth As Integer = 50
        '        Dim barSpacing As Integer = 20
        '        Dim startX As Integer = 80
        '        Dim startY As Integer = 300 ' Adjust startY to position names higher upwards

        '        For i As Integer = 0 To counts.Length - 1
        '            Dim barHeight As Integer = CInt((counts(i) / maxValue) * (height - 100))
        '            g.FillRectangle(Brushes.Blue, startX + (i * (barWidth + barSpacing)), startY - barHeight, barWidth, barHeight)

        '            ' Rotate and draw name upwards
        '            Dim nameSize As SizeF = g.MeasureString(names(i), font)
        '            g.TranslateTransform(CSng(startX + (i * (barWidth + barSpacing)) + (barWidth / 2)), startY + 10)
        '            g.RotateTransform(-90)
        '            g.DrawString(names(i), font, Brushes.Black, -nameSize.Width / 2, -nameSize.Height / 2)
        '            g.ResetTransform()

        '            ' Draw count above each bar
        '            Dim countSize As SizeF = g.MeasureString(counts(i).ToString(), font)
        '            Dim countX As Integer = CInt(startX + (i * (barWidth + barSpacing)) + (barWidth / 2) - (countSize.Width / 2))
        '            Dim countY As Integer = startY - barHeight - 30
        '            g.DrawString(counts(i).ToString(), font, Brushes.Black, countX, countY)
        '        Next
        '    End Using

        '    Return bmp
        'End Function
        ''''' <summary>
        ''''' Retrieves and displays the count of reposted YouTube links by users.
        ''''' </summary>
        ''''' <param name="commandContext">Represents a context in which a command is executed.</param>
        ''''' <returns>Asynchronous task.</returns>
        '<UsedImplicitly>
        '<Command("reposted"), Description("Displays the count of reposted YouTube links by users.")>
        '<SuppressMessage("StaticMembers", "CA1822:Mark members as static", Justification:="Avoiding marking members as static to prevent breaking commands.")>
        '<SuppressMessage("Usage", "CA1416:Validate platform compatibility", Justification:="This method targets a specific platform where the compatibility validation is not applicable.")>
        'Public Async Function DisplayRepostedLinksCount(commandContext As CommandContext) As Task
        '    Dim service As New YouTubeRepostedLinksService()
        '    Dim chartImage As Image = service.CreateGraph()

        '    If chartImage IsNot Nothing Then
        '        Dim tempFilePath As String = Path.Combine(Path.GetTempPath(), "chart.png")
        '        Dim saveImage As New Bitmap(chartImage)
        '        saveImage.Save(tempFilePath, Imaging.ImageFormat.Jpeg)

        '        Try
        '            Using fs As New FileStream(tempFilePath, FileMode.Open, FileAccess.Read)
        '                Await New DiscordMessageBuilder().
        '                    WithContent("Reposted Links Count Chart").
        '                    AddFile(fs).
        '                    SendAsync(commandContext.Channel)
        '            End Using
        '        Catch ex As Exception
        '        Finally
        '            If File.Exists(tempFilePath) Then
        '                File.Delete(tempFilePath)
        '            End If
        '        End Try
        '    End If
        'end function


#Enable Warning CA1416
    End Class
End Namespace

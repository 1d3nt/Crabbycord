Imports Crabbycord.Classes.BotOutput.UserStatsHandler.Classes

Namespace Classes.BotOutput.UserStatsHandler

    ''' <summary>
    ''' Builds the HTML leaderboard for live and scheduled user activity reports.
    ''' </summary>
    ''' <remarks>
    ''' The retrieval service supplies the ranking order. Only the first ten entries are displayed.
    ''' </remarks>
    Friend NotInheritable Class UserStatsHtmlGenerator

        ''' <summary>
        ''' Limits each report to the ten highest ranked members.
        ''' </summary>
        Private Const RankingLimit As Integer = 10

        ''' <summary>
        ''' Caches the immutable artwork shared by scheduled and manual reports.
        ''' </summary>
        Private Shared ReadOnly Artwork As New Lazy(Of String)(AddressOf LoadArtwork)

        ''' <summary>
        ''' Draws mirrored laurel branches around the first three ranks.
        ''' </summary>
        Private Const Laurels As String = "
<svg width='68' height='46' viewBox='0 0 68 46' fill='currentColor'>
<defs><path id='leaf' d='M28 43Q4 36 11 4Q7 36 28 43M11 15Q7 7 15 2Q16 10 11 15M10 22Q2 19 3 10Q10 14 10 22M11 26Q10 17 17 14Q18 22 11 26M14 32Q4 31 3 22Q12 25 14 32M18 36Q12 27 19 23Q22 30 18 36M25 41Q13 44 10 35Q19 35 25 41'/></defs>
<use href='#leaf'/><use href='#leaf' transform='translate(68 0) scale(-1 1)'/></svg>
        "


        ''' <summary>
        ''' Defines the shared layout, podium colours and report-specific accents.
        ''' </summary>
        Private Const Styles As String = "
*{box-sizing:border-box}
body{margin:0;background:#060c17;color:white;font:600 26px 'Segoe UI',sans-serif;
 --pop:#46ffcd;--ink:#041324;--edge:#17759a;--x:0px;--shade:#074253}
body.weekly{--pop:#ffda69;--ink:#1c0b20;--edge:#983c68;--x:-768px;--shade:#62223c}
main{width:768px;zoom:1.45;background:linear-gradient(115deg,var(--ink),#060b16 155%);border-radius:28px;overflow:hidden;position:relative}
main:after{content:'';position:absolute;inset:0;border:3px solid var(--edge);border-radius:28px}
header{height:344px;position:relative;isolation:isolate;background:radial-gradient(ellipse at 60% 40%,var(--shade),var(--ink) 68%)}
header:before,footer{background-size:1536px 1024px;background-repeat:no-repeat}
header:before{content:'';position:absolute;inset:0;z-index:-1;background-position:var(--x) 0;
 mask-image:linear-gradient(black 153px,transparent 166px),linear-gradient(105deg,transparent 43.5%,black 47%),linear-gradient(transparent 313px,black 332px)}
.weekly header:before{mask-image:linear-gradient(black 153px,transparent 166px),linear-gradient(105deg,transparent 46%,black 51%),linear-gradient(transparent 313px,black 332px)}
svg{display:block}
strong{position:absolute;top:167px;left:34px;background:var(--pop);color:var(--ink);font:900 italic 22px/32px 'Segoe UI';padding:0 23px;letter-spacing:2px;clip-path:polygon(6% 0,100% 0,94% 100%,0 100%)}
h2,b{white-space:nowrap;overflow:hidden;text-overflow:ellipsis}
h2{position:absolute;top:194px;left:40px;margin:0;width:294px;font:900 italic 65px/1.2 'Segoe UI'}
p{position:absolute;top:262px;left:40px;margin:0;font:italic 28px 'Segoe UI'}
i{font-weight:900;color:var(--pop)}
p i{font-size:44px}

.line{display:grid;grid-template-columns:78px 213px 144px 140px 1fr;align-items:center;height:51px;margin:0 18px;padding:0 12px;border-bottom:1px solid #ffffff2b;font-variant-numeric:tabular-nums}
.labels{font:bold 18px 'Segoe UI';height:50px}
.labels div{text-align:center}
.first{border:2px solid var(--pop);border-radius:13px;background:linear-gradient(90deg,var(--shade),transparent);box-shadow:0 0 12px color-mix(in srgb,var(--pop) 45%,transparent);height:64px}
span{text-align:right}
.rank{text-align:center;font-weight:900;position:relative}
.r1{color:#ffda68}.r2{color:#dce6ff}.r3{color:#ffac70}
.rank svg{position:absolute;inset:0;margin:auto}
.person{display:flex;align-items:center;gap:10px;min-width:0}
b{font:900 italic 27px 'Segoe UI'}
.avatar{flex:none;width:46px;height:46px;border-radius:50%;border:1px solid var(--pop);background:var(--shade);position:relative;display:grid;place-items:center;overflow:hidden;font-size:19px}
img{position:absolute;inset:0;width:100%;height:100%;object-fit:cover}
footer{height:100px;background-position:var(--x) -924px;mask-image:linear-gradient(transparent,black 26%)}
        "

        ''' <summary>
        ''' Prevents construction of this stateless HTML generator.
        ''' </summary>
        Private Sub New()
        End Sub

        ''' <summary>
        ''' Formats ranked members and their activity totals as a complete HTML document.
        ''' </summary>
        ''' <param name="rows">Members in descending ranking order.</param>
        ''' <param name="isWeekly">True for weekly rankings, False for daily rankings.</param>
        ''' <param name="isLive">True for an on-demand report, False for a scheduled announcement.</param>
        ''' <param name="guild">The destination guild for cached display names and avatars. Missing members use stored usernames and initials.</param>
        ''' <returns>The styled HTML document with encoded member names.</returns>
        ''' <remarks>
        ''' The first row identifies the leader without changing the order of tied members.
        ''' </remarks>
        ''' <exception cref="ArgumentNullException">The supplied list is Nothing.</exception>
        ''' <exception cref="ArgumentException">The list is empty or a displayed entry is Nothing.</exception>
        Friend Shared Function GenerateHtml(rows As IReadOnlyList(Of UserStatsData), isWeekly As Boolean, isLive As Boolean, guild As DiscordGuild) As String
            ArgumentNullException.ThrowIfNull(rows)
            If rows.Count = 0 Then
                Throw New ArgumentException("At least one ranking is required.", NameOf(rows))
            End If

            Dim theme = If(isWeekly, "weekly", "daily")
            Dim title = If(isWeekly, "WEEKLY STATS", "DAILY STATS")
            Dim leader = If(isWeekly AndAlso Not isLive, "WEEKLY CHAMPION", "CURRENT LEADER")
            Dim html As New StringBuilder()
            html.Append($"<!doctype html><html><head><meta charset='utf-8'><style>{Styles}header:before,footer{{background-image:url(data:image/png;base64,{Artwork.Value})}}</style></head>")
            html.Append($"<body class='{theme}'><main>")

            For index As Integer = 0 To Math.Min(rows.Count, RankingLimit) - 1
                Dim member = rows(index)
                If member Is Nothing Then
                    Throw New ArgumentException("A ranking cannot be Nothing.", NameOf(rows))
                End If

                Dim rank = index + 1
                Dim cachedMember As DiscordMember = Nothing
                Dim hasMember = guild IsNot Nothing AndAlso guild.Members.TryGetValue(member.UserId, cachedMember)
                Dim displayName As String = cachedMember?.DisplayName
                If String.IsNullOrWhiteSpace(displayName) Then
                    displayName = If(String.IsNullOrWhiteSpace(member.Username), "Unknown User", member.Username.Trim())
                End If
                Dim encodedName = WebUtility.HtmlEncode(displayName)
                If index = 0 Then
                    html.Append($"<header aria-label='{title}'><strong>{leader}</strong><h2 dir='auto'>{encodedName}</h2><p><i>{member.WordCount:N0}</i> words</p></header>")
                    html.Append("<div class='line labels'><div>#</div><div>MEMBER</div><span>WORDS</span><span>MESSAGES</span><span>CHARS</span></div>")
                End If

                Dim rowClass = If(index = 0, "line first", "line")
                html.Append($"<div class='{rowClass}'><div class='rank r{rank}'>{rank}")
                If rank <= 3 Then html.Append(Laurels)
                html.Append("</div><div class='person'><div class='avatar'>")
                html.Append(WebUtility.HtmlEncode(Global.System.Globalization.StringInfo.GetNextTextElement(displayName)))
                If hasMember Then
                    Dim avatarUrl = cachedMember.AvatarUrl
                    If Not String.IsNullOrWhiteSpace(avatarUrl) Then
                        html.Append($"<img src='{WebUtility.HtmlEncode(avatarUrl)}' onerror='this.remove()' alt=''>")
                    End If
                End If
                html.Append($"</div><b dir='auto'>{encodedName}</b></div><span><i>{member.WordCount:N0}</i></span>")
                html.Append($"<span>{member.MessageCount:N0}</span><span>{member.CharacterCount:N0}</span></div>")
            Next

            Return html.Append("<footer></footer></main></body></html>").ToString()
        End Function

        ''' <summary>
        ''' Reads the bundled illustration once for use by the CSS background layers.
        ''' </summary>
        ''' <returns>The PNG bytes encoded as Base64.</returns>
        ''' <exception cref="InvalidOperationException">The artwork is missing from the assembly.</exception>
        Private Shared Function LoadArtwork() As String
            Using resource = GetType(UserStatsHtmlGenerator).Assembly.GetManifestResourceStream("Crabbycord.StatsArtwork.png")
                If resource Is Nothing Then Throw New InvalidOperationException("Missing embedded stats artwork.")
                Using buffer As New MemoryStream()
                    resource.CopyTo(buffer)
                    Return Convert.ToBase64String(buffer.ToArray())
                End Using
            End Using
        End Function

    End Class

End Namespace

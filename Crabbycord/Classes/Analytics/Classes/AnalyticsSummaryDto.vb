Namespace Classes.Analytics.Classes

    ''' <summary>
    ''' Holds aggregated top analytics results across all categories for dashboard rendering and data exports.
    ''' </summary>
    Friend Class AnalyticsSummaryDto

        ''' <summary>
        ''' Gets or sets the list of top link sharing statistics.
        ''' </summary>
        ''' <value>A <see cref="List(Of UserLinkStats)"/> containing top link records.</value>
        Public Property TopLinks As List(Of UserLinkStats) = New List(Of UserLinkStats)()

        ''' <summary>
        ''' Gets or sets the list of top emoji usage statistics in posted messages.
        ''' </summary>
        ''' <value>A <see cref="List(Of UserEmojiStats)"/> containing top message emoji records.</value>
        Public Property TopEmojis As List(Of UserEmojiStats) = New List(Of UserEmojiStats)()

        ''' <summary>
        ''' Gets or sets the list of top quote statistics.
        ''' </summary>
        ''' <value>A <see cref="List(Of UserQuoteStats)"/> containing top quote records.</value>
        Public Property TopQuotes As List(Of UserQuoteStats) = New List(Of UserQuoteStats)()

        ''' <summary>
        ''' Gets or sets the list of top reaction emoji statistics added to messages.
        ''' </summary>
        ''' <value>A <see cref="List(Of UserEmojiStats)"/> containing top reaction emoji records.</value>
        Public Property TopReactions As List(Of UserEmojiStats) = New List(Of UserEmojiStats)()

        ''' <summary>
        ''' Gets or sets the list of top self-reaction statistics (Loser Counter).
        ''' </summary>
        ''' <value>A <see cref="List(Of UserLoserStats)"/> containing top self-reaction records.</value>
        Public Property TopLosers As List(Of UserLoserStats) = New List(Of UserLoserStats)()
    End Class
End Namespace
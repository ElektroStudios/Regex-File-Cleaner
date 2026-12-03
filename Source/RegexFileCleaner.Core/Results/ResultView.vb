''' <summary>Projects the scan into visible rows without changing the removal plan.</summary>
Public NotInheritable Class ResultView
    ''' <summary>Prevents instantiation of the result projection utility.</summary>
    Private Sub New()
    End Sub

    ''' <summary>Projects scan entries into the visible row order.</summary>
    ''' <param name="matches">Number of matching entries.</param>
    ''' <param name="issues">Number of skipped entries following the matches.</param>
    ''' <param name="includeIssues">Whether skipped items are visible.</param>
    ''' <param name="removed">Indices excluded from the result view.</param>
    ''' <returns>The scan indices remaining after applying visibility and exclusion filters.</returns>
    Public Shared Function Build(matches As Integer, issues As Integer, includeIssues As Boolean, removed As ISet(Of Integer)) As Integer()
        Dim count As Integer = matches + If(includeIssues, issues, 0)
        Dim order As New List(Of Integer)(count)
        For i As Integer = 0 To count - 1
            If Not removed.Contains(i) Then order.Add(i)
        Next
        Return order.ToArray()
    End Function

    ''' <summary>Keeps the selected item at its previous viewport position when possible.</summary>
    ''' <param name="newIndex">Selected index after rebuilding the view.</param>
    ''' <param name="oldIndex">Selected index before rebuilding the view.</param>
    ''' <param name="oldTop">Previous first visible row.</param>
    ''' <param name="page">Number of rows visible at once.</param>
    ''' <param name="count">Number of entries under consideration.</param>
    ''' <returns>The bounded first row that preserves the selection's previous screen position.</returns>
    Public Shared Function RestoreTop(newIndex As Integer, oldIndex As Integer, oldTop As Integer, page As Integer, count As Integer) As Integer
        Dim target As Integer = oldTop
        If oldIndex >= oldTop AndAlso oldIndex < oldTop + page AndAlso newIndex >= 0 Then target += newIndex - oldIndex
        Return Math.Max(0, Math.Min(target, count - page))
    End Function
    ''' <summary>Finds the next matching initial once around the projected result list.</summary>
    ''' <param name="order">Visible scan indices in current display order.</param>
    ''' <param name="names">Leaf names indexed by original scan identity.</param>
    ''' <param name="current">Current visible row.</param>
    ''' <param name="letter">Typed Unicode letter.</param>
    ''' <returns>The next visible row, or -1 when no other row matches.</returns>
    Public Shared Function NextInitial(order As Integer(), names As String(), current As Integer, letter As Char) As Integer
        If current < 0 OrElse current >= order.Length OrElse Not Char.IsLetter(letter) Then Return -1
        Dim prefix As String = letter.ToString()
        Dim row As Integer = current
        For stepIndex As Integer = 1 To order.Length - 1
            row += 1
            If row = order.Length Then row = 0
            If names(order(row)).StartsWith(prefix, StringComparison.CurrentCultureIgnoreCase) Then Return row
        Next
        Return -1
    End Function
End Class

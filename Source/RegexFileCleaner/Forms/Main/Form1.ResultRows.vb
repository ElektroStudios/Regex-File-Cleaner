Imports RegexFileCleaner.Core
Imports System.IO

Namespace Global.RegexFileCleaner.Forms
    Partial Public NotInheritable Class Form1
        ''' <summary>Clears the previous snapshot when starting a search or after removal ends.</summary>
        Private Sub ClearResults()
            results.RowCount = 0
            BindRuleTabs(Nothing)
            removed.Clear()
            visibleMatches = 0
            results.ResetOffset()
            previewIsCurrent = False
            currentScan = Nothing
            showSkipped.Text = If(foldersOnly.Checked, "Show s&kipped folders", "Show s&kipped files")
            checkedMatches = Array.Empty(Of Boolean)()
            checkedMatchCount = 0
            resultOrder = Nothing
            resultNames = Array.Empty(Of String)()
            If sortedColumn >= 0 Then results.Columns(sortedColumn).HeaderCell.SortGlyphDirection = SortOrder.None
            sortedColumn = -1
            sortDirection = SortOrder.None
            results.Columns(ResultOutcomeColumn).Visible = False
            selectedPath.ShowDetails("", "", Nothing)
            UpdateDetailsState()
        End Sub

        ''' <summary>Formats the read-only scan totals.</summary>
        ''' <returns>A summary of scanned, matching, selected and skipped items.</returns>
        Private Function ScanSummary() As String
            Return $"{currentScan.Scanned:N0} {ItemKind()} scanned · {visibleMatches:N0} matches · {checkedMatchCount:N0} selected · {currentScan.Issues.Count:N0} skipped"
        End Function

        ''' <summary>Changes the virtual view order when a result header is clicked.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub SortResultColumn(sender As Object, e As DataGridViewCellMouseEventArgs)
            If e.Button <> MouseButtons.Left OrElse e.ColumnIndex < 0 OrElse results.RowCount < 2 Then Return
            defaultNameOrder = False
            Dim descending As Boolean = sortedColumn = e.ColumnIndex AndAlso sortDirection = SortOrder.Ascending
            If sortedColumn >= 0 Then results.Columns(sortedColumn).HeaderCell.SortGlyphDirection = SortOrder.None
            sortedColumn = e.ColumnIndex
            sortDirection = If(descending, SortOrder.Descending, SortOrder.Ascending)
            results.Columns(sortedColumn).HeaderCell.SortGlyphDirection = sortDirection
            RefreshResultOrder()
        End Sub

        ''' <summary>Sorts display indices while leaving the scan and recycle plan in their original order.</summary>
        Private Sub RefreshResultOrder()
            RebuildView()
        End Sub

        ''' <summary>Compares the selected column and keeps equal entries in scan order.</summary>
        ''' <param name="left">Left comparison operand.</param>
        ''' <param name="right">Right comparison operand.</param>
        ''' <returns>The signed comparison result with scan order as the tie breaker.</returns>
        Private Function CompareResultIndices(left As Integer, right As Integer) As Integer
            Dim compared As Integer
            Select Case sortedColumn
                Case ResultCheckColumn
                    Dim a As Integer = If(left >= checkedMatches.Length, -1, If(checkedMatches(left), 1, 0))
                    Dim b As Integer = If(right >= checkedMatches.Length, -1, If(checkedMatches(right), 1, 0))
                    compared = a.CompareTo(b)
                Case ResultRuleColumn
                    compared = NativeMethods.StrCmpLogicalW(RuleLabel(left), RuleLabel(right))
                Case ResultPathColumn
                    If defaultNameOrder OrElse Not showFullPaths.Checked Then
                        compared = NativeMethods.StrCmpLogicalW(resultNames(left), resultNames(right))
                        If compared = 0 Then compared = NativeMethods.StrCmpLogicalW(GetResultPath(left), GetResultPath(right))
                    Else
                        compared = NativeMethods.StrCmpLogicalW(GetResultPath(left), GetResultPath(right))
                    End If
                Case Else
                    compared = NativeMethods.StrCmpLogicalW(GetOutcomeText(left), GetOutcomeText(right))
            End Select
            If compared = 0 Then Return left.CompareTo(right)
            Return If(sortDirection = SortOrder.Descending, -Math.Sign(compared), Math.Sign(compared))
        End Function

        ''' <summary>Maps a visual row to the corresponding scan entry.</summary>
        ''' <param name="row">Zero-based row in the current view.</param>
        ''' <returns>The underlying scan index for the displayed row.</returns>
        Private Function ResultIndex(row As Integer) As Integer
            Return If(resultOrder Is Nothing, row, resultOrder(row))
        End Function

        ''' <summary>Returns the complete list of matching rules for display and natural sorting.</summary>
        ''' <param name="index">Original scan index.</param>
        ''' <returns>Numeric rule identifiers, or an empty string for skipped entries.</returns>
        Private Function RuleLabel(index As Integer) As String
            Return If(index < currentScan.Matches.Count, currentScan.Matches(index).RuleList, String.Empty)
        End Function

        ''' <summary>Gets the full path from a matched or skipped entry.</summary>
        ''' <param name="index">Zero-based entry index.</param>
        ''' <returns>The full path of the matched or skipped item.</returns>
        Private Function GetResultPath(index As Integer) As String
            Dim matchCount As Integer = currentScan.Matches.Count
            Return If(index < matchCount, currentScan.Matches(index).FilePath, currentScan.Issues(index - matchCount).Path)
        End Function

        ''' <summary>Reports an actual outcome or the reason a file was skipped.</summary>
        ''' <param name="index">Zero-based entry index.</param>
        ''' <returns>The removal outcome or skip reason for the entry.</returns>
        Private Function GetOutcomeText(index As Integer) As String
            Dim matchCount As Integer = currentScan.Matches.Count
            Return If(index >= matchCount, $"Skipped. {currentScan.Issues(index - matchCount).Detail}", "")
        End Function

        ''' <summary>Provides a selectable copy of the path in the current row.</summary>
        Private Sub UpdateDetailsState()
            Dim available As Boolean = activeRun Is Nothing AndAlso previewIsCurrent AndAlso currentScan IsNot Nothing AndAlso
                results.CurrentRow IsNot Nothing AndAlso selectedPath.TextLength > 0
            selectedPath.Enabled = available
            selectedPath.TabStop = available
            detailsScroll.Enabled = available
            ruleTabs.Enabled = available
            ruleTabs.TabStop = available AndAlso ruleTabs.Item IsNot Nothing AndAlso ruleTabs.Item.RuleMatches.Count > 1
        End Sub

        ''' <summary>Tracks whether the details section reserves space for the tab strip.</summary>
        Private showingTabs As Boolean

        ''' <summary>Leaf names shared by natural sorting, display and keyboard navigation.</summary>
        Private resultNames As String() = Array.Empty(Of String)()

        ''' <summary>Uses leaf names for the initial order even when full paths are visible.</summary>
        Private defaultNameOrder As Boolean

        ''' <summary>Builds the scan's name index and selects ascending natural order.</summary>
        Private Sub InitializeResultOrder()
            resultNames = New String(currentScan.Matches.Count + currentScan.Issues.Count - 1) {}
            For i As Integer = 0 To resultNames.Length - 1
                resultNames(i) = Path.GetFileName(GetResultPath(i))
            Next
            defaultNameOrder = True
            sortedColumn = ResultPathColumn
            sortDirection = SortOrder.Ascending
            fullPathColumn.HeaderCell.SortGlyphDirection = sortDirection
        End Sub

        ''' <summary>Shows the rules of a match without taking height from the text viewport.</summary>
        ''' <param name="value">Match to inspect, or Nothing for an empty selection or issue.</param>
        Private Sub BindRuleTabs(value As FileMatch)
            ruleTabs.Bind(value, ruleColors)
            Dim show As Boolean = value IsNot Nothing
            If showingTabs = show Then Return
            showingTabs = show
            ruleTabs.Visible = show
            FitOptions()
        End Sub

        ''' <summary>Displays the pattern and captures belonging to the active rule only.</summary>
        Private Sub RenderRuleTab()
            Dim hit As RuleHit = ruleTabs.SelectedHit
            If hit IsNot Nothing Then selectedPath.ShowHit(ruleTabs.Item.FilePath, hit.Rule.Pattern, hit)
        End Sub

        ''' <summary>Refreshes details for the current result or clears them when unavailable.</summary>
        Private Sub UpdateSelectedPath()
            If rebuildingRows OrElse Disposing OrElse IsDisposed Then Return
            Dim row As DataGridViewRow = results.CurrentRow
            If row Is Nothing OrElse currentScan Is Nothing Then
                BindRuleTabs(Nothing)
                selectedPath.ShowDetails("", "", Nothing)
                UpdateDetailsState()
                Return
            End If
            Dim index As Integer = ResultIndex(row.Index)
            If index < currentScan.Matches.Count Then
                BindRuleTabs(currentScan.Matches(index))
                RenderRuleTab()
            Else
                BindRuleTabs(Nothing)
                selectedPath.ShowDetails(GetResultPath(index), GetOutcomeText(index), Nothing)
            End If
            UpdateDetailsState()
        End Sub

        ''' <summary>Populates a virtual cell for a match or skipped entry.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub SupplyResultValue(sender As Object, e As DataGridViewCellValueEventArgs)
            Dim index As Integer = ResultIndex(e.RowIndex)
            Select Case e.ColumnIndex
                Case ResultCheckColumn
                    If index < checkedMatches.Length Then e.Value = checkedMatches(index)
                Case ResultRuleColumn
                    e.Value = RuleLabel(index)
                Case ResultPathColumn
                    e.Value = DisplayPath(index)
                Case ResultOutcomeColumn
                    e.Value = GetOutcomeText(index)
            End Select
        End Sub
    End Class
End Namespace

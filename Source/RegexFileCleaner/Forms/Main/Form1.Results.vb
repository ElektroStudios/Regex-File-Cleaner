Imports System.IO
Imports System.Diagnostics
Imports RegexFileCleaner.Core

Namespace Global.RegexFileCleaner.Forms
    Partial Public NotInheritable Class Form1
        ''' <summary>Suppresses transient selection changes while rebuilding the virtual grid.</summary>
        Private rebuildingRows As Boolean

        ''' <summary>Excludes committed scan identities without changing the original scan or pending checks.</summary>
        ''' <param name="paths">Completed source paths from the worker, read only after completion.</param>
        ''' <param name="includeChildren">Whether a single shell operation also removed nested matches.</param>
        Friend Sub RetireCompleted(paths As ISet(Of String), includeChildren As Boolean)
            For i As Integer = 0 To checkedMatches.Length - 1
                If Not checkedMatches(i) Then Continue For
                Dim candidate As String = currentScan.Matches(i).ExtendedPath
                While includeChildren AndAlso candidate IsNot Nothing AndAlso Not paths.Contains(candidate)
                    candidate = Path.GetDirectoryName(candidate)
                End While
                If candidate Is Nothing OrElse Not paths.Contains(candidate) Then Continue For
                checkedMatches(i) = False
                checkedMatchCount -= 1
                visibleMatches -= 1
                removed.Add(i)
            Next
            RebuildView(keepOrder:=True)
        End Sub

        ''' <summary>Cycles through visible rows by the typed letter, independent of the directory prefix.</summary>
        ''' <param name="sender">The results grid.</param>
        ''' <param name="e">Character translated by the current keyboard layout.</param>
        Private Sub JumpToResult(sender As Object, e As KeyPressEventArgs)
            If activeRun IsNot Nothing OrElse results.CurrentRow Is Nothing OrElse Not Char.IsLetter(e.KeyChar) Then Return
            If (ModifierKeys And (Keys.Alt Or Keys.Control)) <> Keys.None Then Return
            e.Handled = True
            Dim target As Integer = ResultView.NextInitial(resultOrder, resultNames, results.CurrentRow.Index, e.KeyChar)
            If target < 0 Then Return
            Dim column As Integer = results.CurrentCell.ColumnIndex
            results.ClearSelection()
            results.CurrentCell = results.Rows(target).Cells(column)
            results.Rows(target).Selected = True
            results.SyncScroll()
        End Sub

        ''' <summary>Restore focus and multi-selection by scan index, including after natural sorting.</summary>
        ''' <param name="keepOrder">Filter the existing order when the only change is removal of completed items.</param>
        Private Sub RebuildView(Optional keepOrder As Boolean = False)
            If currentScan Is Nothing Then Return
            Dim oldRow As Integer = If(results.CurrentCell Is Nothing, -1, results.CurrentCell.RowIndex)
            Dim oldColumn As Integer = If(oldRow < 0, ResultPathColumn, results.CurrentCell.ColumnIndex)
            Dim oldItem As Integer = If(oldRow < 0, -1, ResultIndex(oldRow))
            Dim top As Integer = Math.Max(0, results.FirstDisplayedScrollingRowIndex)
            Dim highlighted As New HashSet(Of Integer)()
            For Each row As DataGridViewRow In results.SelectedRows
                highlighted.Add(ResultIndex(row.Index))
            Next
            If oldRow >= 0 AndAlso removed.Contains(oldItem) Then
                ' Prefer the next surviving row in the old view, then the nearest preceding row.
                Dim nextRow As Integer = oldRow + 1
                While nextRow < results.RowCount AndAlso removed.Contains(ResultIndex(nextRow))
                    nextRow += 1
                End While
                If nextRow = results.RowCount Then
                    nextRow = oldRow - 1
                    While nextRow >= 0 AndAlso removed.Contains(ResultIndex(nextRow))
                        nextRow -= 1
                    End While
                End If
                If nextRow >= 0 Then oldItem = ResultIndex(nextRow)
            End If
            Dim order As Integer()
            If keepOrder Then
                order = Array.FindAll(resultOrder, Function(index As Integer) Not removed.Contains(index))
            Else
                order = ResultView.Build(currentScan.Matches.Count, currentScan.Issues.Count, showSkipped.Checked, removed)
            End If
            Dim outcomes As Boolean = order.Length > visibleMatches
            If Not outcomes AndAlso sortedColumn = ResultOutcomeColumn Then
                outcomeColumn.HeaderCell.SortGlyphDirection = SortOrder.None
                sortedColumn = -1
                sortDirection = SortOrder.None
            End If
            If Not keepOrder AndAlso sortedColumn >= 0 Then Array.Sort(order, AddressOf CompareResultIndices)
            rebuildingRows = True
            results.SuspendLayout()
            Try
                results.CurrentCell = Nothing
                If order.Length < results.RowCount Then results.RowCount = order.Length
                resultOrder = order
                outcomeColumn.Visible = outcomes
                If results.RowCount <> order.Length Then results.RowCount = order.Length
                If order.Length > 0 Then
                    Dim target As Integer = Array.IndexOf(order, oldItem)
                    If target < 0 Then target = Math.Max(0, Math.Min(order.Length - 1, oldRow))
                    If Not results.Columns(oldColumn).Visible Then oldColumn = ResultPathColumn
                    results.CurrentCell = results.Rows(target).Cells(oldColumn)
                    results.ClearSelection()
                    If highlighted.Count > 0 Then
                        For i As Integer = 0 To order.Length - 1
                            If highlighted.Contains(order(i)) Then results.Rows(i).Selected = True
                        Next
                    End If
                    If results.SelectedRows.Count = 0 Then results.Rows(target).Selected = True
                    Dim page As Integer = Math.Max(1, results.DisplayedRowCount(False))
                    results.FirstDisplayedScrollingRowIndex = ResultView.RestoreTop(target, oldRow, top, page, order.Length)
                End If
            Finally
                rebuildingRows = False
                results.ResumeLayout(True)
            End Try
            results.SyncScroll()
            results.Invalidate()
            UpdateSelectedPath()
            resultSummary.Text = ScanSummary()
        End Sub

        ''' <summary>Opens Explorer with the current result selected.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        '''
        ''' <exception cref="IOException"></exception>
        Private Sub OpenInExplorer(sender As Object, e As EventArgs)
            If results.CurrentRow Is Nothing OrElse activeRun IsNot Nothing Then Return
            Dim item As String = GetResultPath(ResultIndex(results.CurrentRow.Index))
            Try
                If Not File.Exists(item) AndAlso Not Directory.Exists(item) Then Throw New IOException($"Item unavailable: {item}")
                Dim explorer As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "explorer.exe")
                Using started As Process = Process.Start(New ProcessStartInfo(explorer, "/select,""" & item & """") With {.UseShellExecute = False})
                End Using
            Catch ex As Exception When TypeOf ex Is IOException OrElse TypeOf ex Is ComponentModel.Win32Exception OrElse TypeOf ex Is InvalidOperationException
                SetStatus(ex.Message, DarkTheme.ErrorColor)
            End Try
        End Sub

        ''' <summary>Toggles an eligible result with Space.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub ToggleResultWithKeyboard(sender As Object, e As KeyEventArgs)
            If e.KeyData = Keys.Space AndAlso results.CurrentRow IsNot Nothing Then
                ToggleMatch(results.CurrentRow.Index)
                e.SuppressKeyPress = True
            End If
        End Sub

        ''' <summary>Stores a check against the scan index so sorting cannot change file selection.</summary>
        ''' <param name="row">Zero-based row in the current view.</param>
        Private Sub ToggleMatch(row As Integer)
            Dim index As Integer = ResultIndex(row)
            If index >= checkedMatches.Length Then Return
            checkedMatches(index) = Not checkedMatches(index)
            checkedMatchCount += If(checkedMatches(index), 1, -1)
            results.InvalidateCell(ResultCheckColumn, row)
            resultSummary.Text = ScanSummary()
            UpdateActions()
        End Sub

        ''' <summary>Checks or clears every eligible match, excluding scan issues.</summary>
        ''' <param name="selected">Whether all eligible matches should be checked.</param>
        Private Sub SetMatchSelection(selected As Boolean)
            If selected Then
                For index As Integer = 0 To checkedMatches.Length - 1
                    checkedMatches(index) = Not removed.Contains(index)
                Next
            Else
                Array.Clear(checkedMatches, 0, checkedMatches.Length)
            End If
            checkedMatchCount = If(selected, visibleMatches, 0)
            results.Invalidate()
            resultSummary.Text = ScanSummary()
            UpdateActions()
        End Sub
    End Class
End Namespace

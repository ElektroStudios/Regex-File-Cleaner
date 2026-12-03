Namespace Global.RegexFileCleaner.Forms
    Partial Public NotInheritable Class Form1
        ''' <summary>Active rule sort column, or minus one for priority order.</summary>
        Private ruleSortIndex As Integer = -1
        ''' <summary>Indicates descending rule order.</summary>
        Private ruleDescending As Boolean

        ''' <summary>Sorting the view must not change matching priority or persisted rule order.</summary>
        ''' <returns>The rule rows in their original matching order.</returns>
        Private Function OrderedRules() As IEnumerable(Of DataGridViewRow)
            Dim rows As IEnumerable(Of DataGridViewRow) = rules.Rows.Cast(Of DataGridViewRow)()
            If ruleSortIndex < 0 Then Return rows
            Return rows.OrderBy(Function(row As DataGridViewRow) CInt(row.Cells(1).Value))
        End Function

        ''' <summary>Clears the rule sort indicator and resets the active sort column.</summary>
        Private Sub ResetRuleSort()
            If ruleSortIndex >= 0 Then rules.Columns(ruleSortIndex).HeaderCell.SortGlyphDirection = SortOrder.None
            ruleSortIndex = -1
            ruleDescending = False
        End Sub

        ''' <summary>Compares visible rule rows without changing their matching priority.</summary>
        Private NotInheritable Class RuleComparer
            Implements Collections.IComparer

            ''' <summary>Column compared by this rule comparer.</summary>
            Private ReadOnly column As Integer
            ''' <summary>Reverses the ordering of unequal values.</summary>
            Private ReadOnly reverse As Boolean

            ''' <summary>Captures the active sort column and direction.</summary>
            ''' <param name="index">Zero-based entry index.</param>
            ''' <param name="descending">Whether to reverse the comparison.</param>
            Public Sub New(index As Integer, descending As Boolean)
                column = index
                reverse = descending
            End Sub

            ''' <summary>Orders two rule rows according to the selected column.</summary>
            ''' <param name="x">First rule row.</param>
            ''' <param name="y">Second rule row.</param>
            ''' <returns>A signed comparison result for the two rule rows.</returns>
            Public Function Compare(x As Object, y As Object) As Integer Implements Collections.IComparer.Compare
                Dim a As DataGridViewRow = DirectCast(x, DataGridViewRow)
                Dim b As DataGridViewRow = DirectCast(y, DataGridViewRow)
                Dim order As Integer
                Select Case column
                    Case 0
                        order = CBool(a.Cells(0).Value).CompareTo(CBool(b.Cells(0).Value))
                    Case 1
                        order = CInt(a.Cells(1).Value).CompareTo(CInt(b.Cells(1).Value))
                    Case 3
                        order = StringComparer.Ordinal.Compare(TryCast(a.Cells(3).Tag, String), TryCast(b.Cells(3).Tag, String))
                    Case Else
                        order = NativeMethods.StrCmpLogicalW(CStr(a.Cells(2).Value), CStr(b.Cells(2).Value))
                End Select
                If order = 0 Then Return CInt(a.Cells(1).Value).CompareTo(CInt(b.Cells(1).Value))
                Return If(reverse, -Math.Sign(order), Math.Sign(order))
            End Function
        End Class

        ''' <summary>Orders visible rules by the clicked column.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub SortRules(sender As Object, e As DataGridViewCellMouseEventArgs)
            If e.Button <> MouseButtons.Left OrElse e.ColumnIndex < 0 OrElse rules.RowCount < 2 Then Return
            Dim descending As Boolean = ruleSortIndex = e.ColumnIndex AndAlso Not ruleDescending
            ResetRuleSort()
            ruleSortIndex = e.ColumnIndex
            ruleDescending = descending
            rules.Sort(New RuleComparer(ruleSortIndex, descending))
            rules.Columns(ruleSortIndex).HeaderCell.SortGlyphDirection = If(descending, SortOrder.Descending, SortOrder.Ascending)
            rules.SyncScroll()
        End Sub

        ''' <summary>Connects scroll tracks and interaction handlers for both grids.</summary>
        Private Sub ConfigureGrids()
            AddHandler rules.ColumnHeaderMouseClick, AddressOf SortRules
            ruleMenu.Items.Add("&Select", Nothing, Sub() rules.CurrentRow.Cells(0).Value = True)
            ruleMenu.Items.Add("&Deselect", Nothing, Sub() rules.CurrentRow.Cells(0).Value = False)
            AddHandler ruleMenu.Opening,
                Sub(sender As Object, e As ComponentModel.CancelEventArgs)
                    e.Cancel = rules.CurrentRow Is Nothing OrElse activeRun IsNot Nothing
                    If e.Cancel Then Return
                    ruleMenu.Items(0).Enabled = Not CBool(rules.CurrentRow.Cells(0).Value)
                    ruleMenu.Items(1).Enabled = Not ruleMenu.Items(0).Enabled
                End Sub
            resultMenu.Items.Add("&Select", Nothing, Sub() SetCurrentMatch(True))
            resultMenu.Items.Add("&Deselect", Nothing, Sub() SetCurrentMatch(False))
            resultMenu.Items.Add("&Remove", Nothing, Sub() RemoveCurrentResult())
            resultMenu.Items.Add("&Open in Explorer", Nothing, AddressOf OpenInExplorer)
            AddHandler resultMenu.Opening,
                Sub(sender As Object, e As ComponentModel.CancelEventArgs)
                    e.Cancel = results.CurrentRow Is Nothing OrElse activeRun IsNot Nothing
                    If e.Cancel Then Return
                    Dim index As Integer = ResultIndex(results.CurrentRow.Index)
                    resultMenu.Items(0).Enabled = index < checkedMatches.Length AndAlso Not checkedMatches(index)
                    resultMenu.Items(1).Enabled = index < checkedMatches.Length AndAlso checkedMatches(index)
                End Sub
            AddHandler results.CellMouseDown,
                Sub(sender As Object, e As DataGridViewCellMouseEventArgs)
                    If e.Button <> MouseButtons.Right OrElse e.RowIndex < 0 OrElse activeRun IsNot Nothing Then Return
                    results.CurrentCell = results.Rows(e.RowIndex).Cells(Math.Max(0, e.ColumnIndex))
                    results.CurrentRow.Selected = True
                    resultMenu.Show(Cursor.Position)
                End Sub
            AddHandler results.KeyDown,
                Sub(sender As Object, e As KeyEventArgs)
                    If results.CurrentRow Is Nothing OrElse activeRun IsNot Nothing Then Return
                    Select Case e.KeyData
                        Case Keys.Apps, Keys.Shift Or Keys.F10
                            Dim cell As Rectangle = results.GetCellDisplayRectangle(2, results.CurrentRow.Index, True)
                            resultMenu.Show(resultHost, 8, cell.Bottom)
                        Case Keys.Delete
                            RemoveCurrentResult()
                        Case Else
                            Return
                    End Select
                    e.SuppressKeyPress = True
                End Sub
        End Sub

        ''' <summary>Changes the check state of the active result.</summary>
        ''' <param name="value">Requested check state.</param>
        Private Sub SetCurrentMatch(value As Boolean)
            If results.CurrentRow Is Nothing OrElse activeRun IsNot Nothing Then Return
            Dim row As Integer = results.CurrentRow.Index
            Dim index As Integer = ResultIndex(row)
            If index < checkedMatches.Length AndAlso checkedMatches(index) <> value Then ToggleMatch(row)
        End Sub

        ''' <summary>Hide one entry, retaining its unchecked identity for parent-folder validation.</summary>
        Private Sub RemoveCurrentResult()
            If results.CurrentRow Is Nothing OrElse activeRun IsNot Nothing Then Return
            Dim row As Integer = results.CurrentRow.Index
            Dim index As Integer = ResultIndex(row)
            If index < checkedMatches.Length Then
                SetCurrentMatch(False)
                visibleMatches -= 1
            End If
            removed.Add(index)
            RebuildView(keepOrder:=True)
            UpdateActions()
        End Sub
    End Class
End Namespace

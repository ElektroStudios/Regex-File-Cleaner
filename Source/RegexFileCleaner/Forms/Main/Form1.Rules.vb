Imports System.Collections.Specialized
Imports RegexFileCleaner.Core

Namespace Global.RegexFileCleaner.Forms
    Partial Public NotInheritable Class Form1
        ''' <summary>Paints the checkbox at four fifths of the row height.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub PaintCheckBox(sender As Object, e As DataGridViewCellPaintingEventArgs)
            If e.RowIndex < 0 OrElse e.ColumnIndex <> 0 Then Return
            e.Paint(e.ClipBounds, e.PaintParts And Not (DataGridViewPaintParts.ContentForeground Or DataGridViewPaintParts.Focus))
            e.Handled = True
            If e.Value Is Nothing Then Return
            Dim size As Integer = Math.Min(CInt(e.CellBounds.Height * 0.8), e.CellBounds.Width - 8)
            Dim box As New Rectangle(e.CellBounds.X + (e.CellBounds.Width - size) \ 2,
                                      e.CellBounds.Y + (e.CellBounds.Height - size) \ 2, size - 1, size - 1)
            Dim isChecked As Boolean = CBool(e.Value)
            Using background As New SolidBrush(If(isChecked, DarkTheme.Primary, DarkTheme.Canvas)),
                  outline As New Pen(DarkTheme.ScrollThumb)
                e.Graphics.FillRectangle(background, box)
                e.Graphics.DrawRectangle(outline, box)
            End Using
            If isChecked Then
                Using mark As New Pen(DarkTheme.TextColor, Math.Max(2.0F, box.Width / 9.0F))
                    e.Graphics.DrawLines(mark, {
                        New Point(box.X + box.Width \ 5, box.Y + box.Height \ 2),
                        New Point(box.X + box.Width * 2 \ 5, box.Y + box.Height * 7 \ 10),
                        New Point(box.X + box.Width * 4 \ 5, box.Y + box.Height \ 4)
                    })
                End Using
            End If
        End Sub

        ''' <summary>Toggles the rule on a click anywhere in its checkbox cell.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub ClickRuleCheckBox(sender As Object, e As DataGridViewCellMouseEventArgs)
            If e.Button = MouseButtons.Left AndAlso e.Clicks = 1 AndAlso e.RowIndex >= 0 AndAlso e.ColumnIndex = 0 Then
                ToggleRule(e.RowIndex)
            End If
        End Sub

        ''' <summary>Toggles the rule on a double-click outside its checkbox cell.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub DoubleClickRule(sender As Object, e As DataGridViewCellMouseEventArgs)
            If e.Button = MouseButtons.Left AndAlso e.RowIndex >= 0 AndAlso e.ColumnIndex > 0 AndAlso e.ColumnIndex <> colorColumn.Index Then ToggleRule(e.RowIndex)
        End Sub

        ''' <summary>Toggles the focused rule with Space from any cell in its row.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub ToggleRuleWithKeyboard(sender As Object, e As KeyEventArgs)
            If e.KeyData = Keys.Space AndAlso rules.CurrentRow IsNot Nothing Then
                ToggleRule(rules.CurrentRow.Index)
                e.SuppressKeyPress = True
            End If
        End Sub

        ''' <summary>Updates the check value without entering cell edit mode.</summary>
        ''' <param name="index">Zero-based entry index.</param>
        Private Sub ToggleRule(index As Integer)
            Dim cell As DataGridViewCell = rules.Rows(index).Cells(0)
            cell.Value = Not CBool(cell.Value)
        End Sub

        ''' <summary>Loads patterns in order and preserves the state of individual duplicates on edit.</summary>
        ''' <param name="patterns">Expressions in matching priority order.</param>
        ''' <param name="previous">Earlier selection states grouped by expression.</param>
        Private Sub LoadRules(patterns As IEnumerable(Of String), previous As Dictionary(Of String, Queue(Of Boolean)))
            Dim validated As New List(Of String)()
            Dim validation As New RuleValidation()
            Dim line As Integer = 0
            Dim warning As String = Nothing
            For Each expression As String In patterns
                line += 1
                Try
                    validation.Add(expression, line)
                    validated.Add(expression)
                Catch ex As ArgumentException
                    If warning Is Nothing Then warning = $"Line {line}: {ex.GetBaseException().Message}"
                End Try
            Next
            If warning IsNot Nothing Then DarkPrompt.ShowPrompt(Me, "Invalid or duplicate rules skipped", warning)
            Dim keep As New HashSet(Of String)(validated, StringComparer.Ordinal)
            For Each key As String In ruleColors.Keys.ToArray()
                If Not keep.Contains(key) Then ruleColors.Remove(key)
            Next
            ResetRuleSort()
            updatingRules = True
            Try
                rules.Rows.Clear()
                Dim number As Integer = 0
                For Each pattern As String In validated
                    number += 1
                    Dim states As Queue(Of Boolean) = Nothing
                    Dim checked As Boolean = previous.TryGetValue(pattern, states) AndAlso states.Count > 0 AndAlso states.Dequeue()
                    Dim rowIndex As Integer = rules.Rows.Add(checked, number, pattern)
                    Dim tint As Color
                    If ruleColors.TryGetValue(pattern, tint) Then rules.Rows(rowIndex).Cells(3).Tag = ColorKey(tint)
                Next
            Finally
                updatingRules = False
            End Try
            RefreshRuleCount()
            results.Invalidate()
            ruleTabs.Invalidate()
        End Sub

        ''' <summary>Opens the bulk editor and retains checkbox states for matching occurrences.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub EditRuleList(sender As Object, e As EventArgs)
            Dim patterns As New List(Of String)(rules.RowCount)
            Dim previous As New Dictionary(Of String, Queue(Of Boolean))(StringComparer.Ordinal)
            For Each row As DataGridViewRow In OrderedRules()
                Dim pattern As String = CStr(row.Cells(2).Value)
                patterns.Add(pattern)
                Dim states As Queue(Of Boolean) = Nothing
                If Not previous.TryGetValue(pattern, states) Then
                    states = New Queue(Of Boolean)()
                    previous.Add(pattern, states)
                End If
                states.Enqueue(CBool(row.Cells(0).Value))
            Next
            Using editor As New DarkRuleEditor(patterns)
                If rules.CurrentRow IsNot Nothing AndAlso rules.CurrentRow.Selected Then editor.FocusLine(CInt(rules.CurrentRow.Cells(1).Value) - 1)
                If editor.ShowDialog(Me) = DialogResult.OK Then LoadRules(editor.Patterns, previous)
            End Using
        End Sub

        ''' <summary>Selects every rule unless every rule is already selected.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub ToggleAllRules(sender As Object, e As EventArgs)
            Dim check As Boolean = selectedRuleCount < rules.RowCount
            updatingRules = True
            Try
                For Each row As DataGridViewRow In rules.Rows
                    row.Cells(0).Value = check
                Next
            Finally
                updatingRules = False
            End Try
            RefreshRuleCount()
        End Sub

        ''' <summary>Restores the bundled list after confirmation.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub RestoreDefaultRules(sender As Object, e As EventArgs)
            If DarkPrompt.ShowPrompt(Me, "Restore default rules?", "This replaces the current list. Click Save to keep the changes.", "Restore") Then
                ruleColors.Clear()
                LoadRules(RuleDefaults.DefaultRegexes.Cast(Of String)(), New Dictionary(Of String, Queue(Of Boolean))(StringComparer.Ordinal))
                results.Invalidate()
            ruleTabs.Invalidate()
            End If
        End Sub

        ''' <summary>Persists rule text through the existing portable settings provider.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub SaveRuleList(sender As Object, e As EventArgs)
            Dim patterns As New StringCollection()
            For Each row As DataGridViewRow In OrderedRules()
                patterns.Add(CStr(row.Cells(2).Value))
            Next
            Try
                Dim colors As New StringCollection()
                colors.AddRange(ColorValues())
                My.Settings.RuleColors = colors
                My.Settings.Regexes = patterns
                My.Settings.RulesSaved = True
                My.Settings.Save()
                savedRules = RuleTexts()
                savedColors = ColorValues()
                SetStatus("Rules saved.", DarkTheme.TextColor)
            Catch ex As Exception When IsSettingsError(ex)
                SetStatus($"Could not save rules. {ex.Message}", DarkTheme.ErrorColor)
            End Try
        End Sub

        ''' <summary>Refreshes the rule summary and command state after edits.</summary>
        Private Sub RefreshRuleCount()
            If updatingRules Then Return
            selectedRuleCount = 0
            For Each row As DataGridViewRow In rules.Rows
                If CBool(row.Cells(0).Value) Then selectedRuleCount += 1
            Next
            ruleSummary.Text = $"{selectedRuleCount:N0} of {rules.RowCount:N0} selected"
            toggleRules.Text = If(rules.RowCount > 0 AndAlso selectedRuleCount = rules.RowCount, "Clear &all", "Select &all")
            If extensionError IsNot Nothing Then
                SetStatus(extensionError, DarkTheme.ErrorColor)
            ElseIf previewIsCurrent Then
                SetStatus("Results reflect the last search. Select a result to inspect its matching rules.", DarkTheme.Muted)
            End If
            UpdateActions()
        End Sub
    End Class
End Namespace

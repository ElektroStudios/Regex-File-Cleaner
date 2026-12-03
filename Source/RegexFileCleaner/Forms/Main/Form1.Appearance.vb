Imports System.Collections.Specialized
Imports System.Diagnostics
Imports System.Globalization
Imports System.IO

Namespace Global.RegexFileCleaner.Forms
    Partial Public NotInheritable Class Form1
        ''' <summary>Stores optional rule tints for the working rule list.</summary>
        Private ReadOnly ruleColors As New Dictionary(Of String, Color)(StringComparer.Ordinal)
        ''' <summary>Serialized colors used to detect unsaved edits.</summary>
        Private savedColors As String() = Array.Empty(Of String)()

        ''' <summary>Initializes appearance preferences and repository navigation.</summary>
        Private Sub ConfigureAppearance()
            Using stream As Stream = GetType(Form1).Assembly.GetManifestResourceStream("GitHub.png"),
                  source As New Bitmap(stream)
                Dim darkImage As New Bitmap(source, New Size(17, 17))
                Dim lightImage As New Bitmap(source, New Size(17, 17))
                For y As Integer = 0 To 16
                    For x As Integer = 0 To 16
                        darkImage.SetPixel(x, y, Color.FromArgb(darkImage.GetPixel(x, y).A, 191, 207, 221))
                    Next
                Next
                DarkTheme.Own(Me, darkImage, lightImage)
                github.Image = If(lightTheme.Checked, lightImage, darkImage)
                AddHandler lightTheme.CheckedChanged, Sub() github.Image = If(lightTheme.Checked, lightImage, darkImage)
            End Using
            AddHandler github.LinkClicked, AddressOf OpenRepository
            AddHandler lightTheme.CheckedChanged,
                Sub()
                    ApplyTheme()
                    If Not Visible Then Return
                    Try
                        My.Settings.LightTheme = lightTheme.Checked
                        My.Settings.Save()
                    Catch ex As Exception When IsSettingsError(ex)
                        SetStatus("Could not save the theme. " & ex.Message, DarkTheme.ErrorColor)
                    End Try
                End Sub
            AddHandler rules.CellPainting, AddressOf PaintSwatch
            AddHandler results.CellFormatting, AddressOf FormatMatch
            AddHandler rules.CellMouseClick,
                Sub(sender As Object, e As DataGridViewCellMouseEventArgs)
                    If e.RowIndex >= 0 AndAlso e.ColumnIndex = colorColumn.Index AndAlso e.Button = MouseButtons.Left AndAlso e.Clicks = 1 Then
                        PickColor(rules.Rows(e.RowIndex))
                    End If
                End Sub
            ruleMenu.Items.Add("Choose co&lor…", Nothing, Sub() PickColor(rules.CurrentRow))
            Dim clear As ToolStripItem = ruleMenu.Items.Add("Clear c&olor", Nothing, Sub() SetRuleColor(rules.CurrentRow, Color.Empty))
            AddHandler ruleMenu.Opening,
                Sub(sender As Object, e As ComponentModel.CancelEventArgs)
                    If Not e.Cancel Then clear.Enabled = ruleColors.ContainsKey(CStr(rules.CurrentRow.Cells(2).Value))
                End Sub
            ApplyTheme()
        End Sub

        ''' <summary>Applies the selected palette while retaining the current data and selection.</summary>
        Private Sub ApplyTheme()
            DarkTheme.Light = lightTheme.Checked
            DarkTheme.Apply(Me)
            ruleTabs.Invalidate()
            If statusIsError Then status.ForeColor = DarkTheme.ErrorColor
            If summaryIsError Then resultSummary.ForeColor = DarkTheme.ErrorColor
            github.LinkColor = If(DarkTheme.Light, Color.FromArgb(41, 74, 109), Color.FromArgb(191, 207, 221))
            github.ActiveLinkColor = github.LinkColor
            github.VisitedLinkColor = github.LinkColor
            For Each menu As ContextMenuStrip In {ruleMenu, resultMenu, modeMenu, presetMenu}
                DarkTheme.StyleMenu(menu, Font)
            Next
            search.BackColor = If(DarkTheme.Light, Color.FromArgb(49, 96, 138), Color.FromArgb(52, 78, 101))
            search.ForeColor = Color.White
            search.FlatAppearance.BorderColor = Color.FromArgb(100, 138, 171)
            ChooseAction(currentAction)
            If extensionError IsNot Nothing Then extensions.BackColor = If(DarkTheme.Light, Color.MistyRose, Color.FromArgb(78, 44, 44))
            UpdateActions()
        End Sub

        ''' <summary>Opens the project repository in the default browser.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub OpenRepository(sender As Object, e As EventArgs)
            Try
                Using launched As Process = Process.Start(New ProcessStartInfo("https://github.com/ElektroStudios/Regex-File-Cleaner") With {.UseShellExecute = True})
                End Using
            Catch ex As Exception When TypeOf ex Is ComponentModel.Win32Exception OrElse TypeOf ex Is InvalidOperationException
                SetStatus(ex.Message, DarkTheme.ErrorColor)
            End Try
        End Sub

        ''' <summary>Restores optional rule colors from the saved settings.</summary>
        ''' <param name="patterns">Expressions in matching priority order.</param>
        Private Sub ReadColors(patterns As StringCollection)
            Dim values As StringCollection = My.Settings.RuleColors
            ruleColors.Clear()
            If values Is Nothing OrElse values.Count <> patterns.Count Then Return
            For i As Integer = 0 To patterns.Count - 1
                Dim rgb As Integer
                If patterns(i) IsNot Nothing AndAlso values(i) IsNot Nothing AndAlso values(i).Length = 6 AndAlso
                   Integer.TryParse(values(i), NumberStyles.HexNumber, CultureInfo.InvariantCulture, rgb) Then
                    ruleColors(patterns(i)) = Color.FromArgb(rgb Or &HFF000000)
                End If
            Next
        End Sub

        ''' <summary>Serializes rule colors in matching priority order.</summary>
        ''' <returns>The serialized color entries in rule order.</returns>
        Friend Function ColorValues() As String()
            Dim values As New List(Of String)(rules.RowCount)
            For Each row As DataGridViewRow In OrderedRules()
                Dim tint As Color
                values.Add(If(ruleColors.TryGetValue(CStr(row.Cells(2).Value), tint), ColorKey(tint), "-"))
            Next
            Return values.ToArray()
        End Function

        ''' <summary>Encodes a rule tint for settings storage.</summary>
        ''' <param name="tint">User-selected rule color.</param>
        ''' <returns>A six-digit hexadecimal RGB value.</returns>
        Private Shared Function ColorKey(tint As Color) As String
            Return (tint.ToArgb() And &HFFFFFF).ToString("X6", CultureInfo.InvariantCulture)
        End Function

        ''' <summary>Opens the color picker for the selected expression.</summary>
        ''' <param name="row">Zero-based row in the current view.</param>
        Private Sub PickColor(row As DataGridViewRow)
            If row Is Nothing OrElse activeRun IsNot Nothing Then Return
            Using picker As New ColorDialog With {.FullOpen = True}
                Dim tint As Color
                If ruleColors.TryGetValue(CStr(row.Cells(2).Value), tint) Then picker.Color = tint
                If picker.ShowDialog(Me) = DialogResult.OK Then SetRuleColor(row, picker.Color)
            End Using
        End Sub

        ''' <summary>Assigns or clears the optional tint for a rule.</summary>
        ''' <param name="row">Zero-based row in the current view.</param>
        ''' <param name="tint">User-selected rule color.</param>
        Friend Sub SetRuleColor(row As DataGridViewRow, tint As Color)
            Dim pattern As String = CStr(row.Cells(2).Value)
            If tint.IsEmpty Then
                ruleColors.Remove(pattern)
            Else
                ruleColors(pattern) = tint
            End If
            row.Cells(colorColumn.Index).Tag = If(tint.IsEmpty, Nothing, ColorKey(tint))
            rules.InvalidateCell(colorColumn.Index, row.Index)
            results.Invalidate()
            ruleTabs.Invalidate()
        End Sub

        ''' <summary>Draws the rule preview with the same tint used for matching rows.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub PaintSwatch(sender As Object, e As DataGridViewCellPaintingEventArgs)
            If e.ColumnIndex <> colorColumn.Index OrElse e.RowIndex < 0 Then Return
            e.Paint(e.ClipBounds, e.PaintParts And Not DataGridViewPaintParts.ContentForeground)
            e.Handled = True
            Dim tint As Color
            If Not ruleColors.TryGetValue(CStr(rules.Rows(e.RowIndex).Cells(2).Value), tint) Then Return
            Using brush As New SolidBrush(DarkTheme.RuleTint(tint))
                e.Graphics.FillRectangle(brush, Rectangle.Inflate(e.CellBounds, -6, -4))
            End Using
        End Sub

        ''' <summary>Applies the matching rule's tint to a result row.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub FormatMatch(sender As Object, e As DataGridViewCellFormattingEventArgs)
            If currentScan Is Nothing OrElse e.RowIndex < 0 OrElse ruleColors.Count = 0 Then Return
            Dim index As Integer = ResultIndex(e.RowIndex)
            If index >= currentScan.Matches.Count Then Return
            Dim tint As Color
            If Not ruleColors.TryGetValue(currentScan.Matches(index).PrimaryMatch.Rule.Pattern, tint) Then Return
            Dim colorValue As Color = DarkTheme.RuleTint(tint)
            e.CellStyle.BackColor = colorValue
            e.CellStyle.SelectionBackColor = colorValue
            e.CellStyle.SelectionForeColor = DarkTheme.TextColor
        End Sub

    End Class
End Namespace

Imports System.IO
Imports RegexFileCleaner.Core

Namespace Global.RegexFileCleaner.Forms
    Partial Public NotInheritable Class Form1
        ''' <summary>Rule snapshot used to detect unsaved changes.</summary>
        Private savedRules As String()
        ''' <summary>Operation selected by the split button.</summary>
        Private currentAction As FileAction

        ''' <summary>Gets the operation that the next confirmation will use.</summary>
        ''' <value>The active file command, independent of caption or icon changes.</value>
        Friend ReadOnly Property SelectedAction As FileAction
            Get
                Return currentAction
            End Get
        End Property

        ''' <summary>Gets whether the user selected permanent deletion.</summary>
        ''' <value>True if the current action permanently deletes the selection.</value>
        Private ReadOnly Property permanent As Boolean
            Get
                Return currentAction = FileAction.Delete
            End Get
        End Property
        ''' <summary>Current extension validation error, or Nothing for valid input.</summary>
        Private extensionError As String

        ''' <summary>Reads expressions in priority order independently of grid sorting.</summary>
        ''' <returns>The current patterns in matching priority order.</returns>
        Private Function RuleTexts() As String()
            Dim entries As New List(Of String)(rules.RowCount)
            For Each row As DataGridViewRow In OrderedRules()
                entries.Add(CStr(row.Cells(2).Value))
            Next
            Return entries.ToArray()
        End Function

        ''' <summary>Connects action menus, presets and row commands.</summary>
        Private Sub ConfigureCommands()
            ConfigureGrids()
            ChooseAction(FileAction.Recycle)
            DarkTheme.SetSymbol(browse, &HE8B7)
            DarkTheme.SetSymbol(search, &HE721)
            DarkTheme.SetSymbol(stopRun, &HE71A)
            DarkTheme.SetSymbol(saveRules, &HE74E)
            DarkTheme.SetSymbol(restoreRules, &HE777)
            DarkTheme.SetSymbol(editRules, DarkTheme.EditSymbol)
            DarkTheme.SetSymbol(toggleRules, &HE762)
            DarkTheme.SetSymbol(selectAllMatches, &HE762)
            DarkTheme.SetSymbol(clearMatchSelection, &HE739)
            DarkTheme.SetSymbol(presets, &HE71C)
            DarkTheme.SetSymbol(recycle, &HE74D)
            For Each panel As Control In {folderLayout, ruleSection, resultSection}
                AddHandler panel.Paint, AddressOf DarkTheme.Outline
            Next
            For Each menu As ContextMenuStrip In {modeMenu, ruleMenu, resultMenu, presetMenu}
                DarkTheme.StyleMenu(menu, Font)
            Next
            AddPreset("&All files", "*")
            AddPreset("A&udio files", "mp3; flac; wav; m4a; ogg; opus; aac; wma; ape; alac; aiff; wv")
            AddPreset("&Image files", "jpg; jpeg; png; gif; bmp; webp; tif; tiff; avif; heic; svg")
            AddPreset("&Video files", "mp4; mkv; avi; mov; webm; wmv; m4v; mpg; mpeg")
            AddPreset("&Documents", "pdf; txt; doc; docx; xls; xlsx; ppt; pptx; rtf; odt")
            AddPreset("A&rchives", "zip; rar; 7z; tar; gz; bz2; xz")
            AddHandler presets.Click, Sub() presetMenu.Show(presets, 0, presets.Height)
            pathTip.SetToolTip(folderCaption, "Choose where to start the search.")
            pathTip.SetToolTip(folderPath, "Enter a folder path, paste an environment variable such as %USERPROFILE%, or drop a folder here.")
            pathTip.SetToolTip(browse, "Choose the input folder.")
            pathTip.SetToolTip(recursiveSearch, "Search inside subfolders as well as the input folder.")
            pathTip.SetToolTip(foldersOnly, "Apply the rules to folder names. Clear this box to match file names instead.")
            pathTip.SetToolTip(extensionCaption, "Limit the search to the file types listed here.")
            pathTip.SetToolTip(extensions, "Separate extensions with semicolons, for example mp3; .flac. Use * for all file types.")
            pathTip.SetToolTip(presets, "Choose a list of file extensions for audio, video, images, documents or archives.")
            pathTip.SetToolTip(ruleCaption, "All checked rules are tested. Select a rule tab to inspect its captures. The first matching rule sets the row color.")
            pathTip.SetToolTip(ruleSummary, "Shows how many rules will be used for the next search.")
            pathTip.SetToolTip(editRules, "Edit all rules, starting at the selected rule.")
            pathTip.SetToolTip(toggleRules, "Check all rules, or clear them if they are all checked.")
            pathTip.SetToolTip(restoreRules, "Restore the default rules. Click Save to keep the changes.")
            pathTip.SetToolTip(saveRules, "Save the current rules and their colors for the next time you open the app.")
            pathTip.SetToolTip(resultCaption, "Check the files or folders you want to act on. Skipped entries cannot be checked.")
            pathTip.SetToolTip(resultSummary, "Shows the number scanned, the matches found, your current selection and any skipped entries.")
            pathTip.SetToolTip(selectAllMatches, "Check all matching files or folders in the results.")
            pathTip.SetToolTip(clearMatchSelection, "Uncheck every result without removing it from the list.")
            pathTip.SetToolTip(showFullPaths, "Show each result's full path. Clear this box to show only its name.")
            pathTip.SetToolTip(showSkipped, "Show entries that could not be checked and why they were skipped.")
            pathTip.SetToolTip(search, "Find matches in the input folder without changing any files. This replaces the previous results.")
            pathTip.SetToolTip(stopRun, "Stop the current operation. Completed changes will be kept.")
            pathTip.SetToolTip(removalOptions, "Click to open or close the action menu (Alt+M). Scroll here to change the action without running it.")
            pathTip.SetToolTip(lightTheme, "Use light colors. Clear this box to return to the dark theme.")
            pathTip.SetToolTip(github, "Open the Regex File Cleaner repository in your web browser.")
            pathTip.SetToolTip(status, status.Text)
            AddHandler recursiveSearch.CheckedChanged, Sub() InvalidatePreview()
            AddHandler foldersOnly.CheckedChanged, Sub() InvalidatePreview()
            AddHandler extensions.TextChanged, Sub() InvalidatePreview()
            AddHandler showSkipped.CheckedChanged, Sub() RebuildView()
            AddHandler showFullPaths.CheckedChanged,
                Sub()
                    fullPathColumn.HeaderText = If(showFullPaths.Checked, "Full path", "Name")
                    results.MeasureHeaders()
                    If sortedColumn = ResultPathColumn Then RefreshResultOrder()
                    results.Invalidate()
                End Sub
            modeMenu.Items.Add("&Send to Recycle Bin", Nothing, Sub() ChooseAction(FileAction.Recycle))
            modeMenu.Items.Add("&Delete permanently…", Nothing, Sub() ChooseAction(FileAction.Delete))
            modeMenu.Items.Add("&Copy to...", Nothing, Sub() ChooseAction(FileAction.Copy))
            modeMenu.Items.Add("&Move to...", Nothing, Sub() ChooseAction(FileAction.Move))
            AddHandler removalOptions.WheelStep, AddressOf CycleAction
            AddHandler modeMenu.Closed, AddressOf ActionMenuClosed
            AddHandler removalOptions.MouseDown, AddressOf ActionArrowDown
            AddHandler removalOptions.KeyDown, Sub() ignoreRelease = False
            AddHandler removalOptions.Click, AddressOf ToggleActionMenu
            ruleMenu.Items.Add("&Copy to clipboard", Nothing, AddressOf CopyRule)
            ruleMenu.Items.Add("&Edit…", Nothing, AddressOf EditOneRule)
            ruleMenu.Items.Add("&Remove", Nothing, AddressOf DeleteRule)
            AddHandler rules.KeyDown,
                Sub(sender As Object, e As KeyEventArgs)
                    If rules.CurrentRow Is Nothing OrElse activeRun IsNot Nothing Then Return
                    Select Case e.KeyData
                        Case Keys.Apps, Keys.Shift Or Keys.F10
                            Dim cell As Rectangle = rules.GetCellDisplayRectangle(2, rules.CurrentRow.Index, True)
                            ruleMenu.Show(rules, cell.Left, cell.Bottom)
                        Case Keys.F2
                            EditOneRule(sender, e)
                        Case Keys.Delete
                            DeleteRule(sender, e)
                        Case Else
                            Return
                    End Select
                    e.SuppressKeyPress = True
                End Sub
            AddHandler rules.CellMouseDown,
                Sub(sender As Object, e As DataGridViewCellMouseEventArgs)
                    If e.Button <> MouseButtons.Right OrElse e.RowIndex < 0 OrElse activeRun IsNot Nothing Then Return
                    rules.CurrentCell = rules.Rows(e.RowIndex).Cells(2)
                    rules.CurrentRow.Selected = True
                    ruleMenu.Show(Cursor.Position)
                End Sub
        End Sub

        ''' <summary>Routes keyboard commands before normal control input.</summary>
        ''' <param name="msg">Window message carrying the key command.</param>
        ''' <param name="keyData">Key code and active modifiers.</param>
        ''' <returns>True if the command was handled and should not be dispatched again.</returns>
        Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
            If keyData = (Keys.Alt Or Keys.M) AndAlso removalOptions.Enabled Then
                ignoreRelease = False
                removalOptions.PerformClick()
                Return True
            End If
            Return MyBase.ProcessCmdKey(msg, keyData)
        End Function

        ''' <summary>Adds a named extension filter to the presets menu.</summary>
        ''' <param name="label">Caption displayed for the preset.</param>
        ''' <param name="filter">Semicolon-separated preset extensions.</param>
        Private Sub AddPreset(label As String, filter As String)
            presetMenu.Items.Add(label, Nothing, Sub() extensions.Text = filter)
        End Sub

        ''' <summary>Message timestamp used to avoid reopening a dismissed menu.</summary>
        Private dismissedOnPress As Integer?
        ''' <summary>Suppresses the release belonging to a menu dismissal.</summary>
        Private ignoreRelease As Boolean

        ' A dropdown can close on the initial mouse-down, before the button receives Click.
        ''' <summary>Records whether a press dismissed the menu to avoid reopening it on release.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub ActionMenuClosed(sender As Object, e As ToolStripDropDownClosedEventArgs)
            dismissedOnPress = Nothing
            If e.CloseReason = ToolStripDropDownCloseReason.AppClicked AndAlso
                removalOptions.ClientRectangle.Contains(removalOptions.PointToClient(MousePosition)) Then
                dismissedOnPress = NativeMethods.GetMessageTime()
            End If
        End Sub

        ''' <summary>Detects a press that closes the already open action menu.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub ActionArrowDown(sender As Object, e As MouseEventArgs)
            ignoreRelease = e.Button = MouseButtons.Left AndAlso
                (modeMenu.Visible OrElse (dismissedOnPress.HasValue AndAlso dismissedOnPress.Value = NativeMethods.GetMessageTime()))
            dismissedOnPress = Nothing
        End Sub

        ''' <summary>Opens or dismisses the available file operations.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub ToggleActionMenu(sender As Object, e As EventArgs)
            Dim closeOnly As Boolean = ignoreRelease
            ignoreRelease = False
            If modeMenu.Visible Then
                modeMenu.Close()
            ElseIf Not closeOnly Then
                modeMenu.Show(removalOptions, New Point(removalOptions.Width, 0), ToolStripDropDownDirection.AboveLeft)
            End If
        End Sub

        ''' <summary>Changes the selected operation by the requested number of wheel steps.</summary>
        ''' <param name="stepCount">Signed number of action menu steps.</param>
        Private Sub CycleAction(stepCount As Integer)
            If activeRun IsNot Nothing OrElse Not removalOptions.Enabled OrElse modeMenu.Visible Then Return
            Dim count As Integer = modeMenu.Items.Count
            Dim nextIndex As Integer = InteractionBounds.ActionIndex(CInt(currentAction), stepCount, count)
            If nextIndex = CInt(currentAction) Then Return
            ChooseAction(CType(nextIndex, FileAction))
        End Sub

        ''' <summary>Applies the caption, glyph and color of the chosen operation.</summary>
        ''' <param name="value">Operation to display on the action button.</param>
        Private Sub ChooseAction(value As FileAction)
            currentAction = value
            Select Case value
                Case FileAction.Copy
                    recycle.Text = "Cop&y to..."
                    pathTip.SetToolTip(recycle, "Choose a destination and review the selected files or folders before copying.")
                    DarkTheme.SetSymbol(recycle, &HE8C8)
                Case FileAction.Move
                    recycle.Text = "M&ove to..."
                    pathTip.SetToolTip(recycle, "Choose a destination and review the selected files or folders before moving them.")
                    DarkTheme.SetSymbol(recycle, &HE8DE)
                Case FileAction.Delete
                    recycle.Text = "Delete pe&rmanently"
                    pathTip.SetToolTip(recycle, "Review the selection before deleting it permanently. This cannot be undone.")
                    DarkTheme.SetSymbol(recycle, &HE783)
                Case Else
                    recycle.Text = "Send to &Recycle Bin"
                    pathTip.SetToolTip(recycle, "Review the selection before sending it to the Recycle Bin.")
                    DarkTheme.SetSymbol(recycle, &HE74D)
            End Select
            recycle.ForeColor = Color.White
            recycle.BackColor = DarkTheme.ActionColor(value, False)
            recycle.FlatAppearance.BorderColor = ControlPaint.Light(recycle.BackColor)
        End Sub

        ''' <summary>Copies the current expression to the clipboard.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub CopyRule(sender As Object, e As EventArgs)
            Try
                Clipboard.SetText(CStr(rules.CurrentRow.Cells(2).Value))
            Catch ex As Runtime.InteropServices.ExternalException
                SetStatus(ex.Message, DarkTheme.ErrorColor)
            End Try
        End Sub

        ''' <summary>Opens the editor for the selected rule only.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub EditOneRule(sender As Object, e As EventArgs)
            Dim row As DataGridViewRow = rules.CurrentRow
            Using dialog As New DarkRuleEditor(RuleTexts(), CInt(row.Cells(1).Value) - 1)
                If dialog.ShowDialog(Me) = DialogResult.OK Then
                    Dim original As String = CStr(row.Cells(2).Value)
                    Dim tint As Color
                    If ruleColors.TryGetValue(original, tint) Then
                        ruleColors.Remove(original)
                        ruleColors(dialog.Patterns(0)) = tint
                    End If
                    row.Cells(2).Value = dialog.Patterns(0)
                    rules.InvalidateRow(row.Index)
                    results.Invalidate()
                End If
            End Using
        End Sub

        ''' <summary>Removes the selected expression from the working rule list.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub DeleteRule(sender As Object, e As EventArgs)
            Dim index As Integer = rules.CurrentRow.Index
            updatingRules = True
            Try
                Dim number As Integer = CInt(rules.Rows(index).Cells(1).Value)
                ruleColors.Remove(CStr(rules.Rows(index).Cells(2).Value))
                rules.Rows.RemoveAt(index)
                results.Invalidate()
                For Each row As DataGridViewRow In rules.Rows
                    Dim value As Integer = CInt(row.Cells(1).Value)
                    If value > number Then row.Cells(1).Value = value - 1
                Next
            Finally
                updatingRules = False
            End Try
            RefreshRuleCount()
        End Sub

        ''' <summary>Selects the current display form of a result path.</summary>
        ''' <param name="index">Zero-based entry index.</param>
        ''' <returns>The full path or leaf name according to the display preference.</returns>
        Private Function DisplayPath(index As Integer) As String
            Return If(showFullPaths.Checked, GetResultPath(index), resultNames(index))
        End Function

        ''' <summary>Chooses the noun appropriate for the scanned entry type.</summary>
        ''' <returns>The item noun for the current file or folder search.</returns>
        Private Function ItemKind() As String
            Return If(If(currentScan Is Nothing, foldersOnly.Checked, resultFolders), "folders", "files")
        End Function

        ''' <summary>Performs the selected removal method on a verified item.</summary>
        ''' <param name="item">Snapshot of the entry being processed.</param>
        ''' <param name="owner">Parent window for the operation.</param>
        ''' <param name="deletePermanently">Whether permanent deletion was explicitly selected.</param>
        ''' <returns>The removal disposition confirmed by the selected operation.</returns>
        Private Shared Function RemoveItem(item As FileMatch, owner As IWin32Window, deletePermanently As Boolean) As RemovalDisposition
            If Not deletePermanently Then Return WindowsRecycleBin.RecycleFile(item.FilePath, owner)
            If item.IsFolder Then
                Directory.Delete(item.ExtendedPath, recursive:=True)
            Else
                File.Delete(item.ExtendedPath)
            End If
            Return RemovalDisposition.Deleted
        End Function
    End Class
End Namespace

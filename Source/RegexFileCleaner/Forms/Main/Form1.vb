Imports System.Collections.Specialized
Imports System.Configuration
Imports System.Globalization
Imports System.IO
Imports System.ComponentModel
Imports System.Threading
Imports RegexFileCleaner.Core

Namespace Global.RegexFileCleaner.Forms
    ''' <summary>Coordinates rule selection, read-only previews and confirmed recycling.</summary>
    Public NotInheritable Partial Class Form1

        ''' <summary>Completes the initial layout and prepares the window for interaction.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnShown(e As EventArgs)
            MyBase.OnShown(e)
            If Not DesignMode Then
                PerformLayout()
                Refresh()
                Opacity = 1
            End If
        End Sub

        ''' <summary>Controls that accept a single input folder while idle.</summary>
        Private ReadOnly folderDropTargets As New List(Of Control)()

        ''' <summary>Snapshot backing the visible results.</summary>
        Private currentScan As ScanResult
        ''' <summary>Indicates whether the snapshot contains directory matches.</summary>
        Private resultFolders As Boolean
        ''' <summary>Scan indices explicitly excluded from the current view.</summary>
        Private ReadOnly removed As New HashSet(Of Integer)()
        ''' <summary>Number of matches remaining after manual exclusions.</summary>
        Private visibleMatches As Integer
        ''' <summary>Tracks whether a completed preview is available.</summary>
        Private previewIsCurrent As Boolean
        ''' <summary>Index of the result selection column.</summary>
        Private Const ResultCheckColumn As Integer = 0
        ''' <summary>Index of the matching rule number column.</summary>
        Private Const ResultRuleColumn As Integer = 1
        ''' <summary>Index of the name or full path column.</summary>
        Private Const ResultPathColumn As Integer = 2
        ''' <summary>Index of the result diagnostic column.</summary>
        Private Const ResultOutcomeColumn As Integer = 3
        ''' <summary>Selection flags indexed by original scan position.</summary>
        Private checkedMatches As Boolean() = Array.Empty(Of Boolean)()
        ''' <summary>Number of selected matches eligible for the operation.</summary>
        Private checkedMatchCount As Integer
        ''' <summary>Maps visible rows to immutable scan indices.</summary>
        Private resultOrder As Integer()
        ''' <summary>Current result sort column.</summary>
        Private sortedColumn As Integer = -1
        ''' <summary>Direction of the active result ordering.</summary>
        Private sortDirection As SortOrder = SortOrder.None
        ''' <summary>Cancellation source for the running search or file operation.</summary>
        Private activeRun As CancellationTokenSource
        ''' <summary>Requests closure when the active operation stops.</summary>
        Private closeWhenFinished As Boolean
        ''' <summary>Suppresses change handling during bulk rule updates.</summary>
        Private updatingRules As Boolean
        ''' <summary>Number of enabled regular expressions.</summary>
        Private selectedRuleCount As Integer
        ''' <summary>Fraction of the current operation completed.</summary>
        Private progressFraction As Double

        ''' <summary>Initializes the workspace and connects runtime behavior.</summary>
        Public Sub New()
            Dim runtime As Boolean = LicenseManager.UsageMode <> LicenseUsageMode.Designtime
            If runtime Then
                Try
                    DarkTheme.Light = My.Settings.LightTheme
                Catch ex As Exception When IsSettingsError(ex)
                    DarkTheme.Light = False
                End Try
                BackColor = DarkTheme.Canvas
                Opacity = 0
            End If
            InitializeComponent()
            If runtime Then lightTheme.Checked = DarkTheme.Light
            If LicenseManager.UsageMode = LicenseUsageMode.Designtime Then Return

            DarkTheme.OwnFonts(Me, ruleCaption.Font, resultCaption.Font)
            DarkTheme.UseDarkCaption(Me)
            Text = $"{My.Application.Info.Title} {My.Application.Info.Version}"
            Dim applicationIcon As Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath)
            If applicationIcon IsNot Nothing Then
                DarkTheme.Own(Me, applicationIcon)
                Icon = applicationIcon
            End If
            AddHandler Disposed, AddressOf ReleaseOperation
            rules.AttachScrollTracks(ruleVerticalTrack, ruleHorizontalTrack)
            results.AttachScrollTracks(resultVerticalTrack, resultHorizontalTrack)
            ConfigureCommands()
            WireEvents()
            ConfigureAppearance()
            selectedPath.AttachTrack(detailsScroll)
            AddHandler ruleTabs.SelectionChanged, AddressOf RenderRuleTab
            ConfigureLayout()
            UpdateActions()
        End Sub

        ''' <summary>Loads the portable user settings and handles a damaged settings file.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnLoad(e As EventArgs)
            MyBase.OnLoad(e)
            If DesignMode Then Return
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("en-US")
            Thread.CurrentThread.CurrentUICulture = CultureInfo.GetCultureInfo("en-US")
            Try
                Dim patterns As StringCollection = My.Settings.Regexes
                If patterns Is Nothing OrElse (patterns.Count = 0 AndAlso Not My.Settings.RulesSaved) Then
                    patterns = RuleDefaults.DefaultRegexes
                End If
                ReadColors(patterns)
                LoadRules(patterns.Cast(Of String)(), New Dictionary(Of String, Queue(Of Boolean))(StringComparer.Ordinal))
            Catch ex As Exception When IsSettingsError(ex)
                LoadRules(RuleDefaults.DefaultRegexes.Cast(Of String)(), New Dictionary(Of String, Queue(Of Boolean))(StringComparer.Ordinal))
                SetStatus($"Could not load saved rules. Defaults loaded. {ex.Message}", DarkTheme.ErrorColor)
            End Try
            savedRules = RuleTexts()
            savedColors = ColorValues()
            rules.MeasureHeaders()
            results.MeasureHeaders()
            patternColumn.Width = Math.Max(patternColumn.MinimumWidth, ruleHost.ClientSize.Width - useColumn.Width - ruleIndexColumn.Width - colorColumn.Width - 8)
            fullPathColumn.Width = Math.Max(fullPathColumn.MinimumWidth, resultHost.ClientSize.Width - recycleColumn.Width - matchedRuleColumn.Width - 8)
            ActiveControl = folderPath
        End Sub

        ''' <summary>Defers closing until the active scan or shell operation stops.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            MyBase.OnFormClosing(e)
            If e.Cancel Then Return
            If activeRun IsNot Nothing AndAlso e.CloseReason = CloseReason.UserClosing Then
                e.Cancel = True
                If closeWhenFinished OrElse askingToStop Then Return
                Dim requested As CancellationTokenSource = activeRun
                If searching AndAlso Not requested.IsCancellationRequested Then
                    askingToStop = True
                    Try
                        If Not ConfirmStopSearch() Then Return
                    Finally
                        askingToStop = False
                    End Try
                End If
                ' A modal prompt pumps messages. Completion may already have disposed this run.
                If activeRun Is Nothing Then
                    BeginInvoke(New Action(AddressOf Close))
                ElseIf activeRun Is requested Then
                    closeWhenFinished = True
                    If Not requested.IsCancellationRequested Then CancelRun()
                End If
            ElseIf Not e.Cancel AndAlso savedRules IsNot Nothing AndAlso (Not savedRules.SequenceEqual(RuleTexts(), StringComparer.Ordinal) OrElse Not savedColors.SequenceEqual(ColorValues())) Then
                e.Cancel = Not DarkPrompt.ShowPrompt(Me, "Unsaved rules", "Exit without saving the changes to your regular expressions?", "Exit without saving")
                If e.Cancel Then closeWhenFinished = False
            End If
        End Sub

        ''' <summary>Connects commands, virtual grid data and folder input events.</summary>
        Private Sub WireEvents()
            AddHandler includeExtensions.CheckedChanged, Sub() InvalidatePreview()
            pathTip.SetToolTip(includeExtensions, "Include the extension when applying rules, for example song.mp3 instead of song. The file type filter still applies.")
            AddHandler resultSummary.TextChanged, Sub()
                                                      summaryIsError = False
                                                      resultSummary.ForeColor = DarkTheme.Muted
                                                  End Sub
            AddHandler browse.Click, AddressOf BrowseFolder
            AddHandler folderPath.TextChanged, Sub() InvalidatePreview()
            WireFolderDropTargets()
            AddHandler progressTrack.SizeChanged, Sub() UpdateProgress(progressFraction)
            AddHandler search.Click, AddressOf StartScan
            AddHandler recycle.Click, AddressOf ConfirmRecycle
            AddHandler stopRun.Click, Sub() CancelRun()
            AddHandler editRules.Click, AddressOf EditRuleList
            AddHandler toggleRules.Click, AddressOf ToggleAllRules
            AddHandler restoreRules.Click, AddressOf RestoreDefaultRules
            AddHandler saveRules.Click, AddressOf SaveRuleList
            AddHandler rules.CellPainting, AddressOf PaintCheckBox
            AddHandler rules.CellMouseClick, AddressOf ClickRuleCheckBox
            AddHandler rules.CellMouseDoubleClick, AddressOf DoubleClickRule
            AddHandler rules.KeyDown, AddressOf ToggleRuleWithKeyboard
            AddHandler rules.CellValueChanged, Sub() RefreshRuleCount()
            AddHandler results.CellPainting, AddressOf PaintCheckBox
            AddHandler results.KeyDown, AddressOf ToggleResultWithKeyboard
            AddHandler results.KeyPress, AddressOf JumpToResult
            AddHandler rules.ToggleRequested, AddressOf ToggleRule
            AddHandler results.ToggleRequested, AddressOf ToggleMatch
            AddHandler selectAllMatches.Click, Sub() SetMatchSelection(True)
            AddHandler clearMatchSelection.Click, Sub() SetMatchSelection(False)
            AddHandler results.CellValueNeeded, AddressOf SupplyResultValue
            AddHandler results.ColumnHeaderMouseClick, AddressOf SortResultColumn
            AddHandler results.CurrentCellChanged, Sub() UpdateSelectedPath()
            AddHandler selectedPath.KeyDown,
                Sub(sender As Object, e As KeyEventArgs)
                    If e.KeyData = (Keys.Control Or Keys.A) Then
                        selectedPath.SelectAll()
                        e.SuppressKeyPress = True
                    End If
                End Sub
        End Sub

        ''' <summary>Identifies access errors when loading or saving local settings.</summary>
        ''' <param name="errorValue">Exception to classify.</param>
        ''' <returns>True for a configuration or access failure handled by the application.</returns>
        Private Shared Function IsSettingsError(errorValue As Exception) As Boolean
            Return TypeOf errorValue Is ConfigurationErrorsException OrElse TypeOf errorValue Is InvalidOperationException OrElse
                TypeOf errorValue Is IOException OrElse TypeOf errorValue Is UnauthorizedAccessException OrElse
                TypeOf errorValue Is Security.SecurityException
        End Function
    End Class
End Namespace

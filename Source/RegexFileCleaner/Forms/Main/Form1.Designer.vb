Namespace Global.RegexFileCleaner.Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class Form1
        Inherits Global.System.Windows.Forms.Form

        ''' <summary>Owns nonvisual components disposed with this form.</summary>
        Private components As Global.System.ComponentModel.IContainer

        ''' <summary>Releases owned resources before delegating disposal to the base class.</summary>
        ''' <param name="disposing">True to release managed resources during explicit disposal.</param>
        <Global.System.Diagnostics.DebuggerNonUserCode()>
        Protected Overrides Sub Dispose(disposing As Boolean)
            Try
                If disposing AndAlso components IsNot Nothing Then components.Dispose()
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        ''' <summary>Constructs the designer controls and configures their layout and tab order.</summary>
        <Global.System.Diagnostics.DebuggerStepThrough()>
        Private Sub InitializeComponent()
            Me.components = New Global.System.ComponentModel.Container()
            Me.showSkipped = New CheckBox()
            Me.lightTheme = New CheckBox()
            Me.github = New LinkLabel()
            Me.toolsRow = New BufferedLayout()
            Me.includeExtensions = New CheckBox()
            Me.ruleHost = New BufferedPanel()
            Me.ruleHorizontalTrack = New DarkScrollBar()
            Me.viewOptions = New BufferedPanel()
            Me.colorColumn = New DataGridViewTextBoxColumn()
            Me.filters = New BufferedLayout()
            Me.recursiveSearch = New CheckBox()
            Me.foldersOnly = New CheckBox()
            Me.showFullPaths = New CheckBox()
            Me.extensionCaption = New Label()
            Me.extensions = New SelectionTextBox()
            Me.presets = New ActionButton()
            Me.removalOptions = New ActionButton()
            Me.ruleMenu = New ContextMenuStrip(Me.components)
            Me.modeMenu = New ContextMenuStrip(Me.components)
            Me.presetMenu = New ContextMenuStrip(Me.components)
            Me.resultMenu = New ContextMenuStrip(Me.components)
            Me.resultHost = New BufferedPanel()
            Me.mainLayout = New BufferedLayout()
            Me.folderLayout = New BufferedLayout()
            Me.folderCaption = New Label()
            Me.folderPath = New SelectionTextBox()
            Me.browse = New ActionButton()
            Me.search = New ActionButton()
            Me.recycle = New ActionButton()
            Me.selectAllMatches = New ActionButton()
            Me.clearMatchSelection = New ActionButton()
            Me.stopRun = New ActionButton()
            Me.editRules = New ActionButton()
            Me.toggleRules = New ActionButton()
            Me.restoreRules = New ActionButton()
            Me.saveRules = New ActionButton()
            Me.workspaceLayout = New SplitContainer()
            Me.ruleSection = New BufferedLayout()
            Me.ruleCaption = New Label()
            Me.ruleSummary = New Label()
            Me.ruleViewport = New Panel()
            Me.resultSection = New BufferedLayout()
            Me.resultCaption = New Label()
            Me.resultSummary = New BufferedLabel()
            Me.resultBody = New BufferedPanel()
            Me.detailsSplitter = New Splitter()
            Me.resultViewport = New Panel()
            Me.ruleActions = New ActionFlow()
            Me.pathStrip = New BufferedLayout()
            Me.resultToolbar = New BufferedPanel()
            Me.selectedPath = New MatchDetails()
            Me.resultActions = New ActionFlow()
            Me.rules = New DarkGrid()
            Me.results = New DarkGrid()
            Me.useColumn = New DataGridViewCheckBoxColumn()
            Me.ruleIndexColumn = New DataGridViewTextBoxColumn()
            Me.patternColumn = New DataGridViewTextBoxColumn()
            Me.recycleColumn = New DataGridViewCheckBoxColumn()
            Me.matchedRuleColumn = New DataGridViewTextBoxColumn()
            Me.fullPathColumn = New DataGridViewTextBoxColumn()
            Me.outcomeColumn = New DataGridViewTextBoxColumn()
            Me.ruleVerticalTrack = New DarkScrollBar()
            Me.resultVerticalTrack = New DarkScrollBar()
            Me.resultHorizontalTrack = New DarkScrollBar()
            Me.footerLayout = New BufferedLayout()
            Me.status = New BufferedLabel()
            Me.commands = New ActionFlow()
            Me.progressTrack = New BufferedPanel()
            Me.progressFill = New Panel()
            Me.pathTip = New ToolTip(Me.components)
            CType(Me.rules, Global.System.ComponentModel.ISupportInitialize).BeginInit()
            CType(Me.results, Global.System.ComponentModel.ISupportInitialize).BeginInit()
            Me.filters.SuspendLayout()
            Me.mainLayout.SuspendLayout()
            Me.folderLayout.SuspendLayout()
            CType(Me.workspaceLayout, Global.System.ComponentModel.ISupportInitialize).BeginInit()
            Me.workspaceLayout.Panel1.SuspendLayout()
            Me.workspaceLayout.Panel2.SuspendLayout()
            Me.workspaceLayout.SuspendLayout()
            Me.ruleSection.SuspendLayout()
            Me.ruleViewport.SuspendLayout()
            Me.resultSection.SuspendLayout()
            Me.resultBody.SuspendLayout()
            Me.resultViewport.SuspendLayout()
            Me.ruleActions.SuspendLayout()
            Me.pathStrip.SuspendLayout()
            Me.resultActions.SuspendLayout()
            Me.footerLayout.SuspendLayout()
            Me.commands.SuspendLayout()
            Me.progressTrack.SuspendLayout()
            Me.progressFill.SuspendLayout()
            Me.SuspendLayout()

            Me.mainLayout.Dock = DockStyle.Fill
            Me.mainLayout.RowCount = 4
            Me.mainLayout.ColumnCount = 1
            Me.mainLayout.Padding = New Padding(22, 15, 22, 14)
            Me.mainLayout.Name = "mainLayout"
            Me.mainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 117.0F))
            Me.mainLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            Me.mainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 63.0F))
            Me.mainLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 41.0F))
            Me.mainLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            Me.folderLayout.Dock = DockStyle.Fill
            Me.folderLayout.RowCount = 2
            Me.folderLayout.ColumnCount = 3
            Me.folderLayout.BackColor = Color.FromArgb(40, 40, 40)
            Me.folderLayout.Padding = New Padding(12, 4, 12, 7)
            Me.folderLayout.Margin = New Padding(0, 0, 0, 12)
            Me.folderLayout.Name = "folderLayout"
            Me.folderLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 36.0F))
            Me.folderLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            Me.folderLayout.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            Me.folderLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            Me.folderLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120.0F))
            Me.folderCaption.Text = "Input folder:"
            Me.folderCaption.ForeColor = Color.FromArgb(179, 179, 179)
            Me.folderCaption.AutoSize = True
            Me.folderCaption.Anchor = AnchorStyles.Left
            Me.folderCaption.AutoEllipsis = True
            Me.folderCaption.TextAlign = ContentAlignment.MiddleLeft
            Me.folderCaption.Margin = New Padding(0, 0, 10, 0)
            Me.folderCaption.Name = "folderCaption"
            Me.folderPath.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            Me.folderPath.Margin = New Padding(0, 0, 10, 0)
            Me.folderPath.BorderStyle = BorderStyle.FixedSingle
            Me.folderPath.BackColor = Color.FromArgb(30, 30, 30)
            Me.folderPath.ForeColor = Color.FromArgb(224, 224, 224)
            Me.folderPath.AccessibleName = "Folder path"
            Me.folderPath.Name = "folderPath"
            Me.browse.Text = "&Browse…"
            Me.browse.Size = New Size(120, 33)
            Me.browse.FlatStyle = FlatStyle.Flat
            Me.browse.BackColor = Color.FromArgb(49, 49, 49)
            Me.browse.ForeColor = Color.FromArgb(224, 224, 224)
            Me.browse.UseVisualStyleBackColor = False
            Me.browse.Margin = Padding.Empty
            Me.browse.Anchor = AnchorStyles.Left
            Me.browse.Cursor = Cursors.Hand
            Me.browse.AutoEllipsis = True
            Me.browse.Name = "browse"
            Me.browse.FlatAppearance.BorderColor = Color.FromArgb(79, 79, 79)
            Me.browse.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 63)
            Me.browse.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 49, 49)
            Me.search.Text = "&Search"
            Me.search.Size = New Size(126, 33)
            Me.search.FlatStyle = FlatStyle.Flat
            Me.search.BackColor = Color.FromArgb(52, 73, 90)
            Me.search.ForeColor = Color.FromArgb(224, 224, 224)
            Me.search.UseVisualStyleBackColor = False
            Me.search.Margin = New Padding(0, 0, 8, 0)
            Me.search.Cursor = Cursors.Hand
            Me.search.AutoEllipsis = True
            Me.search.Name = "search"
            Me.search.FlatAppearance.BorderColor = Color.FromArgb(102, 140, 169)
            Me.search.FlatAppearance.MouseOverBackColor = Color.FromArgb(65, 90, 109)
            Me.search.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 49, 49)
            Me.recycle.Text = "Send to &Recycle Bin"
            Me.recycle.Size = New Size(205, 33)
            Me.recycle.FlatStyle = FlatStyle.Flat
            Me.recycle.BackColor = Color.FromArgb(49, 49, 49)
            Me.recycle.ForeColor = Color.FromArgb(224, 224, 224)
            Me.recycle.UseVisualStyleBackColor = False
            Me.recycle.Margin = Padding.Empty
            Me.recycle.Cursor = Cursors.Hand
            Me.recycle.AutoEllipsis = True
            Me.recycle.Name = "recycle"
            Me.recycle.FlatAppearance.BorderColor = Color.FromArgb(79, 79, 79)
            Me.recycle.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 63)
            Me.recycle.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 49, 49)
            Me.selectAllMatches.Text = "Select a&ll"
            Me.selectAllMatches.Size = New Size(112, 33)
            Me.selectAllMatches.FlatStyle = FlatStyle.Flat
            Me.selectAllMatches.BackColor = Color.FromArgb(49, 49, 49)
            Me.selectAllMatches.ForeColor = Color.FromArgb(224, 224, 224)
            Me.selectAllMatches.UseVisualStyleBackColor = False
            Me.selectAllMatches.Margin = New Padding(0, 0, 8, 0)
            Me.selectAllMatches.Cursor = Cursors.Hand
            Me.selectAllMatches.AutoEllipsis = True
            Me.selectAllMatches.Name = "selectAllMatches"
            Me.selectAllMatches.FlatAppearance.BorderColor = Color.FromArgb(79, 79, 79)
            Me.selectAllMatches.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 63)
            Me.selectAllMatches.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 49, 49)
            Me.clearMatchSelection.Text = "&Clear selection"
            Me.clearMatchSelection.Size = New Size(149, 33)
            Me.clearMatchSelection.FlatStyle = FlatStyle.Flat
            Me.clearMatchSelection.BackColor = Color.FromArgb(49, 49, 49)
            Me.clearMatchSelection.ForeColor = Color.FromArgb(224, 224, 224)
            Me.clearMatchSelection.UseVisualStyleBackColor = False
            Me.clearMatchSelection.Margin = New Padding(0, 0, 8, 0)
            Me.clearMatchSelection.Cursor = Cursors.Hand
            Me.clearMatchSelection.AutoEllipsis = True
            Me.clearMatchSelection.Name = "clearMatchSelection"
            Me.clearMatchSelection.FlatAppearance.BorderColor = Color.FromArgb(79, 79, 79)
            Me.clearMatchSelection.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 63)
            Me.clearMatchSelection.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 49, 49)
            Me.stopRun.Text = "S&top"
            Me.stopRun.Size = New Size(95, 33)
            Me.stopRun.FlatStyle = FlatStyle.Flat
            Me.stopRun.BackColor = Color.FromArgb(49, 49, 49)
            Me.stopRun.ForeColor = Color.FromArgb(224, 224, 224)
            Me.stopRun.UseVisualStyleBackColor = False
            Me.stopRun.Margin = New Padding(0, 0, 8, 0)
            Me.stopRun.Cursor = Cursors.Hand
            Me.stopRun.AutoEllipsis = True
            Me.stopRun.Name = "stopRun"
            Me.stopRun.FlatAppearance.BorderColor = Color.FromArgb(79, 79, 79)
            Me.stopRun.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 63)
            Me.stopRun.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 49, 49)
            Me.editRules.Text = "&Edit…"
            Me.editRules.Size = New Size(84, 33)
            Me.editRules.FlatStyle = FlatStyle.Flat
            Me.editRules.BackColor = Color.FromArgb(49, 49, 49)
            Me.editRules.ForeColor = Color.FromArgb(224, 224, 224)
            Me.editRules.UseVisualStyleBackColor = False
            Me.editRules.Margin = New Padding(0, 0, 8, 0)
            Me.editRules.Cursor = Cursors.Hand
            Me.editRules.AutoEllipsis = True
            Me.editRules.Name = "editRules"
            Me.editRules.FlatAppearance.BorderColor = Color.FromArgb(79, 79, 79)
            Me.editRules.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 63)
            Me.editRules.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 49, 49)
            Me.toggleRules.Text = "Select &all"
            Me.toggleRules.Size = New Size(112, 33)
            Me.toggleRules.FlatStyle = FlatStyle.Flat
            Me.toggleRules.BackColor = Color.FromArgb(49, 49, 49)
            Me.toggleRules.ForeColor = Color.FromArgb(224, 224, 224)
            Me.toggleRules.UseVisualStyleBackColor = False
            Me.toggleRules.Margin = New Padding(0, 0, 8, 0)
            Me.toggleRules.Cursor = Cursors.Hand
            Me.toggleRules.AutoEllipsis = True
            Me.toggleRules.Name = "toggleRules"
            Me.toggleRules.FlatAppearance.BorderColor = Color.FromArgb(79, 79, 79)
            Me.toggleRules.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 63)
            Me.toggleRules.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 49, 49)
            Me.restoreRules.Text = "&Defaults"
            Me.restoreRules.Size = New Size(99, 33)
            Me.restoreRules.FlatStyle = FlatStyle.Flat
            Me.restoreRules.BackColor = Color.FromArgb(49, 49, 49)
            Me.restoreRules.ForeColor = Color.FromArgb(224, 224, 224)
            Me.restoreRules.UseVisualStyleBackColor = False
            Me.restoreRules.Margin = New Padding(0, 0, 8, 0)
            Me.restoreRules.Cursor = Cursors.Hand
            Me.restoreRules.AutoEllipsis = True
            Me.restoreRules.Name = "restoreRules"
            Me.restoreRules.FlatAppearance.BorderColor = Color.FromArgb(79, 79, 79)
            Me.restoreRules.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 63)
            Me.restoreRules.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 49, 49)
            Me.saveRules.Text = "Sa&ve"
            Me.saveRules.Size = New Size(80, 33)
            Me.saveRules.FlatStyle = FlatStyle.Flat
            Me.saveRules.BackColor = Color.FromArgb(49, 49, 49)
            Me.saveRules.ForeColor = Color.FromArgb(224, 224, 224)
            Me.saveRules.UseVisualStyleBackColor = False
            Me.saveRules.Margin = New Padding(0, 0, 8, 0)
            Me.saveRules.Cursor = Cursors.Hand
            Me.saveRules.AutoEllipsis = True
            Me.saveRules.Name = "saveRules"
            Me.saveRules.FlatAppearance.BorderColor = Color.FromArgb(79, 79, 79)
            Me.saveRules.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 63)
            Me.saveRules.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 49, 49)
            Me.browse.Height = 29
            Me.browse.Margin = Padding.Empty
            Me.workspaceLayout.Size = New Size(1166, 490)
            Me.workspaceLayout.Dock = DockStyle.Fill
            Me.workspaceLayout.Margin = Padding.Empty
            Me.workspaceLayout.Name = "workspaceLayout"
            Me.workspaceLayout.BackColor = Color.FromArgb(63, 63, 63)
            Me.workspaceLayout.SplitterWidth = 7
            Me.workspaceLayout.SplitterDistance = 464
            Me.workspaceLayout.Panel1MinSize = 430
            Me.workspaceLayout.Panel2MinSize = 400
            Me.ruleSection.Dock = DockStyle.Fill
            Me.ruleSection.RowCount = 4
            Me.ruleSection.ColumnCount = 1
            Me.ruleSection.Margin = Padding.Empty
            Me.ruleSection.Padding = New Padding(10, 7, 10, 9)
            Me.ruleSection.BackColor = Color.FromArgb(40, 40, 40)
            Me.ruleSection.Name = "ruleSection"
            Me.ruleSection.RowStyles.Add(New RowStyle(SizeType.Absolute, 29.0F))
            Me.ruleSection.RowStyles.Add(New RowStyle(SizeType.Absolute, 28.0F))
            Me.ruleSection.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            Me.ruleSection.RowStyles.Add(New RowStyle(SizeType.Absolute, 43.0F))
            Me.ruleSection.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            Me.ruleCaption.Text = "Rules"
            Me.ruleCaption.ForeColor = Color.FromArgb(224, 224, 224)
            Me.ruleCaption.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
            Me.ruleCaption.AutoSize = True
            Me.ruleCaption.Anchor = AnchorStyles.Left
            Me.ruleCaption.AutoEllipsis = True
            Me.ruleCaption.TextAlign = ContentAlignment.MiddleLeft
            Me.ruleCaption.Margin = Padding.Empty
            Me.ruleCaption.Name = "ruleCaption"
            Me.ruleSummary.Text = ""
            Me.ruleSummary.ForeColor = Color.FromArgb(179, 179, 179)
            Me.ruleSummary.AutoSize = True
            Me.ruleSummary.Anchor = AnchorStyles.Left
            Me.ruleSummary.AutoEllipsis = True
            Me.ruleSummary.TextAlign = ContentAlignment.MiddleLeft
            Me.ruleSummary.Margin = Padding.Empty
            Me.ruleSummary.Name = "ruleSummary"
            Me.ruleViewport.Padding = New Padding(1)
            Me.ruleViewport.Dock = DockStyle.Fill
            Me.ruleViewport.Margin = Padding.Empty
            Me.ruleViewport.BackColor = Color.FromArgb(49, 49, 49)
            Me.ruleViewport.Name = "ruleViewport"
            Me.resultSection.Dock = DockStyle.Fill
            Me.resultSection.RowCount = 3
            Me.resultSection.ColumnCount = 1
            Me.resultSection.Margin = Padding.Empty
            Me.resultSection.Padding = New Padding(10, 7, 10, 9)
            Me.resultSection.BackColor = Color.FromArgb(40, 40, 40)
            Me.resultSection.Name = "resultSection"
            Me.resultSection.RowStyles.Add(New RowStyle(SizeType.Absolute, 29.0F))
            Me.resultSection.RowStyles.Add(New RowStyle(SizeType.Absolute, 28.0F))
            Me.resultSection.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            Me.resultSection.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            Me.resultCaption.Text = "Results"
            Me.resultCaption.ForeColor = Color.FromArgb(224, 224, 224)
            Me.resultCaption.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
            Me.resultCaption.AutoSize = True
            Me.resultCaption.Anchor = AnchorStyles.Left
            Me.resultCaption.AutoEllipsis = True
            Me.resultCaption.TextAlign = ContentAlignment.MiddleLeft
            Me.resultCaption.Margin = Padding.Empty
            Me.resultCaption.Name = "resultCaption"
            Me.resultSummary.BackColor = Color.FromArgb(40, 40, 40)
            Me.resultSummary.Text = "Use Search to find matching items."
            Me.resultSummary.ForeColor = Color.FromArgb(179, 179, 179)
            Me.resultSummary.AutoSize = True
            Me.resultSummary.Anchor = AnchorStyles.Left
            Me.resultSummary.AutoEllipsis = True
            Me.resultSummary.TextAlign = ContentAlignment.MiddleLeft
            Me.resultSummary.Margin = Padding.Empty
            Me.resultSummary.Name = "resultSummary"
            Me.resultBody.Name = "resultBody"
            Me.resultBody.Dock = DockStyle.Fill
            Me.resultBody.Margin = Padding.Empty
            Me.resultBody.TabIndex = 1
            Me.detailsSplitter.Name = "detailsSplitter"
            Me.detailsSplitter.Dock = DockStyle.Bottom
            Me.detailsSplitter.Height = 10
            Me.detailsSplitter.MinExtra = 80
            Me.detailsSplitter.MinSize = 100
            Me.detailsSplitter.TabStop = False
            Me.detailsSplitter.AccessibleName = "Resize match details"
            Me.resultViewport.Padding = New Padding(1)
            Me.resultViewport.Dock = DockStyle.Fill
            Me.resultViewport.Margin = Padding.Empty
            Me.resultViewport.BackColor = Color.FromArgb(49, 49, 49)
            Me.resultViewport.Name = "resultViewport"
            Me.ruleActions.Dock = DockStyle.Fill
            Me.ruleActions.WrapContents = False
            Me.ruleActions.Margin = Padding.Empty
            Me.ruleActions.Padding = New Padding(0, 10, 0, 0)
            Me.ruleActions.Name = "ruleActions"
            Me.pathStrip.Dock = DockStyle.Bottom
            Me.pathStrip.Height = 119
            Me.pathStrip.RowCount = 2
            Me.pathStrip.ColumnCount = 1
            Me.pathStrip.Margin = Padding.Empty
            Me.pathStrip.Padding = Padding.Empty
            Me.pathStrip.Name = "pathStrip"
            Me.pathStrip.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            Me.pathStrip.RowStyles.Add(New RowStyle(SizeType.Absolute, 42.0F))
            Me.pathStrip.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            Me.resultToolbar.Name = "resultToolbar"
            Me.resultToolbar.Margin = Padding.Empty
            Me.resultToolbar.TabIndex = 1
            Me.resultToolbar.Dock = DockStyle.Fill
            Me.detailHost = New BufferedPanel()
            Me.detailHost.Name = "detailHost"
            Me.detailHost.Padding = New Padding(1)
            Me.detailHost.Margin = New Padding(0, 0, 0, 6)
            Me.detailHost.Dock = DockStyle.Fill
            Me.detailsScroll = New DarkScrollBar()
            Me.detailsScroll.Name = "detailsScroll"
            Me.detailsScroll.Dock = DockStyle.Right
            Me.detailsScroll.Width = 15
            Me.detailsScroll.Visible = False
            Me.ruleTabs = New RuleTabs()
            Me.ruleTabs.Name = "ruleTabs"
            Me.ruleTabs.Dock = DockStyle.Top
            Me.ruleTabs.Height = 30
            Me.ruleTabs.TabIndex = 0
            Me.ruleTabs.Visible = False
            Me.detailHost.Controls.Add(Me.selectedPath)
            Me.detailHost.Controls.Add(Me.detailsScroll)
            Me.detailHost.Controls.Add(Me.ruleTabs)
            Me.selectedPath.Dock = DockStyle.Fill
            Me.selectedPath.AccessibleName = "Full path and matching expression or skip reason"
            Me.selectedPath.Name = "selectedPath"
            Me.resultActions.Size = New Size(277, 35)
            Me.resultActions.WrapContents = False
            Me.resultActions.Margin = Padding.Empty
            Me.resultActions.Name = "resultActions"
            Me.rules.Dock = DockStyle.Fill
            Me.rules.MultiSelect = False
            Me.rules.ReadOnly = True
            Me.rules.AccessibleName = "Regex rules"
            Me.rules.Name = "rules"
            Me.results.Dock = DockStyle.Fill
            Me.results.VirtualMode = True
            Me.results.MultiSelect = True
            Me.results.ReadOnly = True
            Me.results.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableWithoutHeaderText
            Me.results.AllowUserToResizeColumns = False
            Me.results.AccessibleName = "Matching items and scan issues"
            Me.results.Name = "results"
            Me.useColumn.Resizable = DataGridViewTriState.False
            Me.useColumn.Resizable = DataGridViewTriState.False
            Me.useColumn.HeaderText = "Use"
            Me.useColumn.ReadOnly = True
            Me.useColumn.SortMode = DataGridViewColumnSortMode.Programmatic
            Me.useColumn.Width = 53
            Me.useColumn.Name = "useColumn"
            Me.ruleIndexColumn.Resizable = DataGridViewTriState.False
            Me.ruleIndexColumn.Resizable = DataGridViewTriState.False
            Me.ruleIndexColumn.HeaderText = "#"
            Me.ruleIndexColumn.ReadOnly = True
            Me.ruleIndexColumn.SortMode = DataGridViewColumnSortMode.Programmatic
            Me.ruleIndexColumn.Width = 39
            Me.ruleIndexColumn.Name = "ruleIndexColumn"
            Me.patternColumn.HeaderText = "Expression"
            Me.patternColumn.ReadOnly = True
            Me.patternColumn.SortMode = DataGridViewColumnSortMode.Programmatic
            Me.patternColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None
            Me.patternColumn.Resizable = DataGridViewTriState.True
            Me.patternColumn.Width = 230
            Me.patternColumn.Name = "patternColumn"
            Me.colorColumn.Name = "colorColumn"
            Me.colorColumn.HeaderText = "Color"
            Me.colorColumn.ReadOnly = True
            Me.colorColumn.SortMode = DataGridViewColumnSortMode.Programmatic
            Me.colorColumn.Resizable = DataGridViewTriState.False
            Me.rules.Columns.AddRange(New DataGridViewColumn() {Me.useColumn, Me.ruleIndexColumn, Me.patternColumn, Me.colorColumn})
            Me.colorColumn.DisplayIndex = 2
            Me.recycleColumn.Resizable = DataGridViewTriState.False
            Me.recycleColumn.HeaderText = "Select"
            Me.recycleColumn.ReadOnly = True
            Me.recycleColumn.SortMode = DataGridViewColumnSortMode.Programmatic
            Me.recycleColumn.Width = 78
            Me.recycleColumn.MinimumWidth = 52
            Me.recycleColumn.Frozen = True
            Me.recycleColumn.Name = "recycleColumn"
            Me.matchedRuleColumn.Resizable = DataGridViewTriState.True
            Me.matchedRuleColumn.HeaderText = "Rules"
            Me.matchedRuleColumn.ReadOnly = True
            Me.matchedRuleColumn.SortMode = DataGridViewColumnSortMode.Programmatic
            Me.matchedRuleColumn.Width = 112
            Me.matchedRuleColumn.MinimumWidth = 52
            Me.matchedRuleColumn.Name = "matchedRuleColumn"
            Me.fullPathColumn.Resizable = DataGridViewTriState.True
            Me.fullPathColumn.HeaderText = "Full path"
            Me.fullPathColumn.ReadOnly = True
            Me.fullPathColumn.SortMode = DataGridViewColumnSortMode.Programmatic
            Me.fullPathColumn.Width = 610
            Me.fullPathColumn.MinimumWidth = 52
            Me.fullPathColumn.Name = "fullPathColumn"
            Me.outcomeColumn.Resizable = DataGridViewTriState.True
            Me.outcomeColumn.HeaderText = "Outcome"
            Me.outcomeColumn.ReadOnly = True
            Me.outcomeColumn.SortMode = DataGridViewColumnSortMode.Programmatic
            Me.outcomeColumn.Width = 200
            Me.outcomeColumn.MinimumWidth = 52
            Me.outcomeColumn.Visible = False
            Me.outcomeColumn.Name = "outcomeColumn"
            Me.results.Columns.AddRange(New DataGridViewColumn() {Me.recycleColumn, Me.matchedRuleColumn, Me.fullPathColumn, Me.outcomeColumn})
            Me.ruleVerticalTrack.Dock = DockStyle.Right
            Me.ruleVerticalTrack.Width = 15
            Me.ruleVerticalTrack.AccessibleName = "Vertical scroll"
            Me.ruleVerticalTrack.Name = "ruleVerticalTrack"
            Me.resultVerticalTrack.Dock = DockStyle.Right
            Me.resultVerticalTrack.Width = 15
            Me.resultVerticalTrack.AccessibleName = "Vertical scroll"
            Me.resultVerticalTrack.Name = "resultVerticalTrack"
            Me.resultHorizontalTrack.Visible = False
            Me.resultHorizontalTrack.Dock = DockStyle.Bottom
            Me.resultHorizontalTrack.Height = 15
            Me.resultHorizontalTrack.AccessibleName = "Horizontal scroll"
            Me.resultHorizontalTrack.Name = "resultHorizontalTrack"
            Me.footerLayout.Dock = DockStyle.Fill
            Me.footerLayout.RowCount = 2
            Me.footerLayout.ColumnCount = 2
            Me.footerLayout.Margin = New Padding(0, 10, 0, 0)
            Me.footerLayout.Name = "footerLayout"
            Me.footerLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 34.0F))
            Me.footerLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 12.0F))
            Me.footerLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            Me.footerLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 500.0F))
            Me.status.BackColor = Color.FromArgb(30, 30, 30)
            Me.status.UseMnemonic = False
            Me.status.Text = "Choose a folder and select at least one rule."
            Me.status.ForeColor = Color.FromArgb(179, 179, 179)
            Me.status.AutoSize = True
            Me.status.Anchor = AnchorStyles.Left
            Me.status.AutoEllipsis = True
            Me.status.TextAlign = ContentAlignment.MiddleLeft
            Me.status.Margin = New Padding(0, 0, 12, 0)
            Me.status.Name = "status"
            Me.commands.Dock = DockStyle.Fill
            Me.commands.WrapContents = False
            Me.commands.Margin = Padding.Empty
            Me.commands.FlowDirection = FlowDirection.RightToLeft
            Me.commands.Name = "commands"
            Me.progressTrack.Dock = DockStyle.Bottom
            Me.progressTrack.Height = 7
            Me.progressTrack.BackColor = Color.FromArgb(49, 49, 49)
            Me.progressTrack.Margin = New Padding(0, 0, 8, 0)
            Me.progressTrack.Name = "progressTrack"
            Me.progressFill.Dock = DockStyle.Left
            Me.progressFill.Width = 0
            Me.progressFill.BackColor = Color.FromArgb(112, 154, 188)
            Me.progressFill.Name = "progressFill"
            Me.pathTip.AutoPopDelay = 12000

            Me.toolsRow.Name = "toolsRow"
            Me.toolsRow.Dock = DockStyle.Fill
            Me.toolsRow.Margin = New Padding(0, 10, 0, 0)
            Me.toolsRow.RowCount = 1
            Me.toolsRow.ColumnCount = 2
            Me.toolsRow.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            Me.toolsRow.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            Me.toolsRow.TabIndex = 3
            Me.github.Name = "github"
            Me.github.AutoSize = True
            Me.github.LinkBehavior = LinkBehavior.HoverUnderline
            Me.github.ImageAlign = ContentAlignment.MiddleLeft
            Me.github.TextAlign = ContentAlignment.MiddleCenter
            Me.github.Padding = New Padding(0, 2, 0, 2)
            Me.github.TabStop = True
            Me.github.Text = "      &GitHub"
            Me.github.AccessibleName = "Open Regex File Cleaner on GitHub"
            Me.github.Margin = Padding.Empty
            Me.lightTheme.Name = "lightTheme"
            Me.lightTheme.Text = "Light t&heme"
            Me.lightTheme.AutoSize = True
            Me.lightTheme.Margin = Padding.Empty
            Me.lightTheme.Anchor = AnchorStyles.Right
            Me.github.Anchor = AnchorStyles.Left
            Me.toolsRow.Controls.Add(Me.lightTheme, 1, 0)
            Me.toolsRow.Controls.Add(Me.github, 0, 0)
            Me.mainLayout.Controls.Add(Me.toolsRow, 0, 3)
            Me.folderLayout.Controls.Add(Me.folderCaption, 0, 0)
            Me.folderLayout.Controls.Add(Me.folderPath, 1, 0)
            Me.folderLayout.Controls.Add(Me.browse, 2, 0)
            Me.ruleSection.Controls.Add(Me.ruleCaption, 0, 0)
            Me.ruleSection.Controls.Add(Me.ruleSummary, 0, 1)
            Me.ruleSection.Controls.Add(Me.ruleViewport, 0, 2)
            Me.resultSection.Controls.Add(Me.resultCaption, 0, 0)
            Me.resultSection.Controls.Add(Me.resultSummary, 0, 1)
            Me.resultSection.Controls.Add(Me.resultBody, 0, 2)
            Me.resultBody.Controls.Add(Me.resultViewport)
            Me.resultBody.Controls.Add(Me.detailsSplitter)
            Me.resultBody.Controls.Add(Me.pathStrip)
            Me.ruleActions.Controls.Add(Me.editRules)
            Me.ruleActions.Controls.Add(Me.toggleRules)
            Me.ruleActions.Controls.Add(Me.restoreRules)
            Me.ruleActions.Controls.Add(Me.saveRules)
            Me.ruleSection.Controls.Add(Me.ruleActions, 0, 3)
            Me.resultActions.Controls.Add(Me.selectAllMatches)
            Me.resultActions.Controls.Add(Me.clearMatchSelection)
            Me.pathStrip.Controls.Add(Me.detailHost, 0, 0)
            Me.resultToolbar.Controls.Add(Me.resultActions)
            Me.pathStrip.Controls.Add(Me.resultToolbar, 0, 1)
            Me.workspaceLayout.Panel1.Controls.Add(Me.ruleSection)
            Me.workspaceLayout.Panel2.Controls.Add(Me.resultSection)
            Me.ruleHost.Name = "ruleHost"
            Me.ruleHost.Dock = DockStyle.Fill
            Me.ruleHost.Controls.Add(Me.rules)
            Me.ruleHorizontalTrack.Name = "ruleHorizontalTrack"
            Me.ruleHorizontalTrack.AccessibleName = "Scroll expressions horizontally"
            Me.ruleHorizontalTrack.Dock = DockStyle.Bottom
            Me.ruleHorizontalTrack.Height = 15
            Me.ruleViewport.Controls.Add(Me.ruleHost)
            Me.ruleViewport.Controls.Add(Me.ruleVerticalTrack)
            Me.ruleViewport.Controls.Add(Me.ruleHorizontalTrack)
            Me.resultHost.Name = "resultHost"
            Me.resultHost.Dock = DockStyle.Fill
            Me.resultHost.Controls.Add(Me.results)
            Me.resultViewport.Controls.Add(Me.resultHost)
            Me.resultViewport.Controls.Add(Me.resultVerticalTrack)
            Me.resultViewport.Controls.Add(Me.resultHorizontalTrack)
            Me.filters.Name = "filters"
            Me.recursiveSearch.Name = "recursiveSearch"
            Me.foldersOnly.Name = "foldersOnly"
            Me.showFullPaths.Name = "showFullPaths"
            Me.extensionCaption.Name = "extensionCaption"
            Me.extensions.Name = "extensions"
            Me.presets.Name = "presets"
            Me.removalOptions.Name = "removalOptions"
            Me.ruleMenu.Name = "ruleMenu"
            Me.modeMenu.Name = "modeMenu"
            Me.presetMenu.Name = "presetMenu"
            Me.filters.Dock = DockStyle.Fill
            Me.filters.Margin = Padding.Empty
            Me.filters.RowCount = 2
            Me.filters.ColumnCount = 5
            Me.filters.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
            Me.filters.RowStyles.Add(New RowStyle(SizeType.Percent, 50.0F))
            Me.filters.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            Me.filters.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            Me.filters.ColumnStyles.Add(New ColumnStyle(SizeType.AutoSize))
            Me.includeExtensions.Name = "includeExtensions"
            Me.includeExtensions.Text = "Match f&ile extensions"
            Me.includeExtensions.Checked = True
            Me.includeExtensions.AutoSize = True
            Me.includeExtensions.Anchor = AnchorStyles.Left
            Me.includeExtensions.Margin = New Padding(0, 0, 20, 0)
            Me.includeExtensions.TabIndex = 2
            Me.filters.Controls.Add(Me.includeExtensions, 1, 1)
            Me.filters.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            Me.filters.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 120.0F))
            Me.recursiveSearch.Checked = True
            Me.extensionCaption.TextAlign = ContentAlignment.MiddleLeft
            Me.extensions.BorderStyle = BorderStyle.FixedSingle
            Me.extensions.BackColor = Color.FromArgb(30, 30, 30)
            Me.extensions.ForeColor = Color.FromArgb(224, 224, 224)
            Me.extensions.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            Me.extensions.Margin = New Padding(0, 0, 10, 0)
            Me.extensions.MaxLength = 32767
            Me.resultMenu.Name = "resultMenu"
            Me.recursiveSearch.Text = "Include s&ubfolders"
            Me.filters.Controls.Add(Me.recursiveSearch, 0, 0)
            Me.filters.SetRowSpan(Me.recursiveSearch, 2)
            Me.recursiveSearch.AutoSize = True
            Me.recursiveSearch.Anchor = AnchorStyles.Left
            Me.recursiveSearch.Margin = New Padding(0, 0, 20, 0)
            Me.foldersOnly.Text = "Match &folder names instead of file names"
            Me.filters.Controls.Add(Me.foldersOnly, 1, 0)
            Me.foldersOnly.AutoSize = True
            Me.foldersOnly.Anchor = AnchorStyles.Left
            Me.foldersOnly.Margin = New Padding(0, 0, 20, 0)
            Me.showFullPaths.Text = "Sho&w full paths"
            Me.showFullPaths.Checked = True
            Me.showSkipped.Name = "showSkipped"
            Me.showSkipped.AutoSize = True
            Me.showSkipped.Checked = True
            Me.showSkipped.Text = "Show s&kipped files"
            Me.showSkipped.Margin = New Padding(8, 0, 0, 0)
            Me.viewOptions.Name = "viewOptions"
            Me.viewOptions.Size = New Size(310, 28)
            Me.viewOptions.Location = New Point(290, 5)
            Me.viewOptions.Anchor = AnchorStyles.Top Or AnchorStyles.Left
            Me.viewOptions.Margin = Padding.Empty
            Me.showFullPaths.Location = New Point(0, 2)
            Me.showSkipped.Location = New Point(144, 2)
            Me.viewOptions.Controls.Add(Me.showSkipped)
            Me.viewOptions.Controls.Add(Me.showFullPaths)
            Me.resultToolbar.Controls.Add(Me.viewOptions)
            Me.showFullPaths.Anchor = AnchorStyles.Top Or AnchorStyles.Left
            Me.showFullPaths.AutoSize = True
            Me.showFullPaths.Margin = Padding.Empty
            Me.extensionCaption.Text = "E&xtensions:"
            Me.filters.Controls.Add(Me.extensionCaption, 2, 0)
            Me.filters.SetRowSpan(Me.extensionCaption, 2)
            Me.extensionCaption.AutoSize = True
            Me.extensionCaption.Anchor = AnchorStyles.Left
            Me.extensionCaption.Margin = New Padding(0, 0, 10, 0)
            Me.extensions.Text = "*"
            Me.filters.Controls.Add(Me.extensions, 3, 0)
            Me.filters.SetRowSpan(Me.extensions, 2)
            Me.presets.Text = "&Presets"
            Me.filters.Controls.Add(Me.presets, 4, 0)
            Me.filters.SetRowSpan(Me.presets, 2)
            Me.presets.Size = New Size(120, 30)
            Me.presets.FlatStyle = FlatStyle.Flat
            Me.presets.FlatAppearance.BorderColor = Color.FromArgb(79, 79, 79)
            Me.presets.BackColor = Color.FromArgb(49, 49, 49)
            Me.presets.Margin = Padding.Empty
            Me.presets.Anchor = AnchorStyles.Left
            Me.removalOptions.Size = New Size(33, 33)
            Me.removalOptions.FlatStyle = FlatStyle.Flat
            Me.removalOptions.FlatAppearance.BorderColor = Color.FromArgb(79, 79, 79)
            Me.removalOptions.BackColor = Color.FromArgb(49, 49, 49)
            Me.removalOptions.Margin = Padding.Empty
            Me.removalOptions.Anchor = AnchorStyles.Left
            Me.removalOptions.Text = ""
            Me.removalOptions.DrawArrow = True
            Me.removalOptions.AccessibleName = "File actions"
            Me.removalOptions.Margin = New Padding(0, 0, 8, 0)
            Me.folderLayout.Controls.Add(Me.filters, 0, 1)
            Me.folderLayout.SetColumnSpan(Me.filters, 3)
            Me.commands.Controls.Add(Me.removalOptions)
            Me.commands.Controls.Add(Me.recycle)
            Me.commands.Controls.Add(Me.search)
            Me.commands.Controls.Add(Me.stopRun)
            Me.progressTrack.Controls.Add(Me.progressFill)
            Me.footerLayout.Controls.Add(Me.status, 0, 0)
            Me.footerLayout.Controls.Add(Me.commands, 1, 0)
            Me.footerLayout.Controls.Add(Me.progressTrack, 0, 1)
            Me.footerLayout.SetColumnSpan(Me.progressTrack, 2)
            Me.detailHost.TabIndex = 0
            Me.mainLayout.Controls.Add(Me.folderLayout, 0, 0)
            Me.mainLayout.Controls.Add(Me.workspaceLayout, 0, 1)
            Me.mainLayout.Controls.Add(Me.footerLayout, 0, 2)
            Me.Controls.Add(Me.mainLayout)

            Me.workspaceLayout.TabStop = False
            Me.DoubleBuffered = True
            Me.folderLayout.TabIndex = 0
            Me.workspaceLayout.TabIndex = 1
            Me.footerLayout.TabIndex = 2
            Me.folderPath.TabIndex = 0
            Me.browse.TabIndex = 1
            Me.filters.TabIndex = 2
            Me.recursiveSearch.TabIndex = 0
            Me.foldersOnly.TabIndex = 1
            Me.extensions.TabIndex = 3
            Me.presets.TabIndex = 4
            Me.lightTheme.TabIndex = 1
            Me.github.TabIndex = 0
            Me.ruleViewport.TabIndex = 0
            Me.ruleActions.TabIndex = 1
            Me.editRules.TabIndex = 0
            Me.toggleRules.TabIndex = 1
            Me.restoreRules.TabIndex = 2
            Me.saveRules.TabIndex = 3
            Me.viewOptions.TabIndex = 2
            Me.resultViewport.TabIndex = 1
            Me.pathStrip.TabIndex = 2
            Me.showFullPaths.TabIndex = 0
            Me.showSkipped.TabIndex = 1
            Me.detailHost.TabIndex = 0
            Me.selectedPath.Enabled = False
            Me.selectedPath.TabStop = False
            Me.selectedPath.TabIndex = 1
            Me.resultActions.TabIndex = 1
            Me.selectAllMatches.TabIndex = 0
            Me.clearMatchSelection.TabIndex = 1
            Me.workspaceLayout.Panel1.TabIndex = 0
            Me.workspaceLayout.Panel2.TabIndex = 1
            Me.ruleHost.TabIndex = 0
            Me.resultHost.TabIndex = 0
            Me.rules.TabIndex = 0
            Me.results.TabIndex = 0
            Me.stopRun.TabIndex = 0
            Me.search.TabIndex = 1
            Me.recycle.TabIndex = 2
            Me.removalOptions.TabIndex = 3
            Me.AutoScaleDimensions = New SizeF(96.0F, 96.0F)
            Me.AutoScaleMode = AutoScaleMode.Dpi
            Me.Font = New Font("Segoe UI", 10.0F)
            Me.BackColor = Color.FromArgb(30, 30, 30)
            Me.ForeColor = Color.FromArgb(224, 224, 224)
            Me.ClientSize = New Size(1210, 780)
            Me.Name = "Form1"
            Me.Text = "Regex File Cleaner"
            Me.StartPosition = FormStartPosition.CenterScreen
            Me.MinimumSize = New Size(1094, 650)
            Me.AcceptButton = Me.search
            CType(Me.rules, Global.System.ComponentModel.ISupportInitialize).EndInit()
            CType(Me.results, Global.System.ComponentModel.ISupportInitialize).EndInit()
            Me.progressFill.ResumeLayout(False)
            Me.progressTrack.ResumeLayout(False)
            Me.commands.ResumeLayout(False)
            Me.footerLayout.ResumeLayout(False)
            Me.resultActions.ResumeLayout(False)
            Me.pathStrip.ResumeLayout(False)
            Me.ruleActions.ResumeLayout(False)
            Me.resultViewport.ResumeLayout(False)
            Me.resultBody.ResumeLayout(False)
            Me.resultSection.ResumeLayout(False)
            Me.ruleViewport.ResumeLayout(False)
            Me.ruleSection.ResumeLayout(False)
            Me.workspaceLayout.Panel1.ResumeLayout(False)
            Me.workspaceLayout.Panel2.ResumeLayout(False)
            CType(Me.workspaceLayout, Global.System.ComponentModel.ISupportInitialize).EndInit()
            Me.workspaceLayout.ResumeLayout(False)
            Me.folderLayout.ResumeLayout(False)
            Me.filters.ResumeLayout(False)
            Me.filters.PerformLayout()
            Me.mainLayout.ResumeLayout(False)
            Me.ResumeLayout(False)
        End Sub

        ''' <summary>Includes skipped files or folders in the results view.</summary>
        Friend WithEvents showSkipped As CheckBox
        ''' <summary>Selects the persisted light appearance.</summary>
        Friend WithEvents lightTheme As CheckBox
        ''' <summary>Opens the project's GitHub repository.</summary>
        Friend WithEvents github As LinkLabel
        ''' <summary>Arranges the repository link and theme selector below the progress bar.</summary>
        Friend WithEvents toolsRow As BufferedLayout
        ''' <summary>Includes file name suffixes in regex matching.</summary>
        Friend WithEvents includeExtensions As CheckBox
        ''' <summary>Hosts the rule grid and its scrolling controls.</summary>
        Friend WithEvents ruleHost As BufferedPanel
        ''' <summary>Scrolls long expressions horizontally.</summary>
        Friend WithEvents ruleHorizontalTrack As DarkScrollBar
        ''' <summary>Groups result display preferences independently of selection commands.</summary>
        Friend WithEvents viewOptions As BufferedPanel
        ''' <summary>Displays each rule's optional tint.</summary>
        Friend WithEvents colorColumn As DataGridViewTextBoxColumn
        ''' <summary>Arranges search options and filters.</summary>
        Friend WithEvents filters As BufferedLayout
        ''' <summary>Includes nested directories during enumeration.</summary>
        Friend WithEvents recursiveSearch As CheckBox
        ''' <summary>Matches folder names instead of file names.</summary>
        Friend WithEvents foldersOnly As CheckBox
        ''' <summary>Switches between absolute paths and leaf names.</summary>
        Friend WithEvents showFullPaths As CheckBox
        ''' <summary>Identifies the extension filter field.</summary>
        Friend WithEvents extensionCaption As Label
        ''' <summary>Receives the semicolon-separated list of file extensions.</summary>
        Friend WithEvents extensions As SelectionTextBox
        ''' <summary>Opens predefined extension lists.</summary>
        Friend WithEvents presets As ActionButton
        ''' <summary>Opens the action menu and supports wheel navigation.</summary>
        Friend WithEvents removalOptions As ActionButton
        ''' <summary>Provides commands for the current rule.</summary>
        Friend WithEvents ruleMenu As ContextMenuStrip
        ''' <summary>Lists copy, move, recycle and permanent deletion operations.</summary>
        Friend WithEvents modeMenu As ContextMenuStrip
        ''' <summary>Lists the built-in extension filters.</summary>
        Friend WithEvents presetMenu As ContextMenuStrip
        ''' <summary>Provides commands for the selected result.</summary>
        Friend WithEvents resultMenu As ContextMenuStrip
        ''' <summary>Hosts the result grid and its scroll tracks.</summary>
        Friend WithEvents resultHost As BufferedPanel
        ''' <summary>Arranges search inputs, the split workspace and the footer.</summary>
        Friend WithEvents mainLayout As BufferedLayout
        ''' <summary>Arranges the input directory and search criteria.</summary>
        Friend WithEvents folderLayout As BufferedLayout
        ''' <summary>Identifies the input directory field.</summary>
        Friend WithEvents folderCaption As Label
        ''' <summary>Receives the root directory to scan.</summary>
        Friend WithEvents folderPath As SelectionTextBox
        ''' <summary>Opens the directory picker.</summary>
        Friend WithEvents browse As ActionButton
        ''' <summary>Starts a read-only scan of the input directory.</summary>
        Friend WithEvents search As ActionButton
        ''' <summary>Runs the selected file command after confirmation.</summary>
        Friend WithEvents recycle As ActionButton
        ''' <summary>Checks all eligible matches.</summary>
        Friend WithEvents selectAllMatches As ActionButton
        ''' <summary>Unchecks all matches without removing rows.</summary>
        Friend WithEvents clearMatchSelection As ActionButton
        ''' <summary>Requests cancellation of the active operation.</summary>
        Friend WithEvents stopRun As ActionButton
        ''' <summary>Opens the full rule editor.</summary>
        Friend WithEvents editRules As ActionButton
        ''' <summary>Enables or disables all expressions.</summary>
        Friend WithEvents toggleRules As ActionButton
        ''' <summary>Offers to restore the built-in rules.</summary>
        Friend WithEvents restoreRules As ActionButton
        ''' <summary>Persists the working expressions and colors.</summary>
        Friend WithEvents saveRules As ActionButton
        ''' <summary>Divides the rule and result panels with an adjustable splitter.</summary>
        Friend WithEvents workspaceLayout As SplitContainer
        ''' <summary>Groups rule controls and their selection summary.</summary>
        Friend WithEvents ruleSection As BufferedLayout
        ''' <summary>Identifies the rule panel.</summary>
        Friend WithEvents ruleCaption As Label
        ''' <summary>Reports the enabled rule count.</summary>
        Friend WithEvents ruleSummary As Label
        ''' <summary>Clips the rule grid during horizontal scrolling.</summary>
        Friend WithEvents ruleViewport As Panel
        ''' <summary>Groups scan results, details and selection controls.</summary>
        Friend WithEvents resultSection As BufferedLayout
        ''' <summary>Identifies the result panel.</summary>
        Friend WithEvents resultCaption As Label
        ''' <summary>Displays totals or the current operation diagnostic.</summary>
        Friend WithEvents resultSummary As BufferedLabel
        ''' <summary>Clips the result grid during horizontal scrolling.</summary>
        Friend WithEvents resultViewport As Panel
        ''' <summary>Hosts the docked result list, splitter and detail area.</summary>
        Friend WithEvents resultBody As BufferedPanel
        ''' <summary>Resizes the match details using the existing gap below the grid.</summary>
        Friend WithEvents detailsSplitter As Splitter
        ''' <summary>Groups editing and persistence commands.</summary>
        Friend WithEvents ruleActions As ActionFlow
        ''' <summary>Reserves separate rows for match details and the result toolbar.</summary>
        Friend WithEvents pathStrip As BufferedLayout
        ''' <summary>Hosts selection commands and view preferences.</summary>
        Friend WithEvents resultToolbar As BufferedPanel
        ''' <summary>Scrolls wrapped match details vertically.</summary>
        Friend WithEvents detailsScroll As DarkScrollBar
        ''' <summary>Frames the selected path and pattern.</summary>
        Friend WithEvents detailHost As BufferedPanel
        ''' <summary>Switches between the selected item's matching rules in one details editor.</summary>
        Friend WithEvents ruleTabs As RuleTabs
        ''' <summary>Displays the selected path with captures or a skip diagnostic.</summary>
        Friend WithEvents selectedPath As MatchDetails
        ''' <summary>Groups commands that change the selected matches.</summary>
        Friend WithEvents resultActions As ActionFlow
        ''' <summary>Lists expressions, priority numbers, tints and enabled states.</summary>
        Friend WithEvents rules As DarkGrid
        ''' <summary>Displays scan entries using virtual rows.</summary>
        Friend WithEvents results As DarkGrid
        ''' <summary>Controls whether a rule participates in searches.</summary>
        Friend WithEvents useColumn As DataGridViewCheckBoxColumn
        ''' <summary>Shows the original matching priority.</summary>
        Friend WithEvents ruleIndexColumn As DataGridViewTextBoxColumn
        ''' <summary>Displays the regular expression text.</summary>
        Friend WithEvents patternColumn As DataGridViewTextBoxColumn
        ''' <summary>Marks matches for the chosen command.</summary>
        Friend WithEvents recycleColumn As DataGridViewCheckBoxColumn
        ''' <summary>Lists the identifiers of every matching rule.</summary>
        Friend WithEvents matchedRuleColumn As DataGridViewTextBoxColumn
        ''' <summary>Displays the result name or full path.</summary>
        Friend WithEvents fullPathColumn As DataGridViewTextBoxColumn
        ''' <summary>Displays skip reasons and operation outcomes.</summary>
        Friend WithEvents outcomeColumn As DataGridViewTextBoxColumn
        ''' <summary>Scrolls the rule rows vertically.</summary>
        Friend WithEvents ruleVerticalTrack As DarkScrollBar
        ''' <summary>Scrolls result rows vertically.</summary>
        Friend WithEvents resultVerticalTrack As DarkScrollBar
        ''' <summary>Scrolls long result paths horizontally.</summary>
        Friend WithEvents resultHorizontalTrack As DarkScrollBar
        ''' <summary>Arranges status text, commands and progress feedback.</summary>
        Friend WithEvents footerLayout As BufferedLayout
        ''' <summary>Displays the latest operation status or validation error.</summary>
        Friend WithEvents status As BufferedLabel
        ''' <summary>Groups the main operation buttons.</summary>
        Friend WithEvents commands As ActionFlow
        ''' <summary>Defines the full extent of the progress indicator.</summary>
        Friend WithEvents progressTrack As BufferedPanel
        ''' <summary>Shows the completed fraction of the operation.</summary>
        Friend WithEvents progressFill As Panel
        ''' <summary>Provides contextual help for the main window.</summary>
        Friend WithEvents pathTip As ToolTip
    End Class
End Namespace

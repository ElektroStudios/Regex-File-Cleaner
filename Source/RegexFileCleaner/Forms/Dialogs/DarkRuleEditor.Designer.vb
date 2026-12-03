Namespace Global.RegexFileCleaner.Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class DarkRuleEditor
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
            Me.editorLayout = New TableLayoutPanel()
            Me.editorTitle = New Label()
            Me.editorInstructions = New Label()
            Me.feedback = New Label()
            Me.caseHint = New Label()
            Me.viewport = New Panel()
            Me.editor = New RuleTextBox()
            Me.verticalTrack = New DarkScrollBar()
            Me.horizontalTrack = New DarkScrollBar()
            Me.wrapText = New CheckBox()
            Me.apply = New ActionButton()
            Me.cancel = New ActionButton()
            Me.editorActions = New ActionFlow()
            Me.editorLayout.SuspendLayout()
            Me.viewport.SuspendLayout()
            Me.editorActions.SuspendLayout()
            Me.SuspendLayout()

            Me.editorLayout.Dock = DockStyle.Fill
            Me.editorLayout.RowCount = 6
            Me.editorLayout.ColumnCount = 1
            Me.editorLayout.Padding = New Padding(20)
            Me.editorLayout.Name = "editorLayout"
            Me.editorLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 34.0F))
            Me.editorLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 31.0F))
            Me.editorLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            Me.editorLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 27.0F))
            Me.editorLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 42.0F))
            Me.editorLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 34.0F))
            Me.editorLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            Me.editorTitle.Text = "Regular expressions"
            Me.editorTitle.ForeColor = Color.FromArgb(224, 224, 224)
            Me.editorTitle.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
            Me.editorTitle.AutoSize = True
            Me.editorTitle.Anchor = AnchorStyles.Left
            Me.editorTitle.AutoEllipsis = True
            Me.editorTitle.TextAlign = ContentAlignment.MiddleLeft
            Me.editorTitle.Margin = Padding.Empty
            Me.editorTitle.Name = "editorTitle"
            Me.editorInstructions.Text = "One regex per line. Ctrl+mouse wheel changes the text size."
            Me.editorInstructions.ForeColor = Color.FromArgb(179, 179, 179)
            Me.editorInstructions.AutoSize = True
            Me.editorInstructions.Anchor = AnchorStyles.Left
            Me.editorInstructions.AutoEllipsis = True
            Me.editorInstructions.TextAlign = ContentAlignment.MiddleLeft
            Me.editorInstructions.Margin = Padding.Empty
            Me.editorInstructions.Name = "editorInstructions"
            Me.feedback.Text = ""
            Me.feedback.ForeColor = Color.FromArgb(211, 171, 167)
            Me.feedback.AutoSize = True
            Me.feedback.Anchor = AnchorStyles.Left
            Me.feedback.AutoEllipsis = False
            Me.feedback.UseMnemonic = False
            Me.feedback.TextAlign = ContentAlignment.TopLeft
            Me.feedback.Margin = Padding.Empty
            Me.feedback.Name = "feedback"
            Me.viewport.Padding = New Padding(1)
            Me.viewport.Dock = DockStyle.Fill
            Me.viewport.Margin = Padding.Empty
            Me.viewport.Name = "viewport"
            Me.editor.Dock = DockStyle.Fill
            Me.editor.AccessibleName = "Regular expressions, one per line"
            Me.editor.Name = "editor"
            Me.verticalTrack.Dock = DockStyle.Right
            Me.verticalTrack.Width = 15
            Me.verticalTrack.AccessibleName = "Vertical scroll"
            Me.verticalTrack.Name = "verticalTrack"
            Me.horizontalTrack.Dock = DockStyle.Bottom
            Me.horizontalTrack.Height = 15
            Me.horizontalTrack.AccessibleName = "Horizontal scroll"
            Me.horizontalTrack.Name = "horizontalTrack"
            Me.apply.Text = "&Apply"
            Me.apply.Size = New Size(104, 33)
            Me.apply.FlatStyle = FlatStyle.Flat
            Me.apply.BackColor = Color.FromArgb(63, 63, 63)
            Me.apply.ForeColor = Color.FromArgb(224, 224, 224)
            Me.apply.UseVisualStyleBackColor = False
            Me.apply.Margin = New Padding(0, 0, 8, 0)
            Me.apply.Cursor = Cursors.Hand
            Me.apply.AutoEllipsis = True
            Me.apply.Name = "apply"
            Me.apply.FlatAppearance.BorderColor = Color.FromArgb(79, 79, 79)
            Me.apply.FlatAppearance.MouseOverBackColor = Color.FromArgb(79, 79, 79)
            Me.apply.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 49, 49)
            Me.cancel.Text = "&Cancel"
            Me.cancel.Size = New Size(104, 33)
            Me.cancel.FlatStyle = FlatStyle.Flat
            Me.cancel.BackColor = Color.FromArgb(49, 49, 49)
            Me.cancel.ForeColor = Color.FromArgb(224, 224, 224)
            Me.cancel.UseVisualStyleBackColor = False
            Me.cancel.Margin = New Padding(0, 0, 8, 0)
            Me.cancel.Cursor = Cursors.Hand
            Me.cancel.AutoEllipsis = True
            Me.cancel.DialogResult = DialogResult.Cancel
            Me.cancel.Name = "cancel"
            Me.cancel.FlatAppearance.BorderColor = Color.FromArgb(79, 79, 79)
            Me.cancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 63)
            Me.cancel.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 49, 49)
            Me.editorActions.Dock = DockStyle.Fill
            Me.editorActions.WrapContents = False
            Me.editorActions.Margin = Padding.Empty
            Me.editorActions.Name = "editorActions"

            Me.viewport.Controls.Add(Me.editor)
            Me.viewport.Controls.Add(Me.verticalTrack)
            Me.viewport.Controls.Add(Me.horizontalTrack)
            Me.editorActions.Controls.Add(Me.apply)
            Me.editorActions.Controls.Add(Me.cancel)
            Me.wrapText.Name = "wrapText"
            Me.wrapText.Text = "&Word wrap"
            Me.wrapText.AutoSize = True
            Me.wrapText.Margin = New Padding(12, 5, 0, 0)
            Me.editorActions.Controls.Add(Me.wrapText)
            Me.editorLayout.Controls.Add(Me.editorTitle, 0, 0)
            Me.editorLayout.Controls.Add(Me.editorInstructions, 0, 1)
            Me.editorLayout.Controls.Add(Me.viewport, 0, 2)
            Me.caseHint.Name = "caseHint"
            Me.caseHint.Text = "Matching is case-sensitive. Start a pattern with (?i) to ignore case."
            Me.caseHint.AutoSize = True
            Me.caseHint.Anchor = AnchorStyles.Left
            Me.caseHint.TextAlign = ContentAlignment.MiddleLeft
            Me.caseHint.Margin = Padding.Empty
            Me.caseHint.AutoEllipsis = True
            Me.editorLayout.Controls.Add(Me.caseHint, 0, 3)
            Me.editorLayout.Controls.Add(Me.feedback, 0, 4)
            Me.editorLayout.Controls.Add(Me.editorActions, 0, 5)
            Me.Controls.Add(Me.editorLayout)

            Me.viewport.TabIndex = 0
            Me.editorActions.TabIndex = 1
            Me.apply.TabIndex = 0
            Me.cancel.TabIndex = 1
            Me.wrapText.TabIndex = 2
            Me.AutoScaleDimensions = New SizeF(96.0F, 96.0F)
            Me.AutoScaleMode = AutoScaleMode.Dpi
            Me.Font = New Font("Segoe UI", 10.0F)
            Me.BackColor = Color.FromArgb(30, 30, 30)
            Me.ForeColor = Color.FromArgb(224, 224, 224)
            Me.ClientSize = New Size(760, 490)
            Me.Name = "DarkRuleEditor"
            Me.Text = "Edit regex rules"
            Me.StartPosition = FormStartPosition.CenterParent
            Me.MinimumSize = New Size(520, 320)
            Me.ShowInTaskbar = False
            Me.MinimizeBox = False
            Me.MaximizeBox = False
            Me.CancelButton = Me.cancel
            Me.editorActions.ResumeLayout(False)
            Me.viewport.ResumeLayout(False)
            Me.editorLayout.ResumeLayout(False)
            Me.ResumeLayout(False)
        End Sub

        ''' <summary>Arranges editor instructions, viewport, validation feedback and actions.</summary>
        Friend WithEvents editorLayout As TableLayoutPanel
        ''' <summary>Heading describing the current editing mode.</summary>
        Friend WithEvents editorTitle As Label
        ''' <summary>Explains the rule entry format.</summary>
        Friend WithEvents editorInstructions As Label
        ''' <summary>Explains the inline option for case-insensitive matching.</summary>
        Friend WithEvents caseHint As Label
        ''' <summary>Displays the current validation result.</summary>
        Friend WithEvents feedback As Label
        ''' <summary>Hosts the editor and its scroll tracks.</summary>
        Friend WithEvents viewport As Panel
        ''' <summary>Scintilla surface for editing regular expressions.</summary>
        Friend WithEvents editor As RuleTextBox
        ''' <summary>Vertical viewport scrollbar.</summary>
        Friend WithEvents verticalTrack As DarkScrollBar
        ''' <summary>Horizontal viewport scrollbar.</summary>
        Friend WithEvents horizontalTrack As DarkScrollBar
        ''' <summary>Enables visual wrapping without adding line breaks.</summary>
        Friend WithEvents wrapText As CheckBox
        ''' <summary>Accepts the validated expressions.</summary>
        Friend WithEvents apply As ActionButton
        ''' <summary>Closes the dialog without committing changes.</summary>
        Friend WithEvents cancel As ActionButton
        ''' <summary>Groups the editor commands and wrapping preference.</summary>
        Friend WithEvents editorActions As ActionFlow
    End Class
End Namespace

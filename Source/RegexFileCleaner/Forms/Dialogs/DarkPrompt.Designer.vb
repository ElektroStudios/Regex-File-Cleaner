Namespace Global.RegexFileCleaner.Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class DarkPrompt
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
            Me.promptLayout = New TableLayoutPanel()
            Me.heading = New Label()
            Me.detail = New Label()
            Me.safeAction = New ActionButton()
            Me.confirm = New ActionButton()
            Me.actions = New ActionFlow()
            Me.promptLayout.SuspendLayout()
            Me.actions.SuspendLayout()
            Me.SuspendLayout()

            Me.promptLayout.Dock = DockStyle.Fill
            Me.promptLayout.RowCount = 3
            Me.promptLayout.ColumnCount = 1
            Me.promptLayout.Padding = New Padding(22)
            Me.promptLayout.Name = "promptLayout"
            Me.promptLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 33.0F))
            Me.promptLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
            Me.promptLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 35.0F))
            Me.promptLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
            Me.heading.Text = "Confirmation"
            Me.heading.ForeColor = Color.FromArgb(224, 224, 224)
            Me.heading.Font = New Font("Segoe UI", 13.0F, FontStyle.Bold)
            Me.heading.AutoSize = True
            Me.heading.Anchor = AnchorStyles.Left
            Me.heading.AutoEllipsis = True
            Me.heading.TextAlign = ContentAlignment.MiddleLeft
            Me.heading.Margin = Padding.Empty
            Me.heading.Name = "heading"
            Me.detail.Text = ""
            Me.detail.ForeColor = Color.FromArgb(179, 179, 179)
            Me.detail.AutoSize = True
            Me.detail.Anchor = AnchorStyles.Left
            Me.detail.AutoEllipsis = False
            Me.detail.TextAlign = ContentAlignment.MiddleLeft
            Me.detail.Margin = Padding.Empty
            Me.detail.Name = "detail"
            Me.safeAction.Text = "&Cancel"
            Me.safeAction.Size = New Size(100, 33)
            Me.safeAction.FlatStyle = FlatStyle.Flat
            Me.safeAction.BackColor = Color.FromArgb(63, 63, 63)
            Me.safeAction.ForeColor = Color.FromArgb(224, 224, 224)
            Me.safeAction.UseVisualStyleBackColor = False
            Me.safeAction.Margin = New Padding(0, 0, 8, 0)
            Me.safeAction.Cursor = Cursors.Hand
            Me.safeAction.AutoEllipsis = True
            Me.safeAction.DialogResult = DialogResult.Cancel
            Me.safeAction.Name = "safeAction"
            Me.safeAction.FlatAppearance.BorderColor = Color.FromArgb(79, 79, 79)
            Me.safeAction.FlatAppearance.MouseOverBackColor = Color.FromArgb(79, 79, 79)
            Me.safeAction.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 49, 49)
            Me.confirm.Text = "OK"
            Me.confirm.Size = New Size(100, 33)
            Me.confirm.FlatStyle = FlatStyle.Flat
            Me.confirm.BackColor = Color.FromArgb(49, 49, 49)
            Me.confirm.ForeColor = Color.FromArgb(224, 224, 224)
            Me.confirm.UseVisualStyleBackColor = False
            Me.confirm.Margin = New Padding(0, 0, 8, 0)
            Me.confirm.Cursor = Cursors.Hand
            Me.confirm.AutoEllipsis = True
            Me.confirm.DialogResult = DialogResult.OK
            Me.confirm.Name = "confirm"
            Me.confirm.FlatAppearance.BorderColor = Color.FromArgb(79, 79, 79)
            Me.confirm.FlatAppearance.MouseOverBackColor = Color.FromArgb(63, 63, 63)
            Me.confirm.FlatAppearance.MouseDownBackColor = Color.FromArgb(49, 49, 49)
            Me.actions.Dock = DockStyle.Fill
            Me.actions.WrapContents = False
            Me.actions.Margin = Padding.Empty
            Me.actions.FlowDirection = FlowDirection.RightToLeft
            Me.actions.Name = "actions"

            Me.actions.Controls.Add(Me.safeAction)
            Me.actions.Controls.Add(Me.confirm)
            Me.promptLayout.Controls.Add(Me.heading, 0, 0)
            Me.promptLayout.Controls.Add(Me.detail, 0, 1)
            Me.promptLayout.Controls.Add(Me.actions, 0, 2)
            Me.Controls.Add(Me.promptLayout)

            Me.safeAction.TabIndex = 1
            Me.confirm.TabIndex = 0
            Me.AutoScaleDimensions = New SizeF(96.0F, 96.0F)
            Me.AutoScaleMode = AutoScaleMode.Dpi
            Me.Font = New Font("Segoe UI", 10.0F)
            Me.BackColor = Color.FromArgb(30, 30, 30)
            Me.ForeColor = Color.FromArgb(224, 224, 224)
            Me.ClientSize = New Size(560, 228)
            Me.Name = "DarkPrompt"
            Me.Text = "Confirmation"
            Me.StartPosition = FormStartPosition.CenterParent
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.ShowInTaskbar = False
            Me.MinimizeBox = False
            Me.MaximizeBox = False
            Me.AcceptButton = Me.safeAction
            Me.CancelButton = Me.safeAction
            Me.actions.ResumeLayout(False)
            Me.promptLayout.ResumeLayout(False)
            Me.ResumeLayout(False)
        End Sub

        ''' <summary>Arranges the message and response buttons.</summary>
        Friend WithEvents promptLayout As TableLayoutPanel
        ''' <summary>Displays the dialog title and optional action color.</summary>
        Friend WithEvents heading As Label
        ''' <summary>Displays the full prompt message.</summary>
        Friend WithEvents detail As Label
        ''' <summary>Provides the default non-destructive response.</summary>
        Friend WithEvents safeAction As ActionButton
        ''' <summary>Accepts the operation after validation.</summary>
        Friend WithEvents confirm As ActionButton
        ''' <summary>Groups the dialog's confirmation and cancellation commands.</summary>
        Friend WithEvents actions As ActionFlow
    End Class
End Namespace

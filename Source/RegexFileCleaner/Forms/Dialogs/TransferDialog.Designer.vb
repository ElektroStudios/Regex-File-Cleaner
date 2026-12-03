Namespace Global.RegexFileCleaner.Forms
    <Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
    Partial Class TransferDialog
        Inherits Form

        ''' <summary>Displays the dialog title and optional action color.</summary>
        Friend WithEvents heading As Label
        ''' <summary>Describes the selected items and destination requirements.</summary>
        Friend WithEvents description As Label
        ''' <summary>Receives the destination directory path.</summary>
        Friend WithEvents destination As SelectionTextBox
        ''' <summary>Opens the directory picker.</summary>
        Friend WithEvents browse As ActionButton
        ''' <summary>Allows replacement of existing files on confirmation.</summary>
        Friend WithEvents overwrite As CheckBox
        ''' <summary>Requests recreation of the source directory structure.</summary>
        Friend WithEvents tree As CheckBox
        ''' <summary>Controls preservation of original file attributes.</summary>
        Friend WithEvents attributes As CheckBox
        ''' <summary>Controls preservation of file timestamps.</summary>
        Friend WithEvents dates As CheckBox
        ''' <summary>Displays the current validation result.</summary>
        Friend WithEvents feedback As Label
        ''' <summary>Accepts the operation after validation.</summary>
        Friend WithEvents confirm As ActionButton
        ''' <summary>Closes the dialog without committing changes.</summary>
        Friend WithEvents cancel As ActionButton
        ''' <summary>Arranges the destination, preservation options and confirmation controls.</summary>
        Private transferLayout As BufferedLayout
        ''' <summary>Groups the dialog's confirmation and cancellation commands.</summary>
        Private actions As ActionFlow
        ''' <summary>Owns nonvisual components disposed with this form.</summary>
        Private components As ComponentModel.IContainer
        ''' <summary>Supplies contextual descriptions for dialog controls.</summary>
        Private help As ToolTip

        ''' <summary>Releases owned resources before delegating disposal to the base class.</summary>
        ''' <param name="disposing">True to release managed resources during explicit disposal.</param>
        Protected Overrides Sub Dispose(disposing As Boolean)
            Try
                If disposing Then
                    StopValidation()
                    components?.Dispose()
                End If
            Finally
                MyBase.Dispose(disposing)
            End Try
        End Sub

        ''' <summary>Constructs the designer controls and configures their layout and tab order.</summary>
        Private Sub InitializeComponent()
            Me.components = New ComponentModel.Container()
            Me.help = New ToolTip(Me.components)
            Me.transferLayout = New BufferedLayout()
            Me.actions = New ActionFlow()
            Me.heading = New Label()
            Me.description = New Label()
            Me.destination = New SelectionTextBox()
            Me.browse = New ActionButton()
            Me.overwrite = New CheckBox()
            Me.tree = New CheckBox()
            Me.attributes = New CheckBox()
            Me.dates = New CheckBox()
            Me.feedback = New Label()
            Me.confirm = New ActionButton()
            Me.cancel = New ActionButton()
            Me.SuspendLayout()
            Me.transferLayout.SuspendLayout()
            Me.actions.SuspendLayout()
            Me.transferLayout.Dock = DockStyle.Fill
            Me.transferLayout.Padding = New Padding(20, 0, 20, 6)
            Me.transferLayout.ColumnCount = 2
            Me.transferLayout.RowCount = 8
            Me.transferLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100))
            Me.transferLayout.ColumnStyles.Add(New ColumnStyle(SizeType.Absolute, 122))
            Me.transferLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 44))
            Me.transferLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 40))
            Me.transferLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
            Me.transferLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
            Me.transferLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
            Me.transferLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 26))
            Me.transferLayout.RowStyles.Add(New RowStyle(SizeType.Percent, 100))
            Me.transferLayout.RowStyles.Add(New RowStyle(SizeType.Absolute, 40))
            Me.heading.Font = New Font("Segoe UI", 14.0F, FontStyle.Bold)
            Me.heading.Text = "Copy to..."
            Me.heading.AutoSize = False
            Me.heading.Height = 50
            Me.heading.Dock = DockStyle.Top
            Me.heading.TextAlign = ContentAlignment.BottomLeft
            Me.heading.Padding = New Padding(31, 0, 0, 5)
            Me.description.AutoSize = True
            Me.description.Anchor = AnchorStyles.Left
            Me.description.TextAlign = ContentAlignment.MiddleLeft
            Me.description.Text = "Choose a destination folder."
            Me.destination.Anchor = AnchorStyles.Left Or AnchorStyles.Right
            Me.destination.BorderStyle = BorderStyle.FixedSingle
            Me.destination.AccessibleName = "Destination folder"
            Me.destination.TabIndex = 0
            Me.browse.Text = "&Browse…"
            Me.browse.Dock = DockStyle.Fill
            Me.browse.TabIndex = 1
            Me.overwrite.Text = "&Overwrite existing files"
            Me.overwrite.AutoSize = True
            Me.overwrite.Margin = New Padding(3, 0, 3, 0)
            Me.overwrite.Anchor = AnchorStyles.Left
            Me.overwrite.TabIndex = 5
            Me.tree.Name = "tree"
            Me.tree.Text = "Preserve &folder structure"
            Me.tree.Checked = True
            Me.tree.AutoSize = True
            Me.tree.Margin = New Padding(3, 0, 3, 0)
            Me.tree.Anchor = AnchorStyles.Left
            Me.tree.TabIndex = 2
            Me.attributes.Name = "attributes"
            Me.attributes.Text = "Preserve file &attributes"
            Me.attributes.Checked = True
            Me.attributes.AutoSize = True
            Me.attributes.Margin = New Padding(3, 0, 3, 0)
            Me.attributes.Anchor = AnchorStyles.Left
            Me.attributes.TabIndex = 3
            Me.dates.Name = "dates"
            Me.dates.Text = "Preserve file &dates"
            Me.dates.Checked = True
            Me.dates.AutoSize = True
            Me.dates.Margin = New Padding(3, 0, 3, 0)
            Me.dates.Anchor = AnchorStyles.Left
            Me.dates.TabIndex = 4
            Me.feedback.UseMnemonic = False
            Me.feedback.AutoEllipsis = False
            Me.feedback.AutoSize = True
            Me.feedback.Anchor = AnchorStyles.Left
            Me.actions.Dock = DockStyle.Fill
            Me.actions.FlowDirection = FlowDirection.RightToLeft
            Me.actions.TabIndex = 6
            Me.actions.Margin = Padding.Empty
            Me.confirm.Text = "Cop&y"
            Me.confirm.Size = New Size(120, 34)
            Me.confirm.Enabled = False
            Me.confirm.TabIndex = 0
            Me.cancel.Text = "&Cancel"
            Me.cancel.Size = New Size(120, 34)
            Me.cancel.DialogResult = DialogResult.Cancel
            Me.cancel.TabIndex = 1
            Me.actions.Controls.Add(Me.cancel)
            Me.actions.Controls.Add(Me.confirm)
            Me.transferLayout.Controls.Add(Me.description, 0, 0)
            Me.transferLayout.SetColumnSpan(Me.description, 2)
            Me.transferLayout.Controls.Add(Me.destination, 0, 1)
            Me.transferLayout.Controls.Add(Me.browse, 1, 1)
            Me.transferLayout.Controls.Add(Me.overwrite, 0, 5)
            Me.transferLayout.SetColumnSpan(Me.overwrite, 2)
            Me.transferLayout.Controls.Add(Me.tree, 0, 2)
            Me.transferLayout.SetColumnSpan(Me.tree, 2)
            Me.transferLayout.Controls.Add(Me.attributes, 0, 3)
            Me.transferLayout.SetColumnSpan(Me.attributes, 2)
            Me.transferLayout.Controls.Add(Me.dates, 0, 4)
            Me.transferLayout.SetColumnSpan(Me.dates, 2)
            Me.transferLayout.Controls.Add(Me.feedback, 0, 6)
            Me.transferLayout.SetColumnSpan(Me.feedback, 2)
            Me.transferLayout.Controls.Add(Me.actions, 0, 7)
            Me.transferLayout.SetColumnSpan(Me.actions, 2)
            Me.Controls.Add(Me.transferLayout)
            Me.Controls.Add(Me.heading)
            Me.AutoScaleDimensions = New SizeF(96, 96)
            Me.AutoScaleMode = AutoScaleMode.Dpi
            Me.Font = New Font("Segoe UI", 10)
            Me.ClientSize = New Size(670, 339)
            Me.FormBorderStyle = FormBorderStyle.FixedDialog
            Me.StartPosition = FormStartPosition.CenterParent
            Me.ShowInTaskbar = False
            Me.MinimizeBox = False
            Me.MaximizeBox = False
            Me.CancelButton = Me.cancel
            Me.AcceptButton = Me.confirm
            Me.actions.ResumeLayout(False)
            Me.transferLayout.ResumeLayout(False)
            Me.transferLayout.PerformLayout()
            Me.ResumeLayout(False)
        End Sub
    End Class
End Namespace

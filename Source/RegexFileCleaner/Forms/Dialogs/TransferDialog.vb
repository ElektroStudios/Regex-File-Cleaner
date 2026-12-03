Imports System.Threading
Imports System.Threading.Tasks
Imports RegexFileCleaner.Core
Imports Ookii.Dialogs.WinForms

Namespace Global.RegexFileCleaner.Forms
    ''' <summary>Validates the destination and builds a copy or move plan before confirmation.</summary>
    Public NotInheritable Partial Class TransferDialog
        ''' <summary>Items chosen for the current transfer.</summary>
        Private selection As IReadOnlyList(Of FileMatch)
        ''' <summary>Determines whether successfully transferred sources are removed.</summary>
        Private moving As Boolean
        ''' <summary>Cancellation source for the outstanding destination check.</summary>
        Private validation As CancellationTokenSource
        ''' <summary>Most recent validated transfer plan.</summary>
        Private prepared As TransferPlan

        ''' <summary>Initializes transfer options and drag-and-drop handling.</summary>
        Public Sub New()
            InitializeComponent()
            If ComponentModel.LicenseManager.UsageMode = ComponentModel.LicenseUsageMode.Designtime Then Return
            DarkTheme.OwnFonts(Me, heading.Font)
            DarkTheme.UseDarkCaption(Me)
            DarkTheme.SetSymbol(browse, &HE8B7)
            DarkTheme.SetSymbol(cancel, &HE711)
            DarkTheme.SetSymbol(confirm, &HE73E)
            WireDestinationDrop()
            help.SetToolTip(tree, "Include the original input folder and its subfolders in the destination.")
            help.SetToolTip(destination, "Enter an existing destination folder or drop one folder anywhere in this window.")
            help.SetToolTip(browse, "Choose the destination folder.")
            help.SetToolTip(overwrite, "Allow files with the same name at the destination to be replaced.")
            help.SetToolTip(cancel, "Close this window without copying or moving any files.")
            help.SetToolTip(attributes, "Keep standard file attributes such as Read-only, Hidden and Archive.")
            help.SetToolTip(dates, "Keep creation, last modification and last access times where supported.")
        End Sub

        ''' <summary>Registers the dialog and its descendants as destination drop targets.</summary>
        Private Sub WireDestinationDrop()
            Dim pending As New Stack(Of Control)()
            pending.Push(Me)
            While pending.Count > 0
                Dim control As Control = pending.Pop()
                control.AllowDrop = True
                AddHandler control.DragEnter, AddressOf DestinationDrag
                AddHandler control.DragDrop, AddressOf DestinationDrop
                For Each child As Control In control.Controls
                    pending.Push(child)
                Next
            End While
        End Sub

        ''' <summary>Accepts a copy drop only for a single existing directory.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub DestinationDrag(sender As Object, e As DragEventArgs)
            e.Effect = DragDropEffects.None
            If (e.AllowedEffect And DragDropEffects.Copy) <> 0 AndAlso Form1.DroppedFolder(e.Data) IsNot Nothing Then e.Effect = DragDropEffects.Copy
        End Sub

        ''' <summary>Copies the dropped directory path into the destination field.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub DestinationDrop(sender As Object, e As DragEventArgs)
            e.Effect = DragDropEffects.None
            If (e.AllowedEffect And DragDropEffects.Copy) = 0 Then Return
            Dim folder As String = Form1.DroppedFolder(e.Data)
            If folder Is Nothing Then Return
            destination.Text = folder
            e.Effect = DragDropEffects.Copy
        End Sub

        ''' <summary>Prepares confirmation for the selected copy or move operation.</summary>
        ''' <param name="items">Selected roots of the transfer.</param>
        ''' <param name="action">Selected file operation.</param>
        Friend Sub New(items As IReadOnlyList(Of FileMatch), action As FileAction)
            Me.New()
            selection = items
            moving = action = FileAction.Move
            Text = If(moving, "Move to...", "Copy to...")
            heading.Text = Text
            heading.BackColor = DarkTheme.ActionColor(action, False)
            heading.ForeColor = Color.White
            confirm.Text = If(moving, "&Move", "Cop&y")
            confirm.BackColor = DarkTheme.ActionColor(action, False)
            confirm.ForeColor = Color.White
            confirm.FlatAppearance.BorderColor = ControlPaint.Light(confirm.BackColor)
            Dim actionName As String = If(moving, "Move", "Copy")
            Dim noun As String = TransferText.Quantity(items.Count, If(items(0).IsFolder, "folder", "file"))
            description.Text = $"Choose a destination for {noun}." & If(items(0).IsFolder,
                vbCrLf & "All contents are included. Folders with the same name will be merged.", "")
            help.SetToolTip(heading, If(moving, "Move the selection out of the input folder.", "Copy the selection and keep the originals."))
            help.SetToolTip(description, description.Text)
            help.SetToolTip(confirm, $"{actionName} the selected {If(items(0).IsFolder, "folders and their contents", "files")} to the destination shown above.")
            AddHandler browse.Click, AddressOf BrowseDestination
            AddHandler destination.TextChanged, AddressOf ValidateDestination
            For Each optionBox As CheckBox In {overwrite, tree}
                AddHandler optionBox.CheckedChanged, AddressOf ValidateDestination
            Next
            AddHandler confirm.Click,
                Sub()
                    If prepared IsNot Nothing AndAlso confirm.Enabled Then DialogResult = DialogResult.OK
                End Sub
            ActiveControl = destination
        End Sub

        ''' <summary>Gets the validated transfer with the current metadata selections, or Nothing before validation.</summary>
        ''' <value>The validated transfer with the current metadata selections, or Nothing before validation.</value>
        Friend ReadOnly Property Plan As TransferPlan
            Get
                Return prepared?.WithMetadata(attributes.Checked, dates.Checked)
            End Get
        End Property

        ''' <summary>Opens a folder picker for the transfer target.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub BrowseDestination(sender As Object, e As EventArgs)
            Using picker As New VistaFolderBrowserDialog With {.Description = "Choose a destination folder", .UseDescriptionForTitle = True}
                Dim folder As String = Environment.ExpandEnvironmentVariables(destination.Text.Trim())
                If IO.Directory.Exists(folder) Then picker.SelectedPath = folder
                If picker.ShowDialog(Me) = DialogResult.OK Then destination.Text = picker.SelectedPath
            End Using
        End Sub

        ''' <summary>Cancels and releases the pending destination check.</summary>
        Private Sub StopValidation()
            If validation IsNot Nothing Then
                validation.Cancel()
                validation.Dispose()
                validation = Nothing
            End If
        End Sub

        ''' <summary>Replaces the previous validation request and enables confirmation only for a valid plan.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub ValidateDestination(sender As Object, e As EventArgs)
            StopValidation()
            confirm.Enabled = False
            prepared = Nothing
            feedback.ForeColor = DarkTheme.Muted
            feedback.Text = ""
            help.SetToolTip(feedback, "Checking the destination for file name conflicts.")
            Dim folder As String = destination.Text
            If String.IsNullOrWhiteSpace(folder) Then Return
            feedback.Text = "Checking destination…"
            validation = New CancellationTokenSource()
            Dim token As CancellationToken = validation.Token
            Dim replace As Boolean = overwrite.Checked
            Dim recreate As Boolean = tree.Checked
            Dim scheduler As TaskScheduler = TaskScheduler.FromCurrentSynchronizationContext()
            Task.Delay(220, token).ContinueWith(
                Function(delay As Task) TransferPlan.Prepare(selection, folder, moving, replace, token, recreate),
                token, TaskContinuationOptions.OnlyOnRanToCompletion, TaskScheduler.Default).ContinueWith(
                Sub(task As Task(Of TransferPlan))
                    Dim failure As AggregateException = task.Exception
                    If token.IsCancellationRequested OrElse task.IsCanceled OrElse IsDisposed OrElse Disposing Then Return
                    If failure IsNot Nothing Then
                        feedback.ForeColor = DarkTheme.ErrorColor
                        feedback.Text = WindowsPaths.DisplayMessage(failure.GetBaseException().Message)
                        help.SetToolTip(feedback, feedback.Text)
                        Return
                    End If
                    prepared = task.Result
                    feedback.Text = TransferText.Preview(prepared.FileCount, prepared.FolderCount, moving, replace, prepared.OverwriteCount)
                    help.SetToolTip(feedback, feedback.Text)
                    If prepared.OverwriteCount > 0 Then feedback.ForeColor = DarkTheme.ActionColor(FileAction.Recycle, True)
                    confirm.Enabled = True
                End Sub, CancellationToken.None, TaskContinuationOptions.None, scheduler)
        End Sub
    End Class
End Namespace

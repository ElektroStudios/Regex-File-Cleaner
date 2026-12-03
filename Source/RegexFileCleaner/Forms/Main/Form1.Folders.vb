Imports System.IO
Imports Ookii.Dialogs.WinForms

Namespace Global.RegexFileCleaner.Forms
    Partial Public NotInheritable Class Form1
        ''' <summary>Opens the system folder picker with the currently typed directory selected.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub BrowseFolder(sender As Object, e As EventArgs)
            Using picker As New VistaFolderBrowserDialog With {.Description = "Select a folder to scan", .UseDescriptionForTitle = True}
                Dim current As String = Environment.ExpandEnvironmentVariables(folderPath.Text.Trim())
                If Directory.Exists(current) Then picker.SelectedPath = current
                If picker.ShowDialog(Me) = DialogResult.OK Then folderPath.Text = picker.SelectedPath
            End Using
        End Sub

        ''' <summary>Registers the form and its child controls as folder drop targets.</summary>
        Private Sub WireFolderDropTargets()
            folderDropTargets.Add(Me)
            Dim index As Integer = 0
            While index < folderDropTargets.Count
                Dim target As Control = folderDropTargets(index)
                AddHandler target.DragEnter, AddressOf FolderDragEnter
                AddHandler target.DragOver, AddressOf FolderDragOver
                AddHandler target.DragDrop, AddressOf FolderDragDrop
                For Each child As Control In target.Controls
                    folderDropTargets.Add(child)
                Next
                index += 1
            End While
        End Sub

        ''' <summary>Accepts just one existing directory from a drop payload.</summary>
        ''' <param name="data">Data supplied by the drag source.</param>
        ''' <returns>The single existing directory, or Nothing for an unsupported drop.</returns>
        Friend Shared Function DroppedFolder(data As IDataObject) As String
            If data Is Nothing OrElse Not data.GetDataPresent(DataFormats.FileDrop) Then Return Nothing
            Dim paths As String() = TryCast(data.GetData(DataFormats.FileDrop), String())
            If paths Is Nothing OrElse paths.Length <> 1 OrElse Not Directory.Exists(paths(0)) Then Return Nothing
            Return paths(0)
        End Function

        ''' <summary>Shows the copy cursor for a single folder while the form is idle.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub FolderDragEnter(sender As Object, e As DragEventArgs)
            e.Effect = DragDropEffects.None
            If activeRun Is Nothing AndAlso (e.AllowedEffect And DragDropEffects.Copy) <> 0 AndAlso
               DroppedFolder(e.Data) IsNot Nothing Then
                e.Effect = DragDropEffects.Copy
            End If
        End Sub

        ''' <summary>Rejects a drag already in progress when an operation starts.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub FolderDragOver(sender As Object, e As DragEventArgs)
            If activeRun IsNot Nothing Then e.Effect = DragDropEffects.None
        End Sub

        ''' <summary>Rechecks availability and uses the dropped directory as the scan input.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub FolderDragDrop(sender As Object, e As DragEventArgs)
            e.Effect = DragDropEffects.None
            If activeRun IsNot Nothing OrElse (e.AllowedEffect And DragDropEffects.Copy) = 0 Then Return

            Dim path As String = DroppedFolder(e.Data)
            If path IsNot Nothing Then
                folderPath.Text = path
                e.Effect = DragDropEffects.Copy
            End If
        End Sub
    End Class
End Namespace

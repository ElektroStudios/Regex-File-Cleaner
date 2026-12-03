Imports RegexFileCleaner.Core
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.ExceptionServices
Imports System.Runtime.InteropServices
Imports System.Threading
Imports System.Windows.Forms
Imports Xunit

Partial Public NotInheritable Class WindowsResourceTests
    <Fact>
    Public Sub TransferOptionsResetAndOnlyOneExistingFolderCanBeDropped()
        RunSta(Sub()
                   For i As Integer = 1 To 2
                       Using dialog As New TransferDialog()
                           Assert.True(dialog.tree.Checked AndAlso dialog.attributes.Checked AndAlso dialog.dates.Checked)
                           Assert.False(dialog.overwrite.Checked)
                           Assert.True(dialog.AllowDrop AndAlso dialog.destination.AllowDrop AndAlso dialog.heading.AllowDrop)
                           dialog.tree.Checked = False
                           dialog.attributes.Checked = False
                           dialog.dates.Checked = False
                           dialog.overwrite.Checked = True
                       End Using
                   Next
                   Dim folder As String = IO.Path.GetTempPath()
                   Assert.Equal(folder, Form1.DroppedFolder(New DataObject(DataFormats.FileDrop, {folder})))
                   Assert.Null(Form1.DroppedFolder(New DataObject(DataFormats.FileDrop, {folder, folder})))
                   Assert.Null(Form1.DroppedFolder(New DataObject(DataFormats.FileDrop, {Application.ExecutablePath})))
               End Sub)
    End Sub

    <Fact>
    Public Sub MetadataTogglesDoNotRestartValidation()
        RunSta(Sub()
                   Dim root As String = IO.Path.Combine(IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"))
                   Dim source As String = IO.Directory.CreateDirectory(IO.Path.Combine(root, "in")).FullName
                   Dim target As String = IO.Directory.CreateDirectory(IO.Path.Combine(root, "out")).FullName
                   Try
                       IO.File.WriteAllText(IO.Path.Combine(source, "a.txt"), "test")
                       Dim snapshot As ScanResult = FileScanner.Scan(source, {New RegexRule(1, ".")}, CancellationToken.None)
                       Using dialog As New TransferDialog(snapshot.Matches, FileAction.Copy)
                           dialog.Show()
                           dialog.destination.Text = target
                           Dim clock As Stopwatch = Stopwatch.StartNew()
                           While Not dialog.confirm.Enabled AndAlso clock.ElapsedMilliseconds < 5000
                               Application.DoEvents()
                               Thread.Sleep(10)
                           End While
                           Assert.True(dialog.confirm.Enabled, dialog.feedback.Text)
                           dialog.attributes.Checked = False
                           dialog.dates.Checked = False
                           Assert.True(dialog.confirm.Enabled)
                           Assert.NotNull(dialog.Plan)
                           Assert.Equal(1, dialog.Plan.FileCount)
                           dialog.tree.Checked = False
                           Assert.False(dialog.confirm.Enabled)
                       End Using
                   Finally
                       IO.Directory.Delete(root, True)
                   End Try
               End Sub)
    End Sub
End Class

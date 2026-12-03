Imports System.Diagnostics
Imports System.IO
Imports System.Windows.Forms
Imports Xunit

Partial Public NotInheritable Class WindowsResourceTests
    <Fact>
    Public Sub DisposingAnUnshownEditorDestroysTheNativeScintillaWindow()
        RunSta(Sub()
                   For index As Integer = 1 To 5
                       Dim handle As IntPtr
                       Using dialog As New DarkRuleEditor({"alpha", "beta"})
                           handle = dialog.editor.Handle
                           Assert.True(NativeMethods.IsWindow(handle))
                           dialog.wrapText.Checked = True
                           dialog.wrapText.Checked = False
                       End Using
                       Assert.False(NativeMethods.IsWindow(handle), "The native editor still exists after Dispose.")
                   Next
               End Sub)
    End Sub

    Private Shared Sub PumpUntil(done As Func(Of Boolean))
        Dim clock As Stopwatch = Stopwatch.StartNew()
        While Not done() AndAlso clock.ElapsedMilliseconds < 10000
            Application.DoEvents()
            Threading.Thread.Sleep(5)
        End While
        Assert.True(done(), "The expected UI transition did not complete.")
    End Sub

    Private Shared Sub StartFixtureSearch(window As Form1, folder As String)
        window.Opacity = 0
        window.Show()
        window.folderPath.Text = folder
        window.extensions.Text = "txt"
        window.rules.Rows.Clear()
        window.rules.Rows.Add(False, 2, "(?<part>東|京)+")
        window.rules.Rows.Add(False, 10, "(京)")
        window.rules.Rows(0).Cells(0).Value = True
        window.rules.Rows(1).Cells(0).Value = True
        Assert.True(window.search.Enabled)
        window.search.PerformClick()
        Assert.False(window.search.Enabled)
    End Sub

    <Fact>
    Public Sub SwitchingHitsReusesTheEditorAndClearsStaleCaptures()
        RunSta(Sub()
                   Dim folder As String = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))).FullName
                   Try
                       Dim filePath As String = Path.Combine(folder, "東京.txt")
                       File.WriteAllText(filePath, "")
                       Using window As New Form1()
                           StartFixtureSearch(window, folder)
                           PumpUntil(Function() window.search.Enabled)
                           Assert.Equal(1, window.results.RowCount)
                           Assert.Equal("#2, #10", CStr(window.results.Rows(0).Cells(1).Value))
                           Dim original As IntPtr = window.selectedPath.Handle
                           Dim start As Integer = filePath.LastIndexOf("東京", StringComparison.Ordinal)
                           Dim plain As Integer = window.selectedPath.GetStyleAt(0)
                           Assert.NotEqual(plain, window.selectedPath.GetStyleAt(start))
                           For i As Integer = 1 To 15
                               window.ruleTabs.SelectRule(1)
                               Assert.Equal(10, window.ruleTabs.SelectedHit.Rule.Number)
                               Assert.EndsWith("""(京)""", window.selectedPath.Text)
                               Assert.Equal(plain, window.selectedPath.GetStyleAt(start))
                               Assert.NotEqual(plain, window.selectedPath.GetStyleAt(start + 1))
                               window.ruleTabs.SelectRule(0)
                               Assert.NotEqual(plain, window.selectedPath.GetStyleAt(start))
                               Assert.Equal(original, window.selectedPath.Handle)
                           Next
                           window.ruleTabs.SelectRule(1)
                           window.showFullPaths.Checked = Not window.showFullPaths.Checked
                           Assert.Equal(10, window.ruleTabs.SelectedHit.Rule.Number)
                           window.resultMenu.Items(2).PerformClick()
                           Assert.Null(window.ruleTabs.SelectedHit)
                           Assert.Empty(window.selectedPath.Text)
                           Assert.True(File.Exists(filePath))
                       End Using
                   Finally
                       Directory.Delete(folder, True)
                   End Try
               End Sub)
    End Sub

    <Theory, InlineData(True), InlineData(False)>
    Public Sub ClosingDuringSearchHonorsTheAnswerAndPreservesUnsavedRulesPrompt(accept As Boolean)
        RunSta(Sub()
                   Dim folder As String = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))).FullName
                   Try
                       Dim filePath As String = Path.Combine(folder, "東京.txt")
                       File.WriteAllText(filePath, "unchanged")
                       Using window As New Form1(), responder As New Timer With {.Interval = 15}
                           StartFixtureSearch(window, folder)
                           Dim questions As Integer = 0
                           AddHandler responder.Tick,
                               Sub()
                                   Dim prompt As DarkPrompt = Application.OpenForms.OfType(Of DarkPrompt)().FirstOrDefault()
                                   If prompt Is Nothing OrElse Not prompt.Visible Then Return
                                   questions += 1
                                   If accept Then
                                       prompt.confirm.PerformClick()
                                   Else
                                       prompt.safeAction.PerformClick()
                                   End If
                               End Sub
                           responder.Start()
                           window.Close()
                           PumpUntil(Function() window.IsDisposed OrElse window.search.Enabled)
                           Application.DoEvents()
                           responder.Stop()
                           Assert.Equal(accept, window.IsDisposed)
                           Assert.Equal(If(accept, 2, 1), questions)
                           If Not accept Then Assert.Equal(1, window.results.RowCount)
                           Assert.Equal("unchanged", File.ReadAllText(filePath))
                       End Using
                   Finally
                       Directory.Delete(folder, True)
                   End Try
               End Sub)
    End Sub
    <Fact>
    Public Sub CompletedRowsStayExcludedAndTheOtherDuplicateKeepsItsTab()
        RunSta(Sub()
                   Dim folder As String = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))).FullName
                   Try
                       Dim a As String = Directory.CreateDirectory(Path.Combine(folder, "A")).FullName
                       Dim b As String = Directory.CreateDirectory(Path.Combine(folder, "B")).FullName
                       Dim first As String = Path.Combine(a, "東京2.txt")
                       Dim kept As String = Path.Combine(b, "東京2.txt")
                       Dim last As String = Path.Combine(a, "東京10.txt")
                       For Each filePath As String In {last, first, kept}
                           File.WriteAllText(filePath, "")
                       Next
                       Using window As New Form1()
                           StartFixtureSearch(window, folder)
                           PumpUntil(Function() window.search.Enabled)
                           Assert.Equal(3, window.results.RowCount)
                           Assert.Equal(first, CStr(window.results.Rows(0).Cells(2).Value))
                           Assert.Equal(kept, CStr(window.results.Rows(1).Cells(2).Value))
                           Assert.Equal(last, CStr(window.results.Rows(2).Cells(2).Value))
                           window.results.CurrentCell = window.results.Rows(0).Cells(2)
                           window.resultMenu.Items(0).PerformClick()
                           Dim source As String = window.ruleTabs.Item.ExtendedPath
                           window.results.CurrentCell = window.results.Rows(1).Cells(2)
                           window.ruleTabs.SelectRule(1)
                           window.RetireCompleted(New HashSet(Of String) From {source}, False)
                           window.showFullPaths.Checked = False
                           window.showSkipped.Checked = False
                           window.showSkipped.Checked = True
                           Assert.Equal(2, window.results.RowCount)
                           Assert.Equal(kept, window.ruleTabs.Item.FilePath)
                           Assert.Equal(10, window.ruleTabs.SelectedHit.Rule.Number)
                           Assert.False(CBool(window.results.CurrentRow.Cells(0).Value))
                       End Using
                   Finally
                       Directory.Delete(folder, True)
                   End Try
               End Sub)
    End Sub

    <Fact>
    Public Sub TypingEnyeNavigatesNamesInBothPathModesWithoutCheckingRows()
        RunSta(Sub()
                   Dim folder As String = Directory.CreateDirectory(Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"))).FullName
                   Try
                       For Each name As String In {"A東京.txt", "Ñ東京2.txt", "ñ東京10.txt"}
                           File.WriteAllText(Path.Combine(folder, name), "")
                       Next
                       Using window As New Form1()
                           StartFixtureSearch(window, folder)
                           PumpUntil(Function() window.search.Enabled)
                           window.results.Focus()
                           For Each full As Boolean In {True, False}
                               window.showFullPaths.Checked = full
                               For Each expected As String In {"Ñ東京2.txt", "ñ東京10.txt", "Ñ東京2.txt", "A東京.txt"}
                                   Dim letter As Char = If(expected(0) = "A"c, "a"c, "ñ"c)
                                   Global.RegexFileCleaner.Interop.NativeMethods.SendMessage(window.results.Handle, &H102, New IntPtr(AscW(letter)), New IntPtr(1))
                                   Assert.Equal(expected, Path.GetFileName(window.ruleTabs.Item.FilePath))
                                   Assert.False(CBool(window.results.CurrentRow.Cells(0).Value))
                               Next
                           Next
                       End Using
                   Finally
                       Directory.Delete(folder, True)
                   End Try
               End Sub)
    End Sub
End Class

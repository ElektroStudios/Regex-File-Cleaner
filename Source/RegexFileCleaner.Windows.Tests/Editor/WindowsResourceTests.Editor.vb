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
    Public Sub SingleRulePasteCannotAddPhysicalLines()
        RunSta(Sub()
                   Using dialog As New DarkRuleEditor({"abc"}, 0)
                       dialog.editor.SelectAll()
                       dialog.editor.ReplaceSelection("a" & vbCrLf & "b")
                       Assert.Equal(1, dialog.editor.Lines.Count)
                       dialog.wrapText.Checked = True
                       Assert.Equal(1, dialog.editor.Lines.Count)
                   End Using
               End Sub)
    End Sub
    <Fact>
    Public Sub PreviewIsReadOnlyAndClearsPreviousStyles()
        RunSta(Sub()
                   Using view As New MatchDetails()
                       Dim path As String = "C:\音楽\東京.mp3"
                       view.ShowDetails(path, "Skipped. Access denied.", Nothing)
                       Assert.True(view.ReadOnly)
                       Assert.Equal(path & vbCrLf & "Skipped. Access denied.", view.Text)
                       Dim diagnostic As Integer = view.GetStyleAt(path.Length + 2)
                       Assert.NotEqual(view.GetStyleAt(0), diagnostic)
                       view.ShowDetails(path & ".bak", "", Nothing)
                       Assert.NotEqual(diagnostic, view.GetStyleAt(path.Length + 2))
                       view.ShowDetails("", "", Nothing)
                       Assert.Empty(view.Text)
                   End Using
               End Sub)
    End Sub

    <Fact>
    Public Sub QuotedPatternAndGroupStylesSurviveThemeChanges()
        RunSta(Sub()
                   Dim directory As String = IO.Path.Combine(IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"))
                   IO.Directory.CreateDirectory(directory)
                   Dim original As Boolean = DarkTheme.Light
                   Try
                       IO.File.WriteAllText(IO.Path.Combine(directory, "東京.txt"), "")
                       Dim item As FileMatch = Assert.Single(FileScanner.Scan(directory, {New RegexRule(1, "(?<first>東)(?<second>京)")}, CancellationToken.None).Matches)
                       Using view As New MatchDetails()
                           view.ShowDetails(item.FilePath, "(?<first>東)(?<second>京)", item)
                           Assert.Equal(item.FilePath & vbCrLf & """(?<first>東)(?<second>京)""", view.Text)
                           For Each light As Boolean In {True, False}
                               DarkTheme.Light = light
                               view.ApplyColors()
                               Dim quote As Integer = item.FilePath.Length + 2
                               Dim ordinary As Integer = view.GetStyleAt(quote)
                               Assert.NotEqual(ordinary, view.GetStyleAt(quote + 1))
                               Assert.Equal(ordinary, view.GetStyleAt(view.TextLength - 1))
                               Assert.NotEqual(view.GetStyleAt(item.Captures(1).Start), view.GetStyleAt(item.Captures(2).Start))
                           Next
                       End Using
                   Finally
                       DarkTheme.Light = original
                       IO.Directory.Delete(directory, True)
                   End Try
               End Sub)
    End Sub

    <Fact>
    Public Sub ScrollingWorksAfterWrapAndUnwrap()
        RunSta(Sub()
                   Using dialog As New DarkRuleEditor({New String("A"c, 2800), "second"})
                       dialog.Show()
                       Application.DoEvents()
                       Assert.True(dialog.horizontalTrack.ScrollRange > 0)
                       dialog.wrapText.Checked = True
                       dialog.editor.Focus()
                       dialog.editor.Refresh()
                       Application.DoEvents()
                       Assert.True(dialog.verticalTrack.ScrollRange > 0)
                       Assert.False(dialog.horizontalTrack.Visible)
                       If SystemInformation.MouseWheelScrollLines <> 0 Then
                           Global.RegexFileCleaner.Interop.NativeMethods.SendMessage(dialog.editor.Handle, &H20A, New IntPtr(-120 << 16), IntPtr.Zero)
                           Assert.True(dialog.editor.FirstVisibleLine > 0)
                       End If
                       dialog.wrapText.Checked = False
                       dialog.editor.Refresh()
                       Application.DoEvents()
                       Assert.True(dialog.horizontalTrack.Visible)
                       Assert.True(dialog.horizontalTrack.ScrollRange > 0)
                   End Using
                   Using dialog As New DarkRuleEditor({New String("x"c, 1000)}, 0)
                       dialog.Show()
                       Application.DoEvents()
                       Assert.False(dialog.verticalTrack.Visible)
                       Assert.True(dialog.horizontalTrack.ScrollRange > 0)
                       dialog.wrapText.Checked = True
                       Assert.False(dialog.verticalTrack.Visible)
                   End Using
               End Sub)
    End Sub

    <Fact>
    Public Sub EditorOpensAtTheBeginningOfChosenRule()
        RunSta(Sub()
                   Using editor As New DarkRuleEditor({"one", "two", "three"})
                       editor.FocusLine(2)
                       editor.Show()
                       Application.DoEvents()
                       Assert.Equal(editor.editor.Lines(2).Position, editor.editor.CurrentPosition)
                   End Using
               End Sub)
    End Sub
    <Fact>
    Public Sub EveryOccurrenceIsStyledAndSwitchingRulesClearsAllOldRanges()
        RunSta(Sub()
                   Const name As String = "08 - Day by day recommendations.mp3"
                   Dim folder As String = IO.Directory.CreateDirectory(IO.Path.Combine(IO.Path.GetTempPath(), Guid.NewGuid().ToString("N"))).FullName
                   Try
                       Dim path As String = IO.Path.Combine(folder, name)
                       IO.File.WriteAllText(path, "")
                       Dim rules As RegexRule() = {New RegexRule(1, "(a)"), New RegexRule(2, "08")}
                       Dim item As FileMatch = Assert.Single(FileScanner.Scan(folder, rules, CancellationToken.None).Matches)
                       Using view As New MatchDetails()
                           view.ShowHit(path, "(a)", item.RuleMatches(0))
                           Dim plain As Integer = view.GetStyleAt(0)
                           For i As Integer = 0 To path.Length - 1
                               Assert.Equal(i >= path.Length - name.Length AndAlso path(i) = "a"c, view.GetStyleAt(i) <> plain)
                           Next
                           view.ShowHit(path, "08", item.RuleMatches(1))
                           For i As Integer = path.Length - name.Length + 2 To path.Length - 1
                               Assert.Equal(plain, view.GetStyleAt(i))
                           Next
                       End Using
                   Finally
                       IO.Directory.Delete(folder, True)
                   End Try
               End Sub)
    End Sub
End Class

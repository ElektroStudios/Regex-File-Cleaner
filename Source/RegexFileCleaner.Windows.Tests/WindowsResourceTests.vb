Imports RegexFileCleaner.Core
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.ExceptionServices
Imports System.Runtime.InteropServices
Imports System.Threading
Imports System.Windows.Forms
Imports Xunit
Imports Xunit.Sdk

<Assembly: Xunit.v3.Parallelization(Mode:=ParallelMode.None)>

<Trait("Category", "Windows")>
Partial Public NotInheritable Class WindowsResourceTests
    Private Shared Sub RunSta(action As Action)
        Dim failure As ExceptionDispatchInfo = Nothing
        Dim worker As New Thread(
            Sub()
                Try
                    action()
                Catch ex As Exception
                    failure = ExceptionDispatchInfo.Capture(ex)
                End Try
            End Sub)
        worker.SetApartmentState(ApartmentState.STA)
        worker.Start()
        worker.Join()
        failure?.Throw()
    End Sub

    Private Shared Sub ExerciseDialogs(surface As String, owner As Form, processHandle As IntPtr,
                                       ByRef editorDelta As Long, ByRef promptDelta As Long)
        Dim before As Long = NativeMethods.GetGuiResources(processHandle, 0UI)
        Dim shown As Boolean = surface = "OwnedPair"
        If surface <> "Prompt" Then
            Using editor As New DarkRuleEditor({"alpha", "bravo"})
                If shown Then
                    editor.Opacity = 0
                    editor.Show(owner)
                Else
                    Dim childHandle As IntPtr = editor.editor.Handle
                    Assert.NotEqual(IntPtr.Zero, childHandle)
                End If
                editor.wrapText.Checked = True
                editor.wrapText.Checked = False
                If shown Then editor.Close()
            End Using
        End If
        Dim middle As Long = NativeMethods.GetGuiResources(processHandle, 0UI)
        editorDelta += middle - before
        If surface <> "Editor" Then
            Using prompt As New DarkPrompt()
                If shown Then
                    prompt.Opacity = 0
                    prompt.Show(owner)
                End If
                Using image As New Bitmap(prompt.Width, prompt.Height)
                    prompt.DrawToBitmap(image, prompt.ClientRectangle)
                End Using
                If shown Then prompt.Close()
            End Using
        End If
        promptDelta += CLng(NativeMethods.GetGuiResources(processHandle, 0UI)) - middle
        ' Drain posted handle cleanup between cycles, just as the UI message loop does.
        Application.DoEvents()
    End Sub

    <Theory, InlineData("Both"), InlineData("Editor"), InlineData("Prompt"), InlineData("OwnedPair")>
    Public Sub RepeatedDialogsReleaseGdiAndUserObjects(surface As String)
        RunSta(Sub()
                   Using process As Process = Diagnostics.Process.GetCurrentProcess(), owner As New Form()
                       owner.Opacity = 0
                       owner.ShowInTaskbar = False
                       If surface = "OwnedPair" Then owner.Show()
                       Dim editorDelta As Long = 0, promptDelta As Long = 0
                       For i As Integer = 1 To 3
                           ExerciseDialogs(surface, owner, process.Handle, editorDelta, promptDelta)
                       Next
                       Application.DoEvents()
                       Dim gdi As Long = NativeMethods.GetGuiResources(process.Handle, 0UI)
                       Dim user As Long = NativeMethods.GetGuiResources(process.Handle, 1UI)
                       Assert.True(gdi > 0 AndAlso user > 0)
                       editorDelta = 0
                       promptDelta = 0
                       For i As Integer = 1 To 24
                           ExerciseDialogs(surface, owner, process.Handle, editorDelta, promptDelta)
                       Next
                       Application.DoEvents()
                       Dim afterGdi As Long = NativeMethods.GetGuiResources(process.Handle, 0UI)
                       Dim afterUser As Long = NativeMethods.GetGuiResources(process.Handle, 1UI)
                       Assert.True(afterGdi > 0 AndAlso afterUser > 0, "GetGuiResources failed after the dialog cycles.")
                       Assert.True(afterGdi - gdi <= 8L AndAlso afterUser - user <= 8L,
                                   $"{surface} after 24 cycles. GDI {gdi} -> {afterGdi} (delta {afterGdi - gdi}), " &
                                   $"GDI by phase: editor {editorDelta}, prompt {promptDelta}, message pump {afterGdi - gdi - editorDelta - promptDelta}. " &
                                   $"USER {user} -> {afterUser} (delta {afterUser - user}). Maximum growth per category is 8.")
                   End Using
               End Sub)
    End Sub

    <Fact>
    Public Sub ThemeRoundTripAndDisposalReleaseOwnedComponents()
        RunSta(Sub()
                   Dim tipDisposed As Boolean = False
                   Dim menuDisposed As Boolean = False
                   Dim button As LinkLabel
                   Using window As New Form1()
                       button = window.github
                       AddHandler window.pathTip.Disposed, Sub() tipDisposed = True
                       AddHandler window.resultMenu.Disposed, Sub() menuDisposed = True
                       window.lightTheme.Checked = False
                       window.lightTheme.Checked = True
                       window.lightTheme.Checked = False
                       Assert.False(window.recycle.Enabled)
                   End Using
                   Assert.True(tipDisposed AndAlso menuDisposed)
                   Assert.True(button.IsDisposed)
               End Sub)
    End Sub

    <Fact>
    Public Sub NarrowToolbarCannotOverlapOrBorrowHeightFromDetails()
        RunSta(Sub()
                   Using window As New Form1()
                       window.Show()
                       Application.DoEvents()
                       Dim height As Integer = window.detailHost.Height
                       window.Width = window.MinimumSize.Width
                       For Each folders As Boolean In {False, True, False}
                           window.foldersOnly.Checked = folders
                           For Each width As Integer In {window.workspaceLayout.Panel1MinSize,
                               window.workspaceLayout.ClientSize.Width - window.workspaceLayout.Panel2MinSize - window.workspaceLayout.SplitterWidth,
                               window.workspaceLayout.Panel1MinSize}
                               window.workspaceLayout.SplitterDistance = width
                               Application.DoEvents()
                               Assert.False(window.resultActions.Bounds.IntersectsWith(window.viewOptions.Bounds))
                               Assert.Equal(height, window.detailHost.Height)
                               Assert.True(window.resultToolbar.ClientRectangle.Contains(window.viewOptions.Bounds))
                               Assert.True(window.resultToolbar.ClientRectangle.Contains(window.resultActions.Bounds),
                                           $"Buttons {window.resultActions.Bounds}, toolbar {window.resultToolbar.ClientRectangle}")
                               Assert.True(window.resultActions.ClientRectangle.Contains(window.clearMatchSelection.Bounds))
                               Assert.False(window.showFullPaths.Bounds.IntersectsWith(window.showSkipped.Bounds))
                               Assert.True(window.viewOptions.ClientRectangle.Contains(window.showSkipped.Bounds),
                                           $"Skipped {window.showSkipped.Bounds}, options {window.viewOptions.ClientRectangle}, folders={folders}")
                               Assert.True(window.viewOptions.ClientRectangle.Contains(window.showFullPaths.Bounds))
                           Next
                       Next
                       Assert.True(window.folderCaption.Right <= window.folderPath.Left)
                       Assert.True(window.foldersOnly.Bottom <= window.includeExtensions.Top)
                   End Using
               End Sub)
    End Sub
End Class

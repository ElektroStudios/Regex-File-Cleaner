Imports RegexFileCleaner.Core
Imports System.Diagnostics
Imports System.Drawing
Imports System.Runtime.ExceptionServices
Imports System.Runtime.InteropServices
Imports System.Threading
Imports System.Windows.Forms
Imports Xunit

Partial Public NotInheritable Class WindowsResourceTests
    <Theory, InlineData(999), InlineData(1000), InlineData(1001), InlineData(5000)>
    Public Sub ExpressionHintRespectsLengthLimit(length As Integer)
        Dim value As String = New String("x"c, length - 1) & "z"
        Dim actual As String = DarkGrid.GetHintText(value, "patternColumn")
        Dim expected As String = If(length <= 1000, value, New String("x"c, 999) & "…")
        Assert.Equal(expected, actual)
    End Sub

    <Fact>
    Public Sub ExpressionHintDoesNotSplitSurrogatePair()
        Dim prefix As String = New String("x"c, 998)
        Dim value As String = prefix & Char.ConvertFromUtf32(&H1F600) & "z"
        Assert.Equal(prefix & "…", DarkGrid.GetHintText(value, "patternColumn"))
    End Sub

    <Theory, InlineData("fullPathColumn"), InlineData("outcomeColumn")>
    Public Sub NonExpressionHintsRetainFullText(columnName As String)
        Dim value As String = New String("x"c, 5000)
        Assert.Equal(value, DarkGrid.GetHintText(value, columnName))
    End Sub

    <Fact>
    Public Sub ColorCanBeClearedWithoutAffectingNeighbor()
        RunSta(Sub()
                   Using window As New Form1()
                       window.rules.Rows.Add(False, 1, "first")
                       window.rules.Rows.Add(True, 2, "second")
                       window.SetRuleColor(window.rules.Rows(1), Color.Magenta)
                       Assert.Equal({"-", "FF00FF"}, window.ColorValues())
                       window.SetRuleColor(window.rules.Rows(1), Color.Empty)
                       Assert.Equal({"-", "-"}, window.ColorValues())
                   End Using
               End Sub)
    End Sub

    <Fact>
    Public Sub RepeatedAutoFitAvoidsRemeasuringVirtualRows()
        RunSta(Sub()
                   Using grid As New DarkGrid()
                       grid.VirtualMode = True
                       grid.Columns.Add("path", "Full path")
                       Dim calls As Integer = 0
                       AddHandler grid.CellValueNeeded,
                           Sub(sender As Object, e As DataGridViewCellValueEventArgs)
                               calls += 1
                               e.Value = If(e.RowIndex = 199, New String("x"c, 120), "short")
                           End Sub
                       grid.RowCount = 200
                       Dim before As Integer = grid.Columns(0).Width
                       grid.FitColumn(grid.Columns(0))
                       Dim baseline As Integer = calls
                       Assert.True(grid.Columns(0).Width > before)
                       grid.FitColumn(grid.Columns(0))
                       Assert.Equal(baseline, calls)
                   End Using
               End Sub)
    End Sub

    <Fact>
    Public Sub WheelCyclesActionsWithoutActivatingThem()
        RunSta(Sub()
                   Using window As New Form1()
                       Assert.False(window.selectedPath.Enabled)
                       Assert.False(window.selectedPath.TabStop)
                       Dim arrow As IntPtr = window.removalOptions.Handle
                       Dim bin As FileAction = window.SelectedAction
                       Global.RegexFileCleaner.Interop.NativeMethods.SendMessage(arrow, &H20A, New IntPtr(120 << 16), IntPtr.Zero)
                       Assert.Equal(bin, window.SelectedAction)
                       Global.RegexFileCleaner.Interop.NativeMethods.SendMessage(arrow, &H20A, New IntPtr(-60 << 16), IntPtr.Zero)
                       Assert.Equal(bin, window.SelectedAction)
                       Global.RegexFileCleaner.Interop.NativeMethods.SendMessage(arrow, &H20A, New IntPtr(-60 << 16), IntPtr.Zero)
                       Assert.Equal(FileAction.Delete, window.SelectedAction)
                       Global.RegexFileCleaner.Interop.NativeMethods.SendMessage(arrow, &H20A, New IntPtr(120 << 16), IntPtr.Zero)
                       Assert.Equal(bin, window.SelectedAction)
                       Global.RegexFileCleaner.Interop.NativeMethods.SendMessage(arrow, &H20A, New IntPtr(-600 << 16), IntPtr.Zero)
                       Assert.Equal(FileAction.Move, window.SelectedAction)
                       Global.RegexFileCleaner.Interop.NativeMethods.SendMessage(arrow, &H20A, New IntPtr(-120 << 16), IntPtr.Zero)
                       Assert.Equal(FileAction.Move, window.SelectedAction)
                       Assert.False(window.recycle.Enabled)
                   End Using
               End Sub)
    End Sub
End Class

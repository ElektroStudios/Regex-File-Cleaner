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
    Public Sub MnemonicsAreUniqueWithinEachForm()
        RunSta(Sub()
                   Using window As New Form1(), transfer As New TransferDialog(), editor As New DarkRuleEditor()
                       For Each surface As Form In {DirectCast(window, Form), transfer, editor}
                           Dim used As New HashSet(Of Char)()
                           Dim pending As New Stack(Of Control)()
                           pending.Push(surface)
                           While pending.Count > 0
                               Dim child As Control = pending.Pop()
                               For Each nested As Control In child.Controls
                                   pending.Push(nested)
                               Next
                               If Not TypeOf child Is ButtonBase AndAlso Not TypeOf child Is Label Then Continue While
                               Dim pos As Integer = child.Text.IndexOf("&"c)
                               If pos < 0 Then Continue While
                               Assert.True(used.Add(Char.ToUpperInvariant(child.Text(pos + 1))), child.Text)
                           End While
                       Next
                   End Using
               End Sub)
    End Sub

    <Fact>
    Public Sub ArrowTogglesAndResultsTrackOnlyAppearsOnOverflow()
        RunSta(Sub()
                   Using window As New Form1()
                       window.Show()
                       Application.DoEvents()
                       window.removalOptions.PerformClick()
                       Assert.True(window.modeMenu.Visible)
                       window.removalOptions.PerformClick()
                       Assert.False(window.modeMenu.Visible)
                       window.fullPathColumn.Width = window.resultHost.ClientSize.Width + 100
                       Application.DoEvents()
                       Assert.True(window.resultHorizontalTrack.Visible)
                       window.fullPathColumn.Width = window.fullPathColumn.MinimumWidth
                       Application.DoEvents()
                       Assert.False(window.resultHorizontalTrack.Visible)
                   End Using
               End Sub)
    End Sub

    <Fact>
    Public Sub ArrowIsSerializableByTheWinFormsDesigner()
        RunSta(Sub()
                   Using button As New ActionButton()
                       Dim descriptor As System.ComponentModel.PropertyDescriptor = System.ComponentModel.TypeDescriptor.GetProperties(button)("DrawArrow")
                       Assert.NotNull(descriptor)
                       Assert.False(descriptor.IsReadOnly)
                       Assert.False(descriptor.ShouldSerializeValue(button))
                       descriptor.SetValue(button, True)
                       Assert.True(button.DrawArrow AndAlso descriptor.ShouldSerializeValue(button))
                       descriptor.ResetValue(button)
                       Assert.False(button.DrawArrow)
                   End Using
               End Sub)
    End Sub
End Class

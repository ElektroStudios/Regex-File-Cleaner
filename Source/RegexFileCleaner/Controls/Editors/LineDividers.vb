Imports ScintillaNET

Namespace Global.RegexFileCleaner.Controls
    ''' <summary>A sibling window restricted to one-pixel rules. Caret paints cannot erase its pixels.</summary>
    Friend NotInheritable Class LineDividers
        Inherits Control

        ''' <summary>Visible separator positions in client pixels.</summary>
        Private ReadOnly offsets As New List(Of Integer)()
        ''' <summary>Prevents recursive separator layout.</summary>
        Private arranging As Boolean

        ''' <summary>Editor whose logical lines determine the separator positions.</summary>
        Private ReadOnly owner As RuleTextBox

        ''' <summary>Creates a nonselectable overlay for the editor's logical line separators.</summary>
        ''' <param name="editor">Rule editor whose visible lines determine the layout.</param>
        Public Sub New(editor As RuleTextBox)
            owner = editor
            TabStop = False
            Visible = False
            BackColor = DarkTheme.GridLine
            SetStyle(ControlStyles.Selectable, False)
        End Sub

        ''' <summary>Handles control-specific window messages and delegates remaining processing to the base class.</summary>
        ''' <param name="m">Native message and its result.</param>
        Protected Overrides Sub WndProc(ByRef m As Message)
            If m.Msg = &H20A AndAlso owner IsNot Nothing AndAlso Not owner.IsDisposed Then
                owner.ScrollWheel(m.WParam)
                Return
            End If
            If m.Msg = &H84 Then
                m.Result = New IntPtr(-1)
                Return
            End If
            MyBase.WndProc(m)
        End Sub

        ''' <summary>Rebuilds the separator region at visible logical line boundaries.</summary>
        ''' <param name="view">Editor whose visible lines are measured.</param>
        Friend Sub Arrange(view As RuleTextBox)
            If arranging OrElse Not view.IsHandleCreated Then Return
            arranging = True
            Try
                Dim top As Integer = view.FirstVisibleLine
                Dim first As Integer = Math.Max(0, view.DocLineFromVisible(top))
                Dim height As Integer = view.Lines(0).Height
                Dim changed As Boolean = Bounds <> view.Bounds
                Dim count As Integer = 0
                For i As Integer = first To view.Lines.Count - 2
                    Dim row As Line = view.Lines(i)
                    Dim y As Integer = (row.DisplayIndex + row.WrapCount - top) * height - 1
                    If y >= view.ClientSize.Height Then Exit For
                    If y < 0 Then Continue For
                    If count = offsets.Count Then
                        offsets.Add(y)
                        changed = True
                    ElseIf offsets(count) <> y Then
                        offsets(count) = y
                        changed = True
                    End If
                    count += 1
                Next
                If count < offsets.Count Then
                    offsets.RemoveRange(count, offsets.Count - count)
                    changed = True
                End If
                If Not changed Then Return
                If count = 0 Then
                    Visible = False
                    Region = Nothing
                    Return
                End If
                Dim mask As New Region()
                Try
                    mask.MakeEmpty()
                    For Each y As Integer In offsets
                        mask.Union(New Rectangle(0, y, view.Width, 1))
                    Next
                    Region = mask
                Finally
                    If Not Object.ReferenceEquals(Region, mask) Then mask.Dispose()
                End Try
                Bounds = view.Bounds
                Visible = True
            Finally
                arranging = False
            End Try
        End Sub
    End Class
End Namespace

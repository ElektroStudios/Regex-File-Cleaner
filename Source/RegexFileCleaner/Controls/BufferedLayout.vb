Namespace Global.RegexFileCleaner.Controls
    ''' <summary>Buffers layout backgrounds and borders independently of the child windows.</summary>
    Public Class BufferedLayout
        Inherits TableLayoutPanel
        ''' <summary>Previous client extent used to invalidate old border pixels.</summary>
        Private previousSize As Size

        ''' <summary>Updates the painted bounds after a size change.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnSizeChanged(e As EventArgs)
            MyBase.OnSizeChanged(e)
            If IsHandleCreated AndAlso (Name = "folderLayout" OrElse Name = "ruleSection" OrElse Name = "resultSection") Then
                ' Invalidate both the old and new trailing edges without repainting every child.
                For Each extent As Size In {previousSize, ClientSize}
                    If extent.Width > 0 Then Invalidate(New Rectangle(extent.Width - 1, 0, 1, ClientSize.Height))
                    If extent.Height > 0 Then Invalidate(New Rectangle(0, extent.Height - 1, ClientSize.Width, 1))
                Next
            End If
            previousSize = ClientSize
        End Sub

        ''' <summary>Handles control-specific window messages and delegates remaining processing to the base class.</summary>
        ''' <param name="m">Native message and its result.</param>
        Protected Overrides Sub WndProc(ByRef m As Message)
            If DisabledCursor.Handle(Me, m) Then Return
            MyBase.WndProc(m)
        End Sub
        ''' <summary>Enables buffered layout painting with partial border invalidation.</summary>
        Public Sub New()
            DoubleBuffered = True
            ResizeRedraw = False
        End Sub
    End Class
End Namespace

Namespace Global.RegexFileCleaner.Controls
    ''' <summary>Buffers repaints of its child control host.</summary>
    Public Class BufferedPanel
        Inherits Panel
        ''' <summary>Enables double buffering without repainting every child on resize.</summary>
        Public Sub New()
            DoubleBuffered = True
            ResizeRedraw = False
        End Sub
    End Class
End Namespace

Namespace Global.RegexFileCleaner.Controls
    ''' <summary>Buffers frequent status updates to avoid erasing the background between frames.</summary>
    Public Class BufferedLabel
        Inherits Label
        ''' <summary>Enables double buffering for frequent text updates.</summary>
        Public Sub New()
            SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer, True)
            AutoSize = True
        End Sub
    End Class
End Namespace

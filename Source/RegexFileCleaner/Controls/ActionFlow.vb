Namespace Global.RegexFileCleaner.Controls
    ''' <summary>Arranges command buttons and supplies the unavailable cursor for disabled children.</summary>
    Public Class ActionFlow
        Inherits FlowLayoutPanel

#Region " Constructors "

        ''' <summary>
        ''' Initializes a new instance of the <see cref="ActionFlow"/> class.
        ''' </summary>
        Public Sub New()
        End Sub

#End Region

        ''' <summary>Handles control-specific window messages and delegates remaining processing to the base class.</summary>
        ''' <param name="m">Native message and its result.</param>
        Protected Overrides Sub WndProc(ByRef m As Message)
            If DisabledCursor.Handle(Me, m) Then Return
            MyBase.WndProc(m)
        End Sub
    End Class
End Namespace

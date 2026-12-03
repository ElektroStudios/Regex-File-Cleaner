Namespace Global.RegexFileCleaner.Controls
    ''' <summary>Supports repeated-click selection and mouse-wheel text zoom.</summary>
    Public Class SelectionTextBox
        Inherits TextBox
        ''' <summary>Tracks consecutive clicks within the system thresholds.</summary>
        Private ReadOnly clicks As New ClickSequence()
        ''' <summary>Font owned by the text box after zooming.</summary>
        Private zoomFont As Font
        ''' <summary>Wheel movement accumulated between full detents.</summary>
        Private wheelDelta As Integer

#Region " Constructors "

        ''' <summary>
        ''' Initializes a new instance of the <see cref="SelectionTextBox"/> class.
        ''' </summary>
        Public Sub New()
        End Sub

#End Region

        ''' <summary>Accumulates wheel deltas and applies complete steps to the control.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
            If Not Me.ReadOnly OrElse Not Multiline OrElse (ModifierKeys And Keys.Control) = 0 Then
                MyBase.OnMouseWheel(e)
                Return
            End If
            Dim args As HandledMouseEventArgs = TryCast(e, HandledMouseEventArgs)
            If args IsNot Nothing Then args.Handled = True
            wheelDelta += e.Delta
            Dim steps As Integer = wheelDelta \ 120
            wheelDelta = wheelDelta Mod 120
            If steps = 0 Then Return
            Dim size As Single = Math.Max(7.0F, Math.Min(36.0F, Font.SizeInPoints + steps))
            If size = Font.SizeInPoints Then Return
            Dim previous As Font = zoomFont
            Dim replacement As New Font(Font.Name, size, Font.Style, GraphicsUnit.Point)
            Try
                Font = replacement
                zoomFont = replacement
            Catch
                replacement.Dispose()
                Throw
            End Try
            previous?.Dispose()
        End Sub

        ''' <summary>Releases owned resources before delegating disposal to the base class.</summary>
        ''' <param name="disposing">True to release managed resources during explicit disposal.</param>
        Protected Overrides Sub Dispose(disposing As Boolean)
            MyBase.Dispose(disposing)
            If disposing Then
                zoomFont?.Dispose()
                zoomFont = Nothing
            End If
        End Sub
        ''' <summary>Handles control-specific window messages and delegates remaining processing to the base class.</summary>
        ''' <param name="m">Native message and its result.</param>
        Protected Overrides Sub WndProc(ByRef m As Message)
            If clicks IsNot Nothing AndAlso clicks.Handle(m, Me, AddressOf SelectAll) Then Return
            MyBase.WndProc(m)
        End Sub
    End Class
End Namespace

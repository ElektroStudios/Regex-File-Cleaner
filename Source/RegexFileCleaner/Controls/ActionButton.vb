Namespace Global.RegexFileCleaner.Controls
    ''' <summary>Centers the glyph and caption as one group and paints disabled buttons neutrally.</summary>
    Public Class ActionButton
        Inherits Button

        ''' <summary>Segoe MDL2 glyph code displayed alongside the caption.</summary>
        Friend Symbol As Integer
        ''' <summary>Stores the designer-serializable arrow setting.</summary>
        Private arrowVisible As Boolean

        ''' <summary>Gets or sets whether this button acts as the file action selector.</summary>
        ''' <value>True to draw the menu arrow and process wheel steps.</value>
        <ComponentModel.DefaultValue(False), ComponentModel.Category("Appearance"),
         ComponentModel.Description("Display the action selector arrow and enable wheel navigation.")>
        Public Property DrawArrow As Boolean
            Get
                Return arrowVisible
            End Get
            Set(value As Boolean)
                If arrowVisible = value Then Return
                arrowVisible = value
                Invalidate()
            End Set
        End Property

        ''' <summary>Requests a signed change to the selected action after a complete wheel detent.</summary>
        ''' <param name="steps">Signed number of wheel steps.</param>
        Friend Event WheelStep(steps As Integer)
        ''' <summary>Partial wheel movement carried into the next message.</summary>
        Private wheelRemainder As Integer

        ''' <summary>Handles control-specific window messages and delegates remaining processing to the base class.</summary>
        ''' <param name="m">Native message and its result.</param>
        Protected Overrides Sub WndProc(ByRef m As Message)
            If DrawArrow AndAlso Enabled AndAlso m.Msg = &H20A Then
                wheelRemainder += CInt((m.WParam.ToInt64() And &HFFFFFFFFL) >> 16) - If((m.WParam.ToInt64() And &H80000000L) <> 0, 65536, 0)
                Dim ticks As Integer = wheelRemainder \ 120
                wheelRemainder = wheelRemainder Mod 120
                If ticks <> 0 Then RaiseEvent WheelStep(-ticks)
                Return
            End If
            MyBase.WndProc(m)
        End Sub
        ''' <summary>Indicates whether the pointer is over the button.</summary>
        Private hovering As Boolean
        ''' <summary>Indicates whether the button is currently pressed.</summary>
        Private down As Boolean

        ''' <summary>Configures flat, buffered command rendering.</summary>
        Public Sub New()
            FlatStyle = FlatStyle.Flat
            DoubleBuffered = True
            ResizeRedraw = True
        End Sub

        ''' <summary>Enables hover feedback when the pointer enters the button.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseEnter(e As EventArgs)
            MyBase.OnMouseEnter(e)
            hovering = True
            Invalidate()
        End Sub

        ''' <summary>Clears transient pointer feedback as the pointer leaves.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            MyBase.OnMouseLeave(e)
            hovering = False
            wheelRemainder = 0
            Invalidate()
        End Sub

        ''' <summary>Records the press and starts the relevant pointer interaction.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            MyBase.OnMouseDown(e)
            down = e.Button = MouseButtons.Left
            Invalidate()
        End Sub

        ''' <summary>Clears pending drag or press state after mouse capture changes.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseCaptureChanged(e As EventArgs)
            MyBase.OnMouseCaptureChanged(e)
            If Not Capture Then down = False
            Invalidate()
        End Sub

        ''' <summary>Ends the current pointer interaction and releases its transient state.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
            down = False
            MyBase.OnMouseUp(e)
            Invalidate()
        End Sub

        ''' <summary>Refreshes the control when its availability changes.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnEnabledChanged(e As EventArgs)
            MyBase.OnEnabledChanged(e)
            hovering = False
            down = False
            Cursor = If(Enabled, Cursors.Hand, Cursors.No)
            Invalidate()
        End Sub

        ''' <summary>Draws the control using the current theme and interaction state.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            Dim ink As Color = If(Enabled, ForeColor, DarkTheme.Muted)
            Dim face As Color = If(Enabled, BackColor, DarkTheme.Header)
            If Enabled AndAlso hovering Then face = If(down, ControlPaint.Dark(face, 0.12F), ControlPaint.Light(face, 0.12F))
            e.Graphics.Clear(face)
            Dim border As Color = If(Enabled, FlatAppearance.BorderColor, DarkTheme.LineColor)
            ControlPaint.DrawBorder(e.Graphics, ClientRectangle, border, ButtonBorderStyle.Solid)
            Dim flags As TextFormatFlags = TextFormatFlags.NoPadding Or TextFormatFlags.SingleLine Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis
            If Not ShowKeyboardCues Then flags = flags Or TextFormatFlags.HidePrefix
            If DrawArrow Then
                Dim half As Integer = Math.Max(5, Math.Min(Width, Height) \ 4)
                Dim xMid As Integer = Width \ 2
                Dim yMid As Integer = (Height - half) \ 2
                Using brush As New SolidBrush(ink)
                    e.Graphics.FillPolygon(brush, {New Point(xMid - half, yMid), New Point(xMid + half, yMid), New Point(xMid, yMid + half)})
                End Using
                If Focused AndAlso ShowFocusCues Then ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(ClientRectangle, -3, -3), ink, face)
                Return
            End If
            Dim side As Integer = If(Symbol = 0, 0, CInt(Font.Height * 0.86))
            Dim gap As Integer = If(side = 0 OrElse Text.Length = 0, 0, Math.Max(4, side \ 3))
            Dim labelWidth As Integer = Math.Max(0, Math.Min(Width - side - gap - 6, TextRenderer.MeasureText(e.Graphics, Text, Font, New Size(Integer.MaxValue, Integer.MaxValue), flags And Not TextFormatFlags.EndEllipsis).Width))
            Dim x As Integer = (Width - labelWidth - gap - side) \ 2
            Dim rect As New Rectangle(x, (Height - side) \ 2, side, side)
            If Symbol <> 0 Then
                Using glyph As New Font("Segoe MDL2 Assets", CSng(side - 1), FontStyle.Regular, GraphicsUnit.Pixel)
                    TextRenderer.DrawText(e.Graphics, ChrW(Symbol).ToString(), glyph, rect, ink,
                        TextFormatFlags.VerticalCenter Or TextFormatFlags.HorizontalCenter Or TextFormatFlags.SingleLine Or TextFormatFlags.NoPadding)
                End Using
            End If
            TextRenderer.DrawText(e.Graphics, Text, Font, New Rectangle(x + side + gap, 0, labelWidth, Height), ink, flags)
            If Focused AndAlso ShowFocusCues Then ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(ClientRectangle, -3, -3), ink, face)
        End Sub

    End Class
End Namespace

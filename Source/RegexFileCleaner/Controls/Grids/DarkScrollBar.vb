Namespace Global.RegexFileCleaner.Controls
    ''' <summary>Dark line, page and pixel scrollbar with pointer capture and auto-repeat.</summary>
    Public NotInheritable Class DarkScrollBar
        Inherits Control

        ''' <summary>Requests a new position on the scroll track.</summary>
        ''' <param name="position">Zero-based position in the target range.</param>
        Friend Event ScrollRequested(position As Integer)
        ''' <summary>Repeats scroll commands while the mouse button remains down.</summary>
        Private ReadOnly repeatTimer As New Timer()
        ''' <summary>Gets the greatest permitted scroll position.</summary>
        ''' <value>The greatest permitted scroll position.</value>
        Friend ReadOnly Property ScrollRange As Integer
            Get
                Return maximum
            End Get
        End Property
        ''' <summary>Largest valid offset for the current viewport.</summary>
        Private maximum As Integer
        ''' <summary>Number of units visible at one time.</summary>
        Private page As Integer = 1
        ''' <summary>Current offset along the scroll axis.</summary>
        Private position As Integer
        ''' <summary>Tracks the active pointer drag.</summary>
        Private drag As Integer = -1
        ''' <summary>Signed scroll command held by the pointer.</summary>
        Private pressed As Integer
        ''' <summary>Accumulated wheel movement awaiting a complete step.</summary>
        Private wheel As Integer

        ''' <summary>Initializes the scroll track, accessibility role and repeat timer.</summary>
        Public Sub New()
            DoubleBuffered = True
            ResizeRedraw = True
            SetStyle(ControlStyles.Selectable, False)
            TabStop = False
            Dock = DockStyle.Right
            Size = New Size(16, 16)
            BackColor = DarkTheme.Header
            AccessibleRole = AccessibleRole.ScrollBar
            AddHandler repeatTimer.Tick, AddressOf RepeatStep
        End Sub

        ''' <summary>Gets whether the track is docked along a horizontal edge.</summary>
        ''' <value>True when the track is docked along a horizontal edge.</value>
        Private ReadOnly Property Horizontal As Boolean
            Get
                Return Dock = DockStyle.Top OrElse Dock = DockStyle.Bottom
            End Get
        End Property

        ''' <summary>Gets the track length in pixels along its scrolling axis.</summary>
        ''' <value>The track length in pixels along its scrolling axis.</value>
        Private ReadOnly Property Extent As Integer
            Get
                Return If(Horizontal, Width, Height)
            End Get
        End Property

        ''' <summary>Gets the length reserved for each arrow button.</summary>
        ''' <value>The length reserved for each arrow button.</value>
        Private ReadOnly Property Arrow As Integer
            Get
                Return Math.Min(Extent \ 2, If(Horizontal, Height, Width))
            End Get
        End Property

        ''' <summary>Sets the content range, visible page and current scroll position.</summary>
        ''' <param name="count">Number of entries under consideration.</param>
        ''' <param name="visibleItems">Number of items visible on one page.</param>
        ''' <param name="firstItem">First visible item in the viewport.</param>
        Friend Sub SetViewport(count As Integer, visibleItems As Integer, firstItem As Integer)
            Dim newPage As Integer = Math.Max(1, visibleItems)
            Dim newMaximum As Integer = Math.Max(0, count - newPage)
            Dim newPosition As Integer = Math.Min(newMaximum, Math.Max(0, firstItem))
            If page = newPage AndAlso maximum = newMaximum AndAlso position = newPosition Then Return
            page = newPage
            maximum = newMaximum
            position = newPosition
            Invalidate()
        End Sub

        ''' <summary>Calculates the proportional thumb rectangle for the active axis.</summary>
        ''' <returns>The scroll thumb bounds in client coordinates.</returns>
        Private Function Thumb() As Rectangle
            Dim span As Integer = Extent - 2 * Arrow
            Dim length As Integer = Math.Min(span, Math.Max(22, CInt(span * CDbl(page) / (maximum + CDbl(page)))))
            Dim start As Integer = Arrow + CInt((span - length) * CDbl(position) / Math.Max(1, maximum))
            Return If(Horizontal, New Rectangle(start, 3, length, Math.Max(0, Height - 6)),
                      New Rectangle(3, start, Math.Max(0, Width - 6), length))
        End Function

        ''' <summary>Draws the control using the current theme and interaction state.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            MyBase.OnPaint(e)
            Dim active As Boolean = Enabled AndAlso maximum > 0
            Using pen As New Pen(If(active, DarkTheme.TextColor, DarkTheme.ScrollThumb), 1.5F)
                For Each direction As Integer In {-1, 1}
                    Dim center As Integer = If(direction < 0, Arrow \ 2, Extent - Arrow \ 2)
                    Dim midPoint As Integer = If(Horizontal, Height, Width) \ 2
                    Dim points(2) As Point
                    For i As Integer = -1 To 1
                        Dim a As Integer = center + If(i = 0, 2, -2) * direction
                        Dim b As Integer = midPoint + i * 4
                        points(i + 1) = If(Horizontal, New Point(a, b), New Point(b, a))
                    Next
                    e.Graphics.DrawLines(pen, points)
                Next
            End Using
            If active Then
                Using brush As New SolidBrush(If(drag >= 0, DarkTheme.Muted, DarkTheme.ScrollThumb))
                    e.Graphics.FillRectangle(brush, Thumb())
                End Using
            End If
        End Sub

        ''' <summary>Classifies a pointer location as an arrow, track, or thumb.</summary>
        ''' <param name="p">Pointer position in client coordinates.</param>
        ''' <returns>The signed line or page command, or zero for the thumb or outside the track.</returns>
        Private Function Hit(p As Point) As Integer
            If Not ClientRectangle.Contains(p) Then Return 0
            Dim axis As Integer = If(Horizontal, p.X, p.Y)
            If axis < Arrow Then Return -1
            If axis >= Extent - Arrow Then Return 1
            Dim box As Rectangle = Thumb()
            If axis < If(Horizontal, box.Left, box.Top) Then Return -2
            If axis >= If(Horizontal, box.Right, box.Bottom) Then Return 2
            Return 0
        End Function

        ''' <summary>Changes the scroll offset within the available range.</summary>
        ''' <param name="delta">Signed change in scroll units.</param>
        Private Sub MoveBy(delta As Long)
            If Not Enabled OrElse maximum = 0 Then Return
            Dim target As Integer = CInt(Math.Max(0L, Math.Min(CLng(maximum), position + delta)))
            If target <> position Then RaiseEvent ScrollRequested(target)
        End Sub

        ''' <summary>Applies one arrow or page command.</summary>
        Private Sub StepOnce()
            MoveBy(Math.Sign(pressed) * CLng(If(Math.Abs(pressed) = 2, page, If(Horizontal, 24, 1))))
        End Sub

        ''' <summary>Repeats the held scroll command on a timer tick.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub RepeatStep(sender As Object, e As EventArgs)
            repeatTimer.Interval = 55
            If Not Capture OrElse Not Enabled OrElse maximum = 0 Then
                repeatTimer.Stop()
                Return
            End If
            If pressed <> 0 AndAlso Hit(PointToClient(MousePosition)) = pressed Then StepOnce()
        End Sub

        ''' <summary>Records the press and starts the relevant pointer interaction.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            MyBase.OnMouseDown(e)
            If e.Button <> MouseButtons.Left OrElse maximum = 0 Then Return
            Capture = True
            pressed = Hit(e.Location)
            If pressed = 0 Then
                Dim box As Rectangle = Thumb()
                drag = If(Horizontal, e.X - box.Left, e.Y - box.Top)
                Invalidate()
            Else
                StepOnce()
                repeatTimer.Interval = 380
                repeatTimer.Start()
            End If
        End Sub

        ''' <summary>Updates hover or drag feedback for the current pointer position.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
            MyBase.OnMouseMove(e)
            If drag < 0 OrElse Not Capture Then Return
            Dim box As Rectangle = Thumb()
            Dim travel As Integer = Extent - 2 * Arrow - If(Horizontal, box.Width, box.Height)
            If travel <= 0 Then Return
            Dim offset As Integer = Math.Max(0, Math.Min(travel, If(Horizontal, e.X, e.Y) - Arrow - drag))
            MoveBy(CLng(maximum * CDbl(offset) / travel) - position)
        End Sub

        ''' <summary>Accumulates wheel deltas and applies complete steps to the control.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
            Dim args As HandledMouseEventArgs = TryCast(e, HandledMouseEventArgs)
            If args IsNot Nothing Then args.Handled = True
            wheel += e.Delta
            Dim lines As Integer = SystemInformation.MouseWheelScrollLines
            MoveBy(-(wheel \ 120) * CLng(If(lines < 0, page, lines * If(Horizontal, 24, 1))))
            wheel = wheel Mod 120
        End Sub

        ''' <summary>Ends the current pointer interaction and releases its transient state.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
            MyBase.OnMouseUp(e)
            If e.Button = MouseButtons.Left Then Capture = False
        End Sub

        ''' <summary>Clears pending drag or press state after mouse capture changes.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseCaptureChanged(e As EventArgs)
            MyBase.OnMouseCaptureChanged(e)
            If Capture Then Return
            repeatTimer.Stop()
            pressed = 0
            drag = -1
            Invalidate()
        End Sub

        ''' <summary>Releases owned resources before delegating disposal to the base class.</summary>
        ''' <param name="disposing">True to release managed resources during explicit disposal.</param>
        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then repeatTimer.Dispose()
            MyBase.Dispose(disposing)
        End Sub
    End Class
End Namespace

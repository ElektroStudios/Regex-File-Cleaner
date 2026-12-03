Namespace Global.RegexFileCleaner.Controls
    Partial Public NotInheritable Class DarkGrid
        ''' <summary>Maximum expression tooltip length in UTF-16 code units, including the ellipsis.</summary>
        Private Const ExpressionHintMaxLength As Integer = 1000

        ''' <summary>Tracks consecutive presses on the same row.</summary>
        Private ReadOnly clickPair As New RowClicks()
        ''' <summary>Delays tooltip display until the pointer rests.</summary>
        Private ReadOnly hintTimer As New Timer With {.Interval = 600}
        ''' <summary>Tooltip for clipped grid text.</summary>
        Private ReadOnly hint As New ToolTip With {.UseAnimation = False, .UseFading = False, .ShowAlways = False}
        ''' <summary>Row where the pointer was pressed.</summary>
        Private pressedRow As Integer = -1
        ''' <summary>Column where the pointer was pressed.</summary>
        Private pressedColumn As Integer
        ''' <summary>Client coordinates at the start of the press.</summary>
        Private pressLocation As Point
        ''' <summary>Timestamp used to validate the click sequence.</summary>
        Private pressTime As Long
        ''' <summary>Client point used to locate the hovered cell.</summary>
        Private hintPoint As Point
        ''' <summary>Indicates that the clipped-text tooltip is visible.</summary>
        Private hintVisible As Boolean

        ''' <summary>Records the pressed cell and the start of a possible double-click.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub TrackPress(e As MouseEventArgs)
            pressedRow = -1
            If Not VirtualMode Then Return
            Dim hit As HitTestInfo = HitTest(e.X, e.Y)
            If Not Enabled OrElse e.Button <> MouseButtons.Left OrElse hit.Type <> DataGridViewHitTestType.Cell Then
                clickPair.Reset()
                Return
            End If
            pressedRow = hit.RowIndex
            pressedColumn = hit.ColumnIndex
            pressLocation = e.Location
            pressTime = CLng(Diagnostics.Stopwatch.GetTimestamp() * 1000.0 / Diagnostics.Stopwatch.Frequency)
        End Sub

        ''' <summary>Toggles only a valid click sequence completed on the pressed row.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub TrackRelease(e As MouseEventArgs)
            Dim row As Integer = pressedRow
            pressedRow = -1
            If row < 0 OrElse e.Button <> MouseButtons.Left OrElse Not Enabled Then Return
            Dim hit As HitTestInfo = HitTest(e.X, e.Y)
            Dim dragSize As Size = SystemInformation.DragSize
            If row <> hit.RowIndex OrElse pressedColumn <> hit.ColumnIndex OrElse
               Math.Abs(e.X - pressLocation.X) > dragSize.Width OrElse Math.Abs(e.Y - pressLocation.Y) > dragSize.Height Then
                clickPair.Reset()
                Return
            End If
            Dim area As Size = SystemInformation.DoubleClickSize
            If clickPair.Toggle(row, pressedColumn = 0, pressTime, pressLocation.X, pressLocation.Y,
                                SystemInformation.DoubleClickTime, area.Width, area.Height) Then RaiseEvent ToggleRequested(row)
        End Sub

        ''' <summary>Cancels pending tooltip display and hides any active hint.</summary>
        Private Sub HideHint()
            hintTimer.Stop()
            If hintVisible AndAlso IsHandleCreated Then hint.Hide(Me)
            hintVisible = False
        End Sub

        ''' <summary>Starts the hover delay for the new cell.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub TrackHint(e As MouseEventArgs)
            If e.Location = hintPoint OrElse Disposing OrElse IsDisposed Then Return
            HideHint()
            hintPoint = e.Location
            If Enabled AndAlso e.Button = MouseButtons.None AndAlso e.Y >= ColumnHeadersHeight Then hintTimer.Start()
        End Sub

        ''' <summary>Limits expression tooltip text without modifying the underlying cell value.</summary>
        ''' <param name="value">The non-null formatted cell text.</param>
        ''' <param name="columnName">The internal name of the hovered column.</param>
        ''' <returns>The original text or a shortened expression ending with a Unicode ellipsis.</returns>
        ''' <exception cref="ArgumentNullException"><paramref name="value"/> is <see langword="Nothing"/>.</exception>
        Friend Shared Function GetHintText(value As String, columnName As String) As String
            If value Is Nothing Then Return String.Empty
            If Not String.Equals(columnName, "patternColumn", StringComparison.Ordinal) OrElse
               value.Length <= ExpressionHintMaxLength Then Return value

            Dim length As Integer = ExpressionHintMaxLength - 1
            ' Do not split a UTF-16 surrogate pair at the truncation boundary.
            If Char.IsHighSurrogate(value(length - 1)) AndAlso Char.IsLowSurrogate(value(length)) Then length -= 1
            Return $"{value.Substring(0, length)}…"
        End Function

        ''' <summary>Shows an offset tooltip only when the cell text is clipped.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub ShowHint(sender As Object, e As EventArgs)
            hintTimer.Stop()
            If Not Enabled OrElse Not Visible OrElse Control.MouseButtons <> MouseButtons.None OrElse Capture Then Return
            Dim p As Point = PointToClient(MousePosition)
            If p <> hintPoint Then Return
            Dim hit As HitTestInfo = HitTest(p.X, p.Y)
            If hit.Type <> DataGridViewHitTestType.Cell OrElse hit.ColumnIndex < 2 Then Return
            Dim cell As DataGridViewCell = Rows(hit.RowIndex).Cells(hit.ColumnIndex)
            Dim value As String = TryCast(cell.FormattedValue, String)
            If String.IsNullOrEmpty(value) Then Return
            Dim bounds As Rectangle = GetCellDisplayRectangle(hit.ColumnIndex, hit.RowIndex, False)
            Dim viewport As Rectangle = ClientRectangle
            If horizontalTrack IsNot Nothing Then viewport.Intersect(RectangleToClient(Parent.RectangleToScreen(Parent.ClientRectangle)))
            Dim style As DataGridViewCellStyle = cell.InheritedStyle
            Dim size As Size = TextRenderer.MeasureText(value, style.Font, New Size(Integer.MaxValue, Integer.MaxValue),
                TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix)
            Dim start As Integer = bounds.Left + style.Padding.Left
            If start >= viewport.Left AndAlso start + size.Width + style.Padding.Right <= Math.Min(bounds.Right, viewport.Right) Then Return
            Dim screenPoint As Point = PointToScreen(p)
            Dim work As Rectangle = Screen.FromPoint(screenPoint).WorkingArea
            Dim y As Integer = If(screenPoint.Y + 32 + size.Height < work.Bottom, p.Y + 26, p.Y - size.Height - 32)
            hint.Show(GetHintText(value, cell.OwningColumn.Name), Me, p.X + 16, y, 8000)
            hintVisible = True
        End Sub

        ''' <summary>Clears transient pointer feedback as the pointer leaves.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseLeave(e As EventArgs)
            HideHint()
            MyBase.OnMouseLeave(e)
        End Sub

        ''' <summary>Releases owned resources before delegating disposal to the base class.</summary>
        ''' <param name="disposing">True to release managed resources during explicit disposal.</param>
        Protected Overrides Sub Dispose(disposing As Boolean)
            If disposing Then
                hintTimer.Dispose()
                hint.Dispose()
            End If
            MyBase.Dispose(disposing)
        End Sub
    End Class
End Namespace

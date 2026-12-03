Namespace Global.RegexFileCleaner.Controls
    ''' <summary>Keeps WinForms grid keyboard and clipboard behavior with a custom scroll track.</summary>
    Public NotInheritable Partial Class DarkGrid
        Inherits DataGridView

        ''' <summary>Cached preferred widths by column index.</summary>
        Private ReadOnly preferredWidths As New Dictionary(Of Integer, Integer)()
        ''' <summary>Last automatically fitted widths by column index.</summary>
        Private ReadOnly fitWidths As New Dictionary(Of Integer, Integer)()

        ''' <summary>Clears cached content widths after the grid data changes.</summary>
        Friend Sub InvalidateMeasurements()
            preferredWidths.Clear()
            fitWidths.Clear()
        End Sub

        ''' <summary>Updates control-specific styles from the active theme.</summary>
        Friend Sub ApplyColors()
            BackgroundColor = DarkTheme.Surface
            GridColor = DarkTheme.GridLine
            Dim normal As New DataGridViewCellStyle With {
                .BackColor = DarkTheme.Surface, .ForeColor = DarkTheme.TextColor,
                .SelectionBackColor = DarkTheme.Selection, .SelectionForeColor = DarkTheme.TextColor,
                .Padding = New Padding(5, 0, 4, 0), .WrapMode = DataGridViewTriState.False,
                .Alignment = DataGridViewContentAlignment.MiddleLeft, .Font = Font
            }
            DefaultCellStyle = normal
            RowsDefaultCellStyle = New DataGridViewCellStyle(normal)
            AlternatingRowsDefaultCellStyle = New DataGridViewCellStyle(normal) With {.BackColor = DarkTheme.Alternate}
            ColumnHeadersDefaultCellStyle = New DataGridViewCellStyle(normal) With {
                .BackColor = DarkTheme.ColumnFace, .SelectionBackColor = DarkTheme.ColumnFace
            }
            Invalidate()
        End Sub

        ''' <summary>Applies row colors before displaying a cell.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnCellFormatting(e As DataGridViewCellFormattingEventArgs)
            If e.RowIndex >= 0 Then
                e.CellStyle.ForeColor = DarkTheme.TextColor
                e.CellStyle.SelectionForeColor = DarkTheme.TextColor
                e.CellStyle.BackColor = If(e.RowIndex Mod 2 = 0, DarkTheme.Surface, DarkTheme.Alternate)
                e.CellStyle.SelectionBackColor = DarkTheme.Selection
            End If
            MyBase.OnCellFormatting(e)
        End Sub

        ''' <summary>External vertical track for grid rows.</summary>
        Private scrollTrack As DarkScrollBar
        ''' <summary>Horizontal viewport scrollbar.</summary>
        Private horizontalTrack As DarkScrollBar
        ''' <summary>Wheel movement accumulated between full detents.</summary>
        Private wheelDelta As Integer
        ''' <summary>Total width of the horizontally scrollable content.</summary>
        Private scrollWidth As Integer

        ''' <summary>Configures a dark grid and its header and row colors.</summary>
        Public Sub New()
            Dock = DockStyle.Fill
            Margin = Padding.Empty
            ScrollBars = ScrollBars.None
            DoubleBuffered = True
            ShowCellToolTips = False
            AddHandler hintTimer.Tick, AddressOf ShowHint
            BackgroundColor = DarkTheme.Surface
            BorderStyle = BorderStyle.None
            GridColor = Color.FromArgb(63, 63, 63)
            CellBorderStyle = DataGridViewCellBorderStyle.Single
            ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
            EnableHeadersVisualStyles = False
            RowHeadersVisible = False
            AllowUserToAddRows = False
            AllowUserToDeleteRows = False
            AllowUserToResizeRows = False
            AllowUserToResizeColumns = False
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            ColumnHeadersHeight = 34
            RowTemplate.Height = 30
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
            StandardTab = True
            DefaultCellStyle = New DataGridViewCellStyle With {
                .BackColor = DarkTheme.Surface, .ForeColor = DarkTheme.TextColor,
                .SelectionBackColor = DarkTheme.Selection, .SelectionForeColor = DarkTheme.TextColor,
                .Padding = New Padding(5, 0, 4, 0)
            }
            AlternatingRowsDefaultCellStyle.BackColor = DarkTheme.Alternate
            ColumnHeadersDefaultCellStyle = New DataGridViewCellStyle With {
                .BackColor = DarkTheme.Header, .ForeColor = DarkTheme.Muted,
                .SelectionBackColor = DarkTheme.Header, .SelectionForeColor = DarkTheme.Muted,
                .Padding = New Padding(5, 0, 4, 0),
                .Alignment = DataGridViewContentAlignment.MiddleLeft
            }
        End Sub

        ''' <summary>Connects the scrollbar controls created by the form.</summary>
        ''' <param name="vertical">Vertical scroll track.</param>
        ''' <param name="horizontal">Horizontal scroll track, if present.</param>
        Friend Sub AttachScrollTracks(vertical As DarkScrollBar, Optional horizontal As DarkScrollBar = Nothing)
            scrollTrack = vertical
            horizontalTrack = horizontal
            If horizontalTrack IsNot Nothing Then
                Dock = DockStyle.None
                Anchor = AnchorStyles.Left Or AnchorStyles.Top
                AddHandler Parent.ClientSizeChanged, Sub() SyncHorizontalScroll()
                AddHandler horizontalTrack.ScrollRequested, AddressOf ScrollToColumnOffset
                AddHandler ColumnWidthChanged, Sub() SyncHorizontalScroll()
                AddHandler ColumnStateChanged,
                    Sub(sender As Object, e As DataGridViewColumnStateChangedEventArgs)
                        If e.StateChanged = DataGridViewElementStates.Visible Then SyncHorizontalScroll()
                    End Sub
            End If
            AddHandler scrollTrack.ScrollRequested, AddressOf ScrollToRow
            AddHandler Scroll, Sub() SyncScroll()
            AddHandler Scroll, Sub() HideHint()
            AddHandler SizeChanged, Sub() SyncScroll()
            If Not VirtualMode Then AddHandler CellValueChanged,
                Sub(sender As Object, e As DataGridViewCellEventArgs)
                    If e.ColumnIndex >= 0 Then
                        preferredWidths.Remove(e.ColumnIndex)
                        fitWidths.Remove(e.ColumnIndex)
                    End If
                End Sub
            AddHandler RowsAdded, AddressOf DataChanged
            AddHandler RowsRemoved, AddressOf DataChanged
            SyncScroll()
        End Sub

        ''' <summary>Synchronizes the thumb with the grid's current row and size.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub DataChanged(sender As Object, e As EventArgs)
            InvalidateMeasurements()
            clickPair.Reset()
            HideHint()
            SyncScroll()
        End Sub

        ''' <summary>Synchronizes the external scroll tracks with the visible grid area.</summary>
        Friend Sub SyncScroll()
            Dim first As Integer = If(RowCount > 0, FirstDisplayedScrollingRowIndex, 0)
            scrollTrack?.SetViewport(RowCount, PageSize(), first)
            SyncHorizontalScroll()
        End Sub

        ''' <summary>Synchronizes the pixel-based horizontal track with the visible columns.</summary>
        Private Sub SyncHorizontalScroll()
            If horizontalTrack Is Nothing OrElse Parent Is Nothing OrElse positioning OrElse IsDisposed OrElse Disposing Then Return
            PositionGrid(offset)
        End Sub

        ''' <summary>Horizontal pixel offset of the grid viewport.</summary>
        Private offset As Integer
        ''' <summary>Prevents reentrant repositioning of the grid.</summary>
        Private positioning As Boolean

        ''' <summary>Positions the grid within its clipping panel at the requested horizontal offset.</summary>
        ''' <param name="requested">Requested horizontal offset in pixels.</param>
        Private Sub PositionGrid(requested As Integer)
            If positioning OrElse Parent Is Nothing Then Return
            positioning = True
            Try
                Dim viewport As Size = Parent.ClientSize
                Dim extent As Integer = Columns.GetColumnsWidth(DataGridViewElementStates.Visible)
                scrollWidth = Math.Max(0, extent - viewport.Width)
                If VirtualMode Then
                    horizontalTrack.Visible = scrollWidth > 0
                    viewport = Parent.ClientSize
                End If
                offset = Math.Max(0, Math.Min(scrollWidth, requested))
                Dim desired As New Rectangle(-offset, 0, Math.Max(viewport.Width, extent), viewport.Height)
                If Bounds <> desired Then Bounds = desired
                horizontalTrack.SetViewport(extent, viewport.Width, offset)
            Finally
                positioning = False
            End Try
        End Sub

        ''' <summary>Scrolls the viewport horizontally to a pixel offset.</summary>
        ''' <param name="position">Zero-based position in the target range.</param>
        Private Sub ScrollToColumnOffset(position As Integer)
            PositionGrid(position)
        End Sub

        ''' <summary>Returns the horizontal viewport to its origin.</summary>
        Friend Sub ResetOffset()
            If horizontalTrack IsNot Nothing Then PositionGrid(0)
        End Sub

        ''' <summary>Measures how many rows fit below the column headers.</summary>
        ''' <returns>The number of rows that fit in the visible area.</returns>
        Private Function PageSize() As Integer
            Return Math.Max(1, (ClientSize.Height - ColumnHeadersHeight) \ Math.Max(1, RowTemplate.Height))
        End Function

        ''' <summary>Scrolls to a position and refreshes the track.</summary>
        ''' <param name="position">Zero-based position in the target range.</param>
        Private Sub ScrollToRow(position As Integer)
            If RowCount > 0 Then
                FirstDisplayedScrollingRowIndex = Math.Max(0, Math.Min(Math.Max(0, RowCount - PageSize()), position))
                SyncScroll()
            End If
        End Sub

        ''' <summary>Scrolls by the configured wheel distance when native bars are hidden.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
            If Not Enabled Then Return
            Dim handled As HandledMouseEventArgs = TryCast(e, HandledMouseEventArgs)
            If handled IsNot Nothing Then handled.Handled = True
            wheelDelta += e.Delta
            Dim steps As Integer = wheelDelta \ 120
            wheelDelta = wheelDelta Mod 120
            If steps = 0 OrElse RowCount = 0 Then Return

            Dim lines As Integer = SystemInformation.MouseWheelScrollLines
            If horizontalTrack IsNot Nothing AndAlso (ModifierKeys And Keys.Shift) <> 0 Then
                ScrollToColumnOffset(offset - steps * 64)
                Return
            End If
            ScrollToRow(Math.Max(0, FirstDisplayedScrollingRowIndex) - (steps * If(lines < 0, PageSize(), lines)))
        End Sub

        ''' <summary>Paints only the full-row selection highlight for data cells.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnCellPainting(e As DataGridViewCellPaintingEventArgs)
            MyBase.OnCellPainting(e)
            If Not e.Handled AndAlso e.RowIndex >= 0 AndAlso
               (e.PaintParts And DataGridViewPaintParts.Focus) <> 0 Then
                e.Paint(e.ClipBounds, e.PaintParts And Not DataGridViewPaintParts.Focus)
                e.Handled = True
            End If
            If e.RowIndex >= 0 AndAlso (e.State And DataGridViewElementStates.Selected) <> 0 AndAlso
               e.CellStyle.BackColor = e.CellStyle.SelectionBackColor Then
                Using pen As New Pen(DarkTheme.Muted)
                    Dim r As Rectangle = e.CellBounds
                    e.Graphics.DrawLine(pen, r.Left, r.Top, r.Right - 1, r.Top)
                    e.Graphics.DrawLine(pen, r.Left, r.Bottom - 1, r.Right - 1, r.Bottom - 1)
                End Using
            End If
        End Sub

        ''' <summary>Updates the thumb after the grid handles navigation keys.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        ''' <returns>True if the grid consumed the navigation key.</returns>
        Protected Overrides Function ProcessDataGridViewKey(e As KeyEventArgs) As Boolean
            Dim handled As Boolean = MyBase.ProcessDataGridViewKey(e)
            SyncScroll()
            Return handled
        End Function

        ''' <summary>Requests a check state change for a visible grid row.</summary>
        ''' <param name="row">Zero-based row in the current view.</param>
        Friend Event ToggleRequested(row As Integer)

        ''' <summary>Routes keyboard commands before normal control input.</summary>
        ''' <param name="msg">Window message carrying the key command.</param>
        ''' <param name="keyData">Key code and active modifiers.</param>
        ''' <returns>True if the command was handled and should not be dispatched again.</returns>
        Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
            Select Case keyData
                Case Keys.Enter
                    If CurrentRow IsNot Nothing Then RaiseEvent ToggleRequested(CurrentRow.Index)
                    Return True
                Case Keys.Home, Keys.End
                    If RowCount > 0 Then
                        Dim row As Integer = If(keyData = Keys.Home, 0, RowCount - 1)
                        Dim col As Integer = If(CurrentCell Is Nothing, 0, CurrentCell.ColumnIndex)
                        ClearSelection()
                        CurrentCell = Rows(row).Cells(col)
                        Rows(row).Selected = True
                        ScrollToRow(row)
                    End If
                    Return True
            End Select
            Return MyBase.ProcessCmdKey(msg, keyData)
        End Function

        ''' <summary>Reserves enough column width for the caption and sort indicator.</summary>
        Friend Sub MeasureHeaders()
            If Not IsHandleCreated OrElse IsDisposed Then Return
            InvalidateMeasurements()
            Using g As Graphics = CreateGraphics()
                For Each column As DataGridViewColumn In Columns
                    Dim style As DataGridViewCellStyle = column.HeaderCell.InheritedStyle
                    Dim face As Font = If(style.Font, Font)
                    Dim measured As Size = TextRenderer.MeasureText(g, column.HeaderText, face, New Size(Integer.MaxValue, Integer.MaxValue),
                        TextFormatFlags.SingleLine Or TextFormatFlags.NoPrefix)
                    Dim minimum As Integer = measured.Width + style.Padding.Horizontal + CInt(28 * g.DpiX / 96.0F)
                    column.MinimumWidth = Math.Max(12, minimum)
                    If column.Resizable = DataGridViewTriState.False AndAlso column.AutoSizeMode <> DataGridViewAutoSizeColumnMode.Fill Then
                        column.Width = column.MinimumWidth
                    End If
                    ColumnHeadersHeight = Math.Max(ColumnHeadersHeight, measured.Height + 8)
                Next
            End Using
        End Sub

        ''' <summary>Recalculates column limits for the new font.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnFontChanged(e As EventArgs)
            MyBase.OnFontChanged(e)
            If IsHandleCreated Then MeasureHeaders()
        End Sub

        ''' <summary>Remeasures column headers after parent DPI scaling.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnDpiChangedAfterParent(e As EventArgs)
            MyBase.OnDpiChangedAfterParent(e)
            MeasureHeaders()
        End Sub

        ''' <summary>Fits a resizable column to its widest value while preserving the horizontal viewport.</summary>
        ''' <param name="column">Grid column to measure or update.</param>
        Friend Sub FitColumn(column As DataGridViewColumn)
            Dim width As Integer
            If fitWidths.TryGetValue(column.Index, width) AndAlso width = column.Width Then Return
            Dim oldOffset As Integer = offset
            Dim hwnd As IntPtr = Handle
            NativeMethods.SendMessage(hwnd, &HB, IntPtr.Zero, IntPtr.Zero)
            SuspendLayout()
            Try
                Dim measured As Integer
                If Not preferredWidths.TryGetValue(column.Index, measured) Then
                    measured = column.GetPreferredWidth(DataGridViewAutoSizeColumnMode.AllCells, True)
                    preferredWidths(column.Index) = measured
                End If
                width = Math.Max(column.MinimumWidth, Math.Min(65536, measured))
                If column.Width <> width Then column.Width = width
                fitWidths(column.Index) = column.Width
                PositionGrid(oldOffset)
            Finally
                Try
                    ResumeLayout(True)
                Finally
                    NativeMethods.SendMessage(hwnd, &HB, New IntPtr(1), IntPtr.Zero)
                    Invalidate(True)
                End Try
            End Try
        End Sub

        ''' <summary>Identifies the column currently being resized.</summary>
        Private resizing As DataGridViewColumn
        ''' <summary>Tracks the active pointer drag.</summary>
        Private drag As ColumnDrag
        ''' <summary>Tracks a double-click on a column divider.</summary>
        Private fitClick As Boolean

        ''' <summary>Locates the resizable header edge under the pointer.</summary>
        ''' <param name="p">Pointer position in client coordinates.</param>
        ''' <returns>The resizable column at the pointer, or Nothing outside a divider.</returns>
        Private Function DividerAt(p As Point) As DataGridViewColumn
            If horizontalTrack Is Nothing OrElse p.Y < 0 OrElse p.Y >= ColumnHeadersHeight Then Return Nothing
            For Each column As DataGridViewColumn In Columns
                If Not column.Visible OrElse column.Resizable <> DataGridViewTriState.True Then Continue For
                Dim bounds As Rectangle = GetColumnDisplayRectangle(column.Index, False)
                If bounds.Width > 0 AndAlso Math.Abs(p.X - bounds.Right) <= Math.Max(5, DeviceDpi \ 18) Then Return column
            Next
            Return Nothing
        End Function

        ''' <summary>Records the press and starts the relevant pointer interaction.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            HideHint()
            TrackPress(e)
            If e.Button = MouseButtons.Left Then resizing = DividerAt(e.Location)
            If resizing Is Nothing Then
                MyBase.OnMouseDown(e)
                Return
            End If
            Capture = True
            Cursor = Cursors.VSplit
            fitClick = e.Clicks >= 2
            If fitClick Then
                FitColumn(resizing)
                Return
            End If
            drag = New ColumnDrag(MousePosition.X, resizing.Width, offset, GetColumnDisplayRectangle(resizing.Index, False).Right - offset)
        End Sub

        ''' <summary>Compute both geometry and scroll from the original screen coordinate, never from the moving child window.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseMove(e As MouseEventArgs)
            TrackHint(e)
            If resizing Is Nothing Then
                MyBase.OnMouseMove(e)
                If horizontalTrack IsNot Nothing Then Cursor = If(DividerAt(e.Location) Is Nothing, Cursors.Default, Cursors.VSplit)
                Return
            End If
            If fitClick OrElse Not Capture OrElse drag Is Nothing Then Return
            Dim geometry As (Width As Integer, Offset As Integer) = drag.At(MousePosition.X, resizing.MinimumWidth, Parent.ClientSize.Width)
            If geometry.Width = resizing.Width Then Return
            positioning = True
            Try
                resizing.Width = geometry.Width
            Finally
                positioning = False
            End Try
            PositionGrid(geometry.Offset)
            Invalidate()
        End Sub

        ''' <summary>Ends the current pointer interaction and releases its transient state.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseUp(e As MouseEventArgs)
            If resizing Is Nothing Then
                MyBase.OnMouseUp(e)
                TrackRelease(e)
            ElseIf e.Button = MouseButtons.Left Then
                resizing = Nothing
                Capture = False
                Cursor = Cursors.Default
            End If
        End Sub

        ''' <summary>Clears pending drag or press state after mouse capture changes.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnMouseCaptureChanged(e As EventArgs)
            If Not Capture AndAlso resizing IsNot Nothing Then
                resizing = Nothing
                Cursor = Cursors.Default
            End If
            MyBase.OnMouseCaptureChanged(e)
        End Sub
    End Class
End Namespace

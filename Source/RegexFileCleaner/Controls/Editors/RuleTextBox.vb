Imports ScintillaNET

Namespace Global.RegexFileCleaner.Controls
    ''' <summary>Displays Unicode rules with line numbers and a dark scroll viewport.</summary>
    Public NotInheritable Class RuleTextBox
        Inherits DocumentView

        ' Never paint over the sibling region occupied by the logical line separators.
        ''' <summary>Gets the native window styles used when creating the control.</summary>
        ''' <value>The native window styles used when creating the control.</value>
        Protected Overrides ReadOnly Property CreateParams As CreateParams
            Get
                Dim parameters As CreateParams = MyBase.CreateParams
                parameters.Style = parameters.Style Or &H4000000
                Return parameters
            End Get
        End Property

        ''' <summary>Prevents insertion of additional logical lines.</summary>
        Private singleLine As Boolean

        ''' <summary>Prevents line breaks while allowing visual wrapping.</summary>
        Friend Sub RestrictToOneLine()
            singleLine = True
            verticalTrack.Visible = False
            AddHandler InsertCheck,
                Sub(sender As Object, e As InsertCheckEventArgs)
                    If e.Text.IndexOfAny({ControlChars.Cr, ControlChars.Lf}) >= 0 Then
                        e.Text = e.Text.Split(ControlChars.Cr, ControlChars.Lf)(0)
                    End If
                End Sub
        End Sub

        ''' <summary>Switches between visual wrapping and horizontal scrolling.</summary>
        ''' <param name="enabled">Whether to enable this behavior.</param>
        Friend Sub SetWrapping(enabled As Boolean)
            XOffset = 0
            WrapMode = If(enabled, ScintillaNET.WrapMode.Word, ScintillaNET.WrapMode.None)
            horizontalTrack.Visible = Not enabled
            If Not enabled Then MeasureDocument()
            Invalidate()
            SyncTracks()
        End Sub

        ''' <summary>Handles control-specific window messages and delegates remaining processing to the base class.</summary>
        ''' <param name="m">Native message and its result.</param>
        Protected Overrides Sub WndProc(ByRef m As Message)
            If m.Msg = &H20A AndAlso (ModifierKeys And Keys.Control) = 0 AndAlso Enabled Then
                ScrollWheel(m.WParam)
                Return
            End If
            If singleLine AndAlso ((m.Msg = &H100 AndAlso m.WParam.ToInt32() = 13) OrElse
               (m.Msg = &H102 AndAlso (m.WParam.ToInt32() = 13 OrElse m.WParam.ToInt32() = 10))) Then Return
            MyBase.WndProc(m)
        End Sub

        ''' <summary>Widest measured unwrapped line in pixels.</summary>
        Private measuredWidth As Integer = 1
        ''' <summary>Partial wheel movement carried into the next message.</summary>
        Private wheelRemainder As Integer

        ''' <summary>Converts native wheel deltas to bounded line or horizontal pixel offsets.</summary>
        ''' <param name="parameter">Native wheel message parameter containing the signed delta.</param>
        Friend Sub ScrollWheel(parameter As IntPtr)
            Dim delta As Integer = CInt((parameter.ToInt64() >> 16) And &HFFFFL)
            If delta >= 32768 Then delta -= 65536
            wheelRemainder += delta
            Dim ticks As Integer = wheelRemainder \ 120
            wheelRemainder = wheelRemainder Mod 120
            If ticks = 0 Then Return
            Dim page As Integer = Math.Max(1, LinesOnScreen)
            Dim stepSize As Integer = SystemInformation.MouseWheelScrollLines
            If stepSize < 0 Then stepSize = page
            If WrapMode = ScintillaNET.WrapMode.None AndAlso (singleLine OrElse (ModifierKeys And Keys.Shift) <> 0) Then
                XOffset = Math.Max(0, Math.Min(Math.Max(0, measuredWidth - TextAreaWidth()), XOffset - ticks * stepSize * 16))
            Else
                FirstVisibleLine = Math.Max(0, Math.Min(Math.Max(0, DisplayRows() - page), FirstVisibleLine - ticks * stepSize))
            End If
            SyncTracks()
        End Sub

        ''' <summary>Calculates the viewport width available to document text.</summary>
        ''' <returns>The usable text width in pixels after excluding the margin.</returns>
        Private Function TextAreaWidth() As Integer
            Return Math.Max(1, ClientSize.Width - Margins(0).Width - 4)
        End Function

        ''' <summary>Counts physical display lines after word wrapping.</summary>
        ''' <returns>The number of display rows including soft wraps.</returns>
        Private Function DisplayRows() As Integer
            If WrapMode = ScintillaNET.WrapMode.None Then Return Lines.Count
            Dim last As Line = Lines(Lines.Count - 1)
            Return last.DisplayIndex + Math.Max(1, last.WrapCount)
        End Function

        ''' <summary>Measures the widest unwrapped line to set the horizontal scroll range.</summary>
        Private Sub MeasureDocument()
            If WrapMode <> ScintillaNET.WrapMode.None OrElse Not IsHandleCreated OrElse Disposing Then Return
            Dim widest As Integer = 1
            For i As Integer = 0 To Lines.Count - 1
                Dim row As Line = Lines(i)
                Dim content As String = row.Text.TrimEnd(ControlChars.Cr, ControlChars.Lf)
                Dim pixels As Integer = TextWidth(Style.Default, content)
                If content.IndexOf(ControlChars.Tab) >= 0 Then
                    pixels = Math.Max(pixels, PointXFromPosition(row.Position + content.Length) - PointXFromPosition(row.Position))
                End If
                widest = Math.Max(widest, pixels + 16)
            Next
            measuredWidth = widest
            If ScrollWidth <> widest Then ScrollWidth = widest
            Dim limit As Integer = Math.Max(0, widest - TextAreaWidth())
            If XOffset > limit Then XOffset = limit
        End Sub

        ''' <summary>Overlay clipped to logical line boundaries.</summary>
        Private separators As LineDividers

        ''' <summary>Aligns separators with the last display row of each logical line.</summary>
        Private Sub UpdateDividers()
            If separators Is Nothing OrElse separators.IsDisposed OrElse Disposing OrElse IsDisposed Then Return
            separators.Arrange(Me)
        End Sub

        ''' <summary>Updates control-specific styles from the active theme.</summary>
        Friend Sub ApplyColors()
            Styles(Style.Default).BackColor = DarkTheme.Surface
            Styles(Style.Default).ForeColor = DarkTheme.TextColor
            StyleClearAll()
            Styles(Style.LineNumber).BackColor = DarkTheme.Header
            Styles(Style.LineNumber).ForeColor = DarkTheme.Muted
            CaretForeColor = DarkTheme.TextColor
            SelectionBackColor = DarkTheme.Selection
            SelectionTextColor = DarkTheme.TextColor
            Markers(AlternateLineMarker).SetBackColor(DarkTheme.Alternate)
            Invalidate()
        End Sub

        ''' <summary>Scintilla marker reserved for alternating backgrounds.</summary>
        Private Const AlternateLineMarker As Integer = 0
        ''' <summary>Vertical viewport scrollbar.</summary>
        Private verticalTrack As DarkScrollBar
        ''' <summary>Horizontal viewport scrollbar.</summary>
        Private horizontalTrack As DarkScrollBar

        ''' <summary>Configures the editor for mixed scripts and long, unwrapped rules.</summary>
        Public Sub New()
            Dock = DockStyle.Fill
            Technology = ScintillaNET.Technology.DirectWrite
            BorderStyle = BorderStyle.None
            WrapMode = ScintillaNET.WrapMode.None
            VScrollBar = False
            HScrollBar = False
            ScrollWidthTracking = False
            ScrollWidth = 1
            AccessibleName = "Regular expressions, one per line"

            Dim defaultStyle As Style = Styles(Style.Default)
            defaultStyle.Font = "Segoe UI"
            defaultStyle.Size = 14
            defaultStyle.BackColor = DarkTheme.Surface
            defaultStyle.ForeColor = DarkTheme.TextColor
            StyleClearAll()

            Styles(Style.LineNumber).BackColor = DarkTheme.Header
            Styles(Style.LineNumber).ForeColor = DarkTheme.Muted
            For index As Integer = 0 To Margins.Count - 1
                Margins(index).Width = 0
                Margins(index).Mask = 0
            Next
            Margins(0).Type = MarginType.Number
            CaretForeColor = DarkTheme.TextColor
            SelectionBackColor = DarkTheme.Selection
            Markers(AlternateLineMarker).Symbol = MarkerSymbol.Background
            Markers(AlternateLineMarker).SetBackColor(DarkTheme.Alternate)
            Markers(AlternateLineMarker).SetAlpha(256)

            ApplyColors()
            AddHandler UpdateUI, Sub() SyncTracks()
            AddHandler Painted, Sub() SyncTracks()
            AddHandler HandleCreated, Sub() RefreshNumberMargin()
            AddHandler SizeChanged, Sub() SyncTracks()
            AddHandler ZoomChanged, Sub() RefreshNumberMargin()
            AddHandler TextChanged, Sub() RefreshLineAppearance()
            RefreshLineAppearance()
        End Sub

        ''' <summary>Connects the scrollbars created by the form.</summary>
        ''' <param name="vertical">Vertical scroll track.</param>
        ''' <param name="horizontal">Horizontal scroll track, if present.</param>
        Friend Sub AttachScrollTracks(vertical As DarkScrollBar, horizontal As DarkScrollBar)
            If Parent IsNot Nothing AndAlso Not singleLine Then
                separators = New LineDividers(Me)
                Parent.Controls.Add(separators)
                separators.BringToFront()
                AddHandler Painted, Sub() UpdateDividers()
                AddHandler SizeChanged, Sub() UpdateDividers()
            End If
            verticalTrack = vertical
            horizontalTrack = horizontal
            AddHandler verticalTrack.ScrollRequested, Sub(position As Integer) FirstVisibleLine = position
            AddHandler horizontalTrack.ScrollRequested, Sub(position As Integer) XOffset = position
            SyncTracks()
        End Sub

        ''' <summary>Updates line numbering and backgrounds after text edits.</summary>
        Private Sub RefreshLineAppearance()
            MarkerDeleteAll(AlternateLineMarker)
            For index As Integer = 1 To Lines.Count - 1 Step 2
                Lines(index).MarkerAdd(AlternateLineMarker)
            Next
            RefreshNumberMargin()
        End Sub

        ''' <summary>Fits the widest visible line number at the current zoom.</summary>
        Private Sub RefreshNumberMargin()
            Dim digits As Integer = Lines.Count.ToString(Globalization.CultureInfo.InvariantCulture).Length
            Margins(0).Width = TextWidth(Style.LineNumber, New String("9"c, digits) & "  ")
            MeasureDocument()
            SyncTracks()
        End Sub

        ''' <summary>Synchronizes the dark tracks with the editor viewport.</summary>
        Private Sub SyncTracks()
            If verticalTrack Is Nothing OrElse IsDisposed OrElse Disposing OrElse Lines.Count = 0 Then Return
            If Not singleLine Then verticalTrack.SetViewport(DisplayRows(), Math.Max(1, LinesOnScreen), FirstVisibleLine)
            If WrapMode = ScintillaNET.WrapMode.None Then horizontalTrack?.SetViewport(measuredWidth, TextAreaWidth(), XOffset)
        End Sub

        ''' <summary>Moves Down to the end of the document from the final line.</summary>
        ''' <param name="message">Window message carrying the key command.</param>
        ''' <param name="keyData">Key code and active modifiers.</param>
        ''' <returns>True if the command was handled and should not be dispatched again.</returns>
        Protected Overrides Function ProcessCmdKey(ByRef message As Message, keyData As Keys) As Boolean
            If keyData = Keys.Escape Then
                FindForm().Close()
                Return True
            End If
            If singleLine AndAlso (keyData And Keys.KeyCode) = Keys.Enter Then Return True
            If WrapMode = ScintillaNET.WrapMode.None AndAlso keyData = Keys.Down AndAlso LineFromPosition(CurrentPosition) = Lines.Count - 1 Then
                GotoPosition(TextLength)
                Return True
            End If
            Return MyBase.ProcessCmdKey(message, keyData)
        End Function
    End Class
End Namespace

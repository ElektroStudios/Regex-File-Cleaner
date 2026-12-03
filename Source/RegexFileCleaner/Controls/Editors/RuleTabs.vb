Imports RegexFileCleaner.Core

Namespace Global.RegexFileCleaner.Controls
    ''' <summary>Owner-drawn tab selector sharing one details window across all matching rules.</summary>
    Public NotInheritable Class RuleTabs
        Inherits Control

        ''' <summary>Current snapshot, kept only while its row is selected.</summary>
        Private snapshot As FileMatch
        ''' <summary>Live rule colors keyed by the expression captured during the search.</summary>
        Private palette As IDictionary(Of String, Color)
        ''' <summary>Index of the tab whose captures are displayed.</summary>
        Private current As Integer = -1
        ''' <summary>First tab visible after scrolling.</summary>
        Private first As Integer
        ''' <summary>Width of the longest numeric label including padding.</summary>
        Private tabWidth As Integer = 56
        ''' <summary>Partial wheel motion accumulated for high-resolution pointing devices.</summary>
        Private wheelRemainder As Integer
        ''' <summary>Notifies the details view after keyboard, mouse or wheel selection.</summary>
        Friend Event SelectionChanged()

        ''' <summary>Enables keyboard navigation and buffered tab painting.</summary>
        Public Sub New()
            DoubleBuffered = True
            ResizeRedraw = True
            AccessibleRole = AccessibleRole.PageTabList
            AccessibleName = "Matching rules"
            TabStop = False
        End Sub

        ''' <summary>Gets the item whose rules populate this selector.</summary>
        ''' <value>The current match, or Nothing for an empty selection or skipped item.</value>
        Friend ReadOnly Property Item As FileMatch
            Get
                Return snapshot
            End Get
        End Property

        ''' <summary>Gets the hit to display in the shared editor.</summary>
        ''' <value>The active rule with its own capture ranges, or Nothing.</value>
        Friend ReadOnly Property SelectedHit As RuleHit
            Get
                Return If(snapshot Is Nothing, Nothing, snapshot.RuleMatches(current))
            End Get
        End Property

        ''' <summary>Replaces the tab model without allocating any child windows.</summary>
        ''' <param name="value">Selected item, or Nothing to release its snapshot.</param>
        ''' <param name="colors">Current rule color assignments.</param>
        Friend Sub Bind(value As FileMatch, colors As IDictionary(Of String, Color))
            palette = colors
            If snapshot Is value Then Return
            snapshot = value
            first = 0
            wheelRemainder = 0
            current = If(value Is Nothing, -1, 0)
            MeasureTabs()
            AccessibleDescription = If(value Is Nothing, "", value.RuleList)
            AccessibleName = If(value Is Nothing, "Matching rules", "Matching rule #" & SelectedHit.Rule.Number.ToString())
            Invalidate()
        End Sub

        ''' <summary>Recalculates the slot size for the largest rule number.</summary>
        Private Sub MeasureTabs()
            If snapshot Is Nothing Then Return
            Dim largest As Integer = snapshot.RuleMatches(snapshot.RuleMatches.Count - 1).Rule.Number
            tabWidth = TextRenderer.MeasureText("#" & largest.ToString(), Font).Width + Font.Height * 2
            EnsureVisible()
        End Sub

        ''' <summary>Gets the width reserved for each overflow arrow.</summary>
        ''' <value>Zero when the complete tab list fits.</value>
        Private ReadOnly Property Arrow As Integer
            Get
                If snapshot Is Nothing OrElse CLng(snapshot.RuleMatches.Count) * tabWidth <= ClientSize.Width Then Return 0
                Return Math.Min(Height, ClientSize.Width \ 4)
            End Get
        End Property

        ''' <summary>Gets the number of complete tabs in the viewport.</summary>
        ''' <value>At least one slot, including in a narrow host.</value>
        Private ReadOnly Property Slots As Integer
            Get
                Return Math.Max(1, (ClientSize.Width - 2 * Arrow) \ Math.Max(1, tabWidth))
            End Get
        End Property

        ''' <summary>Clamps the viewport so the active tab stays visible during resizing.</summary>
        Private Sub EnsureVisible()
            If snapshot Is Nothing Then Return
            Dim count As Integer = Slots
            first = Math.Max(0, Math.Min(Math.Min(current, snapshot.RuleMatches.Count - count), Math.Max(first, current - count + 1)))
        End Sub

        ''' <summary>Selects a tab and refreshes the shared view only when the active rule changes.</summary>
        ''' <param name="index">Requested index, clamped to the available rules.</param>
        Friend Sub SelectRule(index As Integer)
            If snapshot Is Nothing Then Return
            Dim target As Integer = Math.Max(0, Math.Min(index, snapshot.RuleMatches.Count - 1))
            If current = target Then Return
            current = target
            AccessibleName = "Matching rule #" & SelectedHit.Rule.Number.ToString()
            EnsureVisible()
            Invalidate()
            RaiseEvent SelectionChanged()
        End Sub

        ''' <summary>Draws the keyboard focus indicator on entry.</summary>
        ''' <param name="e">Focus event data.</param>
        Protected Overrides Sub OnGotFocus(e As EventArgs)
            MyBase.OnGotFocus(e)
            Invalidate()
        End Sub

        ''' <summary>Removes keyboard focus feedback when leaving the tab list.</summary>
        ''' <param name="e">Focus event data.</param>
        Protected Overrides Sub OnLostFocus(e As EventArgs)
            MyBase.OnLostFocus(e)
            Invalidate()
        End Sub

        ''' <summary>Maintains the selected tab during live window resizing.</summary>
        ''' <param name="e">Size change data.</param>
        Protected Overrides Sub OnSizeChanged(e As EventArgs)
            MyBase.OnSizeChanged(e)
            EnsureVisible()
        End Sub

        ''' <summary>Remeasures tab labels after a font or DPI change.</summary>
        ''' <param name="e">Font change data.</param>
        Protected Overrides Sub OnFontChanged(e As EventArgs)
            MyBase.OnFontChanged(e)
            MeasureTabs()
            Invalidate()
        End Sub

        ''' <summary>Handles arrow hits and tab selection in client coordinates.</summary>
        ''' <param name="e">Pointer coordinates and pressed button.</param>
        Protected Overrides Sub OnMouseDown(e As MouseEventArgs)
            MyBase.OnMouseDown(e)
            If snapshot Is Nothing OrElse e.Button <> MouseButtons.Left Then Return
            Focus()
            Dim margin As Integer = Arrow
            If e.X < margin Then
                SelectRule(current - 1)
            ElseIf e.X >= Width - margin Then
                SelectRule(current + 1)
            Else
                Dim slot As Integer = (e.X - margin) \ tabWidth
                If slot < Slots AndAlso first + slot < snapshot.RuleMatches.Count Then SelectRule(first + slot)
            End If
        End Sub

        ''' <summary>Steps through matching rules without scrolling the file list.</summary>
        ''' <param name="e">Signed wheel motion.</param>
        Protected Overrides Sub OnMouseWheel(e As MouseEventArgs)
            wheelRemainder += e.Delta
            Dim steps As Integer = wheelRemainder \ SystemInformation.MouseWheelScrollDelta
            wheelRemainder = wheelRemainder Mod SystemInformation.MouseWheelScrollDelta
            If steps <> 0 Then SelectRule(current - steps)
            MyBase.OnMouseWheel(e)
        End Sub

        ''' <summary>Handles tab navigation and leaves focus traversal to Windows Forms.</summary>
        ''' <param name="msg">Keyboard message.</param>
        ''' <param name="keyData">Key code and modifiers.</param>
        ''' <returns>True for a handled navigation key.</returns>
        Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
            Select Case keyData
                Case Keys.Left
                    SelectRule(current - 1)
                Case Keys.Right
                    SelectRule(current + 1)
                Case Keys.Home
                    SelectRule(0)
                Case Keys.End
                    SelectRule(Integer.MaxValue)
                Case Else
                    Return MyBase.ProcessCmdKey(msg, keyData)
            End Select
            Return True
        End Function

        ''' <summary>Draws the visible subset with an independent selection underline and rule tint.</summary>
        ''' <param name="e">Buffered drawing surface.</param>
        Protected Overrides Sub OnPaint(e As PaintEventArgs)
            e.Graphics.Clear(DarkTheme.Header)
            If snapshot Is Nothing Then Return
            Dim margin As Integer = Arrow
            Dim flags As TextFormatFlags = TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.NoPrefix
            If margin > 0 Then
                TextRenderer.DrawText(e.Graphics, "‹", Font, New Rectangle(0, 0, margin, Height), DarkTheme.TextColor, flags)
                TextRenderer.DrawText(e.Graphics, "›", Font, New Rectangle(Width - margin, 0, margin, Height), DarkTheme.TextColor, flags)
            End If
            For i As Integer = first To Math.Min(first + Slots, snapshot.RuleMatches.Count) - 1
                Dim rule As RegexRule = snapshot.RuleMatches(i).Rule
                Dim area As New Rectangle(margin + (i - first) * tabWidth, 0, Math.Min(tabWidth, Width - 2 * margin) - 1, Height)
                If area.Width <= 0 Then Return
                Dim tint As Color
                Dim background As Color = If(current = i, DarkTheme.Selection, DarkTheme.Surface)
                If palette.TryGetValue(rule.Pattern, tint) Then background = DarkTheme.RuleTint(tint)
                Using brush As New SolidBrush(background)
                    e.Graphics.FillRectangle(brush, area)
                End Using
                TextRenderer.DrawText(e.Graphics, "#" & rule.Number.ToString(), Font, area, DarkTheme.TextColor, flags)
                If current = i Then
                    Using mark As New SolidBrush(If(DarkTheme.Light, DarkTheme.TextColor, Color.FromArgb(133, 150, 165)))
                        e.Graphics.FillRectangle(mark, area.Left, Height - 3, area.Width, 3)
                    End Using
                    If Focused Then ControlPaint.DrawFocusRectangle(e.Graphics, Rectangle.Inflate(area, -3, -3), DarkTheme.TextColor, background)
                End If
            Next
        End Sub
    End Class
End Namespace

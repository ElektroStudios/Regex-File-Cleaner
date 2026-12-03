Imports ScintillaNET
Imports RegexFileCleaner.Core

Namespace Global.RegexFileCleaner.Controls
    ''' <summary>Shows the original scan result with captured portions of the file name highlighted.</summary>
    Public NotInheritable Class MatchDetails
        Inherits DocumentView

        ''' <summary>External track for scrolling the displayed details.</summary>
        Private track As DarkScrollBar
        ''' <summary>Prevents recursive updates while synchronizing the viewport.</summary>
        Private syncing As Boolean
        ''' <summary>Full path shown in the details document.</summary>
        Private displayedPath As String = ""
        ''' <summary>Pattern associated with the displayed match.</summary>
        Private expression As String = ""
        ''' <summary>Snapshot providing the current capture spans.</summary>
        Private displayedItem As RuleHit

        ''' <summary>Creates a read-only view for selected paths and match diagnostics.</summary>
        Public Sub New()
            Technology = ScintillaNET.Technology.DirectWrite
            BorderStyle = BorderStyle.None
            WrapMode = ScintillaNET.WrapMode.Word
            VScrollBar = False
            HScrollBar = False
            For i As Integer = 0 To Margins.Count - 1
                Margins(i).Width = 0
                Margins(i).Mask = 0
            Next
            Styles(Style.Default).Font = "Segoe UI"
            Styles(Style.Default).Size = 11
            ApplyColors()
            [ReadOnly] = True
            AddHandler UpdateUI, Sub() SyncTrack()
            AddHandler SizeChanged, Sub() SyncTrack()
            AddHandler ZoomChanged, Sub() SyncTrack()
            AddHandler Painted, Sub() SyncTrack()
        End Sub

        ''' <summary>Refreshes the control when its availability changes.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnEnabledChanged(e As EventArgs)
            MyBase.OnEnabledChanged(e)
            If Enabled AndAlso IsHandleCreated AndAlso Not Disposing AndAlso Not IsDisposed Then ApplyColors()
        End Sub

        ''' <summary>Updates control-specific styles from the active theme.</summary>
        Friend Sub ApplyColors()
            Styles(Style.Default).BackColor = DarkTheme.Surface
            Styles(Style.Default).ForeColor = DarkTheme.TextColor
            StyleClearAll()
            Styles(2).BackColor = If(DarkTheme.Light, Color.FromArgb(176, 205, 229), Color.FromArgb(55, 83, 111))
            Styles(3).BackColor = If(DarkTheme.Light, Color.FromArgb(161, 211, 191), Color.FromArgb(43, 92, 79))
            Styles(4).BackColor = If(DarkTheme.Light, Color.FromArgb(226, 203, 158), Color.FromArgb(105, 78, 43))
            CaretForeColor = DarkTheme.TextColor
            SelectionBackColor = DarkTheme.Selection
            SelectionTextColor = DarkTheme.TextColor
            Styles(5).ForeColor = DarkTheme.ErrorColor
            Styles(40).ForeColor = If(DarkTheme.Light, Color.FromArgb(0, 86, 181), Color.FromArgb(161, 198, 228))
            Restyle()
        End Sub

        ''' <summary>Reapplies the path, pattern, capture and error styles to the displayed item.</summary>
        Private Sub Restyle()
            If TextLength = 0 Then Return
            StartStyling(0)
            SetStyling(TextLength, 0)
            If expression.Length > 0 Then
                StartStyling(displayedPath.Length + If(displayedItem Is Nothing, 2, 3))
                SetStyling(expression.Length, If(displayedItem Is Nothing, 5, 40))
            End If
            If displayedItem Is Nothing Then Return
            For Each part As MatchSpan In displayedItem.Captures
                If part.Length = 0 Then Continue For
                StartStyling(part.Start)
                SetStyling(part.Length, If(part.GroupIndex = 0, 2, 3 + (part.GroupIndex - 1) Mod 2))
            Next
        End Sub

        ''' <summary>Displays a result path with its expression or skip reason.</summary>
        ''' <param name="path">File-system path to process.</param>
        ''' <param name="pattern">Regular expression as entered by the user.</param>
        ''' <param name="item">Snapshot of the entry being processed.</param>
        Friend Sub ShowDetails(path As String, pattern As String, item As FileMatch)
            ShowHit(path, pattern, item?.PrimaryMatch)
        End Sub

        ''' <summary>Renders one tab in the existing native editor without rebuilding the control.</summary>
        ''' <param name="path">Absolute display path.</param>
        ''' <param name="pattern">Original rule text or the skip diagnostic.</param>
        ''' <param name="item">Captures for this tab, or Nothing for a diagnostic.</param>
        Friend Sub ShowHit(path As String, pattern As String, item As RuleHit)
            displayedItem = item
            displayedPath = path
            expression = pattern
            [ReadOnly] = False
            Try
                Dim detail As String = If(item Is Nothing, pattern, """" & pattern & """")
                Text = If(pattern.Length = 0, path, path & vbCrLf & detail)
                Restyle()
                EmptyUndoBuffer()
                GotoPosition(0)
                FirstVisibleLine = 0
            Finally
                [ReadOnly] = True
            End Try
            SyncTrack()
        End Sub

        ''' <summary>Routes scroll requests from the external track to the details view.</summary>
        ''' <param name="bar">Scroll track associated with the viewport.</param>
        Friend Sub AttachTrack(bar As DarkScrollBar)
            track = bar
            AddHandler bar.ScrollRequested, Sub(position As Integer) FirstVisibleLine = position
            SyncTrack()
        End Sub

        ''' <summary>Updates the details scroll range from the wrapped document.</summary>
        Private Sub SyncTrack()
            If syncing OrElse track Is Nothing OrElse Disposing OrElse IsDisposed OrElse track.IsDisposed OrElse Lines.Count = 0 Then Return
            syncing = True
            Try
                Dim last As Line = Lines(Lines.Count - 1)
                Dim count As Integer = last.DisplayIndex + last.WrapCount
                Dim page As Integer = Math.Max(1, LinesOnScreen)
                track.Visible = count > page
                track.SetViewport(count, page, FirstVisibleLine)
            Finally
                syncing = False
            End Try
        End Sub
    End Class
End Namespace

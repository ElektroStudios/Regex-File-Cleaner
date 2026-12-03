Imports System.Runtime.InteropServices

Namespace Global.RegexFileCleaner.Forms
    Partial Public NotInheritable Class Form1
        ''' <summary>Coalesces layout requests during live window resizing.</summary>
        Private frameTimer As Timer
        ''' <summary>Tracks an interactive window resize.</summary>
        Private sizing As Boolean
        ''' <summary>Guards against recursive toolbar layout.</summary>
        Private fitting As Boolean

        ''' <summary>Connects toolbar measurement and throttled live resizing.</summary>
        Private Sub ConfigureLayout()
            buttonCreated = NativeMethods.RegisterWindowMessage("TaskbarButtonCreated")
            AddHandler workspaceLayout.SplitterMoved, Sub() FitOptions()
            AddHandler showSkipped.FontChanged, Sub() FitOptions()
            AddHandler showSkipped.TextChanged, Sub() FitOptions()
            AddHandler showSkipped.SizeChanged, Sub() FitOptions()
            AddHandler showFullPaths.SizeChanged, Sub() FitOptions()
            AddHandler showFullPaths.FontChanged, Sub() FitOptions()
            AddHandler resultBody.SizeChanged, Sub() FitOptions()
            AddHandler detailsSplitter.SplitterMoved, AddressOf DetailsResized
            AddHandler Shown, Sub() FitOptions()
            FitOptions()
            frameTimer = New Timer(components) With {.Interval = 16}
            AddHandler frameTimer.Tick,
                Sub()
                    frameTimer.Stop()
                    If sizing Then mainLayout.Bounds = ClientRectangle
                End Sub
        End Sub

        ''' <summary>Preferred editor height in logical pixels, excluding the optional tabs and toolbar.</summary>
        Private preferredDetails As Integer = 77

        ''' <summary>Records only user resizing so temporary window constraints do not overwrite the preference.</summary>
        ''' <param name="sender">Horizontal splitter below the results.</param>
        ''' <param name="e">Final splitter position.</param>
        Private Sub DetailsResized(sender As Object, e As SplitterEventArgs)
            If fitting Then Return
            Dim editorHeight As Integer = pathStrip.Height - CInt(pathStrip.RowStyles(1).Height) - If(showingTabs, ruleTabs.Height, 0)
            preferredDetails = Math.Max(48, CInt(editorHeight * 96.0 / DeviceDpi))
            FitOptions()
        End Sub

        ''' <summary>Reserves one or two toolbar rows without reducing the height of the match details.</summary>
        Private Sub FitOptions()
            If fitting OrElse Disposing OrElse IsDisposed Then Return
            fitting = True
            resultToolbar.SuspendLayout()
            Try
                Dim gap As Integer = Math.Max(8, Font.Height \ 2)
                Dim buttons As Integer = selectAllMatches.Width + selectAllMatches.Margin.Horizontal +
                    clearMatchSelection.Width + clearMatchSelection.Margin.Horizontal
                Dim left As Size = showFullPaths.GetPreferredSize(Size.Empty)
                Dim right As Size = showSkipped.GetPreferredSize(Size.Empty)
                Dim leftWidth As Integer = Math.Max(left.Width, showFullPaths.Width)
                Dim rightWidth As Integer = Math.Max(right.Width, showSkipped.Width)
                Dim spacing As Integer = Math.Max(gap, showFullPaths.Margin.Right + showSkipped.Margin.Left)
                Dim checks As Integer = leftWidth + spacing + rightWidth
                Dim checkHeight As Integer = Math.Max(Math.Max(left.Height, showFullPaths.Height),
                                                      Math.Max(right.Height, showSkipped.Height)) + 2
                Dim buttonHeight As Integer = Math.Max(selectAllMatches.Height + selectAllMatches.Margin.Vertical,
                                                       clearMatchSelection.Height + clearMatchSelection.Margin.Vertical)
                Dim rowHeight As Integer = Math.Max(buttonHeight, checkHeight) + 2
                Dim available As Integer = resultBody.ClientSize.Width
                Dim narrow As Boolean = available < buttons + checks + gap
                Dim stripHeight As Integer = rowHeight + If(narrow, checkHeight + gap, 0)
                Dim tabs As Integer = If(showingTabs, ruleTabs.Height, 0)
                Dim minGrid As Integer = results.ColumnHeadersHeight + results.RowTemplate.Height + resultHorizontalTrack.Height + 2
                Dim minStrip As Integer = stripHeight + tabs + CInt(48 * DeviceDpi / 96.0)
                Dim desired As Integer = stripHeight + tabs + CInt(preferredDetails * DeviceDpi / 96.0)
                Dim limit As Integer = resultBody.ClientSize.Height - detailsSplitter.Height - minGrid
                Dim needed As Integer = Math.Max(minStrip, Math.Min(desired, limit))
                detailsSplitter.MinExtra = minGrid
                detailsSplitter.MinSize = minStrip
                If pathStrip.RowStyles(1).Height <> stripHeight Then pathStrip.RowStyles(1).Height = stripHeight
                If pathStrip.Height <> needed Then pathStrip.Height = needed
                resultActions.SetBounds(0, 0, buttons, rowHeight)
                Dim y As Integer = If(narrow, rowHeight + gap, (rowHeight - checkHeight) \ 2)
                ' Position both labels in the same coordinate system used to measure the toolbar.
                viewOptions.SetBounds(Math.Max(0, available - checks), y, checks, checkHeight)
                showFullPaths.Location = New Point(0, (checkHeight - showFullPaths.Height) \ 2)
                showSkipped.Location = New Point(leftWidth + spacing, (checkHeight - showSkipped.Height) \ 2)
            Finally
                resultToolbar.ResumeLayout(True)
                fitting = False
            End Try
        End Sub

        ' Coalesce native resize messages while keeping the current contents visible.
        ''' <summary>Starts coalescing layout work during interactive resizing.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnResizeBegin(e As EventArgs)
            MyBase.OnResizeBegin(e)
            If frameTimer Is Nothing Then Return
            sizing = True
            SuspendLayout()
            Try
                mainLayout.Dock = DockStyle.None
                mainLayout.Bounds = ClientRectangle
            Finally
                ResumeLayout(False)
            End Try
        End Sub

        ''' <summary>Schedules a live layout update while the window is being resized.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnResize(e As EventArgs)
            MyBase.OnResize(e)
            If sizing AndAlso Not frameTimer.Enabled Then frameTimer.Start()
        End Sub

        ''' <summary>Restores docking and applies the final client bounds.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnResizeEnd(e As EventArgs)
            If sizing Then
                sizing = False
                frameTimer.Stop()
                mainLayout.Dock = DockStyle.Fill
            End If
            MyBase.OnResizeEnd(e)
        End Sub

        ''' <summary>Registered message sent when the shell creates the taskbar button.</summary>
        Private buttonCreated As Integer
        ''' <summary>Taskbar COM interface bound to the current window handle.</summary>
        Private shellBar As ITaskbarList3
        ''' <summary>Last progress value sent to the shell.</summary>
        Private lastValue As Integer = -2

        ''' <summary>Handles control-specific window messages and delegates remaining processing to the base class.</summary>
        ''' <param name="m">Native message and its result.</param>
        Protected Overrides Sub WndProc(ByRef m As Message)
            MyBase.WndProc(m)
            If buttonCreated = 0 OrElse m.Msg <> buttonCreated OrElse Not IsHandleCreated OrElse DesignMode Then Return
            ReleaseBar()
            Try
                Dim classId As New Guid("56FDF344-FD6D-11D0-958A-006097C9A090")
                shellBar = DirectCast(Activator.CreateInstance(Type.GetTypeFromCLSID(classId)), ITaskbarList3)
                shellBar.HrInit()
                ReportTaskbar()
            Catch ex As Exception When TypeOf ex Is COMException OrElse TypeOf ex Is InvalidCastException
                ReleaseBar()
            End Try
        End Sub

        ''' <summary>Mirrors the active operation's progress to the Windows taskbar.</summary>
        Private Sub ReportTaskbar()
            If shellBar Is Nothing OrElse Not IsHandleCreated Then Return
            Dim value As Integer = If(activeRun Is Nothing, -1, CInt(progressFraction * 10000))
            If value = lastValue Then Return
            Try
                If value < 0 Then
                    shellBar.SetProgressState(Handle, 0)
                Else
                    If lastValue < 0 Then shellBar.SetProgressState(Handle, 2)
                    shellBar.SetProgressValue(Handle, CULng(value), 10000UL)
                End If
                lastValue = value
            Catch ex As COMException
                ReleaseBar()
            End Try
        End Sub

        ''' <summary>Releases the shell interface and invalidates the cached progress value.</summary>
        Private Sub ReleaseBar()
            If shellBar IsNot Nothing Then Marshal.FinalReleaseComObject(shellBar)
            shellBar = Nothing
            lastValue = -2
        End Sub

        ''' <summary>Releases the taskbar binding for the destroyed handle.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnHandleDestroyed(e As EventArgs)
            ReleaseBar()
            MyBase.OnHandleDestroyed(e)
        End Sub
    End Class
End Namespace

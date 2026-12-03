Imports System.Threading
Imports System.Threading.Tasks
Imports RegexFileCleaner.Core

Namespace Global.RegexFileCleaner.Forms
    Partial Public NotInheritable Class Form1
        ''' <summary>Identifies both enumeration and regex evaluation within the active operation.</summary>
        Private searching As Boolean

        ''' <summary>Prevents reentrant closing requests during the modal confirmation.</summary>
        Private askingToStop As Boolean

        ''' <summary>Asks for permission to cancel the active search and exit.</summary>
        ''' <returns>True only when the user explicitly confirms stopping.</returns>
        Private Function ConfirmStopSearch() As Boolean
            Return DarkPrompt.ShowPrompt(Me, "Stop search?", "A search is in progress. Stop searching and close Regex File Cleaner?", "Stop and exit")
        End Function

        ''' <summary>Snapshots all inputs on the UI thread and starts the read-only scan.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub StartScan(sender As Object, e As EventArgs)
            If activeRun IsNot Nothing OrElse Not search.Enabled Then Return

            ClearResults()
            UpdateActions()
            resultSummary.Text = "Preparing search…"
            UpdateProgress(0)
            Dim selected As New List(Of RegexRule)(selectedRuleCount)
            For Each row As DataGridViewRow In OrderedRules()
                If CBool(row.Cells(0).Value) Then
                    selected.Add(New RegexRule(CInt(row.Cells(1).Value), CStr(row.Cells(2).Value)))
                End If
            Next
            Dim path As String = folderPath.Text.Trim()
            If path.Length >= 2 AndAlso path.StartsWith("""", StringComparison.Ordinal) AndAlso path.EndsWith("""", StringComparison.Ordinal) Then
                path = path.Substring(1, path.Length - 2)
            End If
            If String.IsNullOrWhiteSpace(path) Then
                resultSummary.Text = "No search results."
                SetStatus("Enter a folder path.", DarkTheme.ErrorColor)
                Return
            End If

            Dim options As SearchOptions
            Try
                options = New SearchOptions(recursiveSearch.Checked, foldersOnly.Checked, extensions.Text, includeExtensions.Checked)
            Catch ex As ArgumentException
                SetStatus(ex.Message, DarkTheme.ErrorColor)
                extensions.Focus()
                Return
            End Try
            ChooseAction(FileAction.Recycle)
            activeRun = New CancellationTokenSource()
            searching = True
            Dim token As CancellationToken = activeRun.Token
            Dim uiScheduler As TaskScheduler = TaskScheduler.FromCurrentSynchronizationContext()
            Dim searchKind As String = If(options.Folders, "folders", "files")
            Dim reporter As IProgress(Of (Done As Integer, Total As Integer, Found As Integer)) =
                New Progress(Of (Done As Integer, Total As Integer, Found As Integer))(
                    Sub(value As (Done As Integer, Total As Integer, Found As Integer))
                        If IsDisposed OrElse Disposing OrElse activeRun Is Nothing OrElse activeRun.Token <> token OrElse token.IsCancellationRequested Then Return
                        If value.Total < 0 Then
                            resultSummary.Text = $"Enumerating · {value.Done:N0} {searchKind} found"
                        Else
                            UpdateProgress(value.Done / CDbl(Math.Max(1, value.Total)))
                            SetStatus($"Checking {searchKind} · {progressFraction:P0}", DarkTheme.TextColor)
                            resultSummary.Text = $"{value.Done:N0} of {value.Total:N0} scanned · {value.Found:N0} matches"
                        End If
                    End Sub)
            SetStatus($"Enumerating {searchKind}…", DarkTheme.TextColor)
            resultSummary.Text = "Reading input folder…"
            UpdateProgress(0)
            UpdateActions()
            stopRun.Focus()

            Task.Run(Function() FileScanner.Scan(path, selected, token,
                         Sub(count As Integer, ignored As Integer) reporter.Report((count, -1, 0)), options,
                         Sub(done As Integer, total As Integer, found As Integer) reporter.Report((done, total, found))), token).
                ContinueWith(Sub(task As Task(Of ScanResult)) CompleteScan(task, token),
                             CancellationToken.None, TaskContinuationOptions.None, uiScheduler)
        End Sub

        ''' <summary>Publishes the read-only preview for review.</summary>
        ''' <param name="task">Completed worker task whose result is inspected.</param>
        ''' <param name="token">Cancellation token for the operation.</param>
        Private Sub CompleteScan(task As Task(Of ScanResult), token As CancellationToken)
            Dim errorValue As Exception = If(task.IsFaulted, task.Exception.GetBaseException(), Nothing)
            If IsDisposed OrElse Disposing OrElse activeRun Is Nothing OrElse activeRun.Token <> token Then Return
            searching = False
            If task.IsCanceled OrElse token.IsCancellationRequested Then
                RestoreSummary("Scan cancelled.")
                FinishRun("Scan cancelled. No items were removed.", DarkTheme.Muted)
                Return
            End If
            If errorValue IsNot Nothing Then
                RestoreSummary("Scan failed.")
                FinishRun(errorValue.Message, DarkTheme.ErrorColor)
                Return
            End If

            resultFolders = foldersOnly.Checked
            currentScan = task.Result
            visibleMatches = currentScan.Matches.Count
            showSkipped.Text = If(resultFolders, "Show s&kipped folders", "Show s&kipped files")
            ChooseAction(FileAction.Recycle)
            previewIsCurrent = True
            checkedMatches = New Boolean(currentScan.Matches.Count - 1) {}
            InitializeResultOrder()
            RebuildView()
            results.SyncScroll()
            resultSummary.Text = ScanSummary()
            UpdateProgress(1)
            If currentScan.Matches.Count = 0 AndAlso currentScan.Issues.Count > 0 Then
                FinishRun($"No matching items. {currentScan.Issues.Count:N0} skipped.", DarkTheme.ErrorColor)
            Else
                FinishRun(If(currentScan.Matches.Count = 0, "No matching items.", "Search complete."), DarkTheme.TextColor)
            End If
        End Sub

        ''' <summary>Validates the next search independently of the displayed snapshot.</summary>
        Private Sub InvalidatePreview()
            extensionError = Nothing
            Try
                Dim options As New SearchOptions(recursiveSearch.Checked, foldersOnly.Checked, extensions.Text, includeExtensions.Checked)
            Catch ex As ArgumentException
                extensionError = ex.Message
            End Try
            extensions.BackColor = If(extensionError Is Nothing, DarkTheme.Surface, If(DarkTheme.Light, Color.MistyRose, Color.FromArgb(78, 44, 44)))
            If currentScan Is Nothing Then showSkipped.Text = If(foldersOnly.Checked, "Show s&kipped folders", "Show s&kipped files")
            If extensionError IsNot Nothing Then
                SetStatus(extensionError, DarkTheme.ErrorColor)
            ElseIf currentScan IsNot Nothing Then
                SetStatus($"Showing the last search in {currentScan.RootPath}", DarkTheme.Muted)
            Else
                SetStatus("Choose a folder and select at least one rule.", DarkTheme.Muted)
            End If
            ChooseAction(currentAction)
            UpdateActions()
        End Sub
    End Class
End Namespace

Imports System.Threading
Imports System.Threading.Tasks
Imports RegexFileCleaner.Core

Namespace Global.RegexFileCleaner.Forms
    Partial Public NotInheritable Class Form1
        ''' <summary>Confirms and executes exactly the paths shown by the current preview.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub ConfirmRecycle(sender As Object, e As EventArgs)
            If activeRun IsNot Nothing OrElse Not recycle.Enabled Then Return

            Dim selected As List(Of FileMatch)
            Try
                selected = RecyclePlan.SelectedRoots(currentScan.Matches, checkedMatches)
            Catch ex As InvalidOperationException
                DarkPrompt.ShowPrompt(Me, "Conflicting selection", ex.Message)
                Return
            End Try
            If currentAction = FileAction.Copy OrElse currentAction = FileAction.Move Then
                Using dialog As New TransferDialog(selected, currentAction)
                    If dialog.ShowDialog(Me) = DialogResult.OK Then StartTransfer(dialog.Plan, currentAction = FileAction.Move)
                End Using
                Return
            End If
            Dim unselected As Integer = visibleMatches - checkedMatchCount
            Dim action As String = If(permanent, "Delete permanently", "Send to Recycle Bin")
            Dim message As String = If(permanent,
                $"Permanently delete {selected.Count:N0} {ItemKind()}?{Environment.NewLine}{Environment.NewLine}This operation cannot be undone.",
                $"Send {selected.Count:N0} {ItemKind()} to the Recycle Bin?")
            If resultFolders Then
                message &= Environment.NewLine & "This includes ALL contents, even files and folders that did not match a rule. Nested selections are counted once."
            End If
            If Not DarkPrompt.ShowPrompt(Me, action, message, action, DarkTheme.ActionColor(currentAction, False)) Then Return
            activeRun = New CancellationTokenSource()
            resultSummary.Text = If(permanent, "Deleting permanently…", "Recycling…")
            Dim token As CancellationToken = activeRun.Token
            Dim uiScheduler As TaskScheduler = TaskScheduler.FromCurrentSynchronizationContext()
            SetStatus(resultSummary.Text, DarkTheme.Muted)
            UpdateProgress(0)
            UpdateActions()
            stopRun.Focus()
            StartRecycling(selected, unselected, token, uiScheduler)
        End Sub

        ''' <summary>Starts the confirmed removal operation on a worker thread.</summary>
        ''' <param name="selected">Matches confirmed for processing.</param>
        ''' <param name="unselected">Number of matches left unchecked.</param>
        ''' <param name="token">Cancellation token for the operation.</param>
        ''' <param name="uiScheduler">Scheduler associated with the window thread.</param>
        Private Sub StartRecycling(selected As IReadOnlyList(Of FileMatch), unselected As Integer,
                                   token As CancellationToken, uiScheduler As TaskScheduler)
            Dim deleting As Boolean = permanent
            Dim operation As String = If(deleting, "Deleting", "Recycling")
            Dim owner As New WindowsRecycleBin.WindowOwner(Handle)
            Dim completion As New TaskCompletionSource(Of RecycleReport)(TaskCreationOptions.RunContinuationsAsynchronously)
            Dim reporter As IProgress(Of (Processed As Integer, Total As Integer)) =
                New Progress(Of (Processed As Integer, Total As Integer))(
                    Sub(value As (Processed As Integer, Total As Integer))
                        If activeRun IsNot Nothing AndAlso activeRun.Token = token AndAlso Not token.IsCancellationRequested Then
                            SetStatus($"{operation} · {value.Processed:N0} of {value.Total:N0} processed", DarkTheme.Muted)
                            UpdateProgress(value.Processed / CDbl(value.Total))
                        End If
                    End Sub)
            Dim worker As New Thread(
                Sub()
                    Try
                        Dim report As RecycleReport = RecyclePlan.ExecuteItems(selected, Function(item As FileMatch) RemoveItem(item, owner, deleting),
                            token, Sub(processed As Integer, total As Integer) reporter.Report((processed, total)))
                        completion.SetResult(report)
                    Catch ex As Exception
                        completion.SetException(ex)
                    End Try
                End Sub) With {.IsBackground = True, .Name = "Regex File Cleaner removal"}
            completion.Task.ContinueWith(Sub(task As Task(Of RecycleReport)) CompleteRecycle(task, selected, unselected),
                                         CancellationToken.None, TaskContinuationOptions.None, uiScheduler)
            Try
                worker.SetApartmentState(ApartmentState.STA)
                worker.Start()
            Catch ex As Exception
                completion.SetException(ex)
            End Try
        End Sub

        ''' <summary>Updates the remaining results after recycling stops and summarizes the batch.</summary>
        ''' <param name="task">Completed worker task whose result is inspected.</param>
        ''' <param name="selected">Matches confirmed for processing.</param>
        ''' <param name="unselected">Number of matches left unchecked.</param>
        Private Sub CompleteRecycle(task As Task(Of RecycleReport), selected As IReadOnlyList(Of FileMatch), unselected As Integer)
            If IsDisposed OrElse Disposing Then Return
            Dim outcome As String = If(permanent, "permanently deleted", "recycled")
            ChooseAction(FileAction.Recycle)
            If task.IsFaulted Then
                resultSummary.Text = ScanSummary()
                FinishRun(task.Exception.GetBaseException().Message, DarkTheme.ErrorColor)
                Return
            End If

            Dim report As RecycleReport = task.Result
            Dim completedPaths As New HashSet(Of String)(StringComparer.Ordinal)
            Dim recycled As Integer = 0
            Dim firstFailure As String = Nothing
            For index As Integer = 0 To report.Results.Count - 1
                Dim item As RemovalResult = report.Results(index)
                If item.Disposition.HasValue Then
                    completedPaths.Add(selected(index).ExtendedPath)
                    recycled += 1
                ElseIf firstFailure Is Nothing Then
                    firstFailure = $"{selected(index).FilePath} — {item.Detail}"
                End If
            Next
            RetireCompleted(completedPaths, resultFolders)
            Dim failed As Integer = report.Results.Count - recycled
            Dim pending As Integer = selected.Count - report.Results.Count
            If visibleMatches = 0 Then resultSummary.Text = $"{recycled:N0} {outcome} · {failed:N0} failed · {pending + unselected:N0} not processed"
            UpdateProgress(report.Results.Count / CDbl(selected.Count))
            If firstFailure IsNot Nothing Then
                FinishRun($"Could not remove {failed:N0} items. {firstFailure}", DarkTheme.ErrorColor)
            ElseIf report.Cancelled Then
                FinishRun("Removal stopped.", DarkTheme.Muted)
            Else
                FinishRun("Removal complete.", DarkTheme.TextColor)
            End If
        End Sub
    End Class
End Namespace

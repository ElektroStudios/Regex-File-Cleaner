Imports System.Threading
Imports System.Threading.Tasks
Imports RegexFileCleaner.Core

Namespace Global.RegexFileCleaner.Forms
    Partial Public NotInheritable Class Form1
        ''' <summary>Starts the confirmed transfer with cancellation and progress reporting.</summary>
        ''' <param name="plan">Validated transfer plan approved by the user.</param>
        ''' <param name="moving">Whether the plan moves the selected items.</param>
        Private Sub StartTransfer(plan As TransferPlan, moving As Boolean)
            activeRun = New CancellationTokenSource()
            Dim token As CancellationToken = activeRun.Token
            Dim verb As String = If(moving, "Moving", "Copying")
            Dim total As String = TransferText.Contents(plan.FileCount, plan.FolderCount)
            UpdateProgress(0)
            UpdateActions()
            SetStatus(verb & "…", DarkTheme.Muted)
            stopRun.Focus()
            Dim scheduler As TaskScheduler = TaskScheduler.FromCurrentSynchronizationContext()
            Dim reporter As IProgress(Of Integer) = New Progress(Of Integer)(
                Sub(done As Integer)
                    If activeRun Is Nothing OrElse activeRun.Token <> token OrElse token.IsCancellationRequested Then Return
                    UpdateProgress(done / CDbl(plan.Count))
                    SetStatus($"{verb} {total} ({done / CDbl(plan.Count):P0})", DarkTheme.Muted)
                End Sub)
            Dim clock As Diagnostics.Stopwatch = Diagnostics.Stopwatch.StartNew()
            Dim completedPaths As New HashSet(Of String)(StringComparer.Ordinal)
            Dim folders As Boolean = resultFolders
            Dim selectedFolders As New HashSet(Of String)(StringComparer.Ordinal)
            If folders Then
                For i As Integer = 0 To checkedMatches.Length - 1
                    If checkedMatches(i) Then selectedFolders.Add(currentScan.Matches(i).ExtendedPath)
                Next
            End If
            Dim worker As Task = Task.Run(
                Sub()
                    plan.Execute(token,
                        Sub(done As Integer)
                            If clock.ElapsedMilliseconds >= 75 OrElse done = plan.Count Then
                                reporter.Report(done)
                                clock.Restart()
                            End If
                        End Sub,
                        Sub(source As String)
                            If Not folders OrElse selectedFolders.Contains(source) Then completedPaths.Add(source)
                        End Sub)
                End Sub, token)
            worker.ContinueWith(
                Sub(completed As Task)
                    If IsDisposed OrElse Disposing Then Return
                    RetireCompleted(completedPaths, False)
                    If completed.IsFaulted Then
                        FinishRun(verb & " stopped. " & WindowsPaths.DisplayMessage(completed.Exception.GetBaseException().Message), DarkTheme.ErrorColor)
                    ElseIf completed.IsCanceled Then
                        FinishRun(verb & " stopped. Completed transfers were kept.", DarkTheme.Muted)
                    Else
                        UpdateProgress(1)
                        FinishRun(If(moving, "Moved ", "Copied ") & total & ".", DarkTheme.TextColor)
                    End If
                End Sub, CancellationToken.None, TaskContinuationOptions.None, scheduler)
        End Sub
    End Class
End Namespace

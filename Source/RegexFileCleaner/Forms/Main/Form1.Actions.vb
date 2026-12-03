Imports System.Threading
Imports RegexFileCleaner.Core

Namespace Global.RegexFileCleaner.Forms
    Partial Public NotInheritable Class Form1
        ''' <summary>Locks mutable scan inputs while work is in progress.</summary>
        Private Sub UpdateActions()
            Dim idle As Boolean = activeRun Is Nothing
            Dim canScan As Boolean = idle AndAlso selectedRuleCount > 0 AndAlso Not String.IsNullOrWhiteSpace(folderPath.Text)
            search.Enabled = canScan AndAlso extensionError Is Nothing
            stopRun.BackColor = Color.FromArgb(143, 52, 52)
            stopRun.ForeColor = Color.White
            stopRun.FlatAppearance.MouseOverBackColor = Color.FromArgb(164, 65, 65)
            stopRun.FlatAppearance.MouseDownBackColor = Color.FromArgb(119, 45, 45)
            recycle.Enabled = idle AndAlso previewIsCurrent AndAlso checkedMatchCount > 0
            selectAllMatches.Enabled = idle AndAlso previewIsCurrent AndAlso checkedMatchCount < visibleMatches
            clearMatchSelection.Enabled = recycle.Enabled
            stopRun.Enabled = Not idle AndAlso Not activeRun.IsCancellationRequested
            folderPath.Enabled = idle
            browse.Enabled = idle
            recursiveSearch.Enabled = idle
            foldersOnly.Enabled = idle
            showFullPaths.Enabled = idle
            showSkipped.Enabled = idle
            presets.Enabled = idle AndAlso Not foldersOnly.Checked
            extensions.Enabled = presets.Enabled
            extensionCaption.Enabled = presets.Enabled
            removalOptions.Enabled = idle
            includeExtensions.Enabled = presets.Enabled
            ruleHorizontalTrack.Enabled = idle
            ruleVerticalTrack.Enabled = idle
            resultVerticalTrack.Enabled = idle
            resultHorizontalTrack.Enabled = idle
            rules.Enabled = idle
            results.Enabled = idle
            UpdateDetailsState()
            editRules.Enabled = idle
            toggleRules.Enabled = idle AndAlso rules.RowCount > 0
            restoreRules.Enabled = idle
            saveRules.Enabled = idle
            If AllowDrop <> idle Then
                For Each target As Control In folderDropTargets
                    target.AllowDrop = idle
                Next
            End If
        End Sub

        ''' <summary>Restores the result totals and displays the supplied status.</summary>
        ''' <param name="message">Message text to display.</param>
        Private Sub RestoreSummary(message As String)
            resultSummary.Text = If(currentScan Is Nothing, message, ScanSummary())
            UpdateProgress(If(currentScan Is Nothing, 0.0, 1.0))
        End Sub

        ''' <summary>Requests cooperative cancellation between entries or shell operations.</summary>
        Private Sub CancelRun()
            If activeRun Is Nothing OrElse activeRun.IsCancellationRequested Then Return
            activeRun.Cancel()
            SetStatus("Stopping after the current operation…", DarkTheme.Muted)
            UpdateActions()
        End Sub

        ''' <summary>Releases any active operation if the form is explicitly disposed.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub ReleaseOperation(sender As Object, e As EventArgs)
            Dim run As CancellationTokenSource = activeRun
            activeRun = Nothing
            If run IsNot Nothing Then
                Try
                    run.Cancel()
                Finally
                    run.Dispose()
                End Try
            End If
        End Sub

        ''' <summary>Releases cancellation state and restores the idle commands and status.</summary>
        ''' <param name="message">Message text to display.</param>
        ''' <param name="color">Foreground or accent color to apply.</param>
        Private Sub FinishRun(message As String, color As Color)
            activeRun.Dispose()
            activeRun = Nothing
            ReportTaskbar()
            If color = DarkTheme.ErrorColor AndAlso currentScan Is Nothing Then
                summaryIsError = True
                resultSummary.ForeColor = DarkTheme.ErrorColor
            End If
            SetStatus(message, color)
            UpdateActions()
            If closeWhenFinished Then
                closeWhenFinished = False
                Close()
            End If
        End Sub

        ''' <summary>Tracks whether the status uses the error foreground across theme changes.</summary>
        Private statusIsError As Boolean
        ''' <summary>Determines whether the result summary represents an error.</summary>
        Private summaryIsError As Boolean

        ''' <summary>Updates the operation message and its semantic color.</summary>
        ''' <param name="message">Message text to display.</param>
        ''' <param name="color">Foreground or accent color to apply.</param>
        Private Sub SetStatus(message As String, color As Color)
            statusIsError = color = DarkTheme.ErrorColor
            message = WindowsPaths.DisplayMessage(message)
            If status.Text = message AndAlso status.ForeColor = color Then Return
            status.Text = message
            status.ForeColor = color
            pathTip.SetToolTip(status, message)
        End Sub

        ''' <summary>Updates the width of the dark progress track's fill.</summary>
        ''' <param name="fraction">Completed portion of the operation between zero and one.</param>
        Private Sub UpdateProgress(fraction As Double)
            progressFraction = fraction
            progressFill.Width = CInt(progressTrack.ClientSize.Width * fraction)
            ReportTaskbar()
        End Sub
    End Class
End Namespace

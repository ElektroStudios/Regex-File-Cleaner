Imports System.Diagnostics
Imports System.IO
Imports System.Threading

''' <summary>Executes just the file paths recorded in a confirmed scan.</summary>
Public NotInheritable Class RecyclePlan
    ''' <summary>Prevents construction of the plan utility.</summary>
    Private Sub New()
    End Sub

    ''' <summary>Rechecks each file and delegates real removal to the Windows caller.</summary>
    ''' <param name="scan">Completed scan snapshot.</param>
    ''' <param name="remove">Callback that performs the confirmed removal.</param>
    ''' <param name="cancellation">Token used to interrupt the operation.</param>
    ''' <param name="progress">Optional callback reporting completed work.</param>
    ''' <returns>The ordered removal outcomes, including any completed before cancellation.</returns>
    Public Shared Function Execute(scan As ScanResult, remove As Func(Of String, RemovalDisposition),
                                   cancellation As CancellationToken,
                                   Optional progress As Action(Of Integer, Integer) = Nothing) As RecycleReport
        Return Execute(scan.Matches, remove, cancellation, progress)
    End Function

    ''' <summary>Recycles only the confirmed subset of matching files.</summary>
    ''' <param name="matches">Matches in their original scan order.</param>
    ''' <param name="remove">Callback that performs the confirmed removal.</param>
    ''' <param name="cancellation">Token used to interrupt the operation.</param>
    ''' <param name="progress">Optional callback reporting completed work.</param>
    ''' <returns>The ordered removal outcomes, including any completed before cancellation.</returns>
    Public Shared Function Execute(matches As IReadOnlyList(Of FileMatch), remove As Func(Of String, RemovalDisposition),
                                   cancellation As CancellationToken,
                                   Optional progress As Action(Of Integer, Integer) = Nothing) As RecycleReport
        Return ExecuteItems(matches, Function(item As FileMatch) remove(item.FilePath), cancellation, progress)
    End Function

    ''' <summary>Revalidates each selected snapshot and records the callback outcome.</summary>
    ''' <param name="matches">Matches in their original scan order.</param>
    ''' <param name="remove">Callback that performs the confirmed removal.</param>
    ''' <param name="cancellation">Token used to interrupt the operation.</param>
    ''' <param name="progress">Optional callback reporting completed work.</param>
    ''' <returns>The outcomes of the verified attempts and the cancellation state.</returns>
    Public Shared Function ExecuteItems(matches As IReadOnlyList(Of FileMatch), remove As Func(Of FileMatch, RemovalDisposition),
                                        cancellation As CancellationToken,
                                        Optional progress As Action(Of Integer, Integer) = Nothing) As RecycleReport
        Dim results As New List(Of RemovalResult)()
        Dim clock As Stopwatch = Stopwatch.StartNew()

        For Each match As FileMatch In matches
            If cancellation.IsCancellationRequested Then
                Return New RecycleReport(results, True)
            End If

            Try
                VerifyMatch(match)
                If cancellation.IsCancellationRequested Then
                    Return New RecycleReport(results, True)
                End If
                results.Add(New RemovalResult(remove(match), Nothing))
            Catch ex As OperationCanceledException
                Return New RecycleReport(results, True)
            Catch ex As Exception When FileScanner.IsFileAccessError(ex)
                results.Add(New RemovalResult(Nothing, WindowsPaths.DisplayMessage(ex.Message)))
            End Try

            If progress IsNot Nothing AndAlso (clock.ElapsedMilliseconds >= 40 OrElse results.Count = matches.Count) Then
                progress(results.Count, matches.Count)
                clock.Restart()
            End If
        Next

        Return New RecycleReport(results, False)
    End Function

    ''' <summary>Rejects missing, redirected or modified paths before invoking the shell.</summary>
    ''' <param name="match">Match whose recorded metadata must still agree with the source.</param>
    '''
    ''' <exception cref="IOException"></exception>
    Friend Shared Sub VerifyMatch(match As FileMatch)
        FileScanner.EnsurePlainDirectoryPath(Path.GetDirectoryName(match.ExtendedPath))
        Dim current As FileSystemInfo = If(match.IsFolder, DirectCast(New DirectoryInfo(match.ExtendedPath), FileSystemInfo), New FileInfo(match.ExtendedPath))
        If Not current.Exists OrElse (current.Attributes And FileAttributes.ReparsePoint) <> 0 Then
            Throw New IOException("Missing, redirected or different item type.")
        End If
        If (Not match.IsFolder AndAlso DirectCast(current, FileInfo).Length <> match.Length) OrElse
           current.LastWriteTimeUtc <> match.LastWriteUtc OrElse current.CreationTimeUtc <> match.CreationUtc Then
            Throw New IOException("The item changed after the scan. Search again to review it.")
        End If
    End Sub

    ''' <summary>Never silently include an unchecked matching child in a folder removal.</summary>
    ''' <param name="matches">Matches in their original scan order.</param>
    ''' <param name="checks">Selection flags in original scan order.</param>
    ''' <returns>The selected top-level items after collapsing redundant descendants.</returns>
    '''
    ''' <exception cref="ArgumentException"></exception>
    ''' <exception cref="InvalidOperationException"></exception>
    Public Shared Function SelectedRoots(matches As IReadOnlyList(Of FileMatch), checks As Boolean()) As List(Of FileMatch)
        If checks.Length <> matches.Count Then Throw New ArgumentException("Selection size mismatch.")
        Dim roots As New List(Of FileMatch)()
        Dim folders As New HashSet(Of String)(StringComparer.Ordinal)
        For i As Integer = 0 To matches.Count - 1
            If checks(i) AndAlso matches(i).IsFolder Then folders.Add(matches(i).FilePath)
        Next
        For i As Integer = 0 To matches.Count - 1
            Dim parent As String = Path.GetDirectoryName(matches(i).FilePath)
            While folders.Count > 0 AndAlso parent IsNot Nothing AndAlso Not folders.Contains(parent)
                parent = Path.GetDirectoryName(parent)
            End While
            If folders.Count > 0 AndAlso parent IsNot Nothing Then
                If Not checks(i) Then Throw New InvalidOperationException("A selected folder contains an unchecked result. Uncheck its parent or select the child as well.")
            ElseIf checks(i) Then
                roots.Add(matches(i))
            End If
        Next
        Return roots
    End Function
End Class

Imports System.IO
Imports System.Threading
Imports RegexFileCleaner.Core
Imports Xunit

''' <summary>Exercises confirmed plans without calling the Windows Recycle Bin.</summary>
<Trait("Category", "RecyclePlan")>
Public NotInheritable Class RecyclePlanTests

    ''' <summary>Verifies only previewed matches reach the removal callback.</summary>
    <Fact>
    Public Sub RecycleUsesTheReviewedPathsOnly()
        Using folder As New TemporaryFolder()
            Dim planned As String = folder.WriteFile("live.mp3")
            Dim unmatched As String = folder.WriteFile("studio.mp3")
            Dim scan As ScanResult = FileScanner.Scan(folder.Root, {New RegexRule(1, "live")}, CancellationToken.None)
            Dim laterMatch As String = folder.WriteFile("added-live.mp3")

            Dim attempted As New List(Of String)()
            Dim report As RecycleReport = RecyclePlan.Execute(scan,
                Function(path As String) As RemovalDisposition
                    attempted.Add(path)
                    File.Delete(path)
                    Return RemovalDisposition.Recycled
                End Function, CancellationToken.None)

            Assert.Equal(planned, Assert.Single(attempted))
            AssertDisposition(RemovalDisposition.Recycled, Assert.Single(report.Results))
            Assert.False(File.Exists(planned))
            Assert.True(File.Exists(unmatched))
            Assert.True(File.Exists(laterMatch))
        End Using
    End Sub

    ''' <summary>Verifies that changed and disappeared files never reach the removal callback.</summary>
    <Fact>
    Public Sub ChangedAndMissingFilesAreKeptOutOfTheRemovalCallback()
        Using folder As New TemporaryFolder()
            Dim changed As String = folder.WriteFile("changed.mp3")
            Dim gone As String = folder.WriteFile("gone.mp3")
            Dim scan As ScanResult = ScanAll(folder.Root)
            File.AppendAllText(changed, "changed since preview")
            File.Delete(gone)

            Dim report As RecycleReport = RecyclePlan.Execute(scan,
                Function(path As String) As RemovalDisposition
                    Throw New InvalidOperationException("The removed or changed file reached the callback.")
                End Function, CancellationToken.None)

            Assert.Equal(2, report.Results.Count)
            Assert.All(report.Results, Sub(item As RemovalResult) Assert.Null(item.Disposition))
            Assert.True(File.Exists(changed))
        End Using
    End Sub

    ''' <summary>Verifies access errors are reported independently and other items still run.</summary>
    <Fact>
    Public Sub AccessErrorDoesNotStopOtherFiles()
        Using folder As New TemporaryFolder()
            folder.WriteFile("one.mp3")
            folder.WriteFile("two.mp3")
            Dim scan As ScanResult = ScanAll(folder.Root)
            Dim calls As Integer = 0
            Dim report As RecycleReport = RecyclePlan.Execute(scan,
                Function(path As String) As RemovalDisposition
                    calls += 1
                    If calls = 1 Then Throw New UnauthorizedAccessException("access denied")
                    Return RemovalDisposition.Recycled
                End Function, CancellationToken.None)

            Assert.False(report.Cancelled)
            Assert.Equal(2, report.Results.Count)
            Assert.Null(report.Results(0).Disposition)
            Assert.Equal("access denied", report.Results(0).Detail)
            AssertDisposition(RemovalDisposition.Recycled, report.Results(1))
        End Using
    End Sub

    ''' <summary>Verifies a cancellation preserves completed outcomes and leaves subsequent entries unprocessed.</summary>
    <Fact>
    Public Sub CancellationBetweenFilesReturnsPartialResults()
        Using folder As New TemporaryFolder(), cancellation As New CancellationTokenSource()
            folder.WriteFile("one.mp3")
            folder.WriteFile("two.mp3")
            Dim scan As ScanResult = ScanAll(folder.Root)
            Dim report As RecycleReport = RecyclePlan.Execute(scan,
                Function(path As String) As RemovalDisposition
                    cancellation.Cancel()
                    Return RemovalDisposition.Recycled
                End Function, cancellation.Token)
            Assert.True(report.Cancelled)
            AssertDisposition(RemovalDisposition.Recycled, Assert.Single(report.Results))
        End Using
    End Sub

    ''' <summary>Verifies a declined shell operation is never counted as recycled.</summary>
    <Fact>
    Public Sub ShellCancellationIsNotACompletedRemoval()
        Using folder As New TemporaryFolder()
            folder.WriteFile("one.mp3")
            Dim report As RecycleReport = RecyclePlan.Execute(ScanAll(folder.Root),
                Function(path As String) As RemovalDisposition
                    Throw New OperationCanceledException()
                End Function, CancellationToken.None)
            Assert.True(report.Cancelled)
            Assert.Empty(report.Results)
        End Using
    End Sub

    ''' <summary>Verifies a matching file omitted from the selection is never passed to the shell.</summary>
    <Fact>
    Public Sub OnlySelectedMatchesReachTheRecycleCallback()
        Using folder As New TemporaryFolder()
            folder.WriteFile("ignored.mp3")
            Dim pickedPath As String = folder.WriteFile("picked.mp3")
            Dim scan As ScanResult = ScanAll(folder.Root)
            Dim picked As FileMatch = Assert.Single(scan.Matches.Where(Function(item As FileMatch) item.FilePath = pickedPath))
            Dim report As RecycleReport = RecyclePlan.Execute({picked},
                Function(path As String) As RemovalDisposition
                    Assert.Equal(pickedPath, path)
                    Return RemovalDisposition.Recycled
                End Function, CancellationToken.None)

            Assert.Equal(2, scan.Matches.Count)
            AssertDisposition(RemovalDisposition.Recycled, Assert.Single(report.Results))
        End Using
    End Sub

    ''' <summary>Checks the confirmed disposition without nullable assertion overloads.</summary>
    Private Shared Sub AssertDisposition(expected As RemovalDisposition, item As RemovalResult)
        Assert.True(item.Disposition.HasValue)
        Assert.Equal(CInt(expected), CInt(item.Disposition.Value))
    End Sub

    ''' <summary>Builds a plan containing all ordinary MP3 files in the fixture.</summary>
    Private Shared Function ScanAll(path As String) As ScanResult
        Return FileScanner.Scan(path, {New RegexRule(1, "\.mp3$")}, CancellationToken.None)
    End Function
End Class

Imports System.IO
Imports System.Threading
Imports RegexFileCleaner.Core
Imports Xunit

<Trait("Category", "General")>
Public NotInheritable Class DirectorySnapshotTests
    <Theory>
    <InlineData(False)>
    <InlineData(True)>
    Public Sub EnumerationCacheIsRefreshedBeforeRecordingFolder(move As Boolean)
        Using src As New TemporaryFolder(), dest As New TemporaryFolder()
            Dim album As String = Directory.CreateDirectory(Path.Combine(src.Root, "album")).FullName
            ' Force a stale enumeration record before matching, not after the scan snapshot.
            Dim snapshot As ScanResult = FileScanner.Scan(src.Root, {New RegexRule(1, "album")}, CancellationToken.None,
                options:=New SearchOptions(True, True, "*"),
                matching:=Sub(done As Integer, total As Integer, found As Integer)
                              If done = 0 Then Directory.SetLastWriteTimeUtc(album, New Date(2015, 1, 2, 0, 0, 0, DateTimeKind.Utc))
                          End Sub)
            Assert.Single(snapshot.Matches)
            Dim plan As TransferPlan = TransferPlan.Prepare(snapshot.Matches, dest.Root, move, False, CancellationToken.None)
            Assert.Equal(1, plan.Count)
            Assert.Empty(Directory.GetFileSystemEntries(dest.Root))
        End Using
    End Sub
End Class

Imports System.IO
Imports System.Threading
Imports RegexFileCleaner.Core
Imports Xunit

<Trait("Category", "General")>
Public NotInheritable Class ActionAndSummaryTests
    <Theory>
    <InlineData(0, -1, 0)>
    <InlineData(3, 1, 3)>
    <InlineData(0, 1, 1)>
    <InlineData(3, -1, 2)>
    <InlineData(2, Integer.MaxValue, 3)>
    <InlineData(1, Integer.MinValue, 0)>
    Public Sub WheelStopsAtBothEnds(index As Integer, steps As Integer, expected As Integer)
        Assert.Equal(expected, InteractionBounds.ActionIndex(index, steps, 4))
    End Sub

    <Theory>
    <InlineData(1, 0, False, False, 0, "1 file will be copied.")>
    <InlineData(2, 0, True, True, 0, "2 files will be moved.")>
    <InlineData(4, 0, False, True, 1, "4 files will be copied. 1 file in the destination will be overwritten.")>
    <InlineData(0, 1, True, False, 0, "1 folder will be moved.")>
    <InlineData(8, 2, True, True, 3, "8 files and 2 folders will be moved. 3 files in the destination will be overwritten.")>
    Public Sub OnlyReportActualReplacements(files As Integer, folders As Integer, moving As Boolean,
                                           overwrite As Boolean, conflicts As Integer, expected As String)
        Assert.Equal(expected, TransferText.Preview(files, folders, moving, overwrite, conflicts))
    End Sub

    <Fact>
    Public Sub MetadataCanChangeWithoutRevalidatingPathsOrChangingCollisionCounts()
        Using source As New TemporaryFolder(), destination As New TemporaryFolder()
            Dim name As String = source.WriteFile(Path.Combine("album", "track.mp3"), "new contents")
            Directory.CreateDirectory(Path.Combine(source.Root, "album", "empty"))
            Dim target As String = destination.WriteFile(Path.Combine("album", "track.mp3"), "old")
            Dim stamp As New Date(2010, 2, 3, 4, 5, 6, DateTimeKind.Utc)
            File.SetLastWriteTimeUtc(name, stamp)
            Dim selected As ScanResult = FileScanner.Scan(source.Root, {New RegexRule(1, "^album$")},
                CancellationToken.None, options:=New SearchOptions(False, True, "*"))
            Dim plan As TransferPlan = TransferPlan.Prepare(selected.Matches, destination.Root, False, True, CancellationToken.None, False)
            Assert.Equal(1, plan.FileCount)
            Assert.Equal(2, plan.FolderCount)
            Assert.Equal(1, plan.OverwriteCount)
            Dim changed As TransferPlan = plan.WithMetadata(False, False)
            Assert.Equal(plan.Count, changed.Count)
            Assert.Equal(plan.OverwriteCount, changed.OverwriteCount)
            changed.Execute(CancellationToken.None)
            Assert.NotEqual(stamp, File.GetLastWriteTimeUtc(target))
            Assert.Equal("new contents", File.ReadAllText(target))
            Assert.Equal(stamp, File.GetLastWriteTimeUtc(name))
        End Using
    End Sub

    <Fact>
    Public Sub MetadataChangesNeverAuthorizeReplacingANewerDestination()
        Using source As New TemporaryFolder(), destination As New TemporaryFolder()
            source.WriteFile("track.txt", "source")
            Dim target As String = destination.WriteFile("track.txt", "old")
            Dim selected As ScanResult = FileScanner.Scan(source.Root, {New RegexRule(1, ".")}, CancellationToken.None)
            Dim plan As TransferPlan = TransferPlan.Prepare(selected.Matches, destination.Root, True, True, CancellationToken.None, False)
            File.WriteAllText(target, "changed after validation")
            Dim changed As TransferPlan = plan.WithMetadata(False, True)
            Assert.ThrowsAny(Of IOException)(Sub() changed.Execute(CancellationToken.None))
            Assert.Equal("changed after validation", File.ReadAllText(target))
            Assert.Equal("source", File.ReadAllText(Path.Combine(source.Root, "track.txt")))
        End Using
    End Sub
End Class

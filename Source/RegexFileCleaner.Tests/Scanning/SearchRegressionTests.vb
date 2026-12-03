Imports System.IO
Imports System.Threading
Imports RegexFileCleaner.Core
Imports Xunit

<Trait("Category", "General")>
Public NotInheritable Class SearchRegressionTests
    Private Shared ReadOnly All As RegexRule() = {New RegexRule(1, ".")}

    <Fact>
    Public Sub NonRecursiveFilterMatchesOnlyExactExtensions()
        Using fixture As New TemporaryFolder()
            Dim hit As String = fixture.WriteFile("record.FLAC")
            fixture.WriteFile("record.flac.bak")
            fixture.WriteFile(Path.Combine("music", "single.mp3"))
            fixture.WriteFile("README")
            Dim options As New SearchOptions(False, False, "mp3; .flac; *.FLAC")
            Dim scan As ScanResult = FileScanner.Scan(fixture.Root, All, CancellationToken.None, options:=options)
            Assert.Equal(hit, Assert.Single(scan.Matches).FilePath)
            Assert.Equal(1, scan.Scanned)
            Assert.Equal(4, FileScanner.Scan(fixture.Root, All, CancellationToken.None).Scanned)
        End Using
    End Sub

    <Theory>
    <InlineData("*.")>
    <InlineData("txt,png")>
    <InlineData("*;jpg")>
    <InlineData(Nothing)>
    <InlineData("")>
    <InlineData("  ")>
    <InlineData(";mp3")>
    <InlineData("mp3;")>
    <InlineData("mp3;;wav")>
    <InlineData("mp3; ;wav")>
    <InlineData(";cosa1; ;cosa2;")>
    <InlineData(";;")>
    <InlineData("..\txt")>
    Public Sub MalformedExtensionListsCannotBroadenSearch(value As String)
        Assert.Throws(Of ArgumentException)(Function() New SearchOptions(True, False, value))
    End Sub

    <Fact>
    Public Sub FolderSearchExcludesRootAndDoesNotMatchAncestorsOrFiles()
        Using fixture As New TemporaryFolder()
            fixture.WriteFile(Path.Combine("Target", "Child", "Target"))
            Dim result As ScanResult = FileScanner.Scan(fixture.Root, {New RegexRule(3, "^Target$")}, CancellationToken.None,
                options:=New SearchOptions(True, True, "bad,filter"))
            Assert.Equal(2, result.Scanned)
            Dim hit As FileMatch = Assert.Single(result.Matches)
            Assert.True(hit.IsFolder)
            Assert.Equal(Path.Combine(fixture.Root, "Target"), hit.FilePath)
            Dim flat As ScanResult = FileScanner.Scan(fixture.Root, All, CancellationToken.None, options:=New SearchOptions(False, True, ""))
            Assert.Equal(1, flat.Scanned)
        End Using
    End Sub

    <Fact>
    Public Sub ParentSelectionCannotSilentlyRemoveUncheckedChild()
        Using fixture As New TemporaryFolder()
            fixture.WriteFile(Path.Combine("parent", "child", "song"))
            Dim scan As ScanResult = FileScanner.Scan(fixture.Root, All, CancellationToken.None, options:=New SearchOptions(True, True, ""))
            Assert.Throws(Of InvalidOperationException)(Function() RecyclePlan.SelectedRoots(scan.Matches, {True, False}))
            Assert.Equal("parent", Path.GetFileName(Assert.Single(RecyclePlan.SelectedRoots(scan.Matches, {True, True})).FilePath))
            Assert.Equal("child", Path.GetFileName(Assert.Single(RecyclePlan.SelectedRoots(scan.Matches, {False, True})).FilePath))
            Assert.Empty(RecyclePlan.SelectedRoots(scan.Matches, {False, False}))
            Assert.Throws(Of ArgumentException)(Function() RecyclePlan.SelectedRoots(scan.Matches, {True}))
        End Using
    End Sub

    <Fact>
    Public Sub ReplacedFolderIsNotPassedToRemoval()
        Using fixture As New TemporaryFolder()
            Dim target As String = Directory.CreateDirectory(Path.Combine(fixture.Root, "temp")).FullName
            Dim scan As ScanResult = FileScanner.Scan(fixture.Root, All, CancellationToken.None, options:=New SearchOptions(False, True, ""))
            Directory.Delete(target)
            File.WriteAllText(target, "replacement")
            Dim report As RecycleReport = RecyclePlan.Execute(scan, Function(p As String) RemovalDisposition.Deleted, CancellationToken.None)
            Assert.False(Assert.Single(report.Results).Disposition.HasValue)
        End Using
    End Sub

    <Fact>
    Public Sub LongPathsKeepDisplayAndRemovalNamesSeparate()
        Using fixture As New TemporaryFolder()
            Dim full As String = fixture.WriteFile(Path.Combine(New String("a"c, 125), New String("b"c, 125), "track.wav"))
            Dim scan As ScanResult = FileScanner.Scan(fixture.Root, All, CancellationToken.None)
            Dim hit As FileMatch = Assert.Single(scan.Matches)
            Assert.True(hit.FilePath.Length > 260)
            Assert.Equal(full, hit.FilePath)
            Assert.Equal(full, WindowsPaths.GetStandardPath(hit.ExtendedPath))
            Dim report As RecycleReport = RecyclePlan.ExecuteItems(scan.Matches,
                Function(item As FileMatch) As RemovalDisposition
                    File.Delete(item.ExtendedPath)
                    Return RemovalDisposition.Deleted
                End Function, CancellationToken.None)
            Assert.True(Assert.Single(report.Results).Disposition.HasValue)
            Assert.False(File.Exists(full))
        End Using
    End Sub

    <Fact>
    Public Sub LiteralAndUncPathsAreHandledWithoutLosingServerNames()
        Assert.Equal("\\server\share\item", WindowsPaths.GetStandardPath("\\?\UNC\server\share\item"))
        Assert.Equal("C:\Music", WindowsPaths.GetStandardPath("\\?\C:\Music"))
        Assert.Equal("\\?\UNC\server", WindowsPaths.GetStandardPath("\\?\UNC\server"))
        Assert.Equal("C:local", WindowsPaths.GetExtendedPath("C:local"))
        Assert.Equal("Error C:\Music \\server\share", WindowsPaths.DisplayMessage("Error \\?\C:\Music \\?\UNC\server\share"))
    End Sub

    <Fact>
    Public Sub DuplicateUsesFirstPhysicalLineAndDoesNotTrimSignificantSpace()
        Dim validator As New RuleValidation()
        validator.Add("abc", 4)
        validator.Add("abc ", 5)
        Assert.Contains("4", Assert.Throws(Of ArgumentException)(Sub() validator.Add("abc", 8)).Message)
        Assert.Contains("#9", Assert.Throws(Of ArgumentException)(Sub() validator.Add("(", 9)).Message)
        Assert.Throws(Of ArgumentException)(Sub() validator.Add(vbTab, 10))
        For i As Integer = 0 To RuleDefaults.DefaultRegexes.Count - 1
            validator.Add(RuleDefaults.DefaultRegexes(i), i + 11)
        Next
    End Sub

    <Fact>
    Public Sub ProgressReportsActualTotalsAndAllowsCancellationBetweenPhases()
        Using fixture As New TemporaryFolder(), cancel As New CancellationTokenSource()
            fixture.WriteFile("one")
            fixture.WriteFile("two")
            Dim counts As New List(Of Integer)()
            Dim report As ScanResult = FileScanner.Scan(fixture.Root, All, CancellationToken.None,
                matching:=Sub(done As Integer, total As Integer, found As Integer)
                              Assert.Equal(2, total)
                              Assert.Equal(done, found)
                              counts.Add(done)
                          End Sub)
            Assert.Equal(0, counts.First())
            Assert.Equal(report.Scanned, counts.Last())
            Assert.Throws(Of OperationCanceledException)(
                Sub() FileScanner.Scan(fixture.Root, All, cancel.Token,
                    matching:=Sub(done As Integer, total As Integer, found As Integer) cancel.Cancel()))
        End Using
    End Sub
End Class

Imports System.IO
Imports System.Threading
Imports RegexFileCleaner.Core
Imports Xunit

<Trait("Category", "General")>
Public NotInheritable Class TreeTransferTests
    Private Shared Function Items(folder As String, Optional folders As Boolean = False) As IReadOnlyList(Of FileMatch)
        Return FileScanner.Scan(folder, {New RegexRule(1, ".")}, CancellationToken.None,
                                options:=New SearchOptions(True, folders, "*")).Matches
    End Function

    <Theory>
    <InlineData(False)>
    <InlineData(True)>
    Public Sub DefaultLayoutIncludesRootAndAllowsIdenticalLeafNames(move As Boolean)
        Using fixture As New TemporaryFolder()
            Dim source As String = Path.Combine(fixture.Root, "Source")
            Dim dest As String = Directory.CreateDirectory(Path.Combine(fixture.Root, "Source2")).FullName
            Dim a As String = fixture.WriteFile(Path.Combine("Source", "Sub dir", "file.txt"), "a")
            Dim b As String = fixture.WriteFile(Path.Combine("Source", "other", "file.txt"), "b")
            Dim files As IReadOnlyList(Of FileMatch) = Items(source & Path.DirectorySeparatorChar)
            Assert.Throws(Of IOException)(Function() TransferPlan.Prepare(files, dest, move, True, CancellationToken.None, False))
            Dim plan As TransferPlan = TransferPlan.Prepare(files, dest, move, False, CancellationToken.None)
            Assert.Empty(Directory.GetFileSystemEntries(dest))
            plan.Execute(CancellationToken.None)
            Assert.Equal("a", File.ReadAllText(Path.Combine(dest, "Source", "Sub dir", "file.txt")))
            Assert.Equal("b", File.ReadAllText(Path.Combine(dest, "Source", "other", "file.txt")))
            Assert.Equal(Not move, File.Exists(a))
            Assert.Equal(Not move, File.Exists(b))
        End Using
    End Sub

    <Theory>
    <InlineData(False, False)>
    <InlineData(False, True)>
    <InlineData(True, False)>
    <InlineData(True, True)>
    Public Sub RootAndDescendantsAreAlwaysRejected(move As Boolean, tree As Boolean)
        Using fixture As New TemporaryFolder()
            Dim name As String = fixture.WriteFile(Path.Combine("Sub dir", "item.txt"), "keep")
            Dim subdir As String = Path.GetDirectoryName(name)
            Dim nested As String = Directory.CreateDirectory(Path.Combine(fixture.Root, "other", "child")).FullName
            Dim files As IReadOnlyList(Of FileMatch) = Items(fixture.Root)
            For Each dest As String In {fixture.Root, subdir, nested, Path.Combine(nested, "..", "..")}
                Assert.ThrowsAny(Of IOException)(Function() TransferPlan.Prepare(files, dest, move, True, CancellationToken.None, tree))
            Next
            Assert.Equal("keep", File.ReadAllText(name))
            Assert.Empty(Directory.GetFileSystemEntries(nested))
        End Using
    End Sub

    <Fact>
    Public Sub ParentDestinationCannotRecreateSourceOnTopOfItself()
        Using fixture As New TemporaryFolder()
            Dim name As String = fixture.WriteFile(Path.Combine("Source", "sub", "item.txt"))
            Dim files As IReadOnlyList(Of FileMatch) = Items(Path.Combine(fixture.Root, "Source"))
            Assert.Throws(Of IOException)(Function() TransferPlan.Prepare(files, fixture.Root, True, True, CancellationToken.None))
            Assert.True(File.Exists(name))
        End Using
    End Sub

    <Fact>
    Public Sub BlockingFileInIntermediatePathPreventsAllWrites()
        Using src As New TemporaryFolder(), dest As New TemporaryFolder()
            Dim origin As String = src.WriteFile(Path.Combine("nested", "song.mp3"))
            Dim blocker As String = dest.WriteFile(Path.Combine(Path.GetFileName(src.Root), "nested"), "block")
            Assert.Throws(Of IOException)(Function() TransferPlan.Prepare(Items(src.Root), dest.Root, True, True, CancellationToken.None))
            Assert.True(File.Exists(origin))
            Assert.Equal("block", File.ReadAllText(blocker))
        End Using
    End Sub

    <Theory>
    <InlineData(False, True, True)>
    <InlineData(True, True, True)>
    <InlineData(False, False, True)>
    <InlineData(False, True, False)>
    <InlineData(True, False, False)>
    Public Sub AttributesAndTimestampsAreIndependent(move As Boolean, flags As Boolean, dates As Boolean)
        Using src As New TemporaryFolder(), dest As New TemporaryFolder()
            Dim origin As String = src.WriteFile("sample.txt")
            Dim target As String = Path.Combine(dest.Root, "sample.txt")
            Dim stamp As New Date(2004, 3, 2, 12, 30, 0, DateTimeKind.Utc)
            File.SetLastWriteTimeUtc(origin, stamp)
            File.SetLastAccessTimeUtc(origin, stamp)
            If OperatingSystem.IsWindows() Then File.SetCreationTimeUtc(origin, stamp)
            File.SetAttributes(origin, FileAttributes.ReadOnly)
            Try
                Dim plan As TransferPlan = TransferPlan.Prepare(Items(src.Root), dest.Root, move, False, CancellationToken.None, False, flags, dates)
                plan.Execute(CancellationToken.None)
                Assert.Equal(flags, (File.GetAttributes(target) And FileAttributes.ReadOnly) <> 0)
                Assert.Equal(dates, File.GetLastWriteTimeUtc(target) = stamp)
                If OperatingSystem.IsWindows() Then Assert.Equal(dates, File.GetCreationTimeUtc(target) = stamp)
                Assert.Equal(Not move, File.Exists(origin))
            Finally
                If File.Exists(target) Then File.SetAttributes(target, FileAttributes.Normal)
                If File.Exists(origin) Then File.SetAttributes(origin, FileAttributes.Normal)
            End Try
        End Using
    End Sub

    <Theory>
    <InlineData(True)>
    <InlineData(False)>
    Public Sub ChangedDirectoryStillFailsVerification(move As Boolean)
        Using src As New TemporaryFolder(), dest As New TemporaryFolder()
            Dim subdir As String = Directory.CreateDirectory(Path.Combine(src.Root, "album")).FullName
            Dim snapshot As IReadOnlyList(Of FileMatch) = Items(src.Root, True)
            Directory.SetLastWriteTimeUtc(subdir, New Date(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc))
            Assert.Throws(Of IOException)(Function() TransferPlan.Prepare(snapshot, dest.Root, move, False, CancellationToken.None))
            Assert.Empty(Directory.GetFileSystemEntries(dest.Root))
        End Using
    End Sub

    <Theory>
    <InlineData("AlMora", False)>
    <InlineData("(?i)AlMora", True)>
    <InlineData("(?i:AlM)ora", True)>
    <InlineData("(?i)AlM(?-i)ORA", False)>
    Public Sub CaseSensitivityIsControlledByThePattern(pattern As String, expected As Boolean)
        Using fixture As New TemporaryFolder()
            fixture.WriteFile("01 - Balmora.mp3")
            Dim matches As IReadOnlyList(Of FileMatch) = FileScanner.Scan(fixture.Root, {New RegexRule(1, pattern)}, CancellationToken.None).Matches
            Assert.Equal(expected, matches.Count = 1)
        End Using
    End Sub
End Class

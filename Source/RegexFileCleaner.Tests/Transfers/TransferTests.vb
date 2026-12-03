Imports System.IO
Imports System.Threading
Imports RegexFileCleaner.Core
Imports Xunit

<Trait("Category", "General")>
Public NotInheritable Class TransferTests
    Private Shared Function Scan(source As TemporaryFolder, Optional folders As Boolean = False) As IReadOnlyList(Of FileMatch)
        Return FileScanner.Scan(source.Root, {New RegexRule(1, ".*")}, CancellationToken.None,
            options:=New SearchOptions(Not folders, folders, "*")).Matches
    End Function

    <Theory>
    <InlineData(True, False)>
    <InlineData(False, False)>
    <InlineData(True, True)>
    <InlineData(False, True)>
    Public Sub TransferRequiresExplicitOverwriteAndPreservesUnselectedFiles(move As Boolean, existing As Boolean)
        Using source As New TemporaryFolder(), dest As New TemporaryFolder()
            Dim original As String = source.WriteFile("song.mp3", "new content")
            Dim other As String = dest.WriteFile("other.mp3", "keep")
            Dim target As String = Path.Combine(dest.Root, "song.mp3")
            Dim items As IReadOnlyList(Of FileMatch) = Scan(source)
            If existing Then
                dest.WriteFile("song.mp3", "old")
                Assert.Throws(Of IOException)(Function() TransferPlan.Prepare(items, dest.Root, move, False, CancellationToken.None, recreateStructure:=False))
                Assert.Equal("old", File.ReadAllText(target))
            End If
            Dim plan As TransferPlan = TransferPlan.Prepare(items, dest.Root, move, existing, CancellationToken.None, recreateStructure:=False)
            Assert.Equal(If(existing, 1, 0), plan.OverwriteCount)
            plan.Execute(CancellationToken.None)
            Assert.Equal("new content", File.ReadAllText(target))
            Assert.Equal("keep", File.ReadAllText(other))
            Assert.Equal(Not move, File.Exists(original))
            Assert.Equal(2, Directory.GetFiles(dest.Root).Length)
        End Using
    End Sub

    <Fact>
    Public Sub SameDirectoryAndDuplicateTargetsFailBeforeAnyWrite()
        Using source As New TemporaryFolder(), dest As New TemporaryFolder()
            source.WriteFile("song.mp3")
            Assert.Throws(Of IOException)(Function() TransferPlan.Prepare(Scan(source), source.Root, True, True, CancellationToken.None, recreateStructure:=False))
            source.WriteFile(Path.Combine("disc", "SONG.mp3"))
            Assert.Throws(Of IOException)(Function() TransferPlan.Prepare(Scan(source), dest.Root, True, True, CancellationToken.None, recreateStructure:=False))
            Assert.Empty(Directory.GetFileSystemEntries(dest.Root))
            Assert.Equal(2, Scan(source).Count)
        End Using
    End Sub

    <Theory>
    <InlineData(True)>
    <InlineData(False)>
    Public Sub TargetChangedAfterConfirmationIsNeverReplaced(existing As Boolean)
        Using source As New TemporaryFolder(), dest As New TemporaryFolder()
            Dim original As String = source.WriteFile("a.txt", "original")
            If existing Then dest.WriteFile("a.txt", "previous")
            Dim plan As TransferPlan = TransferPlan.Prepare(Scan(source), dest.Root, True, True, CancellationToken.None, recreateStructure:=False)
            Dim changed As String = dest.WriteFile("a.txt", "unexpected new data")
            Assert.ThrowsAny(Of IOException)(Sub() plan.Execute(CancellationToken.None))
            Assert.Equal("unexpected new data", File.ReadAllText(changed))
            Assert.Equal("original", File.ReadAllText(original))
            Assert.Single(Directory.GetFiles(dest.Root))
        End Using
    End Sub

    <Fact>
    Public Sub ChangedSourceAndPreCancelledTransfersLeaveDestinationEmpty()
        Using source As New TemporaryFolder(), dest As New TemporaryFolder()
            Dim fileName As String = source.WriteFile("a.txt")
            Dim plan As TransferPlan = TransferPlan.Prepare(Scan(source), dest.Root, True, False, CancellationToken.None, recreateStructure:=False)
            Assert.ThrowsAny(Of OperationCanceledException)(Sub() plan.Execute(New CancellationToken(True)))
            File.AppendAllText(fileName, "changed")
            Assert.ThrowsAny(Of IOException)(Sub() plan.Execute(CancellationToken.None))
            Assert.Empty(Directory.GetFileSystemEntries(dest.Root))
        End Using
    End Sub

    <Theory>
    <InlineData(True)>
    <InlineData(False)>
    Public Sub FolderTransferRejectsItsOwnDescendantsAndPreservesEmptyFolders(move As Boolean)
        Using source As New TemporaryFolder(), dest As New TemporaryFolder()
            Dim leaf As String = source.WriteFile(Path.Combine("disc", "sub", "a.mp3"))
            Dim nested As String = Directory.CreateDirectory(Path.Combine(source.Root, "disc", "empty")).FullName
            Dim items As IReadOnlyList(Of FileMatch) = Scan(source, True)
            Assert.Throws(Of IOException)(Function() TransferPlan.Prepare(items, nested, move, False, CancellationToken.None, recreateStructure:=False))
            Dim plan As TransferPlan = TransferPlan.Prepare(items, dest.Root, move, False, CancellationToken.None, recreateStructure:=False)
            Dim completed As New List(Of String)()
            plan.Execute(CancellationToken.None, committed:=AddressOf completed.Add)
            Assert.Equal(items(0).ExtendedPath, completed(completed.Count - 1))
            Assert.Equal(completed.Count, New HashSet(Of String)(completed).Count)
            Assert.True(Directory.Exists(Path.Combine(dest.Root, "disc", "empty")))
            Assert.True(File.Exists(Path.Combine(dest.Root, "disc", "sub", "a.mp3")))
            Assert.Equal(Not move, File.Exists(leaf))
        End Using
    End Sub

    <Fact>
    Public Sub MissingOrRelativeDestinationCannotBeConfirmed()
        Using source As New TemporaryFolder()
            source.WriteFile("item.txt")
            Dim items As IReadOnlyList(Of FileMatch) = Scan(source)
            For Each value As String In {"", "   ", "."}
                Assert.Throws(Of ArgumentException)(Function() TransferPlan.Prepare(items, value, False, False, CancellationToken.None, recreateStructure:=False))
            Next
            Assert.Throws(Of DirectoryNotFoundException)(Function() TransferPlan.Prepare(items, Path.Combine(source.Root, "missing"), False, False, CancellationToken.None, recreateStructure:=False))
        End Using
    End Sub

    <Fact>
    Public Sub ExtensionToggleOnlyChangesRegexInput()
        Using source As New TemporaryFolder()
            Dim expected As String = source.WriteFile("v1.demo.mp3")
            source.WriteFile("v1.demo.flac")
            Dim rules As RegexRule() = {New RegexRule(1, "demo$")}
            Dim options As New SearchOptions(True, False, ".mp3", False)
            Dim result As FileMatch = Assert.Single(FileScanner.Scan(source.Root, rules, CancellationToken.None, options:=options).Matches)
            Assert.Equal(expected, result.FilePath)
            Assert.Equal("demo", expected.Substring(Assert.Single(result.Captures).Start, 4))
            Assert.Empty(FileScanner.Scan(source.Root, rules, CancellationToken.None, options:=New SearchOptions(True, False, "mp3")).Matches)
            Assert.Equal(".hidden", options.MatchName(".hidden"))
            Assert.Equal("song", options.MatchName("song"))
            Assert.Equal("folder.mp3", New SearchOptions(True, True, "", False).MatchName("folder.mp3"))
        End Using
    End Sub

    <Fact>
    Public Sub CancellationBetweenMovesLeavesExactlyOneCopyOfEachFile()
        Using source As New TemporaryFolder(), dest As New TemporaryFolder(), stopSource As New CancellationTokenSource()
            source.WriteFile("one.txt", "1")
            source.WriteFile("two.txt", "2")
            Dim plan As TransferPlan = TransferPlan.Prepare(Scan(source), dest.Root, True, False, stopSource.Token, recreateStructure:=False)
            Assert.ThrowsAny(Of OperationCanceledException)(Sub() plan.Execute(stopSource.Token, Sub(done As Integer) stopSource.Cancel()))
            Assert.Single(Directory.GetFiles(source.Root))
            Assert.Single(Directory.GetFiles(dest.Root))
            For Each name As String In {"one.txt", "two.txt"}
                Assert.True(File.Exists(Path.Combine(source.Root, name)) Xor File.Exists(Path.Combine(dest.Root, name)))
            Next
        End Using
    End Sub

    <Fact>
    Public Sub MovingFolderNeverRecursivelyDeletesNewUnplannedChildren()
        Using source As New TemporaryFolder(), dest As New TemporaryFolder()
            source.WriteFile(Path.Combine("disc", "old.txt"))
            Dim plan As TransferPlan = TransferPlan.Prepare(Scan(source, True), dest.Root, True, False, CancellationToken.None, recreateStructure:=False)
            Dim unexpected As String = Path.Combine(source.Root, "disc", "new.txt")
            Assert.ThrowsAny(Of IOException)(
                Sub()
                    plan.Execute(CancellationToken.None,
                        Sub(done As Integer)
                            If done = 1 Then File.WriteAllText(unexpected, "keep")
                        End Sub)
                End Sub)
            Assert.Equal("keep", File.ReadAllText(unexpected))
            Assert.True(File.Exists(Path.Combine(dest.Root, "disc", "old.txt")))
        End Using
    End Sub
    <Theory, InlineData(True), InlineData(False)>
    Public Sub InterruptedTransferReportsOnlyPublishedSources(move As Boolean)
        Using source As New TemporaryFolder(), dest As New TemporaryFolder(), stopSource As New CancellationTokenSource()
            source.WriteFile("a.mp3")
            source.WriteFile("b.mp3")
            Dim items As IReadOnlyList(Of FileMatch) = Scan(source)
            Dim plan As TransferPlan = TransferPlan.Prepare(items, dest.Root, move, False, stopSource.Token)
            Dim completed As New List(Of String)()
            Assert.ThrowsAny(Of OperationCanceledException)(
                Sub() plan.Execute(stopSource.Token, Sub(done As Integer) stopSource.Cancel(), AddressOf completed.Add))
            Assert.Equal(items(0).ExtendedPath, Assert.Single(completed))
            Assert.True(File.Exists(items(1).FilePath))
            Assert.Single(Directory.GetFiles(dest.Root, "*", SearchOption.AllDirectories))
        End Using
    End Sub

    <Theory, InlineData(True), InlineData(False)>
    Public Sub CreatingDestinationFolderDoesNotCompleteAnInterruptedTree(move As Boolean)
        Using source As New TemporaryFolder(), dest As New TemporaryFolder(), stopSource As New CancellationTokenSource()
            source.WriteFile(Path.Combine("album", "disc", "song.mp3"))
            Dim items As IReadOnlyList(Of FileMatch) = Scan(source, True)
            Dim plan As TransferPlan = TransferPlan.Prepare(items, dest.Root, move, False, stopSource.Token)
            Dim completed As New List(Of String)()
            Assert.ThrowsAny(Of OperationCanceledException)(
                Sub() plan.Execute(stopSource.Token, Sub(done As Integer) stopSource.Cancel(), AddressOf completed.Add))
            Assert.Empty(completed)
            Assert.True(Directory.Exists(items(0).FilePath))
        End Using
    End Sub
End Class

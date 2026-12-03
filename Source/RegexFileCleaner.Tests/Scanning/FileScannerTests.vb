Imports System.IO
Imports System.Threading
Imports System.Text.RegularExpressions
Imports RegexFileCleaner.Core
Imports Xunit

''' <summary>Exercises read-only previews against isolated test folders.</summary>
<Trait("Category", "Scan")>
Public NotInheritable Class FileScannerTests

    ''' <summary>Verifies recursion, exact extension matching, case handling and dry-run integrity.</summary>
    <Fact>
    Public Sub ScanUsesMp3FileNamesAndLeavesFilesUntouched()
        Using folder As New TemporaryFolder()
            Dim matching As String = folder.WriteFile(Path.Combine("Disc", "LIVE.MP3"), "original audio")
            Dim sameDirectoryName As String = folder.WriteFile(Path.Combine("live", "Studio.mp3"))
            Dim unrelated As String = folder.WriteFile("Live.mp3.bak")
            Dim timestamp As Date = File.GetLastWriteTimeUtc(matching)
            Dim scan As ScanResult = FileScanner.Scan(folder.Root, {New RegexRule(4, "(?i)^live\.mp3$")}, CancellationToken.None, options:=New SearchOptions(True, False, "mp3"))

            Assert.Equal(2, scan.Scanned)
            Dim item As FileMatch = Assert.Single(scan.Matches)
            Assert.Equal(matching, item.FilePath)
            Assert.Equal(4, item.RuleNumber)
            Assert.Empty(scan.Issues)
            Assert.Equal("original audio", File.ReadAllText(matching))
            Assert.Equal(timestamp, File.GetLastWriteTimeUtc(matching))
            Assert.True(File.Exists(sameDirectoryName))
            Assert.True(File.Exists(unrelated))
        End Using
    End Sub

    ''' <summary>Verifies that every file is reported once under its first matching rule.</summary>
    <Fact>
    Public Sub MultipleMatchesKeepTheFirstRuleNumber()
        Using folder As New TemporaryFolder()
            folder.WriteFile("concert.mp3")
            Dim scan As ScanResult = FileScanner.Scan(folder.Root,
                {New RegexRule(3, "concert"), New RegexRule(9, "\.mp3$")}, CancellationToken.None)
            Dim item As FileMatch = Assert.Single(scan.Matches)
            Assert.Equal(3, item.RuleNumber)
            Assert.Equal("#3, #9", item.RuleList)
            Assert.Equal(2, item.RuleMatches.Count)
        End Using
    End Sub

    ''' <summary>Verifies that an empty library returns a valid scan with zero rows.</summary>
    <Fact>
    Public Sub EmptyFolderHasNoMatches()
        Using folder As New TemporaryFolder()
            Dim scan As ScanResult = FileScanner.Scan(folder.Root, {New RegexRule(1, ".")}, CancellationToken.None)
            Assert.Equal(0, scan.Scanned)
            Assert.Empty(scan.Matches)
            Assert.Empty(scan.Issues)
        End Using
    End Sub

    ''' <summary>Verifies that scanning requires one or more selected rules.</summary>
    <Fact>
    Public Sub MissingRulesAreRejected()
        Using folder As New TemporaryFolder()
            Assert.Throws(Of ArgumentException)(
                Sub() FileScanner.Scan(folder.Root, Array.Empty(Of RegexRule)(), CancellationToken.None))
        End Using
    End Sub

    ''' <summary>Verifies errors identify the actual selected rule number before enumeration.</summary>
    <Theory>
    <InlineData("[")>
    <InlineData("")>
    <InlineData("   ")>
    Public Sub InvalidRulesAreRejectedBeforeDirectoryAccess(pattern As String)
        Using folder As New TemporaryFolder()
            Dim missing As String = Path.Combine(folder.Root, "missing")
            Dim errorValue As ArgumentException = Assert.Throws(Of ArgumentException)(
                Sub() FileScanner.Scan(missing, {New RegexRule(1, "."), New RegexRule(12, pattern)}, CancellationToken.None))
            Assert.Contains("#12", errorValue.Message)
        End Using
    End Sub

    ''' <summary>Preserves Unicode text and meaningful surrounding spaces in a rule.</summary>
    <Fact>
    Public Sub MixedScriptRuleRetainsItsText()
        Const pattern As String = " 董事長樂團祭五条东姑娘क्विद्यात्ᨕᨊर्ᨀअहंइषम्तां憂鬱 "
        Dim expression As Regex = FileScanner.CreateRegex(New RegexRule(1, pattern))
        Assert.Equal(pattern, expression.ToString())
        Assert.True(expression.IsMatch($"Artist -{pattern}Song.mp3"))
        Assert.False(expression.IsMatch(pattern.Trim()))
    End Sub

    ''' <summary>Verifies that a cancelled scan does not begin.</summary>
    <Fact>
    Public Sub CancelledScanThrows()
        Using folder As New TemporaryFolder()
            Assert.Throws(Of OperationCanceledException)(
                Sub() FileScanner.Scan(folder.Root, {New RegexRule(1, ".")}, New CancellationToken(True)))
        End Using
    End Sub

    ''' <summary>Verifies that pathological expressions abort the preview within the match timeout.</summary>
    <Fact>
    Public Sub SlowExpressionAbortsThePreview()
        Using folder As New TemporaryFolder()
            Dim filePath As String = folder.WriteFile(New String("a"c, 120) & "x.mp3")
            Dim errorValue As InvalidOperationException = Assert.Throws(Of InvalidOperationException)(
                Sub() FileScanner.Scan(folder.Root, {New RegexRule(1, "^a"), New RegexRule(9, "^(a+)+$")}, CancellationToken.None))
            Assert.IsType(Of RegexMatchTimeoutException)(errorValue.InnerException)
            Assert.Contains("#9", errorValue.Message)
            Assert.True(File.Exists(filePath))
        End Using
    End Sub

    ''' <summary>Verifies that symlinked folders and MP3 files are excluded from the plan.</summary>
    <Fact>
    Public Sub RedirectedEntriesAreSkipped()
        Using folder As New TemporaryFolder(), outside As New TemporaryFolder()
            Dim original As String = outside.WriteFile("outside.mp3")
            Dim linkedFolder As String = Path.Combine(folder.Root, "linked")
            Dim linkedFile As String = Path.Combine(folder.Root, "linked.mp3")
            Try
                Directory.CreateSymbolicLink(linkedFolder, outside.Root)
                File.CreateSymbolicLink(linkedFile, original)
            Catch ex As IOException When OperatingSystem.IsWindows() AndAlso (ex.HResult And &HFFFF) = 1314
                Assert.Skip("Creating symbolic links requires Windows Developer Mode or the symlink privilege.")
            End Try

            Dim scan As ScanResult = FileScanner.Scan(folder.Root, {New RegexRule(1, ".")}, CancellationToken.None)
            Assert.Empty(scan.Matches)
            Assert.Equal(2, scan.Issues.Count)
            Assert.ThrowsAny(Of IOException)(
                Sub() FileScanner.Scan(linkedFolder, {New RegexRule(1, ".")}, CancellationToken.None))
        End Using
    End Sub

    ''' <summary>Checks that every rule shipped with the original project parses successfully.</summary>
    <Fact>
    Public Sub OriginalDefaultRulesAreValid()
        Assert.NotEmpty(RuleDefaults.DefaultRegexes)
        For index As Integer = 0 To RuleDefaults.DefaultRegexes.Count - 1
            FileScanner.CreateRegex(New RegexRule(index + 1, RuleDefaults.DefaultRegexes(index)))
        Next
    End Sub
End Class

Imports System.IO
Imports System.Threading
Imports System.Text.RegularExpressions
Imports RegexFileCleaner.Core
Imports Xunit

<Trait("Category", "General")>
Public NotInheritable Class ViewRegressionTests
    <Theory>
    <InlineData(68, 48, 42, 12, 100, 62)>
    <InlineData(99, 48, 42, 12, 100, 88)>
    <InlineData(1, 48, 42, 12, 100, 0)>
    <InlineData(4, 4, 0, 12, 5, 0)>
    <InlineData(-1, 2, 0, 10, 0, 0)>
    Public Sub SortPreservesRelativeRowWithinScrollLimits(target As Integer, previous As Integer, top As Integer,
                                                          page As Integer, count As Integer, expected As Integer)
        Assert.Equal(expected, ResultView.RestoreTop(target, previous, top, page, count))
    End Sub

    <Fact>
    Public Sub HiddenIssuesAndRemovedItemsKeepOriginalIdentities()
        Dim hidden As New HashSet(Of Integer) From {1, 4}
        Assert.Equal({0, 2}, ResultView.Build(3, 3, False, hidden))
        Assert.Equal({0, 2, 3, 5}, ResultView.Build(3, 3, True, hidden))
        Assert.Equal({0, 2}, ResultView.Build(3, 3, False, hidden))
        Assert.Empty(ResultView.Build(0, 3, False, hidden))
        Assert.Equal({0, 2}, ResultView.Build(0, 3, True, hidden))
    End Sub

    <Fact>
    Public Sub ScanExpandsEnvironmentBeforeResolvingRelativePaths()
        Dim key As String = "RFC_" & Guid.NewGuid().ToString("N")
        Using fixture As New TemporaryFolder()
            Dim expected As String = fixture.WriteFile(Path.Combine("Sub Folder", "hit.txt"))
            Try
                Environment.SetEnvironmentVariable(key, fixture.Root)
                Dim scan As ScanResult = FileScanner.Scan(Path.Combine("%" & key & "%", "Sub Folder"),
                    {New RegexRule(1, "hit")}, CancellationToken.None)
                Assert.Equal(expected, Assert.Single(scan.Matches).FilePath)
                Assert.DoesNotContain("%" & key & "%", scan.RootPath)
            Finally
                Environment.SetEnvironmentVariable(key, Nothing)
            End Try
        End Using
    End Sub

    <Theory>
    <InlineData("[abc")>
    <InlineData("(?<")>
    <InlineData("(?invalid)")>
    Public Sub RegexValidatorPreservesFrameworkParserError(pattern As String)
        Dim native As ArgumentException = Assert.ThrowsAny(Of ArgumentException)(Function() New Regex(pattern, RegexOptions.None))
        Dim validator As New RuleValidation()
        Dim wrapped As ArgumentException = Assert.Throws(Of ArgumentException)(Sub() validator.Add(pattern, 16))
        Assert.Contains("#16", wrapped.Message)
        Assert.Equal(native.Message, wrapped.GetBaseException().Message)
    End Sub
    <Fact>
    Public Sub InitialSearchCyclesThroughProjectedRowsWithoutConfusingEnyeWithN()
        Dim names As String() = {"Ñandú", "Nube", "ñora", "ñame", "東京"}
        Dim visible As Integer() = {2, 1, 0, 4}
        Assert.Equal(2, ResultView.NextInitial(visible, names, 0, "ñ"c))
        Assert.Equal(0, ResultView.NextInitial(visible, names, 2, "Ñ"c))
        Assert.Equal(3, ResultView.NextInitial(visible, names, 0, "東"c))
        Assert.Equal(-1, ResultView.NextInitial(visible, names, 1, "n"c))
        Assert.Equal(-1, ResultView.NextInitial(Array.Empty(Of Integer)(), names, -1, "ñ"c))
    End Sub
End Class

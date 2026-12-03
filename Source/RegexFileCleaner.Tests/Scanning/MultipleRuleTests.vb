Imports System.IO
Imports System.Threading
Imports RegexFileCleaner.Core
Imports Xunit

<Trait("Category", "General")>
Public NotInheritable Class MultipleRuleTests
    <Theory, InlineData(False), InlineData(True)>
    Public Sub EachItemIsProcessedOnceDespiteSeveralMatchingRules(folders As Boolean)
        Using folder As New TemporaryFolder()
            Dim expected As String = If(folders, Directory.CreateDirectory(Path.Combine(folder.Root, "track10")).FullName,
                                        folder.WriteFile("track10.mp3"))
            Dim rules As RegexRule() = {New RegexRule(10, "^track"), New RegexRule(3, "^missing"),
                                        New RegexRule(2, "10$"), New RegexRule(100, "(?i)TRACK")}
            Dim scan As ScanResult = FileScanner.Scan(folder.Root, rules, CancellationToken.None,
                                                       options:=New SearchOptions(True, folders, "*", False))
            Dim item As FileMatch = Assert.Single(scan.Matches)
            Assert.Equal(1, scan.Scanned)
            Assert.Equal("#2, #10, #100", item.RuleList)
            Assert.Same(rules(0), item.PrimaryMatch.Rule)
            Assert.Same(rules(2), item.RuleMatches(0).Rule)
            Dim attempts As New List(Of String)()
            Dim report As RecycleReport = RecyclePlan.Execute(scan,
                Function(path As String) As RemovalDisposition
                    attempts.Add(path)
                    Return RemovalDisposition.Recycled
                End Function, CancellationToken.None)
            Assert.Equal(expected, Assert.Single(attempts))
            Assert.Single(report.Results)
        End Using
    End Sub

    <Fact>
    Public Sub RepeatedNamedAndSparseNumberedCapturesHaveIndependentPathOffsets()
        Using folder As New TemporaryFolder()
            Dim path As String = folder.WriteFile("𐐀-東京東京.txt")
            Dim expressions As RegexRule() = {New RegexRule(1, "(?<city>東京)+"), New RegexRule(2, "(?<42>京)(東)"),
                                               New RegexRule(5, "(?=(東京))")}
            Dim item As FileMatch = Assert.Single(FileScanner.Scan(folder.Root, expressions, CancellationToken.None).Matches)
            Dim start As Integer = path.IndexOf("東京東京", StringComparison.Ordinal)
            Dim repeated As IReadOnlyList(Of MatchSpan) = item.RuleMatches(0).Captures
            Assert.Equal(3, repeated.Count)
            Assert.Equal(start, repeated(1).Start)
            Assert.Equal(start + 2, repeated(2).Start)
            Assert.Equal(1, repeated(1).GroupIndex)
            Assert.Equal(1, repeated(2).GroupIndex)
            Dim numbered As IReadOnlyList(Of MatchSpan) = item.RuleMatches(1).Captures
            Assert.Equal(1, numbered(1).GroupIndex)
            Assert.Equal(42, numbered(2).GroupIndex)
            Assert.Equal("京", path.Substring(numbered(2).Start, numbered(2).Length))
            Dim lookahead As IReadOnlyList(Of MatchSpan) = item.RuleMatches(2).Captures
            Assert.Equal(0, lookahead(0).Length)
            Assert.Equal("東京", path.Substring(lookahead(1).Start, lookahead(1).Length))
        End Using
    End Sub
    <Fact>
    Public Sub EveryOccurrenceKeepsItsGroupAndOnlyTheLeafNameIsScanned()
        Using folder As New TemporaryFolder()
            Const name As String = "08 - Day by day recommendations.mp3"
            Dim full As String = folder.WriteFile(Path.Combine("aaa", name))
            Dim scan As ScanResult = FileScanner.Scan(folder.Root, {New RegexRule(1, "(a)"), New RegexRule(2, "(?i)day")}, CancellationToken.None)
            Dim item As FileMatch = Assert.Single(scan.Matches)
            Assert.Equal(2, item.RuleMatches.Count)
            Dim spans As IReadOnlyList(Of MatchSpan) = item.RuleMatches(0).Captures
            Assert.Equal(6, spans.Count)
            Dim cursor As Integer = full.Length - name.Length
            For index As Integer = 0 To 2
                Dim expected As Integer = full.IndexOf("a"c, cursor)
                For group As Integer = 0 To 1
                    Dim span As MatchSpan = spans(index * 2 + group)
                    Assert.Equal(group, span.GroupIndex)
                    Assert.Equal(expected, span.Start)
                    Assert.Equal(1, span.Length)
                Next
                cursor = expected + 1
            Next
            Assert.Equal(2, item.RuleMatches(1).Captures.Count)
        End Using
    End Sub

    <Fact>
    Public Sub LookaheadsRetainOverlappingCapturesAndRepeatedGroupsAcrossMatches()
        Using folder As New TemporaryFolder()
            Dim full As String = folder.WriteFile("𐐀-aaa-aa.txt")
            Dim rules As RegexRule() = {New RegexRule(2, "(?=(?<pair>aa))"), New RegexRule(3, "(?<42>a)+")}
            Dim item As FileMatch = Assert.Single(FileScanner.Scan(folder.Root, rules, CancellationToken.None).Matches)
            Dim start As Integer = full.LastIndexOf("aaa-aa", StringComparison.Ordinal)
            Dim spans As IReadOnlyList(Of MatchSpan) = item.RuleMatches(0).Captures
            Assert.Equal(6, spans.Count)
            Assert.Equal(0, spans(0).Length)
            Assert.Equal(start, spans(1).Start)
            Assert.Equal(start + 1, spans(3).Start)
            Assert.Equal(start + 4, spans(5).Start)
            Dim repeated As IReadOnlyList(Of MatchSpan) = item.RuleMatches(1).Captures
            Assert.Equal(7, repeated.Count)
            Assert.Equal(42, repeated(6).GroupIndex)
            Assert.Equal(start + 5, repeated(6).Start)
        End Using
    End Sub
End Class

Imports System.Threading
Imports RegexFileCleaner.Core
Imports Xunit

<Trait("Category", "General")>
Public NotInheritable Class PreviewTests
    <Fact>
    Public Sub FastDoubleClicksOnAdjacentRowsToggleEachRowOnce()
        Dim clicks As New RowClicks()
        For Each row As Integer In {4, 5, 4}
            Assert.False(clicks.Toggle(row, False, 100, 60, 10, 500, 4, 4))
            Assert.True(clicks.Toggle(row, False, 101, 61, 10, 500, 4, 4))
        Next
    End Sub

    <Fact>
    Public Sub RowAndCheckboxDoNotSharePendingClicks()
        Dim clicks As New RowClicks()
        Assert.False(clicks.Toggle(0, False, 1, 10, 10, 500, 4, 4))
        Assert.False(clicks.Toggle(1, False, 2, 10, 11, 500, 4, 4))
        Assert.True(clicks.Toggle(1, True, 3, 10, 11, 500, 4, 4))
        Assert.False(clicks.Toggle(1, True, 4, 10, 11, 500, 4, 4))
        Assert.False(clicks.Toggle(1, False, 5, 10, 11, 500, 4, 4))
        clicks.Reset()
        Assert.False(clicks.Toggle(1, False, 6, 10, 11, 500, 4, 4))
    End Sub

    <Fact>
    Public Sub ClicksOutsidePlatformToleranceNeverToggleTheRow()
        Dim clicks As New RowClicks()
        Assert.False(clicks.Toggle(0, False, 1, 10, 10, 500, 4, 4))
        Assert.False(clicks.Toggle(0, False, 502, 10, 10, 500, 4, 4))
        Assert.False(clicks.Toggle(0, False, 503, 13, 10, 500, 4, 4))
        Assert.False(clicks.Toggle(0, False, 504, 13, 13, 500, 4, 4))
    End Sub

    <Theory>
    <InlineData("(?<part>東|京)+", "東京|東|京")>
    <InlineData("(?=(東京))", "東京")>
    <InlineData("(?=東)", "")>
    <InlineData("(西)?東(京)", "東京|京")>
    Public Sub PreviewPreservesOnlyRealCapturesAfterSupplementaryCharacters(pattern As String, expected As String)
        Using folder As New TemporaryFolder()
            Dim file As String = folder.WriteFile("𐐀-東京.mp3")
            Dim result As ScanResult = FileScanner.Scan(folder.Root, {New RegexRule(2, pattern)}, CancellationToken.None)
            Dim item As FileMatch = Assert.Single(result.Matches)
            Dim fragments As New List(Of String)()
            For Each part As MatchSpan In item.Captures
                Assert.True(part.Length > 0)
                fragments.Add(file.Substring(part.Start, part.Length))
            Next
            Assert.Equal(expected, String.Join("|", fragments))
        End Using
    End Sub
End Class

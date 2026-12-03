Imports System.IO
Imports System.Threading
Imports RegexFileCleaner.Core
Imports Xunit

<Trait("Category", "General")>
Public NotInheritable Class InteractionTests
    <Fact>
    Public Sub DragOutsideAndBackUsesScreenDeltaOnly()
        Dim drag As New ColumnDrag(1000, 500, 0, 695)
        For i As Integer = 0 To 100
            Assert.Equal((800, 300), drag.At(1300, 98, 700))
        Next
        Assert.Equal((620, 120), drag.At(1120, 98, 700))
        Assert.Equal((500, 0), drag.At(1000, 98, 700))
        Assert.Equal((98, 0), drag.At(300, 98, 700))
    End Sub

    <Fact>
    Public Sub DragFromScrolledGridReturnsToOriginalOffset()
        Dim drag As New ColumnDrag(-1000, 900, 400, 660)
        Assert.Equal((1100, 565), drag.At(-800, 105, 700))
        Assert.Equal((900, 400), drag.At(-1000, 105, 700))
        Assert.Equal((105, 260), drag.At(-2000, 105, 700))
    End Sub

    <Fact>
    Public Sub ClickSequenceResetsOnTimeDistanceOrFocusChange()
        Dim clicks As New ClickCounter()
        For i As Integer = 1 To 6
            Assert.Equal(i, clicks.Register(i * 80, 10, 12, 500, 4, 4))
        Next
        Assert.Equal(1, clicks.Register(990, 10, 12, 500, 4, 4))
        Assert.Equal(2, clicks.Register(1000, 11, 13, 500, 4, 4))
        Assert.Equal(1, clicks.Register(1100, 13, 12, 500, 4, 4))
        clicks.Reset()
        Assert.Equal(1, clicks.Register(1150, 13, 12, 500, 4, 4))
    End Sub

    <Fact>
    Public Sub MissingFolderReportsDirectoryAndDisplayPath()
        Using folder As New TemporaryFolder()
            Dim missing As String = Path.Combine(folder.Root, "NoSuchFolder")
            Dim errorValue As DirectoryNotFoundException = Assert.Throws(Of DirectoryNotFoundException)(
                Sub() FileScanner.Scan(missing, {New RegexRule(1, ".")}, CancellationToken.None))
            Assert.Contains("directory", errorValue.Message)
            Assert.Contains(missing, errorValue.Message)
            Assert.DoesNotContain("\\?\", errorValue.Message)
        End Using
    End Sub
End Class

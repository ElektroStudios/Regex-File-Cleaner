Imports System.IO
Imports System.Globalization

''' <summary>Records a matching file and its metadata at scan time.</summary>
Public NotInheritable Class FileMatch
    ''' <summary>Snapshots metadata for a file matched by the specified rule.</summary>
    ''' <param name="file">File-system entry observed during enumeration.</param>
    ''' <param name="hits">All successful rules in evaluation order. Ownership passes to the snapshot.</param>
    ''' <param name="root">Root directory of the scan.</param>
    ''' <exception cref="System.IO.IOException">The entry disappeared or became a reparse point.</exception>
    Friend Sub New(file As FileSystemInfo, hits As List(Of RuleHit), root As String)
        ' Directory enumeration may supply stale cached timestamps. Use the same query as VerifyMatch.
        file.Refresh()
        If Not file.Exists OrElse (file.Attributes And FileAttributes.ReparsePoint) <> 0 Then
            Throw New IOException("The item disappeared or was redirected during the scan.")
        End If
        ScanRoot = root
        ExtendedPath = file.FullName
        FilePath = WindowsPaths.GetStandardPath(ExtendedPath)
        PrimaryMatch = hits(0)
        RuleNumber = PrimaryMatch.Rule.Number
        ' Keep the original paint-only API free of empty spans. RuleMatches retains every capture.
        Captures = PrimaryMatch.Captures
        For Each part As MatchSpan In PrimaryMatch.Captures
            If part.Length <> 0 Then Continue For
            Dim visible As New List(Of MatchSpan)()
            For Each candidate As MatchSpan In PrimaryMatch.Captures
                If candidate.Length > 0 Then visible.Add(candidate)
            Next
            Captures = visible.AsReadOnly()
            Exit For
        Next
        If hits.Count > 1 Then hits.Sort(Function(a As RuleHit, b As RuleHit) a.Rule.Number.CompareTo(b.Rule.Number))
        RuleMatches = hits.AsReadOnly()
        Dim labels(hits.Count - 1) As String
        For i As Integer = 0 To hits.Count - 1
            labels(i) = "#" & hits(i).Rule.Number.ToString(CultureInfo.InvariantCulture)
        Next
        RuleList = String.Join(", ", labels)
        IsFolder = TypeOf file Is DirectoryInfo
        If Not IsFolder Then Length = DirectCast(file, FileInfo).Length
        LastWriteUtc = file.LastWriteTimeUtc
        CreationUtc = file.CreationTimeUtc
    End Sub

    ''' <summary>Gets the first successful rule in evaluation order.</summary>
    ''' <value>The rule supplying this row's default tint and captures.</value>
    Public ReadOnly Property PrimaryMatch As RuleHit

    ''' <summary>Gets every matching rule for this single file-system entry.</summary>
    ''' <value>Read-only hits sorted by numeric rule identifier.</value>
    Public ReadOnly Property RuleMatches As IReadOnlyList(Of RuleHit)

    ''' <summary>Gets the matching identifiers formatted for the virtual results column.</summary>
    ''' <value>The numeric sequence with a number sign before each identifier.</value>
    Public ReadOnly Property RuleList As String

    ''' <summary>Gets the capture spans of the first matching rule.</summary>
    ''' <value>Nonempty spans in display-path coordinates.</value>
    Public ReadOnly Property Captures As IReadOnlyList(Of MatchSpan)
    ''' <summary>Gets the directory supplied to the scan that produced this match.</summary>
    ''' <value>The directory supplied to the scan that produced this match.</value>
    Friend ReadOnly Property ScanRoot As String
    ''' <summary>Gets the native path retained for long-path file operations.</summary>
    ''' <value>The native path retained for long-path file operations.</value>
    Public ReadOnly Property ExtendedPath As String
    ''' <summary>Gets whether this match represents a directory.</summary>
    ''' <value>True when this match represents a directory.</value>
    Public ReadOnly Property IsFolder As Boolean
    ''' <summary>Gets the full path without the extended Windows prefix.</summary>
    ''' <value>The full path without the extended Windows prefix.</value>
    Public ReadOnly Property FilePath As String

    ''' <summary>Gets the first matching rule's one-based position.</summary>
    ''' <value>The one-based number of the first matching rule.</value>
    Public ReadOnly Property RuleNumber As Integer

    ''' <summary>Gets the file length captured during the scan.</summary>
    ''' <value>The recorded file size in bytes.</value>
    Friend ReadOnly Property Length As Long

    ''' <summary>Gets the last-write timestamp captured during the scan.</summary>
    ''' <value>The last write time at scan time in UTC.</value>
    Friend ReadOnly Property LastWriteUtc As Date

    ''' <summary>Gets the creation timestamp captured during the scan.</summary>
    ''' <value>The creation time at scan time in UTC.</value>
    Friend ReadOnly Property CreationUtc As Date
End Class

Imports System.Diagnostics
Imports System.IO
Imports System.Security
Imports System.Text.RegularExpressions
Imports System.Threading

''' <summary>Scans file or folder names without modifying the file system.</summary>
Public NotInheritable Class FileScanner
    ''' <summary>Limits the work spent on a single regex evaluation.</summary>
    Private Shared ReadOnly MatchTimeout As TimeSpan = TimeSpan.FromMilliseconds(250)

    ''' <summary>Prevents construction of the scanner utility.</summary>
    Private Sub New()
    End Sub

    ''' <summary>Validates and creates the regex used for a selected rule.</summary>
    ''' <param name="rule">Expression and original rule number.</param>
    ''' <returns>A case-sensitive regex with a per-match timeout unless inline flags change the matching mode.</returns>
    ''' <exception cref="ArgumentException">The pattern is blank or has invalid regex syntax.</exception>
    Public Shared Function CreateRegex(rule As RegexRule) As Regex
        If String.IsNullOrWhiteSpace(rule.Pattern) Then
            Throw New ArgumentException($"Rule #{rule.Number} contains no expression.")
        End If

        Try
            Return New Regex(rule.Pattern, RegexOptions.None, MatchTimeout)
        Catch ex As ArgumentException
            Throw New ArgumentException($"Rule #{rule.Number} is invalid. {ex.Message}", ex)
        End Try
    End Function

    ''' <summary>Scans the configured scope and records every matching rule for each eligible entry.</summary>
    ''' <param name="rootPath">Input directory to enumerate.</param>
    ''' <param name="rules">Enabled rules in matching order.</param>
    ''' <param name="cancellation">Token used to interrupt the operation.</param>
    ''' <param name="progress">Callback reporting enumeration progress.</param>
    ''' <param name="options">Immutable search filters.</param>
    ''' <param name="matching">Callback receiving the inspected, total and matching candidate counts.</param>
    ''' <returns>A snapshot containing matches, skipped entries and scan totals.</returns>
    ''' <exception cref="ArgumentException">No rules were selected or a rule is invalid.</exception>
    ''' <exception cref="System.IO.DirectoryNotFoundException">The input directory does not exist.</exception>
    ''' <exception cref="OperationCanceledException">Cancellation was requested during enumeration or matching.</exception>
    ''' <exception cref="InvalidOperationException"></exception>
    Public Shared Function Scan(rootPath As String, rules As IReadOnlyList(Of RegexRule),
                                cancellation As CancellationToken,
                                Optional progress As Action(Of Integer, Integer) = Nothing,
                                Optional options As SearchOptions = Nothing,
                                Optional matching As Action(Of Integer, Integer, Integer) = Nothing) As ScanResult
        cancellation.ThrowIfCancellationRequested()
        If rules.Count = 0 Then
            Throw New ArgumentException("Select at least one regex rule.", NameOf(rules))
        End If

        If options Is Nothing Then options = New SearchOptions(True, False, "*")
        Dim candidates As New List(Of FileSystemInfo)()
        Dim expressions(rules.Count - 1) As Regex
        Dim groupNumbers(rules.Count - 1)() As Integer
        For index As Integer = 0 To rules.Count - 1
            cancellation.ThrowIfCancellationRequested()
            expressions(index) = CreateRegex(rules(index))
            groupNumbers(index) = expressions(index).GetGroupNumbers()
        Next

        Dim root As String = Path.GetFullPath(Environment.ExpandEnvironmentVariables(rootPath))
        If Path.DirectorySeparatorChar = "\"c Then
            If root.StartsWith("\\.\", StringComparison.Ordinal) Then Throw New ArgumentException("Use a drive or UNC folder path.")
            root = WindowsPaths.GetExtendedPath(root)
            If WindowsPaths.GetStandardPath(root).StartsWith("\\?\", StringComparison.Ordinal) Then
                Throw New ArgumentException("Use a drive or UNC folder path.")
            End If
        End If
        Try
            EnsurePlainDirectoryPath(root)
        Catch ex As Exception When TypeOf ex Is DirectoryNotFoundException OrElse TypeOf ex Is FileNotFoundException OrElse TypeOf ex Is DriveNotFoundException
            Throw New DirectoryNotFoundException($"Input directory not found: {WindowsPaths.GetStandardPath(root)}")
        End Try

        Dim pending As New Stack(Of String)()
        Dim matches As New List(Of FileMatch)()
        Dim issues As New List(Of ScanIssue)()
        Dim scanned As Integer = 0
        Dim clock As Stopwatch = Stopwatch.StartNew()
        pending.Push(root)

        While pending.Count > 0
            cancellation.ThrowIfCancellationRequested()
            Dim directory As String = pending.Pop()
            Try
                EnsurePlainDirectory(directory)
                For Each entry As FileSystemInfo In New DirectoryInfo(directory).EnumerateFileSystemInfos()
                    cancellation.ThrowIfCancellationRequested()
                    Try
                        If entry.Name.EndsWith(".", StringComparison.Ordinal) OrElse entry.Name.EndsWith(" ", StringComparison.Ordinal) Then
                            issues.Add(New ScanIssue(entry.FullName, "Ambiguous Windows name skipped."))
                            Continue For
                        End If
                        Dim attributes As FileAttributes = entry.Attributes
                        Dim isDirectory As Boolean = (attributes And FileAttributes.Directory) <> 0
                        If (attributes And FileAttributes.ReparsePoint) <> 0 Then
                            If isDirectory OrElse options.Includes(entry.Name, False) Then
                                issues.Add(New ScanIssue(entry.FullName, "Reparse point skipped."))
                            End If
                        Else
                            If isDirectory AndAlso options.Recursive Then pending.Push(entry.FullName)
                            If options.Includes(entry.Name, isDirectory) Then candidates.Add(entry)
                        End If
                    Catch ex As Exception When IsFileAccessError(ex)
                        issues.Add(New ScanIssue(entry.FullName, ex.Message))
                    End Try

                    If progress IsNot Nothing AndAlso clock.ElapsedMilliseconds >= 100 Then
                        progress(candidates.Count, 0)
                        clock.Restart()
                    End If
                Next
            Catch ex As Exception When directory <> root AndAlso IsFileAccessError(ex)
                issues.Add(New ScanIssue(directory, ex.Message))
            End Try
        End While

        cancellation.ThrowIfCancellationRequested()
        If matching IsNot Nothing Then matching(0, candidates.Count, 0)
        clock.Restart()
        For Each entry As FileSystemInfo In candidates
            Dim candidateName As String = options.MatchName(entry.Name)
            Dim hits As List(Of RuleHit) = Nothing
            Dim offset As Integer = 0
            Dim index As Integer = 0
            Try
                For index = 0 To expressions.Length - 1
                    cancellation.ThrowIfCancellationRequested()
                    Dim found As Match = expressions(index).Match(candidateName)
                    If Not found.Success Then Continue For
                    If hits Is Nothing Then
                        hits = New List(Of RuleHit)(1)
                        offset = WindowsPaths.GetStandardPath(entry.FullName).Length - entry.Name.Length
                    End If
                    hits.Add(New RuleHit(rules(index), found, groupNumbers(index), offset, cancellation))
                Next
                cancellation.ThrowIfCancellationRequested()
                If hits IsNot Nothing Then matches.Add(New FileMatch(entry, hits, root))
            Catch ex As RegexMatchTimeoutException
                Throw New InvalidOperationException($"Rule #{rules(index).Number} timed out on ""{entry.FullName}"".", ex)
            Catch ex As Exception When IsFileAccessError(ex)
                issues.Add(New ScanIssue(entry.FullName, ex.Message))
            End Try
            scanned += 1
            If clock.ElapsedMilliseconds >= 125 OrElse scanned = candidates.Count Then
                If matching IsNot Nothing Then matching(scanned, candidates.Count, matches.Count)
                clock.Restart()
            End If
        Next
        cancellation.ThrowIfCancellationRequested()
        Return New ScanResult(WindowsPaths.GetStandardPath(root), scanned, matches, issues)
    End Function

    ''' <summary>Checks a directory and each ancestor for reparse points.</summary>
    ''' <param name="path">File-system path to process.</param>
    Friend Shared Sub EnsurePlainDirectoryPath(path As String)
        Dim directory As DirectoryInfo = New DirectoryInfo(path)
        While directory IsNot Nothing
            EnsurePlainDirectory(directory.FullName)
            directory = directory.Parent
        End While
    End Sub

    ''' <summary>Requires an existing directory that does not redirect to another location.</summary>
    ''' <param name="path">File-system path to process.</param>
    '''
    ''' <exception cref="IOException"></exception>
    Private Shared Sub EnsurePlainDirectory(path As String)
        Dim attributes As FileAttributes = File.GetAttributes(path)
        If (attributes And FileAttributes.Directory) = 0 Then
            Throw New IOException($"The path is not a directory. {path}")
        End If
        If (attributes And FileAttributes.ReparsePoint) <> 0 Then
            Throw New IOException($"The directory is a reparse point. {path}")
        End If
    End Sub

    ''' <summary>Identifies filesystem failures that can be reported per entry.</summary>
    ''' <param name="errorValue">Exception to classify.</param>
    ''' <returns>True for a recoverable file-system access failure.</returns>
    Friend Shared Function IsFileAccessError(errorValue As Exception) As Boolean
        Return TypeOf errorValue Is IOException OrElse TypeOf errorValue Is UnauthorizedAccessException OrElse
            TypeOf errorValue Is SecurityException
    End Function
End Class

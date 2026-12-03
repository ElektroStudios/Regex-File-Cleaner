Imports System.IO
Imports System.Threading

''' <summary>Validates the entire selection without writing to the destination.</summary>
Public NotInheritable Class TransferPlan
    ''' <summary>Captures the source metadata and intended target of one transfer step.</summary>
    Private NotInheritable Class Entry
        ''' <summary>Original absolute path in the transfer snapshot.</summary>
        Public Source As String
        ''' <summary>Enclosing copy step, or Nothing for an independently selected root.</summary>
        Public Parent As Entry
        ''' <summary>Number of immediate children required before a folder copy is complete.</summary>
        Public Children As Integer
        ''' <summary>Intended destination path for this entry.</summary>
        Public Target As String
        ''' <summary>Indicates a directory step, including an empty folder.</summary>
        Public Folder As Boolean
        ''' <summary>File size recorded during transfer planning, in bytes.</summary>
        Public Length As Long
        ''' <summary>Last write time recorded before the transfer.</summary>
        Public Modified As Date
        ''' <summary>Creation time recorded before the transfer.</summary>
        Public Created As Date
        ''' <summary>Last access time recorded before the transfer.</summary>
        Public Accessed As Date
        ''' <summary>File attribute flags captured during planning.</summary>
        Public Attributes As FileAttributes
        ''' <summary>Snapshot of the destination file to replace, if present.</summary>
        Public Existing As FileInfo

#Region " Constructors "

        ''' <summary>
        ''' Initializes a new instance of the <see cref="Entry"/> class.
        ''' </summary>
        Public Sub New()
        End Sub

#End Region

    End Class

    ''' <summary>Ordered directory and file steps for the entire selection.</summary>
    Private ReadOnly entries As New List(Of Entry)()
    ''' <summary>Absolute destination directory validated for this transfer.</summary>
    Private ReadOnly destination As String
    ''' <summary>Selected scan entries at the roots of the transfer.</summary>
    Private ReadOnly roots As IReadOnlyList(Of FileMatch)
    ''' <summary>Determines whether successfully transferred sources are removed.</summary>
    Private ReadOnly moving As Boolean
    ''' <summary>Count of destination files that already exist.</summary>
    Private replacements As Integer
    ''' <summary>Number of planned file transfers.</summary>
    Private files As Integer
    ''' <summary>Requests restoration of the recorded timestamps.</summary>
    Private keepDates As Boolean
    ''' <summary>Requests restoration of the original attribute flags.</summary>
    Private keepAttributes As Boolean
    ''' <summary>Input directory from which relative paths are calculated.</summary>
    Private ReadOnly sourceRoot As String
    ''' <summary>Canonical source directory used to detect aliases.</summary>
    Private resolvedOrigin As String
    ''' <summary>Canonical target directory used to detect aliases.</summary>
    Private resolvedDestination As String

    ''' <summary>Snapshots the selected roots, target folder and transfer policy.</summary>
    ''' <param name="items">Selected roots of the transfer.</param>
    ''' <param name="folder">Existing destination directory.</param>
    ''' <param name="move">Whether to remove transferred sources.</param>
    ''' <param name="dates">Whether to preserve source timestamps.</param>
    ''' <param name="attributes">Whether to preserve source file attributes.</param>
    Private Sub New(items As IReadOnlyList(Of FileMatch), folder As String, move As Boolean, dates As Boolean, attributes As Boolean)
        keepDates = dates
        keepAttributes = attributes
        sourceRoot = items(0).ScanRoot.TrimEnd(Path.DirectorySeparatorChar)
        roots = New List(Of FileMatch)(items).AsReadOnly()
        destination = folder
        moving = move
    End Sub

    ''' <summary>Gets the total number of transfer steps including directories.</summary>
    ''' <value>The total number of transfer steps including directories.</value>
    Public ReadOnly Property Count As Integer
        Get
            Return entries.Count
        End Get
    End Property

    ''' <summary>Gets the number of files in the prepared tree.</summary>
    ''' <value>The number of files in the prepared tree.</value>
    Public ReadOnly Property FileCount As Integer
        Get
            Return files
        End Get
    End Property

    ''' <summary>Gets the number of directories in the prepared tree.</summary>
    ''' <value>The number of directories in the prepared tree.</value>
    Public ReadOnly Property FolderCount As Integer
        Get
            Return entries.Count - files
        End Get
    End Property

    ''' <summary>Reuse the validated path snapshot. Metadata options never affect target names.</summary>
    ''' <param name="preserveAttributes">Whether to retain original file attributes.</param>
    ''' <param name="preserveDates">Whether to retain original timestamps.</param>
    ''' <returns>A plan retaining validated paths with the requested metadata policy.</returns>
    Public Function WithMetadata(preserveAttributes As Boolean, preserveDates As Boolean) As TransferPlan
        Dim result As TransferPlan = DirectCast(MemberwiseClone(), TransferPlan)
        result.keepAttributes = preserveAttributes
        result.keepDates = preserveDates
        Return result
    End Function

    ''' <summary>Gets the number of existing destination files affected by the plan.</summary>
    ''' <value>The number of existing destination files affected by the plan.</value>
    Public ReadOnly Property OverwriteCount As Integer
        Get
            Return replacements
        End Get
    End Property

    ''' <summary>Compares normalized paths at a directory boundary.</summary>
    ''' <param name="candidate">Normalized path to check for containment.</param>
    ''' <param name="parent">Directory against which containment is checked.</param>
    ''' <returns>True for the directory itself or a descendant at a separator boundary.</returns>
    Private Shared Function Within(candidate As String, parent As String) As Boolean
        Return candidate.Equals(parent, StringComparison.OrdinalIgnoreCase) OrElse
            candidate.StartsWith(parent.TrimEnd(Path.DirectorySeparatorChar) & Path.DirectorySeparatorChar, StringComparison.OrdinalIgnoreCase)
    End Function

    ''' <summary>Expands the selection and checks source identities, destination boundaries and collisions.</summary>
    ''' <param name="items">Selected roots of the transfer.</param>
    ''' <param name="folder">Existing destination directory.</param>
    ''' <param name="move">Whether to remove transferred sources.</param>
    ''' <param name="overwrite">Whether existing files may be replaced.</param>
    ''' <param name="token">Cancellation token for the operation.</param>
    ''' <param name="recreateStructure">Whether to retain the source root and relative directory structure.</param>
    ''' <param name="preserveAttributes">Whether to retain original file attributes.</param>
    ''' <param name="preserveDates">Whether to retain original timestamps.</param>
    ''' <returns>A validated plan that has not yet written to the destination.</returns>
    ''' <exception cref="ArgumentException">The selection is empty or the destination path is invalid.</exception>
    ''' <exception cref="System.IO.DirectoryNotFoundException">The requested destination does not exist.</exception>
    ''' <exception cref="System.IO.IOException">The selected items cannot be transferred to the requested location.</exception>
    ''' <exception cref="OperationCanceledException">Cancellation was requested during planning.</exception>
    Public Shared Function Prepare(items As IReadOnlyList(Of FileMatch), folder As String, move As Boolean,
                                   overwrite As Boolean, token As CancellationToken,
                                   Optional recreateStructure As Boolean = True, Optional preserveAttributes As Boolean = True,
                                   Optional preserveDates As Boolean = True) As TransferPlan
        token.ThrowIfCancellationRequested()
        If items.Count = 0 Then Throw New ArgumentException("Select at least one item.")
        If String.IsNullOrWhiteSpace(folder) Then Throw New ArgumentException("Choose a destination folder.")
        Dim value As String = Environment.ExpandEnvironmentVariables(folder.Trim())
        If Not Path.IsPathRooted(value) OrElse (Path.DirectorySeparatorChar = "\"c AndAlso Not WindowsPaths.IsPathFullyQualified(value)) Then
            Throw New ArgumentException("Enter an absolute destination path.")
        End If
        Dim dest As String = WindowsPaths.GetExtendedPath(Path.GetFullPath(value))
        If Path.DirectorySeparatorChar = "\"c AndAlso
            (dest.StartsWith("\\.\", StringComparison.Ordinal) OrElse WindowsPaths.GetStandardPath(dest).StartsWith("\\?\", StringComparison.Ordinal)) Then
            Throw New ArgumentException("Use a drive or UNC folder path.")
        End If
        If Not Directory.Exists(dest) Then Throw New DirectoryNotFoundException("Destination folder not found.")
        FileScanner.EnsurePlainDirectoryPath(dest)
        Dim plan As New TransferPlan(items, dest, move, preserveDates, preserveAttributes)
        plan.CheckSeparation()
        Dim prefix As String = plan.sourceRoot & Path.DirectorySeparatorChar
        Dim rootName As String = If(Path.GetPathRoot(prefix).Length = prefix.Length, "", Path.GetFileName(plan.sourceRoot))
        Dim names As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
        Dim work As New Queue(Of Entry)()
        For Each item As FileMatch In items
            token.ThrowIfCancellationRequested()
            RecyclePlan.VerifyMatch(item)
            If Not String.Equals(item.ScanRoot.TrimEnd(Path.DirectorySeparatorChar), plan.sourceRoot, StringComparison.OrdinalIgnoreCase) OrElse
                Not item.ExtendedPath.StartsWith(prefix, StringComparison.OrdinalIgnoreCase) Then
                Throw New IOException("All items must belong to the same input folder.")
            End If
            Dim relative As String = If(recreateStructure, Path.Combine(rootName, item.ExtendedPath.Substring(prefix.Length)), Path.GetFileName(item.ExtendedPath))
            Dim target As String = Path.Combine(dest, relative)
            Dim physical As String = plan.resolvedDestination & Path.DirectorySeparatorChar & relative
            If Within(target, plan.sourceRoot) OrElse Within(plan.sourceRoot, target) OrElse
               Within(physical, plan.resolvedOrigin) OrElse Within(plan.resolvedOrigin, physical) Then
                Throw New IOException("The output overlaps the input folder.")
            End If
            plan.CheckParents(target, False)
            If Not names.Add(target) Then Throw New IOException("Two selected items have the same destination name: " & Path.GetFileName(target))
            If Within(target, item.ExtendedPath) OrElse Within(item.ExtendedPath, target) Then
                Throw New IOException("Source and destination overlap. Choose another folder.")
            End If
            work.Enqueue(New Entry With {.Source = item.ExtendedPath, .Target = target})
        Next
        For Each item As FileMatch In items
            token.ThrowIfCancellationRequested()
            Dim ancestor As String = item.ExtendedPath
            While Not String.IsNullOrEmpty(ancestor)
                If names.Contains(ancestor) Then Throw New IOException("The destination overlaps a selected source.")
                ancestor = Path.GetDirectoryName(ancestor)
            End While
        Next
        While work.Count > 0
            token.ThrowIfCancellationRequested()
            Dim current As Entry = work.Dequeue()
            Dim attributes As FileAttributes = File.GetAttributes(current.Source)
            RejectLink(attributes)
            current.Folder = (attributes And FileAttributes.Directory) <> 0
            Dim targetAttributes As FileAttributes? = AttributesIfPresent(current.Target)
            If targetAttributes.HasValue Then
                RejectLink(targetAttributes.Value)
                If current.Folder <> ((targetAttributes.Value And FileAttributes.Directory) <> 0) Then Throw New IOException("File and folder names conflict: " & current.Target)
                If Not current.Folder Then
                    If Not overwrite Then Throw New IOException("A file already exists at " & current.Target & ". Choose a different destination or select Overwrite existing files.")
                    If (targetAttributes.Value And FileAttributes.ReadOnly) <> 0 Then Throw New IOException("Read-only destination: " & current.Target)
                    current.Existing = New FileInfo(current.Target)
                    current.Existing.Refresh()
                    plan.replacements += 1
                End If
            End If
            If current.Folder Then
                For Each child As String In Directory.EnumerateFileSystemEntries(current.Source)
                    token.ThrowIfCancellationRequested()
                    current.Children += 1
                    work.Enqueue(New Entry With {.Parent = current, .Source = child, .Target = Path.Combine(current.Target, Path.GetFileName(child))})
                Next
            Else
                Dim info As New FileInfo(current.Source)
                plan.files += 1
                current.Length = info.Length
                current.Modified = info.LastWriteTimeUtc
                current.Created = info.CreationTimeUtc
                current.Accessed = info.LastAccessTimeUtc
                current.Attributes = info.Attributes
            End If
            plan.entries.Add(current)
        End While
        Return plan
    End Function

    ''' <summary>Rejects overlapping source and destination trees after resolving directory aliases.</summary>
    '''
    ''' <exception cref="IOException"></exception>
    Private Sub CheckSeparation()
        FileScanner.EnsurePlainDirectoryPath(destination)
        Dim origin As String = DirectoryIdentity.Resolve(sourceRoot & Path.DirectorySeparatorChar)
        Dim output As String = DirectoryIdentity.Resolve(destination)
        If resolvedOrigin IsNot Nothing AndAlso (Not String.Equals(resolvedOrigin, origin, StringComparison.OrdinalIgnoreCase) OrElse
           Not String.Equals(resolvedDestination, output, StringComparison.OrdinalIgnoreCase)) Then
            Throw New IOException("A folder now resolves to a different location. Please review the transfer again.")
        End If
        resolvedOrigin = origin
        resolvedDestination = output
        If Within(destination, sourceRoot) OrElse Within(output, origin) Then
            Throw New IOException("Choose a destination outside the input folder.")
        End If
    End Sub

    ' Validate every existing component before creating a missing parent, including merged folders.
    ''' <summary>Checks each destination ancestor for redirects and optionally creates missing folders.</summary>
    ''' <param name="target">Destination path whose ancestors must be validated.</param>
    ''' <param name="create">Whether missing directories may be created.</param>
    '''
    ''' <exception cref="IOException"></exception>
    Private Sub CheckParents(target As String, create As Boolean)
        Dim base As String = destination.TrimEnd(Path.DirectorySeparatorChar) & Path.DirectorySeparatorChar
        If Not target.StartsWith(base, StringComparison.OrdinalIgnoreCase) Then Throw New IOException("Invalid destination path.")
        Dim start As Integer = base.Length
        Do
            Dim pos As Integer = target.IndexOf(Path.DirectorySeparatorChar, start)
            If pos < 0 Then Exit Do
            Dim parent As String = target.Substring(0, pos)
            Dim flags As FileAttributes? = AttributesIfPresent(parent)
            If Not flags.HasValue Then
                If Not create Then Exit Do
                Directory.CreateDirectory(parent)
                flags = File.GetAttributes(parent)
            End If
            RejectLink(flags.Value)
            If (flags.Value And FileAttributes.Directory) = 0 Then Throw New IOException("A file blocks the destination folder: " & parent)
            start = pos + 1
        Loop
    End Sub

    ''' <summary>Restores the selected timestamps and file attributes on the transferred item.</summary>
    ''' <param name="item">Snapshot of the entry being processed.</param>
    Private Sub ApplyMetadata(item As Entry)
        Const basic As FileAttributes = FileAttributes.ReadOnly Or FileAttributes.Hidden Or FileAttributes.System Or
            FileAttributes.Archive Or FileAttributes.NotContentIndexed Or FileAttributes.Temporary
        Dim attributes As FileAttributes = File.GetAttributes(item.Target)
        RejectLink(attributes)
        Dim desired As FileAttributes = If(keepAttributes, item.Attributes And basic, FileAttributes.Normal)
        If desired = 0 Then desired = FileAttributes.Normal
        If (attributes And FileAttributes.ReadOnly) <> 0 Then File.SetAttributes(item.Target, FileAttributes.Normal)
        Try
            Dim stamp As Date = Date.UtcNow
            If Path.DirectorySeparatorChar = "\"c Then File.SetCreationTimeUtc(item.Target, If(keepDates, item.Created, stamp))
            File.SetLastWriteTimeUtc(item.Target, If(keepDates, item.Modified, stamp))
            File.SetLastAccessTimeUtc(item.Target, If(keepDates, item.Accessed, stamp))
        Finally
            File.SetAttributes(item.Target, desired)
        End Try
    End Sub

    ''' <summary>Reads attributes while distinguishing a missing path from an access failure.</summary>
    ''' <param name="value">Path whose attributes are requested.</param>
    ''' <returns>The current attributes, or Nothing if the path does not exist.</returns>
    Private Shared Function AttributesIfPresent(value As String) As FileAttributes?
        Try
            Return File.GetAttributes(value)
        Catch ex As FileNotFoundException
            Return Nothing
        Catch ex As DirectoryNotFoundException
            Return Nothing
        End Try
    End Function

    ''' <summary>Refuses traversal through a reparse point.</summary>
    ''' <param name="attributes">File attribute flags to inspect.</param>
    '''
    ''' <exception cref="IOException"></exception>
    Private Shared Sub RejectLink(attributes As FileAttributes)
        If (attributes And FileAttributes.ReparsePoint) <> 0 Then Throw New IOException("Symbolic links and junctions cannot be transferred.")
    End Sub

    ''' <summary>Compares the current source with the metadata recorded during planning.</summary>
    ''' <param name="item">Snapshot of the entry being processed.</param>
    '''
    ''' <exception cref="IOException"></exception>
    Private Shared Sub VerifySource(item As Entry)
        FileScanner.EnsurePlainDirectoryPath(Path.GetDirectoryName(item.Source))
        RejectLink(File.GetAttributes(item.Source))
        Dim info As New FileInfo(item.Source)
        If info.Length <> item.Length OrElse info.LastWriteTimeUtc <> item.Modified OrElse info.CreationTimeUtc <> item.Created Then
            Throw New IOException("Source changed after confirmation: " & item.Source)
        End If
    End Sub

    ''' <summary>Publish only complete copies. Never remove an existing destination before a successful replacement.</summary>
    ''' <param name="item">Snapshot of the entry being processed.</param>
    ''' <param name="token">Cancellation token for the operation.</param>
    ''' <param name="committed">Reports a move as soon as the source path has ceased to exist.</param>
    ''' <exception cref="IOException">The source or destination changed during transfer.</exception>
    Private Sub TransferFile(item As Entry, token As CancellationToken, committed As Action(Of String))
        VerifySource(item)
        If moving AndAlso item.Existing Is Nothing Then
            File.Move(item.Source, item.Target)
            committed?.Invoke(item.Source)
            ApplyMetadata(item)
            Return
        End If
        Dim staging As String = Path.Combine(Path.GetDirectoryName(item.Target), Guid.NewGuid().ToString("N") & ".tmp")
        Dim owned As Boolean = False
        Try
            Using reservation As New FileStream(staging, FileMode.CreateNew, FileAccess.Write, FileShare.None)
                owned = True
            End Using
            File.Copy(item.Source, staging, True)
            token.ThrowIfCancellationRequested()
            VerifySource(item)
            FileScanner.EnsurePlainDirectoryPath(Path.GetDirectoryName(item.Target))
            If item.Existing Is Nothing Then
                File.Move(staging, item.Target)
            Else
                Dim before As FileInfo = item.Existing
                Dim now As New FileInfo(item.Target)
                RejectLink(now.Attributes)
                If before.Length <> now.Length OrElse before.LastWriteTimeUtc <> now.LastWriteTimeUtc OrElse before.CreationTimeUtc <> now.CreationTimeUtc Then
                    Throw New IOException("Destination changed after confirmation: " & item.Target)
                End If
                File.Replace(staging, item.Target, Nothing)
            End If
            owned = False
            ApplyMetadata(item)
            If moving Then
                VerifySource(item)
                File.Delete(item.Source)
                committed?.Invoke(item.Source)
            End If
        Finally
            If owned AndAlso File.Exists(staging) Then
                File.SetAttributes(staging, FileAttributes.Normal)
                File.Delete(staging)
            End If
        End Try
    End Sub

    ''' <summary>Applies the prepared transfers and reports completed steps.</summary>
    ''' <param name="token">Cancellation token for the operation.</param>
    ''' <param name="progress">Optional callback reporting completed work.</param>
    ''' <param name="committed">Reports each completed source path, including folders only after all their contents.</param>
    Public Sub Execute(token As CancellationToken, Optional progress As Action(Of Integer) = Nothing,
                       Optional committed As Action(Of String) = Nothing)
        token.ThrowIfCancellationRequested()
        CheckSeparation()
        For Each item As FileMatch In roots
            token.ThrowIfCancellationRequested()
            RecyclePlan.VerifyMatch(item)
        Next
        Dim done As Integer = 0
        Dim directories As New Stack(Of String)()
        Dim remaining As New Dictionary(Of Entry, Integer)()
        For Each item As Entry In entries
            token.ThrowIfCancellationRequested()
            FileScanner.EnsurePlainDirectoryPath(destination)
            CheckParents(item.Target, True)
            If item.Folder Then
                FileScanner.EnsurePlainDirectoryPath(item.Source)
                Directory.CreateDirectory(item.Target)
                FileScanner.EnsurePlainDirectoryPath(item.Target)
                If moving Then directories.Push(item.Source)
            Else
                TransferFile(item, token, committed)
            End If
            If Not moving AndAlso committed IsNot Nothing Then
                If item.Children > 0 Then
                    remaining.Add(item, item.Children)
                Else
                    ' Parents are visited first. Complete them only when their last child succeeds.
                    Dim finished As Entry = item
                    Do
                        committed(finished.Source)
                        finished = finished.Parent
                        If finished Is Nothing Then Exit Do
                        remaining(finished) -= 1
                        If remaining(finished) > 0 Then Exit Do
                        remaining.Remove(finished)
                    Loop
                End If
            End If
            done += 1
            If progress IsNot Nothing Then progress(done)
        Next
        While directories.Count > 0
            token.ThrowIfCancellationRequested()
            Dim folder As String = directories.Pop()
            FileScanner.EnsurePlainDirectoryPath(folder)
            Directory.Delete(folder, False)
            committed?.Invoke(folder)
        End While
    End Sub
End Class

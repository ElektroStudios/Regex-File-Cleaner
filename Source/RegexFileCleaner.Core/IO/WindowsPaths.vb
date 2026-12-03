Imports System.IO
Imports System.Security
Imports System.Diagnostics

''' <summary>Converts between display paths and extended Windows file-system paths.</summary>
Public NotInheritable Class WindowsPaths
    ''' <summary>Prefix for an extended local Windows path.</summary>
    Private Const ExtendedPathPrefix As String = "\\?\"
    ''' <summary>Prefix for an extended network path.</summary>
    Private Const ExtendedUncPathPrefix As String = "\\?\UNC\"
    ''' <summary>Prefix for a Windows device path.</summary>
    Private Const DevicePathPrefix As String = "\\.\"

    ''' <summary>Prevents instantiation of the path conversion utility.</summary>
    Private Sub New()
    End Sub

    ''' <summary>Removes extended-path prefixes from file-system diagnostics.</summary>
    ''' <param name="message">Message text to display.</param>
    ''' <returns>The diagnostic formatted for display.</returns>
    Public Shared Function DisplayMessage(message As String) As String
        Return message.Replace(ExtendedUncPathPrefix, "\\").Replace("\\?\unc\", "\\").Replace(ExtendedPathPrefix, "").Replace(DevicePathPrefix, "")
    End Function

#Region " Public Methods "

    ''' <summary>
    ''' Converts a standard file-system path into an extended-length path (prefixed with <c>\\?\</c>).
    ''' <para></para>
    ''' Useful for bypassing the traditional 260-character <c>MAX_PATH</c> limitation in Windows APIs.
    ''' </summary>
    '''
    ''' <remarks>
    ''' The <c>\\?\</c> prefix tells Windows to skip path normalization and pass the string verbatim to the file system.
    ''' For that reason, the path is fully normalized before adding the prefix:
    ''' forward slashes are converted to backslashes, duplicated separators are collapsed,
    ''' <c>.</c> and <c>..</c> segments are evaluated, and trailing periods and spaces are trimmed,
    ''' exactly as Windows would do for a standard path.
    ''' <para></para>
    ''' Relative paths, drive-relative paths (<c>C:File.txt</c>) and root-relative paths (<c>\Folder\File.txt</c>)
    ''' depend on the current directory, so they cannot be converted and are returned unchanged.
    ''' </remarks>
    '''
    ''' <param name="standardPath">
    ''' The standard file-system path to be converted (e.g., "C:\Folder\File.txt" or "\\Server\Share").
    ''' </param>
    '''
    ''' <returns>
    ''' The extended-length path string (e.g., "<c>\\?\C:\Folder\File.txt</c>" or "<c>\\?\UNC\Server\Share</c>"),
    ''' or the original <paramref name="standardPath"/> if it is empty, a relative path, already extended,
    ''' a device namespace path, or a malformed path that cannot be normalized
    ''' (in that case, the subsequent I/O operation is the one that reports the failure).
    ''' </returns>
    <DebuggerStepThrough>
    Public Shared Function GetExtendedPath(standardPath As String) As String

        If String.IsNullOrWhiteSpace(standardPath) Then
            Return standardPath
        End If

        ' Already an extended path (\\?\), or a device namespace path (\\.\): return as-is.
        ' Note: an extended path is literal by definition, so it must never be modified.
        If standardPath.StartsWith(ExtendedPathPrefix, StringComparison.Ordinal) OrElse
           standardPath.StartsWith(DevicePathPrefix, StringComparison.Ordinal) Then

            Return standardPath
        End If

        ' Relative paths (including drive-relative "C:File.txt" and root-relative "\Folder") cannot be converted.
        If Not IsPathFullyQualified(standardPath) Then
            Return standardPath
        End If

        ' Normalize the path exactly as Windows would do (GetFullPathName),
        ' because the "\\?\" prefix disables any normalization done by the Windows APIs.
        Dim fullPath As String
        Try
            fullPath = Path.GetFullPath(standardPath)

        Catch ex As Exception When TypeOf ex Is ArgumentException OrElse
                                   TypeOf ex Is NotSupportedException OrElse
                                   TypeOf ex Is PathTooLongException OrElse
                                   TypeOf ex Is SecurityException
            ' Malformed path (or legacy .NET Framework path handling, which does not support "\\?\" paths anyway):
            ' return it unchanged so the subsequent I/O operation reports the failure to the caller.
            Return standardPath

        End Try

        ' Handle UNC paths: "\\Server\Share" -> "\\?\UNC\Server\Share"
        If fullPath.StartsWith("\\", StringComparison.Ordinal) Then
            Return $"{ExtendedUncPathPrefix}{fullPath.Substring(2)}"
        End If

        ' Handle fully qualified local paths: "C:\Folder" -> "\\?\C:\Folder"
        Return $"{ExtendedPathPrefix}{fullPath}"
    End Function

    ''' <summary>
    ''' Converts an extended-length path (prefixed with <c>\\?\</c>) into a standard file-system path.
    ''' <para></para>
    ''' Useful for UI display, logging, or interoperability with legacy (old) Win32/Shell components.
    ''' </summary>
    '''
    ''' <remarks>
    ''' Only extended paths that have a standard equivalent are converted: drive paths (<c>\\?\C:\...</c>)
    ''' and UNC paths (<c>\\?\UNC\Server\Share...</c>).
    ''' Other extended paths, such as volume GUID paths (<c>\\?\Volume{GUID}\...</c>) or
    ''' <c>\\?\GLOBALROOT\...</c> paths, have no standard equivalent and are returned unchanged.
    ''' </remarks>
    '''
    ''' <param name="extendedPath">
    ''' The extended-length path to be converted (e.g., "<c>\\?\C:\Folder\File.txt</c>" or "<c>\\?\UNC\Server\Share</c>").
    ''' </param>
    '''
    ''' <returns>
    ''' The standard file-system path string without the extended prefix (e.g., "<c>C:\Folder\File.txt</c>" or "<c>\\Server\Share</c>"),
    ''' or the original <paramref name="extendedPath"/> if it is empty, null, does not contain an extended prefix,
    ''' or has no standard equivalent.
    ''' </returns>
    <DebuggerStepThrough>
    Public Shared Function GetStandardPath(extendedPath As String) As String

        If String.IsNullOrWhiteSpace(extendedPath) Then
            Return extendedPath
        End If

        ' Revert extended UNC paths: "\\?\UNC\Server\Share" -> "\\Server\Share"
        If extendedPath.StartsWith(ExtendedUncPathPrefix, StringComparison.OrdinalIgnoreCase) Then
            Dim uncCore As String = extendedPath.Substring(ExtendedUncPathPrefix.Length)
            Dim ordinaryUncPath As String = $"\\{uncCore}"
            Return If(IsPathFullyQualified(ordinaryUncPath), ordinaryUncPath, extendedPath)
        End If

        ' Revert extended drive paths: "\\?\C:\Folder" -> "C:\Folder"
        If extendedPath.StartsWith(ExtendedPathPrefix, StringComparison.Ordinal) Then
            Dim localCore As String = extendedPath.Substring(ExtendedPathPrefix.Length)

            ' Only "X:\..." has a standard equivalent.
            ' "Volume{GUID}\..." or "GLOBALROOT\..." would become invalid relative paths,
            ' and "X:" alone would become a drive-relative path (current directory of drive X).
            If IsDriveRootedPath(localCore) Then
                Return localCore
            End If
        End If

        Return extendedPath
    End Function

#End Region

#Region " Private Methods "

    ''' <summary>
    ''' Determines whether the specified path is fully qualified,
    ''' that is, a drive-rooted path (<c>C:\Folder</c>) or a UNC path (<c>\\Server\Share</c>),
    ''' accepting forward slashes as directory separators.
    ''' </summary>
    '''
    ''' <param name="value">
    ''' The path to evaluate.
    ''' </param>
    '''
    ''' <returns>
    ''' <see langword="True"/> if the path is fully qualified; otherwise, <see langword="False"/>.
    ''' </returns>
    <DebuggerStepThrough>
    Friend Shared Function IsPathFullyQualified(value As String) As Boolean

        ' UNC path: "\\Server\Share" (or "//Server/Share").
        If value.Length >= 2 AndAlso IsDirectorySeparator(value.Chars(0)) AndAlso IsDirectorySeparator(value.Chars(1)) Then
            Dim separators As Char() = {"\"c, "/"c}
            Dim serverEnd As Integer = value.IndexOfAny(separators, 2)
            If serverEnd <= 2 OrElse serverEnd >= value.Length - 1 Then Return False
            Dim shareEnd As Integer = value.IndexOfAny(separators, serverEnd + 1)
            Return shareEnd = -1 OrElse shareEnd > serverEnd + 1
        End If

        ' Drive-rooted path: "C:\Folder" (or "C:/Folder").
        Return IsDriveRootedPath(value)
    End Function

    ''' <summary>
    ''' Determines whether the specified path starts with a drive letter, a volume separator and a directory separator
    ''' (e.g. <c>C:\</c> or <c>C:/</c>).
    ''' </summary>
    '''
    ''' <param name="value">
    ''' The path to evaluate.
    ''' </param>
    '''
    ''' <returns>
    ''' <see langword="True"/> if the path is drive-rooted; otherwise, <see langword="False"/>.
    ''' </returns>
    <DebuggerStepThrough>
    Private Shared Function IsDriveRootedPath(value As String) As Boolean

        If value.Length < 3 Then
            Return False
        End If

        Dim driveLetter As Char = value.Chars(0)
        Dim isAsciiLetter As Boolean = (driveLetter >= "A"c AndAlso driveLetter <= "Z"c) OrElse
                                       (driveLetter >= "a"c AndAlso driveLetter <= "z"c)

        Return isAsciiLetter AndAlso value.Chars(1) = ":"c AndAlso IsDirectorySeparator(value.Chars(2))
    End Function

    ''' <summary>
    ''' Determines whether the specified character is a directory separator (<c>\</c> or <c>/</c>).
    ''' </summary>
    '''
    ''' <param name="c">
    ''' The character to evaluate.
    ''' </param>
    '''
    ''' <returns>
    ''' <see langword="True"/> if the character is a directory separator; otherwise, <see langword="False"/>.
    ''' </returns>
    <DebuggerStepThrough>
    Private Shared Function IsDirectorySeparator(c As Char) As Boolean

        Return c = "\"c OrElse c = "/"c
    End Function

#End Region
End Class

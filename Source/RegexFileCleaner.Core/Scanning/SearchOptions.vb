Imports System.IO

''' <summary>Immutable filters captured at the start of a search.</summary>
Public NotInheritable Class SearchOptions
    ''' <summary>Accepted extensions including their leading dots, compared without case.</summary>
    Private ReadOnly suffixes As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
    ''' <summary>Gets whether the scan includes subdirectories.</summary>
    ''' <value>True to include descendants of the input directory.</value>
    Public ReadOnly Property Recursive As Boolean
    ''' <summary>Gets whether the scan matches directory names.</summary>
    ''' <value>True to match directory names instead of file names.</value>
    Public ReadOnly Property Folders As Boolean

    ''' <summary>Gets whether the expression sees the complete file name.</summary>
    ''' <value>True to keep the suffix in the name tested against each expression.</value>
    Public ReadOnly Property IncludeExtensions As Boolean

    ''' <summary>Chooses which portion of a leaf name is passed to the regex engine.</summary>
    ''' <param name="name">Name of the file or directory without its parent.</param>
    ''' <returns>The name supplied to the regex engine, with the final extension removed when appropriate.</returns>
    Public Function MatchName(name As String) As String
        If Folders OrElse IncludeExtensions Then Return name
        Dim suffix As String = Path.GetExtension(name)
        Return If(suffix.Length = 0 OrElse suffix.Length = name.Length, name, name.Substring(0, name.Length - suffix.Length))
    End Function

    ''' <summary>Parses and validates the extension filter for the selected search mode.</summary>
    ''' <param name="recursive">Whether to visit descendant directories.</param>
    ''' <param name="folders">Whether to search for directories rather than files.</param>
    ''' <param name="extensions">Semicolon-separated extension filter or wildcard.</param>
    ''' <param name="includeExtensions">Whether regex matching includes the file extension.</param>
    ''' <exception cref="ArgumentException">The file filter is empty, malformed or mixes wildcard and explicit extensions.</exception>
    Public Sub New(recursive As Boolean, folders As Boolean, extensions As String, Optional includeExtensions As Boolean = True)
        Me.IncludeExtensions = includeExtensions
        Me.Recursive = recursive
        Me.Folders = folders
        If folders Then Return
        If String.IsNullOrWhiteSpace(extensions) Then Throw New ArgumentException("Enter file extensions or use * for all files.")
        Dim all As Boolean = False
        For Each token As String In extensions.Split(";"c)
            Dim value As String = token.Trim()
            If value.Length = 0 Then Throw New ArgumentException("Empty extension. Enter one extension between each pair of semicolons.")
            If value = "*" OrElse value = "*.*" Then
                all = True
                Continue For
            End If
            If value.StartsWith("*.", StringComparison.Ordinal) Then value = value.Substring(1)
            If Not value.StartsWith(".", StringComparison.Ordinal) Then value = "." & value
            If value.Length = 1 OrElse value.Any(AddressOf Char.IsWhiteSpace) OrElse value.IndexOfAny("\/:*?""<>| ,".ToCharArray()) >= 0 OrElse
               value.IndexOf("."c, 1) >= 0 Then
                Throw New ArgumentException($"Invalid extension '{token}'. Use a list such as mp3; flac; wav.")
            End If
            suffixes.Add(value)
        Next
        If (all AndAlso suffixes.Count > 0) OrElse (Not all AndAlso suffixes.Count = 0) Then
            Throw New ArgumentException("Use * for all files or specify extensions separated by semicolons.")
        End If
    End Sub

    ''' <summary>Checks entry type and extension before running any expressions.</summary>
    ''' <param name="name">Name of the file or directory without its parent.</param>
    ''' <param name="isFolder">Whether the entry is a directory.</param>
    ''' <returns>True if the entry type and extension satisfy the search filters.</returns>
    Public Function Includes(name As String, isFolder As Boolean) As Boolean
        Return isFolder = Folders AndAlso (Folders OrElse suffixes.Count = 0 OrElse suffixes.Contains(Path.GetExtension(name)))
    End Function
End Class

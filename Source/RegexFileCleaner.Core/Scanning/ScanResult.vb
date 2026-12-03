Imports System.IO
Imports System.Text.RegularExpressions

''' <summary>Contains the results of a read-only scan.</summary>
Public NotInheritable Class ScanResult
    ''' <summary>Records the scan totals, matches and skipped entries.</summary>
    ''' <param name="rootPath">Input directory to enumerate.</param>
    ''' <param name="scanned">Number of inspected entries.</param>
    ''' <param name="matches">Matches in their original scan order.</param>
    ''' <param name="issues">Skipped entries recorded during the scan.</param>
    Friend Sub New(rootPath As String, scanned As Integer, matches As List(Of FileMatch), issues As List(Of ScanIssue))
        Me.RootPath = rootPath
        Me.Scanned = scanned
        Me.Matches = matches.AsReadOnly()
        Me.Issues = issues.AsReadOnly()
    End Sub

    ''' <summary>Gets the normalized scan root.</summary>
    ''' <value>The root directory of the search.</value>
    Public ReadOnly Property RootPath As String

    ''' <summary>Gets the number of names evaluated.</summary>
    ''' <value>The number of entries inspected.</value>
    Public ReadOnly Property Scanned As Integer

    ''' <summary>Gets the matching files in scan order.</summary>
    ''' <value>The ordered matches in the scan snapshot.</value>
    Public ReadOnly Property Matches As IReadOnlyList(Of FileMatch)

    ''' <summary>Gets the entries skipped during the scan.</summary>
    ''' <value>The paths skipped during enumeration or matching.</value>
    Public ReadOnly Property Issues As IReadOnlyList(Of ScanIssue)
End Class

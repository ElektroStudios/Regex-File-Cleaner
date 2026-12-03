Imports System.IO
Imports System.Text.RegularExpressions

''' <summary>Describes a file or folder the scan could not inspect.</summary>
Public NotInheritable Class ScanIssue
    ''' <summary>Creates a scan issue for the given path.</summary>
    ''' <param name="path">File-system path to process.</param>
    ''' <param name="detail">Diagnostic text associated with the item.</param>
    Friend Sub New(path As String, detail As String)
        Me.Path = WindowsPaths.GetStandardPath(path)
        Me.Detail = WindowsPaths.DisplayMessage(detail)
    End Sub

    ''' <summary>Gets the affected path.</summary>
    ''' <value>The affected file or folder path.</value>
    Public ReadOnly Property Path As String

    ''' <summary>Gets the reason the entry was skipped.</summary>
    ''' <value>The diagnostic text for this entry.</value>
    Public ReadOnly Property Detail As String
End Class

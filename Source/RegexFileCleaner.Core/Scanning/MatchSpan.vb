Imports System.IO
Imports System.Text.RegularExpressions

''' <summary>Stores UTF-16 capture offsets in the displayed path without retaining the regex engine.</summary>
Public Structure MatchSpan
    ''' <summary>Zero-based UTF-16 offset of the capture in the displayed path.</summary>
    Public ReadOnly Start As Integer
    ''' <summary>Number of UTF-16 code units in the capture.</summary>
    Public ReadOnly Length As Integer
    ''' <summary>Regex group ordinal used to select the highlight style.</summary>
    Public ReadOnly GroupIndex As Integer

    ''' <summary>Records a capture offset, length and owning group.</summary>
    ''' <param name="position">Zero-based UTF-16 position within the displayed path.</param>
    ''' <param name="count">Length of the capture in UTF-16 code units.</param>
    ''' <param name="group">Zero-based capture group ordinal.</param>
    Friend Sub New(position As Integer, count As Integer, group As Integer)
        Start = position
        Length = count
        GroupIndex = group
    End Sub
End Structure

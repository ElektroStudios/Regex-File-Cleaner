Imports System.IO
Imports System.Text.RegularExpressions

''' <summary>Identifies a selected expression by its one-based position in the rule list.</summary>
Public NotInheritable Class RegexRule
    ''' <summary>Creates a rule with its original position.</summary>
    ''' <param name="number">One-based rule position.</param>
    ''' <param name="pattern">Regular expression as entered by the user.</param>
    Public Sub New(number As Integer, pattern As String)
        Me.Number = number
        Me.Pattern = pattern
    End Sub

    ''' <summary>Gets the position shown in the rule list.</summary>
    ''' <value>The one-based rule position.</value>
    Public ReadOnly Property Number As Integer

    ''' <summary>Gets the expression exactly as entered.</summary>
    ''' <value>The unmodified regular expression.</value>
    Public ReadOnly Property Pattern As String
End Class

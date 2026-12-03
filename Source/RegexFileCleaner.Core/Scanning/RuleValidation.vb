''' <summary>Validates regex syntax and reports duplicate source line numbers.</summary>
Public NotInheritable Class RuleValidation
    ''' <summary>Tracks expressions already validated to identify duplicates.</summary>
    Private ReadOnly seen As New Dictionary(Of String, Integer)(StringComparer.Ordinal)

#Region " Constructors "

    ''' <summary>
    ''' Initializes a new instance of the <see cref="RuleValidation"/> class.
    ''' </summary>
    Public Sub New()
    End Sub

#End Region

    ''' <summary>Checks pattern syntax and uniqueness before recording its source line.</summary>
    ''' <param name="pattern">Regular expression as entered by the user.</param>
    ''' <param name="line">One-based source line of the expression.</param>
    ''' <exception cref="ArgumentException">The expression is empty, invalid or already registered.</exception>
    Public Sub Add(pattern As String, line As Integer)
        Dim first As Integer
        If pattern IsNot Nothing AndAlso seen.TryGetValue(pattern, first) Then
            Throw New ArgumentException($"Duplicate of line {first}.")
        End If
        FileScanner.CreateRegex(New RegexRule(line, pattern))
        seen.Add(pattern, line)
    End Sub
End Class

Imports System.Text.RegularExpressions
Imports System.Threading

''' <summary>Stores all occurrences of one rule without retaining a Regex or Match object.</summary>
Public NotInheritable Class RuleHit
    ''' <summary>Gets the immutable rule shared by all items from this search.</summary>
    ''' <value>The original number and expression, independent of later edits.</value>
    Public ReadOnly Property Rule As RegexRule

    ''' <summary>Gets the captures of every participating group, including repeated captures.</summary>
    ''' <value>UTF-16 spans in the displayed absolute path, in match, group and capture order.</value>
    Public ReadOnly Property Captures As IReadOnlyList(Of MatchSpan)

    ''' <summary>Copies group coordinates while the regex engine's result is available.</summary>
    ''' <param name="source">Rule that produced the match.</param>
    ''' <param name="found">First match in the candidate name.</param>
    ''' <param name="numbers">Actual .NET group numbers, including sparse explicit numbers.</param>
    ''' <param name="offset">Start of the leaf name in the display path.</param>
    ''' <param name="token">Cancellation signal for large capture collections.</param>
    Friend Sub New(source As RegexRule, found As Match, numbers As Integer(), offset As Integer, token As CancellationToken)
        Rule = source
        Dim spans As New List(Of MatchSpan)()
        ' NextMatch advances correctly after zero-width assertions and keeps the regex timeout.
        While found.Success
            For Each number As Integer In numbers
                token.ThrowIfCancellationRequested()
                For Each part As Capture In found.Groups(number).Captures
                    token.ThrowIfCancellationRequested()
                    spans.Add(New MatchSpan(offset + part.Index, part.Length, number))
                Next
            Next
            token.ThrowIfCancellationRequested()
            found = found.NextMatch()
        End While
        Captures = spans.AsReadOnly()
    End Sub
End Class

Imports System.Diagnostics
Imports System.IO
Imports System.Threading

''' <summary>Contains outcomes in the order of the confirmed scan matches.</summary>
Public NotInheritable Class RecycleReport
    ''' <summary>Creates the report, including partial results after cancellation.</summary>
    ''' <param name="results">Completed removal outcomes in attempt order.</param>
    ''' <param name="cancelled">Whether cancellation interrupted processing.</param>
    Friend Sub New(results As List(Of RemovalResult), cancelled As Boolean)
        Me.Results = results.AsReadOnly()
        Me.Cancelled = cancelled
    End Sub

    ''' <summary>Gets one outcome for each completed attempt.</summary>
    ''' <value>The outcomes recorded before completion or cancellation.</value>
    Public ReadOnly Property Results As IReadOnlyList(Of RemovalResult)

    ''' <summary>Indicates whether work stopped after a cancellation request.</summary>
    ''' <value>True if cancellation interrupted the operation.</value>
    Public ReadOnly Property Cancelled As Boolean
End Class

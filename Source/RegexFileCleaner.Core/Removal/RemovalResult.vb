Imports System.Diagnostics
Imports System.IO
Imports System.Threading

''' <summary>Records what happened to one matching file.</summary>
Public NotInheritable Class RemovalResult
    ''' <summary>Records a successful disposition or the reason for failure.</summary>
    ''' <param name="disposition">Verified outcome of the removal attempt.</param>
    ''' <param name="detail">Diagnostic text associated with the item.</param>
    Friend Sub New(disposition As RemovalDisposition?, detail As String)
        Me.Disposition = disposition
        Me.Detail = detail
    End Sub

    ''' <summary>Gets the verified disposition if the file was removed.</summary>
    ''' <value>The confirmed removal outcome, or Nothing on failure.</value>
    Public ReadOnly Property Disposition As RemovalDisposition?

    ''' <summary>Gets the error or skip reason, if any.</summary>
    ''' <value>The diagnostic text for this entry.</value>
    Public ReadOnly Property Detail As String
End Class

Imports System.Diagnostics
Imports System.IO
Imports System.Threading

''' <summary>Identifies how Windows removed a file.</summary>
Public Enum RemovalDisposition
    ''' <summary>The shell confirmed recycling the item.</summary>
    Recycled
    ''' <summary>The item was permanently removed.</summary>
    Deleted
End Enum

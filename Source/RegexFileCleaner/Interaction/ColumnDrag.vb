Namespace Global.RegexFileCleaner.Interaction
    ''' <summary>Calculates the drag from a fixed origin to avoid accumulating scroll deltas.</summary>
    Friend NotInheritable Class ColumnDrag
        ''' <summary>Screen coordinate where the divider drag started.</summary>
        Private ReadOnly pointer As Integer
        ''' <summary>Column width at the start of the drag.</summary>
        Private ReadOnly originalWidth As Integer
        ''' <summary>Horizontal offset captured at the start of the drag.</summary>
        Private ReadOnly scroll As Integer
        ''' <summary>Original right edge of the dragged column.</summary>
        Private ReadOnly edge As Integer

        ''' <summary>Captures the original pointer, column and viewport geometry.</summary>
        ''' <param name="screenX">Horizontal pointer position in screen pixels.</param>
        ''' <param name="width">Original column width in pixels.</param>
        ''' <param name="offset">Initial horizontal scroll offset in pixels.</param>
        ''' <param name="right">Initial right edge of the column in client coordinates.</param>
        Friend Sub New(screenX As Integer, width As Integer, offset As Integer, right As Integer)
            pointer = screenX
            originalWidth = width
            scroll = offset
            edge = right
        End Sub

        ''' <summary>Recalculates drag geometry from the original pointer and scroll positions.</summary>
        ''' <param name="screenX">Horizontal pointer position in screen pixels.</param>
        ''' <param name="minimum">Smallest width that fits the complete header.</param>
        ''' <param name="viewport">Visible viewport width in pixels.</param>
        ''' <returns>The column width and horizontal offset calculated from the initial drag position.</returns>
        Friend Function At(screenX As Integer, minimum As Integer, viewport As Integer) As (Width As Integer, Offset As Integer)
            Dim target As Integer = Math.Max(minimum, Math.Min(65536, originalWidth + screenX - pointer))
            Dim right As Integer = edge + target - originalWidth
            Dim limit As Integer = Math.Max(5, viewport - 5)
            Dim desired As Integer = scroll + Math.Max(0, right - limit) + Math.Min(0, right - 5)
            Return (target, Math.Max(0, desired))
        End Function
    End Class
End Namespace

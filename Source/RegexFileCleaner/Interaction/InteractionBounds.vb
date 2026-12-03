Namespace Global.RegexFileCleaner.Interaction
    ''' <summary>Limits navigation to available command indices.</summary>
    Friend Module InteractionBounds
        ''' <summary>Applies a bounded wheel step to the current action.</summary>
        ''' <param name="current">Current zero-based action index.</param>
        ''' <param name="steps">Signed number of wheel steps.</param>
        ''' <param name="count">Number of entries under consideration.</param>
        ''' <returns>The new action index clamped to the available commands.</returns>
        ''' <exception cref="ArgumentOutOfRangeException">The menu has no available actions.</exception>
        Friend Function ActionIndex(current As Integer, steps As Integer, count As Integer) As Integer
            If count <= 0 Then Throw New ArgumentOutOfRangeException(NameOf(count))
            Return CInt(Math.Min(count - 1L, Math.Max(0L, CLng(current) + steps)))
        End Function
    End Module
End Namespace

Namespace Global.RegexFileCleaner.Interaction
    ''' <summary>Handles cursor queries over disabled command buttons.</summary>
    Friend Module DisabledCursor
        ''' <summary>Processes the incoming mouse or cursor message.</summary>
        ''' <param name="host">Parent control receiving the cursor query.</param>
        ''' <param name="m">Native message and its result.</param>
        ''' <returns>True when the message has been handled.</returns>
        Friend Function Handle(host As Control, ByRef m As Message) As Boolean
            If m.Msg <> &H20 OrElse Not host.IsHandleCreated Then Return False
            Dim target As Control = host.GetChildAtPoint(host.PointToClient(Control.MousePosition))
            If Not TypeOf target Is Button OrElse target.Enabled Then Return False
            Cursor.Current = Cursors.No
            m.Result = New IntPtr(1)
            Return True
        End Function
    End Module
End Namespace

Namespace Global.RegexFileCleaner.Interaction
    ''' <summary>Uses the system double-click time and rectangle, independently for each editor.</summary>
    Friend NotInheritable Class ClickSequence
        ''' <summary>Tracks repeated clicks without interfering with native word selection.</summary>
        Private ReadOnly counter As New ClickCounter()
        ''' <summary>Indicates that the next release belongs to an already handled press.</summary>
        Private suppressUp As Boolean

#Region " Constructors "

        ''' <summary>
        ''' Initializes a new instance of the <see cref="ClickSequence"/> class.
        ''' </summary>
        Public Sub New()
        End Sub

#End Region

        ''' <summary>Discards the previous click sequence.</summary>
        Friend Sub Reset()
            counter.Reset()
            suppressUp = False
        End Sub

        ''' <summary>Processes the incoming mouse or cursor message.</summary>
        ''' <param name="m">Native message and its result.</param>
        ''' <param name="target">Target of the operation.</param>
        ''' <param name="selectAll">Callback that selects the complete document.</param>
        ''' <param name="selectWord">Callback that selects the word under the pointer.</param>
        ''' <returns>True when the message has been handled.</returns>
        Friend Function Handle(ByRef m As Message, target As Control, selectAll As Action, Optional selectWord As Action(Of Point) = Nothing) As Boolean
            Select Case m.Msg
                Case &H8, &H100, &H204, &H207, &H20A
                    Reset()
                Case &H202
                    If suppressUp Then
                        suppressUp = False
                        Return True
                    End If
                Case &H201, &H203
                    If Control.ModifierKeys <> Keys.None Then
                        Reset()
                        Return False
                    End If
                    Dim stamp As Long = CLng(Diagnostics.Stopwatch.GetTimestamp() * 1000.0 / Diagnostics.Stopwatch.Frequency)
                    Dim p As Point = target.PointToClient(Control.MousePosition)
                    Dim area As Size = SystemInformation.DoubleClickSize
                    Dim count As Integer = counter.Register(stamp, p.X, p.Y, SystemInformation.DoubleClickTime, area.Width, area.Height)
                    If count < 3 Then Return False
                    If count Mod 2 = 1 Then
                        selectAll()
                    ElseIf selectWord IsNot Nothing Then
                        selectWord(p)
                    Else
                        m.Msg = &H203
                        Return False
                    End If
                    suppressUp = True
                    Return True
            End Select
            Return False
        End Function
    End Class
End Namespace

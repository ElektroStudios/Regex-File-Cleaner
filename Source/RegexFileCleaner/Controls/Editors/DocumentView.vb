Imports ScintillaNET

Namespace Global.RegexFileCleaner.Controls
    ''' <summary>Preserves native mouse capture and extends repeated selection to the entire document.</summary>
    Public Class DocumentView
        Inherits Scintilla

#Region " Constructors "

        ''' <summary>
        ''' Initializes a new instance of the <see cref="DocumentView"/> class.
        ''' </summary>
        Public Sub New()
        End Sub

#End Region

        ''' <summary>Destroy native editors on disposal instead of parking them under a message-only window.</summary>
        Shared Sub New()
            ScintillaNET.Scintilla.SetDestroyHandleBehavior(False)
        End Sub

        ''' <summary>Tracks repeated selection gestures after native mouse handling.</summary>
        Private ReadOnly nativeClicks As New ClickCounter()

        ' Scintilla treats Tab as input. Let WinForms navigate the surrounding dialog instead.
        ''' <summary>Leaves Tab and Shift+Tab available for focus navigation.</summary>
        ''' <param name="keyData">Key code and active modifiers.</param>
        ''' <returns>True if the control should process the key directly.</returns>
        Protected Overrides Function IsInputKey(keyData As Keys) As Boolean
            If keyData = Keys.Tab OrElse keyData = (Keys.Shift Or Keys.Tab) Then Return False
            Return MyBase.IsInputKey(keyData)
        End Function

        ''' <summary>Routes keyboard commands before normal control input.</summary>
        ''' <param name="msg">Window message carrying the key command.</param>
        ''' <param name="keyData">Key code and active modifiers.</param>
        ''' <returns>True if the command was handled and should not be dispatched again.</returns>
        Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
            If (keyData = Keys.Tab OrElse keyData = (Keys.Shift Or Keys.Tab)) AndAlso FindForm() IsNot Nothing Then
                Return FindForm().SelectNextControl(Me, keyData = Keys.Tab, True, True, True)
            End If
            Return MyBase.ProcessCmdKey(msg, keyData)
        End Function

        ''' <summary>Selects the word under a client point in the editor.</summary>
        ''' <param name="p">Pointer position in client coordinates.</param>
        Private Sub SelectWordAt(p As Point)
            Dim pos As Integer = CharPositionFromPoint(p.X, p.Y)
            If pos >= 0 Then SetSelection(WordEndPosition(pos, True), WordStartPosition(pos, True))
        End Sub

        ''' <summary>Handles control-specific window messages and delegates remaining processing to the base class.</summary>
        ''' <param name="m">Native message and its result.</param>
        Protected Overrides Sub WndProc(ByRef m As Message)
            Dim msg As Integer = m.Msg
            MyBase.WndProc(m)
            If nativeClicks Is Nothing OrElse IsDisposed Then Return
            Select Case msg
                Case &H8, &H100, &H204, &H20A
                    nativeClicks.Reset()
                Case &H202
                    ' Scintilla must see every button release before applying repeated-click selection.
                    If ModifierKeys <> Keys.None Then
                        nativeClicks.Reset()
                        Return
                    End If
                    Dim p As Point = PointToClient(MousePosition)
                    Dim area As Size = SystemInformation.DoubleClickSize
                    Dim stamp As Long = CLng(Diagnostics.Stopwatch.GetTimestamp() * 1000.0 / Diagnostics.Stopwatch.Frequency)
                    Dim count As Integer = nativeClicks.Register(stamp, p.X, p.Y, SystemInformation.DoubleClickTime, area.Width, area.Height)
                    If count >= 3 AndAlso count Mod 2 = 1 Then
                        SelectAll()
                    ElseIf count >= 4 Then
                        SelectWordAt(p)
                    End If
            End Select
        End Sub

    End Class
End Namespace

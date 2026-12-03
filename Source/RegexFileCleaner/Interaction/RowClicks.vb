Namespace Global.RegexFileCleaner.Interaction
    ''' <summary>Pairs clicks only within the same row, without sharing native double-click state between rows.</summary>
    Friend NotInheritable Class RowClicks
        ''' <summary>Previous row used to recognize consecutive clicks.</summary>
        Private previous As Integer = -1
        ''' <summary>Tracks whether the previous press was on the checkbox.</summary>
        Private checkbox As Boolean
        ''' <summary>Tracks consecutive clicks within the system thresholds.</summary>
        Private ReadOnly clicks As New ClickCounter()

#Region " Constructors "

        ''' <summary>
        ''' Initializes a new instance of the <see cref="RowClicks"/> class.
        ''' </summary>
        Public Sub New()
        End Sub

#End Region

        ''' <summary>Discards the previous click sequence.</summary>
        Friend Sub Reset()
            previous = -1
            clicks.Reset()
        End Sub

        ''' <summary>Recognizes a checkbox click or a double-click elsewhere on the same row.</summary>
        ''' <param name="row">Zero-based row in the current view.</param>
        ''' <param name="inCheckbox">Whether the pointer is inside the checkbox column.</param>
        ''' <param name="stamp">Monotonic click timestamp in milliseconds.</param>
        ''' <param name="x">Horizontal click coordinate in pixels.</param>
        ''' <param name="y">Vertical click coordinate in pixels.</param>
        ''' <param name="delay">Maximum interval between clicks in milliseconds.</param>
        ''' <param name="width">Width of the click tolerance rectangle in pixels.</param>
        ''' <param name="height">Height of the click tolerance rectangle in pixels.</param>
        ''' <returns>True if the completed click should change the row's check state.</returns>
        Friend Function Toggle(row As Integer, inCheckbox As Boolean, stamp As Long, x As Integer, y As Integer,
                               delay As Integer, width As Integer, height As Integer) As Boolean
            If previous <> row OrElse checkbox <> inCheckbox Then Reset()
            previous = row
            checkbox = inCheckbox
            If clicks.Register(stamp, x, y, delay, width, height) = 2 Then
                Reset()
                Return Not inCheckbox
            End If
            Return inCheckbox
        End Function
    End Class
End Namespace

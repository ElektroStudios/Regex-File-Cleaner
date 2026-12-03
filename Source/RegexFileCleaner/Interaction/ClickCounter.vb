Namespace Global.RegexFileCleaner.Interaction
    ''' <summary>Counts consecutive clicks within the platform time and distance limits.</summary>
    Friend NotInheritable Class ClickCounter
        ''' <summary>Timestamp of the previous click.</summary>
        Private last As Long
        ''' <summary>Horizontal origin of the click sequence.</summary>
        Private originX As Integer
        ''' <summary>Vertical origin of the click sequence.</summary>
        Private originY As Integer
        ''' <summary>Number of clicks in the current sequence.</summary>
        Private count As Integer

#Region " Constructors "

        ''' <summary>
        ''' Initializes a new instance of the <see cref="ClickCounter"/> class.
        ''' </summary>
        Public Sub New()
        End Sub

#End Region

        ''' <summary>Discards the previous click sequence.</summary>
        Friend Sub Reset()
            count = 0
        End Sub

        ''' <summary>Advances or restarts a click sequence using system timing and distance limits.</summary>
        ''' <param name="stamp">Monotonic click timestamp in milliseconds.</param>
        ''' <param name="x">Horizontal click coordinate in pixels.</param>
        ''' <param name="y">Vertical click coordinate in pixels.</param>
        ''' <param name="interval">Maximum time between consecutive clicks in milliseconds.</param>
        ''' <param name="width">Width of the click tolerance rectangle in pixels.</param>
        ''' <param name="height">Height of the click tolerance rectangle in pixels.</param>
        ''' <returns>The number of consecutive clicks within the time and distance limits.</returns>
        Friend Function Register(stamp As Long, x As Integer, y As Integer, interval As Integer, width As Integer, height As Integer) As Integer
            If count = 0 OrElse stamp - last > interval OrElse Math.Abs(x - originX) * 2 > width OrElse Math.Abs(y - originY) * 2 > height Then
                originX = x
                originY = y
                count = 0
            End If
            last = stamp
            count += 1
            Return count
        End Function
    End Class
End Namespace

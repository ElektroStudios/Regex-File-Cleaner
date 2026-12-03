Namespace Global.RegexFileCleaner.Presentation
    ''' <summary>Describes the actual files and folders in a transfer, including empty folders.</summary>
    Friend Module TransferText
        ''' <summary>Formats an item count with English pluralization.</summary>
        ''' <param name="count">Number of entries under consideration.</param>
        ''' <param name="noun">Singular English item name.</param>
        ''' <returns>A localized count with the singular or plural noun.</returns>
        Friend Function Quantity(count As Integer, noun As String) As String
            Return $"{count:N0} {noun}" & If(count = 1, "", "s")
        End Function

        ''' <summary>Combines file and directory totals for transfer feedback.</summary>
        ''' <param name="files">Number of files in the transfer.</param>
        ''' <param name="folders">Number of directories in the transfer.</param>
        ''' <returns>A description containing the nonzero file and folder totals.</returns>
        Friend Function Contents(files As Integer, folders As Integer) As String
            If folders = 0 Then Return Quantity(files, "file")
            If files = 0 Then Return Quantity(folders, "folder")
            Return Quantity(files, "file") & " and " & Quantity(folders, "folder")
        End Function

        ''' <summary>Describes the pending transfer and replacement policy.</summary>
        ''' <param name="files">Number of files in the transfer.</param>
        ''' <param name="folders">Number of directories in the transfer.</param>
        ''' <param name="moving">Whether the plan moves the selected items.</param>
        ''' <param name="overwrite">Whether existing files may be replaced.</param>
        ''' <param name="conflicts">Number of existing destination files.</param>
        ''' <returns>A summary of the transfer and any replacement conflicts.</returns>
        Friend Function Preview(files As Integer, folders As Integer, moving As Boolean, overwrite As Boolean, conflicts As Integer) As String
            Dim verb As String = If(moving, "moved", "copied")
            Dim message As String = $"{Contents(files, folders)} will be {verb}."
            If overwrite AndAlso conflicts > 0 Then
                message &= $" {Quantity(conflicts, "file")} in the destination will be overwritten."
            End If
            Return message
        End Function
    End Module
End Namespace

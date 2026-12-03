Namespace Global.RegexFileCleaner.Forms
    Partial Public NotInheritable Class DarkPrompt
        ''' <summary>Opens the complete diagnostic in a scrollable read-only view.</summary>
        ''' <param name="owner">Parent window for the operation.</param>
        ''' <param name="message">Message text to display.</param>
        Friend Shared Sub ShowError(owner As IWin32Window, message As String)
            Using dialog As New DarkPrompt("Invalid regular expression", "", "", DarkTheme.ErrorColor)
                dialog.FormBorderStyle = FormBorderStyle.Sizable
                dialog.MinimumSize = New Size(480, 240)
                dialog.ClientSize = New Size(690, 340)
                dialog.promptLayout.Controls.Remove(dialog.detail)
                dialog.detail.Dispose()
                Dim host As New BufferedPanel With {.Dock = DockStyle.Fill, .Padding = New Padding(1), .BackColor = DarkTheme.LineColor}
                dialog.promptLayout.Controls.Add(host, 0, 1)
                Dim view As New RuleTextBox()
                Dim vertical As New DarkScrollBar()
                Dim horizontal As New DarkScrollBar With {.Dock = DockStyle.Bottom, .Height = 16}
                host.Controls.Add(view)
                host.Controls.Add(vertical)
                host.Controls.Add(horizontal)
                view.AttachScrollTracks(vertical, horizontal)
                view.AccessibleName = "Full error message"
                view.Text = message
                view.EmptyUndoBuffer()
                view.ReadOnly = True
                view.GotoPosition(0)
                dialog.ShowDialog(owner)
            End Using
        End Sub
    End Class
End Namespace

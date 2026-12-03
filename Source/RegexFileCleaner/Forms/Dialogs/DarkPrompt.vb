Namespace Global.RegexFileCleaner.Forms
    ''' <summary>Shows confirmations with the safer action selected when opened.</summary>
    Public NotInheritable Partial Class DarkPrompt

        ''' <summary>Initializes the confirmation controls.</summary>
        Public Sub New()
            InitializeComponent()
            If System.ComponentModel.LicenseManager.UsageMode = System.ComponentModel.LicenseUsageMode.Designtime Then Return
            DarkTheme.OwnFonts(Me, heading.Font)
            DarkTheme.UseDarkCaption(Me)
            DarkTheme.SetSymbol(safeAction, &HE711)
            DarkTheme.SetSymbol(confirm, &HE73E)
        End Sub

        ''' <summary>Sets the text and actions for the current prompt.</summary>
        ''' <param name="title">Window and heading text.</param>
        ''' <param name="message">Message text to display.</param>
        ''' <param name="acceptText">Confirmation caption, or an empty string for a message.</param>
        ''' <param name="accent">Optional highlight color for the heading.</param>
        Friend Sub New(title As String, message As String, acceptText As String, accent As Color)
            Me.New()
            Text = title
            heading.Text = title
            If Not accent.IsEmpty Then
                If acceptText.Length > 0 Then
                    heading.BackColor = accent
                    heading.ForeColor = Color.White
                    SuspendLayout()
                    Try
                        Dim inset As Padding = promptLayout.Padding
                        Dim titleHeight As Integer = CInt(promptLayout.RowStyles(0).Height)
                        Dim band As Integer = inset.Top + titleHeight
                        promptLayout.Controls.Remove(heading)
                        promptLayout.RowStyles(0).Height = 0
                        promptLayout.Padding = New Padding(inset.Left, 0, inset.Right, inset.Bottom)
                        heading.AutoSize = False
                        heading.Height = band
                        heading.TextAlign = ContentAlignment.BottomLeft
                        Dim originalInset As Integer = CInt(8 * DeviceDpi / 96.0)
                        Dim bottomInset As Integer = Math.Max(0, (titleHeight - heading.PreferredHeight) \ 2)
                        heading.Padding = New Padding(inset.Left + originalInset, 0, 0, bottomInset)
                        heading.Dock = DockStyle.Top
                        Controls.Add(heading)
                    Finally
                        ResumeLayout(True)
                    End Try
                Else
                    heading.ForeColor = accent
                End If
            End If
            detail.Text = message
            detail.UseMnemonic = False
            detail.AutoEllipsis = True
            Dim needed As Integer = TextRenderer.MeasureText(message, detail.Font, New Size(Math.Max(100, ClientSize.Width - promptLayout.Padding.Horizontal), Integer.MaxValue),
                TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix).Height
            ClientSize = New Size(ClientSize.Width, Math.Min(CInt(Screen.FromControl(Me).WorkingArea.Height * 0.8), Math.Max(ClientSize.Height, needed + 132)))
            Dim hasConfirmation As Boolean = acceptText.Length > 0
            safeAction.Text = If(hasConfirmation, "&Cancel", "&OK")
            safeAction.DialogResult = If(hasConfirmation, DialogResult.Cancel, DialogResult.OK)
            confirm.Text = "&" & acceptText
            confirm.Visible = hasConfirmation
            Dim width As Integer = Math.Max(safeAction.Width, Math.Max(TextRenderer.MeasureText(safeAction.Text, Font).Width, TextRenderer.MeasureText(confirm.Text, Font).Width) + Font.Height + 24)
            For Each button As Button In {safeAction, confirm}
                button.Width = width
                button.ImageAlign = ContentAlignment.MiddleCenter
                button.TextAlign = ContentAlignment.MiddleCenter
            Next
            Dim tips As New ToolTip(components)
            tips.SetToolTip(heading, If(hasConfirmation, "Review the details before you confirm.", "Read the message below."))
            tips.SetToolTip(detail, message)
            tips.SetToolTip(safeAction, If(hasConfirmation, "Close this dialog without making changes.", "Close this message."))
            If hasConfirmation Then tips.SetToolTip(confirm, "Confirm this action: " & acceptText & ".")
            ActiveControl = safeAction
        End Sub

        ''' <summary>Displays a message or asks the user to explicitly confirm an operation.</summary>
        ''' <param name="owner">Parent window for the operation.</param>
        ''' <param name="title">Window and heading text.</param>
        ''' <param name="message">Message text to display.</param>
        ''' <param name="acceptText">Confirmation caption, or an empty string for a message.</param>
        ''' <param name="accent">Optional highlight color for the heading.</param>
        ''' <returns>True when the user accepts the prompt.</returns>
        Friend Shared Function ShowPrompt(owner As IWin32Window, title As String, message As String,
                                          Optional acceptText As String = "", Optional accent As Color = Nothing) As Boolean
            Using prompt As New DarkPrompt(title, message, acceptText, accent)
                Return prompt.ShowDialog(owner) = DialogResult.OK
            End Using
        End Function
    End Class
End Namespace

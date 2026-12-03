Namespace Global.RegexFileCleaner.Forms
    Partial Public NotInheritable Class DarkRuleEditor
        ''' <summary>Adds contextual help and commands to copy or inspect a validation error.</summary>
        Private Sub ConfigureFeedback()
            Dim help As New ToolTip(components) With {.AutoPopDelay = 15000}
            help.SetToolTip(editorTitle, "Edit the regular expressions used to match file or folder names.")
            help.SetToolTip(editorInstructions, "Use Ctrl and the mouse wheel to change the text size.")
            help.SetToolTip(caseHint, "For example, (?i)live matches Live, LIVE and live.")
            help.SetToolTip(apply, "Check the expressions and apply your changes. Use Save in the main window to keep them.")
            help.SetToolTip(cancel, "Close the editor without applying your changes.")
            help.SetToolTip(wrapText, "Show long patterns on several screen lines without splitting them into separate rules.")
            Dim menu As New ContextMenuStrip(components)
            Dim copyImage As Bitmap = MenuGlyph(&HE8C8)
            DarkTheme.Own(Me, copyImage)
            Dim showImage As Bitmap = MenuGlyph(&HE8A7)
            DarkTheme.Own(Me, showImage)
            menu.Items.Add("&Copy error message", copyImage,
                Sub()
                    Try
                        Clipboard.SetText(feedback.Text)
                    Catch ex As Runtime.InteropServices.ExternalException
                        DarkPrompt.ShowPrompt(Me, "Clipboard unavailable", ex.Message)
                    End Try
                End Sub)
            menu.Items.Add("&Show full error message", showImage, Sub() DarkPrompt.ShowError(Me, feedback.Text))
            DarkTheme.StyleMenu(menu, Font)
            menu.ShowImageMargin = True
            AddHandler menu.Opening, Sub(sender As Object, e As ComponentModel.CancelEventArgs) e.Cancel = feedback.Text.Length = 0
            feedback.ContextMenuStrip = menu
            Dim update As EventHandler =
                Sub()
                    Dim area As Size = feedback.ClientSize
                    Dim needed As Size = TextRenderer.MeasureText(feedback.Text, feedback.Font,
                        New Size(Math.Max(1, area.Width), Integer.MaxValue), TextFormatFlags.WordBreak Or TextFormatFlags.NoPrefix)
                    help.SetToolTip(feedback, If(needed.Width > area.Width OrElse needed.Height > area.Height, feedback.Text, "Right-click to copy the error or read the full message."))
                End Sub
            AddHandler feedback.TextChanged, update
            AddHandler feedback.SizeChanged, update
            AddHandler feedback.FontChanged, update
        End Sub

        ''' <summary>Owned small title-bar icon for the current native window, or zero between handles.</summary>
        Private captionIcon As IntPtr

        ''' <summary>Sets the small caption icon directly without making a second, scaled Form.Icon.</summary>
        ''' <param name="e">Window creation event data.</param>
        Protected Overrides Sub OnHandleCreated(e As EventArgs)
            MyBase.OnHandleCreated(e)
            If DesignMode OrElse Not IsHandleCreated OrElse captionIcon <> IntPtr.Zero Then Return
            Const SetIcon As Integer = &H80
            Using image As Bitmap = MenuGlyph(DarkTheme.EditSymbol)
                captionIcon = image.GetHicon()
            End Using
            NativeMethods.SendMessage(Handle, SetIcon, IntPtr.Zero, captionIcon)
        End Sub

        ''' <summary>Releases only the HICON created for this window, including during handle recreation.</summary>
        ''' <param name="e">Window destruction event data.</param>
        Protected Overrides Sub OnHandleDestroyed(e As EventArgs)
            Dim owned As IntPtr = captionIcon
            captionIcon = IntPtr.Zero
            Try
                MyBase.OnHandleDestroyed(e)
            Finally
                If owned <> IntPtr.Zero Then NativeMethods.DestroyIcon(owned)
            End Try
        End Sub

        ''' <summary>Renders a symbol into a transparent command image.</summary>
        ''' <param name="code">Symbol font code point.</param>
        ''' <returns>A new bitmap owned by the caller.</returns>
        Private Shared Function MenuGlyph(code As Integer) As Bitmap
            Dim image As New Bitmap(20, 20)
            Try
                Using g As Graphics = Graphics.FromImage(image), face As New Font("Segoe MDL2 Assets", 16, FontStyle.Regular, GraphicsUnit.Pixel), brush As New SolidBrush(DarkTheme.TextColor)
                    g.DrawString(ChrW(code).ToString(), face, brush, 0, 0)
                End Using
                Return image
            Catch
                image.Dispose()
                Throw
            End Try
        End Function
    End Class
End Namespace

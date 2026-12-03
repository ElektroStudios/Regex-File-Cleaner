Imports ScintillaNET

Namespace Global.RegexFileCleaner.Forms
    ''' <summary>Edits one regular expression per line in a dark modal window.</summary>
    Public NotInheritable Partial Class DarkRuleEditor

        ''' <summary>Initializes the editor and its controls.</summary>
        Public Sub New()
            InitializeComponent()
            If System.ComponentModel.LicenseManager.UsageMode = System.ComponentModel.LicenseUsageMode.Designtime Then Return

            DarkTheme.OwnFonts(Me, editorTitle.Font)
            DarkTheme.UseDarkCaption(Me)
            DarkTheme.SetSymbol(apply, &HE73E)
            DarkTheme.SetSymbol(cancel, &HE711)
            ConfigureFeedback()
            editor.AttachScrollTracks(verticalTrack, horizontalTrack)
            AddHandler wrapText.CheckedChanged, Sub() editor.SetWrapping(wrapText.Checked)
            AddHandler apply.Click, AddressOf ApplyRules
        End Sub

        ''' <summary>Opens the editor with the current expressions.</summary>
        ''' <param name="patterns">Expressions in matching priority order.</param>
        Friend Sub New(patterns As IEnumerable(Of String))
            Me.New()
            editor.Text = String.Join(Environment.NewLine, patterns)
            original = editor.Text
            editor.GotoPosition(0)
            ActiveControl = editor
        End Sub

        ''' <summary>Gets validated expressions after the dialog is accepted.</summary>
        ''' <value>The expressions accepted by the editor.</value>
        Friend ReadOnly Property Patterns As List(Of String)
            Get
                Return savedPatterns
            End Get
        End Property

        ''' <summary>Zero-based rule line to reveal on opening.</summary>
        Private initialLine As Integer

        ''' <summary>Records the rule to reveal when the editor opens.</summary>
        ''' <param name="index">Zero-based entry index.</param>
        Friend Sub FocusLine(index As Integer)
            initialLine = Math.Max(0, Math.Min(index, editor.Lines.Count - 1))
        End Sub

        ''' <summary>Completes the initial layout and prepares the window for interaction.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnShown(e As EventArgs)
            MyBase.OnShown(e)
            If DesignMode Then Return
            Dim required As Integer = editor.Lines(0).Height * 10
            Dim extra As Integer = required - editor.ClientSize.Height
            If extra > 0 Then Height = Math.Min(Screen.FromControl(Me).WorkingArea.Height, Height + extra)
            editor.Focus()
            editor.GotoPosition(editor.Lines(initialLine).Position)
            editor.FirstVisibleLine = Math.Max(0, initialLine - editor.LinesOnScreen \ 2)
        End Sub

        ''' <summary>Original editor text used to detect unsaved changes.</summary>
        Private original As String = ""
        ''' <summary>Index of the single rule being edited, or minus one for the complete list.</summary>
        Private individualIndex As Integer = -1
        ''' <summary>Maps other expressions to their line numbers for duplicate checks.</summary>
        Private ReadOnly otherPatterns As New Dictionary(Of String, Integer)(StringComparer.Ordinal)

        ''' <summary>Opens a single expression and records the other rules for duplicate validation.</summary>
        ''' <param name="patterns">Expressions in matching priority order.</param>
        ''' <param name="index">Zero-based entry index.</param>
        Friend Sub New(patterns As String(), index As Integer)
            Me.New({patterns(index)})
            individualIndex = index
            editor.RestrictToOneLine()
            editor.AccessibleName = "Regular expression"
            For i As Integer = 0 To patterns.Length - 1
                If i <> index Then otherPatterns.Add(patterns(i), i + 1)
            Next
            Text = $"Edit rule #{index + 1}"
            editorTitle.Text = Text
            editorInstructions.Text = "Enter one regular expression."
        End Sub

        ''' <summary>Routes keyboard commands before normal control input.</summary>
        ''' <param name="msg">Window message carrying the key command.</param>
        ''' <param name="keyData">Key code and active modifiers.</param>
        ''' <returns>True if the command was handled and should not be dispatched again.</returns>
        Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keyData As Keys) As Boolean
            If keyData = Keys.Escape Then
                Close()
                Return True
            End If
            Return MyBase.ProcessCmdKey(msg, keyData)
        End Function

        ''' <summary>Checks for pending changes or operations before allowing the window to close.</summary>
        ''' <param name="e">Event data supplied by the control.</param>
        Protected Overrides Sub OnFormClosing(e As FormClosingEventArgs)
            MyBase.OnFormClosing(e)
            If Not DesignMode AndAlso DialogResult <> DialogResult.OK AndAlso editor.Text <> original Then
                e.Cancel = Not DarkPrompt.ShowPrompt(Me, "Discard edits?", "Your changes have not been applied.", "Discard changes")
            End If
        End Sub

        ''' <summary>Validated expressions returned on acceptance.</summary>
        Private savedPatterns As List(Of String)

        ''' <summary>Validates expressions and highlights the line to correct on failure.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Private Sub ApplyRules(sender As Object, e As EventArgs)
            If individualIndex >= 0 AndAlso editor.Lines.Count <> 1 Then Return
            Dim entries As New List(Of String)()
            Dim validation As New RegexFileCleaner.Core.RuleValidation()
            For index As Integer = 0 To editor.Lines.Count - 1
                Dim line As Line = editor.Lines(index)
                Dim pattern As String = line.Text.TrimEnd(ControlChars.Cr, ControlChars.Lf)
                If pattern.Length = 0 Then Continue For

                Try
                    Dim duplicate As Integer
                    If otherPatterns.TryGetValue(pattern, duplicate) Then Throw New ArgumentException($"Duplicate of rule #{duplicate}.")
                    validation.Add(pattern, index + 1)
                Catch ex As ArgumentException
                    Dim explanation As String = If(String.IsNullOrWhiteSpace(pattern), "Enter an expression or clear the whitespace.",
                                                  ex.GetBaseException().Message)
                    feedback.Text = $"Line {index + 1:N0}: {explanation}"
                    editor.Focus()
                    editor.SetSelection(line.Position + pattern.Length, line.Position)
                    editor.ScrollRange(line.Position, line.Position)
                    Return
                End Try
                entries.Add(pattern)
            Next
            If individualIndex >= 0 AndAlso entries.Count = 0 Then
                feedback.Text = "Line 1: Enter a regular expression."
                editor.Focus()
                Return
            End If
            savedPatterns = entries
            DialogResult = DialogResult.OK
        End Sub

    End Class
End Namespace

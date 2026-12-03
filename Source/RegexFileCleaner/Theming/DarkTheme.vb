Imports System.Runtime.InteropServices

Namespace Global.RegexFileCleaner.Theming
    ''' <summary>Provides the colors and common controls for the dark interface.</summary>
    Friend Module DarkTheme
        ''' <summary>Glyph code shared by the edit command and rule editor.</summary>
        Friend Const EditSymbol As Integer = &HE70F
        ''' <summary>Selects the light palette when enabled.</summary>
        Friend Light As Boolean
        ''' <summary>Gets the background of the main window.</summary>
        ''' <value>The background of the main window.</value>
        Friend ReadOnly Property Canvas As Color
            Get
                Return If(Light, Color.FromArgb(211, 216, 222), Color.FromArgb(30, 30, 30))
            End Get
        End Property
        ''' <summary>Gets the base fill for editing surfaces and ordinary rows.</summary>
        ''' <value>The base fill for editing surfaces and ordinary rows.</value>
        Friend ReadOnly Property Surface As Color
            Get
                Return If(Light, Color.FromArgb(233, 236, 239), Color.FromArgb(31, 31, 31))
            End Get
        End Property
        ''' <summary>Gets the background of alternating untinted rows.</summary>
        ''' <value>The background of alternating untinted rows.</value>
        Friend ReadOnly Property Alternate As Color
            Get
                Return If(Light, Color.FromArgb(223, 228, 233), Color.FromArgb(38, 38, 38))
            End Get
        End Property
        ''' <summary>Gets the neutral fill for commands and headers.</summary>
        ''' <value>The neutral fill for commands and headers.</value>
        Friend ReadOnly Property Header As Color
            Get
                Return If(Light, Color.FromArgb(206, 213, 221), Color.FromArgb(49, 49, 49))
            End Get
        End Property
        ''' <summary>Gets the grid header background.</summary>
        ''' <value>The grid header background.</value>
        Friend ReadOnly Property ColumnFace As Color
            Get
                Return If(Light, Color.FromArgb(182, 196, 210), Color.FromArgb(56, 65, 75))
            End Get
        End Property
        ''' <summary>Gets the background of a grouped workspace panel.</summary>
        ''' <value>The background of a grouped workspace panel.</value>
        Friend ReadOnly Property Section As Color
            Get
                Return If(Light, Color.FromArgb(222, 227, 232), Color.FromArgb(40, 40, 40))
            End Get
        End Property
        ''' <summary>Gets the foreground for ordinary text.</summary>
        ''' <value>The foreground for ordinary text.</value>
        Friend ReadOnly Property TextColor As Color
            Get
                Return If(Light, Color.FromArgb(32, 38, 46), Color.FromArgb(228, 228, 228))
            End Get
        End Property
        ''' <summary>Gets the foreground for secondary information.</summary>
        ''' <value>The foreground for secondary information.</value>
        Friend ReadOnly Property Muted As Color
            Get
                Return If(Light, Color.FromArgb(81, 89, 98), Color.FromArgb(178, 182, 186))
            End Get
        End Property
        ''' <summary>Gets the fill used for primary commands.</summary>
        ''' <value>The fill used for primary commands.</value>
        Friend ReadOnly Property Primary As Color
            Get
                Return If(Light, Color.FromArgb(196, 218, 241), Color.FromArgb(62, 90, 113))
            End Get
        End Property
        ''' <summary>Gets the foreground for errors and skipped-item diagnostics.</summary>
        ''' <value>The foreground for errors and skipped-item diagnostics.</value>
        Friend ReadOnly Property ErrorColor As Color
            Get
                Return If(Light, Color.FromArgb(194, 15, 39), Color.FromArgb(255, 94, 102))
            End Get
        End Property
        ''' <summary>Gets the selected row background.</summary>
        ''' <value>The selected row background.</value>
        Friend ReadOnly Property Selection As Color
            Get
                Return If(Light, Color.FromArgb(174, 201, 225), Color.FromArgb(55, 75, 92))
            End Get
        End Property
        ''' <summary>Gets the draggable scrollbar thumb color.</summary>
        ''' <value>The draggable scrollbar thumb color.</value>
        Friend ReadOnly Property ScrollThumb As Color
            Get
                Return If(Light, Color.FromArgb(128, 139, 151), Color.FromArgb(118, 122, 127))
            End Get
        End Property
        ''' <summary>Gets the control border color.</summary>
        ''' <value>The control border color.</value>
        Friend ReadOnly Property LineColor As Color
            Get
                Return If(Light, Color.FromArgb(170, 180, 191), Color.FromArgb(82, 86, 91))
            End Get
        End Property
        ''' <summary>Gets the grid and editor separator color.</summary>
        ''' <value>The grid and editor separator color.</value>
        Friend ReadOnly Property GridLine As Color
            Get
                Return If(Light, Color.FromArgb(196, 204, 213), Color.FromArgb(58, 60, 64))
            End Get
        End Property
        ''' <summary>Releases the window's cached native font before disposing its designer fonts.</summary>
        ''' <param name="window">Form with an explicitly created, privately owned font.</param>
        ''' <param name="headings">Additional fonts created for the form's headings.</param>
        Friend Sub OwnFonts(window As Form, ParamArray headings As Font())
            Dim original As Font = window.Font
            AddHandler window.Disposed,
                Sub()
                    ' At this point the child HWNDs have gone. ResetFont invalidates the separate
                    ' WinForms HFONT without sending a font change to live native editors.
                    Try
                        window.ResetFont()
                    Finally
                        original.Dispose()
                        For Each heading As Font In headings
                            heading.Dispose()
                        Next
                    End Try
                End Sub
        End Sub

        ''' <summary>Schedules disposal of resources owned exclusively by this window.</summary>
        ''' <param name="window">Window receiving the theme or resource binding.</param>
        ''' <param name="resources">Resources whose lifetime ends with the window.</param>
        Friend Sub Own(window As Form, ParamArray resources As IDisposable())
            AddHandler window.Disposed,
                Sub()
                    For Each resource As IDisposable In resources
                        resource?.Dispose()
                    Next
                End Sub
        End Sub

        ''' <summary>Applies the active palette and styles each newly created window handle.</summary>
        ''' <param name="window">Window receiving the theme or resource binding.</param>
        Friend Sub UseDarkCaption(window As Form)
            AddHandler window.HandleCreated, Sub() SetDarkCaption(window.Handle)
            Apply(window)
        End Sub

        ''' <summary>Uses the Windows dark caption attribute when available.</summary>
        ''' <param name="handle">Native handle used by the operation.</param>
        Private Sub SetDarkCaption(handle As IntPtr)
            Dim enabled As Integer = If(Light, 0, 1)
            If NativeMethods.DwmSetWindowAttribute(handle, 20, enabled, 4) <> 0 Then
                NativeMethods.DwmSetWindowAttribute(handle, 19, enabled, 4)
            End If
            Dim caption As Integer = ColorTranslator.ToWin32(Canvas)
            Dim ink As Integer = ColorTranslator.ToWin32(TextColor)
            Dim customCaption As Boolean = NativeMethods.DwmSetWindowAttribute(handle, 35, caption, 4) = 0
            If customCaption Then
                NativeMethods.DwmSetWindowAttribute(handle, 36, ink, 4)
            Else
                Dim active As Boolean = NativeMethods.GetActiveWindow() = handle
                NativeMethods.SendMessage(handle, &H86, New IntPtr(If(active, 0, 1)), IntPtr.Zero)
                NativeMethods.SendMessage(handle, &H86, New IntPtr(If(active, 1, 0)), IntPtr.Zero)
            End If
            NativeMethods.RedrawWindow(handle, IntPtr.Zero, IntPtr.Zero, &H501UI)
        End Sub


        ''' <summary>Renders Windows monochrome symbols at the button's current scale.</summary>
        ''' <param name="button">Button that receives the glyph.</param>
        ''' <param name="code">Symbol font code point.</param>
        Friend Sub SetSymbol(button As ActionButton, code As Integer)
            button.Symbol = code
            button.Invalidate()
        End Sub

        ''' <summary>Updates the caption and the colors of the entire control tree.</summary>
        ''' <param name="window">Window receiving the theme or resource binding.</param>
        Friend Sub Apply(window As Form)
            If window.IsHandleCreated Then
                SetDarkCaption(window.Handle)
            End If
            window.BackColor = Canvas
            window.ForeColor = TextColor
            Dim todo As New Stack(Of Control)()
            todo.Push(window)
            While todo.Count > 0
                Dim parent As Control = todo.Pop()
                For Each child As Control In parent.Controls
                    If Not TypeOf child Is ScintillaNET.Scintilla Then child.ForeColor = TextColor
                    Select Case True
                        Case TypeOf child Is DarkGrid
                            DirectCast(child, DarkGrid).ApplyColors()
                            Continue For
                        Case TypeOf child Is MatchDetails
                            DirectCast(child, MatchDetails).ApplyColors()
                            Continue For
                        Case TypeOf child Is RuleTextBox
                            DirectCast(child, RuleTextBox).ApplyColors()
                            Continue For
                        Case TypeOf child Is ActionButton
                            Dim button As ActionButton = DirectCast(child, ActionButton)
                            button.BackColor = Header
                            button.FlatAppearance.BorderColor = LineColor
                        Case TypeOf child Is TextBox
                            child.BackColor = Surface
                        Case TypeOf child Is DarkScrollBar
                            child.BackColor = Header
                        Case Else
                            Select Case child.Name
                                Case "folderLayout", "ruleSection", "resultSection"
                                    child.BackColor = Section
                                Case "workspaceLayout", "detailsSplitter", "ruleViewport", "resultViewport", "viewport", "detailHost"
                                    child.BackColor = LineColor
                                Case "progressTrack"
                                    child.BackColor = Header
                                Case "progressFill"
                                    child.BackColor = If(Light, Color.SteelBlue, Color.FromArgb(112, 154, 188))
                                Case Else
                                    child.BackColor = parent.BackColor
                            End Select
                            If child.Name = "feedback" Then child.ForeColor = ErrorColor
                            If child.Name = "caseHint" Then child.ForeColor = Muted
                            If child.Name.EndsWith("Summary", StringComparison.Ordinal) Then child.ForeColor = Muted
                    End Select
                    If child.HasChildren Then todo.Push(child)
                Next
            End While
            window.Invalidate(True)
        End Sub

        ''' <summary>Selects the operation accent for the current theme.</summary>
        ''' <param name="action">Selected file operation.</param>
        ''' <param name="heading">Whether to use the heading variant of the action color.</param>
        ''' <returns>The theme color for the operation and surface.</returns>
        Friend Function ActionColor(action As FileAction, heading As Boolean) As Color
            Dim bright As Boolean = heading AndAlso Not Light
            Select Case action
                Case FileAction.Delete
                    Return If(bright, Color.FromArgb(245, 148, 143), Color.FromArgb(143, 52, 52))
                Case FileAction.Copy
                    Return If(bright, Color.FromArgb(110, 185, 145), Color.FromArgb(36, 94, 64))
                Case FileAction.Move
                    Return If(bright, Color.FromArgb(194, 164, 224), Color.FromArgb(101, 72, 133))
                Case Else
                    Return If(bright, Color.FromArgb(223, 181, 76), If(Light, Color.FromArgb(117, 79, 0), Color.FromArgb(117, 89, 8)))
            End Select
        End Function

        ''' <summary>Draws a thin themed border around the control.</summary>
        ''' <param name="sender">Object that raised the event.</param>
        ''' <param name="e">Event data supplied by the control.</param>
        Friend Sub Outline(sender As Object, e As PaintEventArgs)
            Dim panel As Control = DirectCast(sender, Control)
            ControlPaint.DrawBorder(e.Graphics, panel.ClientRectangle, LineColor, ButtonBorderStyle.Solid)
        End Sub

        ''' <summary>Applies the active menu renderer and font.</summary>
        ''' <param name="menu">Menu to style.</param>
        ''' <param name="uiFont">Font used for menu text.</param>
        Friend Sub StyleMenu(menu As ContextMenuStrip, uiFont As Font)
            menu.Font = uiFont
            menu.BackColor = Header
            menu.ForeColor = TextColor
            menu.ShowImageMargin = False
            If Not TypeOf menu.Renderer Is ThemeRenderer Then menu.Renderer = New ThemeRenderer()
            For Each item As ToolStripItem In menu.Items
                item.ForeColor = TextColor
                item.BackColor = Header
            Next
        End Sub

        ''' <summary>Draws tool strips with the current application palette.</summary>
        Private NotInheritable Class ThemeRenderer
            Inherits ToolStripProfessionalRenderer
            ''' <summary>Installs the application color table on the menu renderer.</summary>
            Public Sub New()
                MyBase.New(New MenuColors())
            End Sub
        End Class

        ''' <summary>Supplies menu backgrounds, borders and selection colors.</summary>
        Private NotInheritable Class MenuColors
            Inherits ProfessionalColorTable
            ''' <summary>Gets the highlighted menu item fill.</summary>
            ''' <value>The highlighted menu item fill.</value>
            Public Overrides ReadOnly Property MenuItemSelected As Color
                Get
                    Return Selection
                End Get
            End Property
            ''' <summary>Gets the background of a drop-down menu.</summary>
            ''' <value>The background of a drop-down menu.</value>
            Public Overrides ReadOnly Property ToolStripDropDownBackground As Color
                Get
                    Return Header
                End Get
            End Property
            ''' <summary>Gets the selected menu item outline.</summary>
            ''' <value>The selected menu item outline.</value>
            Public Overrides ReadOnly Property MenuItemBorder As Color
                Get
                    Return ScrollThumb
                End Get
            End Property

#Region " Constructors "

            ''' <summary>
            ''' Initializes a new instance of the <see cref="MenuColors"/> class.
            ''' </summary>
            Public Sub New()
            End Sub

#End Region

        End Class
        ''' <summary>Computes the common background for a swatch and its corresponding results.</summary>
        ''' <param name="tint">User-selected rule color.</param>
        ''' <returns>The rule color blended with the active theme's base surface.</returns>
        Friend Function RuleTint(tint As Color) As Color
            Return Blend(DarkTheme.Surface, tint, If(DarkTheme.Light, 30, 34))
        End Function

        ''' <summary>Interpolates each RGB channel by the requested tint percentage.</summary>
        ''' <param name="bg">Base surface color.</param>
        ''' <param name="tint">User-selected rule color.</param>
        ''' <param name="percent">Percentage contributed by the tint.</param>
        ''' <returns>The RGB color produced by the requested tint percentage.</returns>
        Friend Function Blend(bg As Color, tint As Color, percent As Integer) As Color
            Dim rest As Integer = 100 - percent
            Return Color.FromArgb((bg.R * rest + tint.R * percent) \ 100,
                                  (bg.G * rest + tint.G * percent) \ 100,
                                  (bg.B * rest + tint.B * percent) \ 100)
        End Function
    End Module
End Namespace

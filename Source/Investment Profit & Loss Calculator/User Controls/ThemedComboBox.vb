#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

Imports Theming

#End Region

#Region " ThemedComboBox "

''' <summary>
''' A native drop-down list with a fully buffered, palette-colored closed field.
''' The native combo box retains selection, keyboard input and drop-down behavior.
''' </summary>
Public NotInheritable Class ThemedComboBox ' NOSONAR
    Inherits ComboBox

#Region " Native Methods "

    ''' <summary>A rectangle in native client coordinates.</summary>
    <StructLayout(LayoutKind.Sequential)>
    Private Structure NativeRect
        ''' <summary>The left edge.</summary>
        Public Left As Integer
        ''' <summary>The top edge.</summary>
        Public Top As Integer
        ''' <summary>The right edge.</summary>
        Public Right As Integer
        ''' <summary>The bottom edge.</summary>
        Public Bottom As Integer
    End Structure

    ''' <summary>Native geometry and handles of a combo box.</summary>
    <StructLayout(LayoutKind.Sequential)>
    Private Structure ComboBoxInfo
        ''' <summary>The size of the structure in bytes.</summary>
        Public Size As UInteger
        ''' <summary>The selection field bounds.</summary>
        Public ItemBounds As NativeRect
        ''' <summary>The drop-down button bounds.</summary>
        Public ButtonBounds As NativeRect
        ''' <summary>The accessibility state of the button.</summary>
        Public ButtonState As UInteger
        ''' <summary>The combo box handle.</summary>
        Public ComboHandle As IntPtr
        ''' <summary>The selection field handle.</summary>
        Public ItemHandle As IntPtr
        ''' <summary>The drop-down list handle.</summary>
        Public ListHandle As IntPtr
    End Structure

    ''' <summary>Retrieves the native combo box geometry.</summary>
    ''' <param name="handle">The combo box handle.</param>
    ''' <param name="info">The size-initialized structure to receive the geometry.</param>
    ''' <returns>True if the geometry was retrieved.</returns>
    <DllImport("user32.dll", ExactSpelling:=True, SetLastError:=True)>
    Private Shared Function GetComboBoxInfo(handle As IntPtr, ByRef info As ComboBoxInfo) As <MarshalAs(UnmanagedType.Bool)> Boolean
    End Function

#End Region

#Region " Fields "

    ''' <summary>The current palette, including the default dark designer appearance.</summary>
    Private paletteField As ThemePalette = ThemePalette.Dark

#End Region

#Region " Constructors "

    ''' <summary>Initializes a new instance of the <see cref="ThemedComboBox"/> class.</summary>
    Public Sub New()
        MyBase.New()
        Me.DropDownStyle = ComboBoxStyle.DropDownList
        Me.FlatStyle = FlatStyle.Flat
        ' UserPaint bypasses the WinForms native flat adapter during WM_PAINT.
        ' OwnerDrawFixed also controls native selection-area paints during focus changes.
        Me.SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or
                    ControlStyles.OptimizedDoubleBuffer Or ControlStyles.Opaque Or
                    ControlStyles.ResizeRedraw, True)
        Me.DrawMode = DrawMode.OwnerDrawFixed
        Me.ItemHeight = Me.Font.Height
    End Sub

#End Region

#Region " Methods "

    ''' <summary>Applies the shared palette to the native field and its painted chrome.</summary>
    ''' <param name="palette">The palette to apply.</param>
    ''' <exception cref="ArgumentNullException">The palette is null.</exception>
    Friend Sub ApplyPalette(palette As ThemePalette)
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(palette)
#Else
        If palette Is Nothing Then Throw New ArgumentNullException(NameOf(palette))
#End If
        Me.paletteField = palette
        Me.BackColor = palette.InputBackColor
        Me.ForeColor = palette.TextColor
        Me.Invalidate()
    End Sub

    ''' <summary>Suppresses the separate background pass; the foreground paint covers the entire field.</summary>
    ''' <param name="pevent">The paint event data.</param>
    Protected Overrides Sub OnPaintBackground(pevent As PaintEventArgs)
        ' The complete client area is painted by OnPaint into the WinForms buffer.
    End Sub

    ''' <summary>Draws the entire closed field in one buffered paint operation.</summary>
    ''' <param name="e">The paint event data.</param>
    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        Dim palette As ThemePalette = If(Me.paletteField, ThemePalette.Dark)
        Dim bounds As Rectangle = Me.ClientRectangle
        Using background As New SolidBrush(palette.InputBackColor)
            e.Graphics.FillRectangle(background, bounds)
        End Using
        If bounds.Width < 4 OrElse bounds.Height < 4 Then Return

        Dim text As String = If(Me.SelectedIndex >= 0, Me.GetItemText(Me.SelectedItem), String.Empty)
        Me.DrawLabel(e.Graphics, Me.GetSelectionTextBounds(), text,
                     If(Me.Enabled, palette.TextColor, palette.DisabledTextColor))
        Me.PaintChrome(e.Graphics)
    End Sub

    ''' <summary>Draws native list items and direct selection-field updates using the same palette.</summary>
    ''' <param name="e">The native owner-draw event data.</param>
    Protected Overrides Sub OnDrawItem(e As DrawItemEventArgs)
        Dim palette As ThemePalette = If(Me.paletteField, ThemePalette.Dark)
        Dim edit As Boolean = (e.State And DrawItemState.ComboBoxEdit) <> 0
        Dim selected As Boolean = Not edit AndAlso (e.State And DrawItemState.Selected) <> 0
        Dim disabled As Boolean = Not Me.Enabled OrElse (e.State And DrawItemState.Disabled) <> 0
        Dim background As Color = If(selected, palette.AccentColor, palette.InputBackColor)
        Dim foreground As Color = If(disabled, palette.DisabledTextColor,
                                     If(selected, palette.AccentTextColor, palette.TextColor))
        Using brush As New SolidBrush(background)
            e.Graphics.FillRectangle(brush, e.Bounds)
        End Using
        If e.Index >= 0 AndAlso e.Index < Me.Items.Count Then
            Dim textBounds As Rectangle
            If edit Then
                ' Native focus/selection paints and buffered WM_PAINT must use the same text origin.
                textBounds = Me.GetSelectionTextBounds()
            Else
                textBounds = e.Bounds
                textBounds.Inflate(-2, 0)
            End If

            ' A native owner-draw request owns only the supplied item rectangle.
            Dim state As GraphicsState = e.Graphics.Save()
            Try
                e.Graphics.SetClip(e.Bounds, CombineMode.Intersect)
                Me.DrawLabel(e.Graphics, textBounds, Me.GetItemText(Me.Items(e.Index)), foreground)
            Finally
                e.Graphics.Restore(state)
            End Try
        End If
        ' The closed field must never receive the native white focus outline.
        ' The open list retains a visible selected item using the palette accent.
        MyBase.OnDrawItem(e)
    End Sub

    ''' <summary>Gets one canonical text rectangle for both closed-field drawing paths.</summary>
    ''' <returns>The padded selection field rectangle in client coordinates.</returns>
    Private Function GetSelectionTextBounds() As Rectangle
        Dim bounds As Rectangle = Me.ClientRectangle
        Dim info As New ComboBoxInfo With {.Size = CUInt(Marshal.SizeOf(GetType(ComboBoxInfo)))}

        If Me.IsHandleCreated AndAlso GetComboBoxInfo(Me.Handle, info) Then
            Dim itemBounds As Rectangle = Rectangle.FromLTRB(info.ItemBounds.Left, info.ItemBounds.Top,
                                                             info.ItemBounds.Right, info.ItemBounds.Bottom)
            If itemBounds.Width > 4 AndAlso itemBounds.Height > 0 Then
                itemBounds.Inflate(-2, 0)
                Return itemBounds
            End If
        End If

        ' During handle creation or destruction native geometry may not yet be available.
        ' Both paint paths use the same deterministic client-area fallback in that state.
        Dim buttonWidth As Integer = Math.Min(SystemInformation.HorizontalScrollBarArrowWidth,
                                              Math.Max(0, bounds.Width - 2))
        Dim rightToLeft As Boolean = Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Return New Rectangle(bounds.Left + If(rightToLeft, buttonWidth + 4, 3),
                             bounds.Top + 1, Math.Max(0, bounds.Width - buttonWidth - 6),
                             Math.Max(0, bounds.Height - 2))
    End Function

    ''' <summary>Draws single-line text without interpreting ampersands as mnemonics.</summary>
    ''' <param name="graphics">The target graphics.</param>
    ''' <param name="bounds">The text bounds.</param>
    ''' <param name="text">The displayed item.</param>
    ''' <param name="color">The text color.</param>
    Private Sub DrawLabel(graphics As Graphics, bounds As Rectangle, text As String, color As Color)
        If bounds.Width <= 0 OrElse bounds.Height <= 0 Then Return
        Dim flags As TextFormatFlags = TextFormatFlags.SingleLine Or TextFormatFlags.VerticalCenter Or
                                       TextFormatFlags.EndEllipsis Or TextFormatFlags.NoPrefix Or
                                       TextFormatFlags.NoPadding Or TextFormatFlags.PreserveGraphicsClipping
        If Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes Then
            flags = flags Or TextFormatFlags.RightToLeft Or TextFormatFlags.Right
        End If
        TextRenderer.DrawText(graphics, text, Me.Font, bounds, color, flags)
    End Sub

    ''' <summary>Recolors the client outline and arrow area without painting the selected item.</summary>
    ''' <param name="graphics">The target graphics surface.</param>
    Private Sub PaintChrome(graphics As Graphics)
        Dim bounds As Rectangle = Me.ClientRectangle
        If bounds.Width < 4 OrElse bounds.Height < 4 Then Return

        Dim palette As ThemePalette = If(Me.paletteField, ThemePalette.Dark)
        Dim borderColor As Color = If(Not Me.Enabled, palette.InputDisabledBorderColor,
                                      palette.InputBorderColor)
        Dim arrowColor As Color = If(Me.Enabled, palette.SecondaryTextColor, palette.DisabledTextColor)
        Dim buttonColor As Color = If(Me.Enabled, palette.ButtonBackColor, palette.InputBackColor)

        ' WinForms FlatComboAdapter uses the system horizontal scroll arrow width for this rectangle.
        ' Cover the native arrow background and its white separator, but leave the selected text untouched.
        Dim buttonWidth As Integer = Math.Min(SystemInformation.HorizontalScrollBarArrowWidth, bounds.Width - 2)
        Dim rightToLeft As Boolean = Me.RightToLeft = System.Windows.Forms.RightToLeft.Yes
        Dim buttonLeft As Integer = If(rightToLeft, bounds.Left + 1, bounds.Right - 1 - buttonWidth)
        Dim buttonBounds As New Rectangle(buttonLeft, bounds.Top + 1, buttonWidth, bounds.Height - 2)
        Dim separatorX As Integer = If(rightToLeft, buttonBounds.Right - 1, buttonBounds.Left)

        Using buttonBrush As New SolidBrush(buttonColor),
              arrowBrush As New SolidBrush(arrowColor),
              borderPen As New Pen(borderColor)
            graphics.FillRectangle(buttonBrush, buttonBounds)
            graphics.DrawRectangle(borderPen, bounds.Left, bounds.Top, bounds.Width - 1, bounds.Height - 1)
            graphics.DrawLine(borderPen, separatorX, bounds.Top + 1, separatorX, bounds.Bottom - 2)

            Dim centerX As Integer = buttonBounds.Left + buttonBounds.Width \ 2
            Dim centerY As Integer = buttonBounds.Top + buttonBounds.Height \ 2
            Dim halfWidth As Integer = Math.Min(Math.Max(2, CInt(Math.Round(2.0R * Me.DeviceDpi / 96.0R))),
                                               (buttonBounds.Width - 2) \ 2)
            If halfWidth > 0 Then
                graphics.FillPolygon(arrowBrush, New Point() {
                    New Point(centerX - halfWidth, centerY - 1),
                    New Point(centerX + halfWidth, centerY - 1),
                    New Point(centerX, centerY + halfWidth)})
            End If
        End Using
    End Sub

    ''' <summary>Refreshes the buffered field when its selection changes.</summary>
    ''' <param name="e">The event data.</param>
    Protected Overrides Sub OnSelectedIndexChanged(e As EventArgs)
        MyBase.OnSelectedIndexChanged(e)
        Me.Invalidate()
    End Sub

    ''' <summary>Keeps owner-drawn item height synchronized with the inherited font.</summary>
    ''' <param name="e">The event data.</param>
    Protected Overrides Sub OnFontChanged(e As EventArgs)
        MyBase.OnFontChanged(e)
        If Me.DrawMode = DrawMode.OwnerDrawFixed Then
            Me.ItemHeight = Me.Font.Height
        End If
        Me.Invalidate()
    End Sub

    ''' <summary>Repaints the neutral border when the native field receives focus.</summary>
    ''' <param name="e">The event data.</param>
    Protected Overrides Sub OnGotFocus(e As EventArgs)
        MyBase.OnGotFocus(e)
        Me.Invalidate()
    End Sub

    ''' <summary>Repaints the neutral border when the native field loses focus.</summary>
    ''' <param name="e">The event data.</param>
    Protected Overrides Sub OnLostFocus(e As EventArgs)
        MyBase.OnLostFocus(e)
        Me.Invalidate()
    End Sub

    ''' <summary>Refreshes the native field when its enabled state changes.</summary>
    ''' <param name="e">The event data.</param>
    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Me.Invalidate()
    End Sub

    ''' <summary>Refreshes the field when the drop-down list opens.</summary>
    ''' <param name="e">The event data.</param>
    Protected Overrides Sub OnDropDown(e As EventArgs)
        MyBase.OnDropDown(e)
        Me.Invalidate()
    End Sub

    ''' <summary>Refreshes the field when the native drop-down list closes.</summary>
    ''' <param name="e">The event data.</param>
    Protected Overrides Sub OnDropDownClosed(e As EventArgs)
        MyBase.OnDropDownClosed(e)
        Me.Invalidate()
    End Sub

#End Region

End Class

#End Region

#Region " Option Statements "

Option Strict Off
Option Explicit On
Option Infer Off

#End Region


Imports System.Diagnostics
Imports System.Drawing.Imaging
Imports System.Globalization
Imports System.Runtime.InteropServices

Imports FormExtensions

Imports Core

Imports Theming

''' <summary>
''' Provides the main investment profit and loss calculator, including live input validation, display preferences and screenshot capture.
''' </summary>
Public NotInheritable Class Form1 ' NOSONAR

    ''' <summary>
    ''' The latest parsed amount of invested capital, or zero when parsing fails.
    ''' </summary>
    Private invested As Double

    ''' <summary>
    ''' The latest parsed asset entry price, or zero when parsing fails.
    ''' </summary>
    Private currentPrice As Double

    ''' <summary>
    ''' The latest parsed asset target price, with negative values normalized to zero.
    ''' </summary>
    Private targetPrice As Double

    ''' <summary>
    ''' The latest parsed leverage multiplier. The initial value is one.
    ''' </summary>
    Private leverage As Double = 1

#Region " Theming "

    ''' <summary>
    ''' The palette of the theme currently applied to the window, which follows the Windows app mode (dark/light).
    ''' </summary>
    Private currentPaletteField As ThemePalette = ThemePalette.FromDarkMode(WindowsTheme.IsAppDarkModeEnabled())

    ''' <summary>
    ''' Gets the palette of the theme currently applied to the window.
    ''' </summary>
    '''
    ''' <value>
    ''' The currently applied theme palette.
    ''' </value>
    Friend ReadOnly Property CurrentPalette As ThemePalette
        Get
            Return Me.currentPaletteField
        End Get
    End Property

    ''' <summary>
    ''' Initializes a new instance of the <see cref="Form1" /> class.
    ''' </summary>
    '''
    ''' <exception cref="InvalidOperationException">
    ''' Thrown when the saved currency or decimal separator preference is invalid.
    ''' </exception>
    Public Sub New()
        Me.InitializeComponent()
        Me.ApplyTheme(Me.currentPaletteField)
        Me.ApplyDisplayFormat(Form1.LoadDisplayFormatFromSettings(), persist:=False)
    End Sub

    ''' <summary>
    ''' Raises the <see cref="Control.HandleCreated"/> event and applies the native dark title bar when the current palette is dark.
    ''' </summary>
    '''
    ''' <param name="e">
    ''' The event data associated with creation of the window handle.
    ''' </param>
    '''
    ''' <remarks>
    ''' The title bar theme is applied when the handle is created, including handle recreation, rather than waiting until the form is loaded.
    ''' </remarks>
    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)

        If Me.currentPaletteField.IsDark Then
            WindowsTheme.SetImmersiveDarkMode(Me.Handle, enabled:=True)
        End If
    End Sub

    ''' <summary>
    ''' Processes Windows messages.
    ''' <para />
    ''' When the user switches between the light and dark modes in the Windows settings, Windows broadcasts
    ''' WM_SETTINGCHANGE with the "ImmersiveColorSet" parameter to all top-level windows,
    ''' and the theme of the window is updated immediately.
    ''' </summary>
    '''
    ''' <param name="m">
    ''' The Windows message to process, passed by reference.
    ''' </param>
    Protected Overrides Sub WndProc(ByRef m As Message)
        MyBase.WndProc(m)

        If WindowsTheme.IsColorModeChangeMessage(m.Msg, m.LParam) Then
            Me.ApplyThemeMode(WindowsTheme.IsAppDarkModeEnabled())
        End If
    End Sub

    ''' <summary>
    ''' Applies the dark or light theme to the window and its title bar, if it is not already applied.
    ''' </summary>
    '''
    ''' <param name="isDarkMode">
    ''' <see langword="True" /> to apply the dark theme; <see langword="False" /> to apply the light theme.
    ''' </param>
    Friend Sub ApplyThemeMode(isDarkMode As Boolean)

        If isDarkMode = Me.currentPaletteField.IsDark Then
            Return
        End If

        Me.currentPaletteField = ThemePalette.FromDarkMode(isDarkMode)
        Me.ApplyTheme(Me.currentPaletteField)
        Me.CalculatePL() ' Updates the color of the result.

        If Me.IsHandleCreated AndAlso WindowsTheme.SetImmersiveDarkMode(Me.Handle, isDarkMode) Then
            WindowsTheme.RedrawNonClientArea(Me.Handle, isActive:=Form.ActiveForm Is Me)
        End If
    End Sub

    ''' <summary>
    ''' Applies the colors of the specified palette to the window and its controls.
    ''' </summary>
    '''
    ''' <param name="palette">
    ''' The palette to apply.
    ''' </param>
    '''
    ''' <exception cref="ArgumentNullException">
    ''' Thrown when <paramref name="palette"/> is <see langword="Nothing"/>.
    ''' </exception>
    Private Sub ApplyTheme(palette As ThemePalette)

#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(palette)
#Else
        If palette Is Nothing Then
            Throw New ArgumentNullException(NameOf(palette))
        End If
#End If

        Me.SuspendLayout()

        Me.BackColor = palette.WindowBackColor
        Me.ForeColor = palette.TextColor

        For Each caption As Label In New Label() {Me.LabelInvestedMoney, Me.LabelLeverage, Me.LabelCurrentPrice, Me.LabelTargetPrice}
            caption.ForeColor = palette.SecondaryTextColor
        Next

        For Each frame As InputFrame In New InputFrame() {Me.FrameInvestedMoney, Me.FrameLeverage, Me.FrameCurrentPrice, Me.FrameTargetPrice, Me.FrameTargetPercent}
            frame.BackColor = palette.InputBackColor
            frame.BorderColor = palette.InputBorderColor
            frame.FocusedBorderColor = palette.FocusBorderColor
            frame.DisabledBorderColor = palette.InputDisabledBorderColor
            frame.ErrorBorderColor = palette.ErrorColor
        Next

        For Each textBox As CustomTextBox In New CustomTextBox() {Me.TextBoxCurrentPrice, Me.TextBoxTargetPrice}
            textBox.BackColor = palette.InputBackColor
            textBox.ForeColor = palette.TextColor
            textBox.HintForeColor = palette.DisabledTextColor
        Next

        For Each numeric As ThemedNumericUpDown In New ThemedNumericUpDown() {Me.NumericUpDownInvestedMoney, Me.NumericUpDownLeverage, Me.NumericUpDownTargetPrice}
            numeric.BackColor = palette.InputBackColor
            numeric.ForeColor = palette.TextColor
            numeric.ButtonBackColor = palette.InputBackColor
            numeric.ButtonHoverBackColor = palette.ButtonHoverBackColor
            numeric.ButtonPressedBackColor = palette.ButtonPressedBackColor
            numeric.ArrowColor = palette.SecondaryTextColor
            numeric.DisabledArrowColor = palette.DisabledTextColor
        Next

        Me.PanelResult.BackColor = palette.CardBackColor
        Me.PanelResult.BorderColor = palette.CardBorderColor
        Me.LabelProfitCaption.ForeColor = palette.SecondaryTextColor

        For Each button As ButtonBase In New ButtonBase() {Me.ButtonClear, Me.ButtonMakeScreenshot, Me.RadioButtonTargetPriceFixed, Me.RadioButtonTargetPricePercent, Me.ButtonCurrency, Me.ButtonDecimalSeparator, Me.ButtonGitHub}
            Form1.ApplyFlatButtonColors(button, palette)
        Next
        Me.UpdateTargetModeButtonColors()
        Me.UpdateGitHubButtonImage(palette)

        Me.CheckBoxAlwaysOnTop.BackColor = palette.WindowBackColor
        Me.CheckBoxAlwaysOnTop.ForeColor = palette.TextColor
        Me.CheckBoxAlwaysOnTop.FlatAppearance.CheckedBackColor = palette.InputBackColor
        Me.CheckBoxAlwaysOnTop.FlatAppearance.MouseOverBackColor = palette.WindowBackColor
        Me.CheckBoxAlwaysOnTop.FlatAppearance.MouseDownBackColor = palette.WindowBackColor
        Me.UpdateAlwaysOnTopCheckBoxColors()

        Me.ResumeLayout()
    End Sub

    ''' <summary>
    ''' Applies the colors of the specified palette to a flat button.
    ''' </summary>
    '''
    ''' <param name="button">
    ''' The button whose flat appearance is updated.
    ''' </param>
    '''
    ''' <param name="palette">
    ''' The theme palette supplying the button colors.
    ''' </param>
    Private Shared Sub ApplyFlatButtonColors(button As ButtonBase, palette As ThemePalette)
        button.UseVisualStyleBackColor = False
        button.FlatStyle = FlatStyle.Flat
        button.BackColor = palette.ButtonBackColor
        button.ForeColor = palette.TextColor
        button.FlatAppearance.BorderSize = 1
        button.FlatAppearance.BorderColor = palette.ButtonBorderColor
        button.FlatAppearance.MouseOverBackColor = palette.ButtonHoverBackColor
        button.FlatAppearance.MouseDownBackColor = palette.ButtonPressedBackColor
    End Sub

    ''' <summary>
    ''' Updates the colors of the "Price" / "Percent" segmented buttons, highlighting the selected one.
    ''' </summary>
    Private Sub UpdateTargetModeButtonColors()
        Dim palette As ThemePalette = Me.currentPaletteField

        For Each segment As RadioButton In New RadioButton() {Me.RadioButtonTargetPriceFixed, Me.RadioButtonTargetPricePercent}
            segment.FlatAppearance.CheckedBackColor = palette.AccentColor
            If segment.Checked Then
                segment.ForeColor = palette.AccentTextColor
                segment.FlatAppearance.BorderColor = palette.AccentColor
                segment.FlatAppearance.MouseOverBackColor = palette.AccentColor
                segment.FlatAppearance.MouseDownBackColor = palette.AccentColor
            Else
                segment.ForeColor = palette.TextColor
                segment.FlatAppearance.BorderColor = palette.ButtonBorderColor
                segment.FlatAppearance.MouseOverBackColor = palette.ButtonHoverBackColor
                segment.FlatAppearance.MouseDownBackColor = palette.ButtonPressedBackColor
            End If
        Next
    End Sub

    ''' <summary>
    ''' Updates the border color of the "Always on top" check box, highlighting it when checked.
    ''' </summary>
    Private Sub UpdateAlwaysOnTopCheckBoxColors()
        Me.CheckBoxAlwaysOnTop.FlatAppearance.BorderColor =
            If(Me.CheckBoxAlwaysOnTop.Checked, Me.currentPaletteField.FocusBorderColor, Me.currentPaletteField.InputBorderColor)
    End Sub

#End Region

#Region " Display Format "

    ''' <summary>
    ''' The URL of the source code repository of the application.
    ''' </summary>
    Friend Const RepositoryUrl As String = "https://github.com/ElektroStudios/Investment-Profit-Loss-Calculator"

    ''' <summary>
    ''' The display format (currency and decimal separator) currently applied to the window.
    ''' <para />
    ''' It is initialized with the default format, because <see cref="Form1.InitializeComponent" /> already raises
    ''' events that format values; the saved format is applied right after it, in the constructor.
    ''' </summary>
    Private displayFormatField As DisplayFormat = DisplayFormat.Default

    ''' <summary>
    ''' Gets the display format (currency and decimal separator) currently applied to the window.
    ''' </summary>
    '''
    ''' <value>
    ''' The currently applied currency and decimal separator preferences.
    ''' </value>
    Friend ReadOnly Property CurrentDisplayFormat As DisplayFormat
        Get
            Return Me.displayFormatField
        End Get
    End Property

    ''' <summary>
    ''' Applies the specified display format (currency and decimal separator) to the window:
    ''' the displayed prices, amounts and numeric controls are reformatted, keeping their values.
    ''' </summary>
    '''
    ''' <param name="format">
    ''' The display format to apply.
    ''' </param>
    '''
    ''' <param name="persist">
    ''' <see langword="True" /> to save the format in the user settings, so it is restored the next time.
    ''' </param>
    '''
    ''' <exception cref="ArgumentNullException">
    ''' Thrown when <paramref name="format" /> is <see langword="Nothing" />.
    ''' </exception>
    Friend Sub ApplyDisplayFormat(format As DisplayFormat, persist As Boolean)

#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(format)
#Else
        If format Is Nothing Then
            Throw New ArgumentNullException(NameOf(format))
        End If
#End If

        ' The prices are parsed with the previous format, before switching to the new one.
        Dim previousFormat As DisplayFormat = Me.displayFormatField
        Dim currentPriceText As String = Form1.ConvertPriceText(Me.TextBoxCurrentPrice.Text, previousFormat, format)
        Dim targetPriceText As String = Form1.ConvertPriceText(Me.TextBoxTargetPrice.Text, previousFormat, format)

        Me.displayFormatField = format

        ' The numeric up/down controls display and parse numbers using the culture of the thread.
        Application.CurrentCulture = format.Culture
        For Each numeric As ThemedNumericUpDown In New ThemedNumericUpDown() {Me.NumericUpDownInvestedMoney, Me.NumericUpDownLeverage, Me.NumericUpDownTargetPrice}
            numeric.RefreshText()
        Next

        Me.TextBoxCurrentPrice.Text = currentPriceText
        If Me.TextBoxTargetPrice.Enabled Then
            ' In "Percent" mode the target price was already regenerated from the entry price.
            Me.TextBoxTargetPrice.Text = targetPriceText
        End If

        Dim zeroHint As String = ProfitLossCalculator.FormatPrice(0, format)
        Me.TextBoxCurrentPrice.Hint = zeroHint
        Me.TextBoxTargetPrice.Hint = zeroHint

        Me.LabelInvestedMoney.Text = $"Amount invested ({format.CurrencySymbol})"
        Me.UpdateDisplayFormatButtons()
        Me.CalculatePL()

        If persist Then
            Form1.SaveDisplayFormatToSettings(format)
        End If
    End Sub

    ''' <summary>
    ''' Converts a price text from a display format to another (e.g. "1,344.00" to "1.344,00").
    ''' <para />
    ''' Empty or invalid text is returned unchanged.
    ''' </summary>
    '''
    ''' <param name="text">
    ''' The original price text to convert.
    ''' </param>
    '''
    ''' <param name="sourceFormat">
    ''' The display format used to parse the original text.
    ''' </param>
    '''
    ''' <param name="targetFormat">
    ''' The display format used to represent the parsed price.
    ''' </param>
    '''
    ''' <returns>
    ''' The price formatted with <paramref name="targetFormat"/> if parsing succeeds; otherwise, the original text.
    ''' </returns>
    '''
    ''' <exception cref="ArgumentNullException">
    ''' Thrown when <paramref name="text"/> or <paramref name="sourceFormat"/> is <see langword="Nothing"/>, or when parsing succeeds and <paramref name="targetFormat"/> is <see langword="Nothing"/>.
    ''' </exception>
    Friend Shared Function ConvertPriceText(text As String, sourceFormat As DisplayFormat, targetFormat As DisplayFormat) As String
        Dim price As Double
        Return If(ProfitLossCalculator.TryParsePrice(text, sourceFormat, price), ProfitLossCalculator.FormatPrice(price, targetFormat), text)
    End Function

    ''' <summary>
    ''' Updates the text and tooltips of the currency and decimal separator buttons.
    ''' </summary>
    Private Sub UpdateDisplayFormatButtons()
        Dim format As DisplayFormat = Me.displayFormatField

        Me.ButtonCurrency.Text = format.CurrencySymbol
        Me.ToolTipMain.SetToolTip(Me.ButtonCurrency,
            If(format.Currency = CurrencyKind.Euro,
               "Currency: euro (€). Click to switch to US dollar ($).",
               "Currency: US dollar ($). Click to switch to euro (€)."))

        Me.ButtonDecimalSeparator.Text = format.FormatNumber(1000, "#,##0.00")
        Me.ToolTipMain.SetToolTip(Me.ButtonDecimalSeparator,
            If(format.DecimalSeparator = DecimalSeparatorKind.Comma,
               "Decimal separator: comma (1.000,00). Click to switch to dot (1,000.00).",
               "Decimal separator: dot (1,000.00). Click to switch to comma (1.000,00)."))
    End Sub

    ''' <summary>
    ''' Switches between US dollars and euros, updates the displayed values and persists the currency preference.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The currency selector button.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The click event data.
    ''' </param>
    Private Sub ButtonCurrency_Click(sender As Object, e As EventArgs) Handles ButtonCurrency.Click
        Dim currency As CurrencyKind = If(Me.displayFormatField.Currency = CurrencyKind.Euro, CurrencyKind.UsDollar, CurrencyKind.Euro)
        Me.ApplyDisplayFormat(Me.displayFormatField.WithCurrency(currency), persist:=True)
    End Sub

    ''' <summary>
    ''' Switches the preferred decimal separator between a dot and a comma, updates the displayed values and persists the preference.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The decimal separator selector button.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The click event data.
    ''' </param>
    Private Sub ButtonDecimalSeparator_Click(sender As Object, e As EventArgs) Handles ButtonDecimalSeparator.Click
        Dim separator As DecimalSeparatorKind = If(Me.displayFormatField.DecimalSeparator = DecimalSeparatorKind.Comma, DecimalSeparatorKind.Dot, DecimalSeparatorKind.Comma)
        Me.ApplyDisplayFormat(Me.displayFormatField.WithDecimalSeparator(separator), persist:=True)
    End Sub

    ''' <summary>
    ''' Loads the display format saved in the user settings.
    ''' </summary>
    '''
    ''' <returns>
    ''' The display format reconstructed from the saved currency and decimal separator preferences.
    ''' </returns>
    '''
    ''' <exception cref="InvalidOperationException">
    ''' Thrown when the saved settings contain an invalid value.
    ''' </exception>
    Friend Shared Function LoadDisplayFormatFromSettings() As DisplayFormat
        Return Form1.ParseDisplayFormat(My.Settings.Currency, My.Settings.DecimalSeparator)
    End Function

    ''' <summary>
    ''' Saves the specified display format in the user settings.
    ''' </summary>
    '''
    ''' <param name="format">
    ''' The currency and decimal separator preferences to persist.
    ''' </param>
    '''
    ''' <exception cref="ArgumentNullException">
    ''' Thrown when <paramref name="format"/> is <see langword="Nothing"/>.
    ''' </exception>
    Friend Shared Sub SaveDisplayFormatToSettings(format As DisplayFormat)
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(format)
#Else
        If format Is Nothing Then
            Throw New ArgumentNullException(NameOf(format))
        End If
#End If

        My.Settings.Currency = format.Currency.ToString()
        My.Settings.DecimalSeparator = format.DecimalSeparator.ToString()
        My.Settings.Save()
    End Sub

    ''' <summary>
    ''' Parses a display format from the names of its currency and decimal separator, as saved in the settings.
    ''' </summary>
    '''
    ''' <param name="currencyName">
    ''' The name of a <see cref="CurrencyKind" /> value (e.g. "Euro").
    ''' </param>
    '''
    ''' <param name="decimalSeparatorName">
    ''' The name of a <see cref="DecimalSeparatorKind" /> value (e.g. "Comma").
    ''' </param>
    '''
    ''' <returns>
    ''' A display format containing the specified currency and decimal separator.
    ''' </returns>
    '''
    ''' <exception cref="InvalidOperationException">
    ''' Thrown when a name is not a valid value.
    ''' </exception>
    Friend Shared Function ParseDisplayFormat(currencyName As String, decimalSeparatorName As String) As DisplayFormat

        Dim currency As CurrencyKind
        If Not [Enum].TryParse(currencyName, ignoreCase:=False, result:=currency) OrElse
           Not [Enum].IsDefined(GetType(CurrencyKind), currency) OrElse
           Not String.Equals(currency.ToString(), currencyName, StringComparison.Ordinal) Then
            Throw New InvalidOperationException($"Invalid currency in the user settings: ""{currencyName}"".")
        End If

        Dim decimalSeparator As DecimalSeparatorKind
        If Not [Enum].TryParse(decimalSeparatorName, ignoreCase:=False, result:=decimalSeparator) OrElse
           Not [Enum].IsDefined(GetType(DecimalSeparatorKind), decimalSeparator) OrElse
           Not String.Equals(decimalSeparator.ToString(), decimalSeparatorName, StringComparison.Ordinal) Then
            Throw New InvalidOperationException($"Invalid decimal separator in the user settings: ""{decimalSeparatorName}"".")
        End If

        Return New DisplayFormat(currency, decimalSeparator)
    End Function

#End Region

#Region " GitHub "

    ''' <summary>
    ''' Updates the GitHub button image: the white mark for the dark theme and the black mark for the light theme,
    ''' scaled to the size of the button.
    ''' </summary>
    '''
    ''' <param name="palette">
    ''' The theme palette used to select the appropriate GitHub mark.
    ''' </param>
    Private Sub UpdateGitHubButtonImage(palette As ThemePalette)

        Dim side As Integer = Math.Max(8, CInt(Math.Round(Me.ButtonGitHub.ClientSize.Height * 0.62)))
        Dim scaled As Bitmap

        ' My.Resources returns a new Bitmap on each call, so it is disposed after scaling it.
        Using source As Bitmap = If(palette.IsDark, My.Resources.GitHub_Invertocat_White, My.Resources.GitHub_Invertocat_Black)
            scaled = Form1.ScaleImage(source, side)
        End Using

        Dim previous As Image = Me.ButtonGitHub.Image
        Me.ButtonGitHub.Image = scaled
        previous?.Dispose()
    End Sub

    ''' <summary>
    ''' Scales an image to fit in a square of the specified side, keeping its aspect ratio, with high quality.
    ''' </summary>
    '''
    ''' <param name="source">
    ''' The source image to scale.
    ''' </param>
    '''
    ''' <param name="side">
    ''' The width and height, in pixels, of the square output bitmap.
    ''' </param>
    '''
    ''' <returns>
    ''' A new square bitmap containing the scaled, centered image on a transparent background. The caller owns the returned bitmap and must dispose it.
    ''' </returns>
    '''
    ''' <exception cref="ArgumentNullException">
    ''' Thrown when <paramref name="source"/> is <see langword="Nothing"/>.
    ''' </exception>
    ''' <exception cref="ArgumentOutOfRangeException">
    ''' Thrown when <paramref name="side"/> is zero or negative.
    ''' </exception>
    Friend Shared Function ScaleImage(source As Image, side As Integer) As Bitmap

#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(source)
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(side)
#Else
        If source Is Nothing Then
            Throw New ArgumentNullException(NameOf(source))
        End If
        If side <= 0 Then
            Throw New ArgumentOutOfRangeException(NameOf(side), side, "The side must be greater than zero.")
        End If
#End If

        Dim ratio As Double = Math.Min(side / source.Width, side / source.Height)
        Dim width As Integer = Math.Max(1, CInt(Math.Round(source.Width * ratio)))
        Dim height As Integer = Math.Max(1, CInt(Math.Round(source.Height * ratio)))

        Dim result As New Bitmap(side, side, PixelFormat.Format32bppArgb)
        Using g As Graphics = Graphics.FromImage(result)
            g.InterpolationMode = Drawing2D.InterpolationMode.HighQualityBicubic
            g.PixelOffsetMode = Drawing2D.PixelOffsetMode.HighQuality
            g.SmoothingMode = Drawing2D.SmoothingMode.HighQuality
            g.DrawImage(source, New Rectangle((side - width) \ 2, (side - height) \ 2, width, height))
        End Using
        Return result
    End Function

    ''' <summary>
    ''' Opens the project repository in the default web browser.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The GitHub repository button.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The click event data.
    ''' </param>
    Private Sub ButtonGitHub_Click(sender As Object, e As EventArgs) Handles ButtonGitHub.Click
        ' UseShellExecute is required to open the URL with the default web browser.
        Using Process.Start(New ProcessStartInfo(RepositoryUrl) With {.UseShellExecute = True})
        End Using
    End Sub

    ''' <summary>
    ''' Disposes the scaled GitHub button image owned by this form.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The form being disposed.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The disposal event data.
    ''' </param>
    Private Sub Form1_Disposed(sender As Object, e As EventArgs) Handles Me.Disposed
        ' Button does not dispose its Image, and the scaled images are owned by this window.
        Me.ButtonGitHub.Image?.Dispose()
    End Sub

#End Region

    ''' <summary>
    ''' Applies the selected numeric culture and sets the window title to include the application version.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The form being loaded.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The load event data.
    ''' </param>
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' The numeric up/down controls display and parse numbers using the culture of the thread.
        Application.CurrentCulture = Me.displayFormatField.Culture

        Me.Text = $"{My.Application.Info.Title} {My.Application.Info.Version.ToString(2)}"
    End Sub

    ''' <summary>
    ''' Reads the live invested amount without forcing edit validation, updates its error indicator and recalculates the result.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The invested amount numeric input control.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The text change or value change event data.
    ''' </param>
    '''
    ''' <remarks>
    ''' The live edit text is read rather than the Value property to avoid formatting the input and moving the caret during typing.
    ''' </remarks>
    Private Sub NumericUpDownInvestedMoney_TextChanged(sender As Object, e As EventArgs) Handles NumericUpDownInvestedMoney.TextChanged, NumericUpDownInvestedMoney.ValueChanged
        ' Value is not read here: reading it while typing reformats the text and moves the caret to the beginning.
        Dim value As Decimal
        Dim isValid As Boolean = Me.NumericUpDownInvestedMoney.TryGetEditValue(value)
        Me.invested = CDbl(value)
        Me.FrameInvestedMoney.HasError = Form1.IsInvalidInput(Me.NumericUpDownInvestedMoney.Text, isValid)
        Me.CalculatePL()
    End Sub

    ''' <summary>
    ''' Restores the minimum invested amount when the control loses focus with an empty or whitespace-only edit.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The invested amount numeric input control that lost focus.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The focus loss event data.
    ''' </param>
    Private Sub NumericUpDownInvestedMoney_LostFocus(sender As Object, e As EventArgs) Handles NumericUpDownInvestedMoney.LostFocus
        Dim num As NumericUpDown = DirectCast(sender, NumericUpDown)
        If String.IsNullOrWhiteSpace(num.Text) Then
            num.Text = num.Minimum
        End If
    End Sub

    ''' <summary>
    ''' Reads the entry price, updates its error indicator, synchronizes the dependent target input and recalculates the result.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The entry price text box.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The text change event data.
    ''' </param>
    Private Sub TextBoxcurrentPrice_TextChanged(sender As Object, e As EventArgs) Handles TextBoxCurrentPrice.TextChanged
        Dim isValid As Boolean = ProfitLossCalculator.TryParsePrice(Me.TextBoxCurrentPrice.Text, Me.displayFormatField, Me.currentPrice)
        Me.FrameCurrentPrice.HasError = Form1.IsInvalidInput(Me.TextBoxCurrentPrice.Text, isValid)

        If Me.RadioButtonTargetPricePercent.Checked Then
            ' In "Percent" mode the percentage is the source of truth: only the target price is recalculated.
            Me.UpdateTargetPriceFromPercent()
        ElseIf Me.targetPrice <> 0 Then
            Me.UpdateNumericUpDownTargetPrice()
        End If
        Me.CalculatePL()
    End Sub

    ''' <summary>
    ''' Reads the target price, normalizes negative values to zero, updates validation and synchronizes the percentage when price mode is active.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The target price text box.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The text change event data.
    ''' </param>
    '''
    ''' <remarks>
    ''' In percentage mode, the displayed target price is derived from the percentage and does not update the percentage input.
    ''' </remarks>
    Private Sub TextBoxtargetPrice_TextChanged(sender As Object, e As EventArgs) Handles TextBoxTargetPrice.TextChanged
        Dim tb As CustomTextBox = DirectCast(sender, CustomTextBox)
        Dim isValid As Boolean = ProfitLossCalculator.TryParsePrice(tb.Text, Me.displayFormatField, Me.targetPrice)
        If Me.targetPrice < 0 Then
            Me.targetPrice = 0
            tb.Text = ProfitLossCalculator.FormatPrice(0, Me.displayFormatField)
            Return ' The assignment above raised this event again with the corrected text.
        End If
        Me.FrameTargetPrice.HasError = Form1.IsInvalidInput(tb.Text, isValid)

        ' In "Percent" mode the target price is calculated from the percentage, so the percentage is not recalculated
        ' from the (rounded) target price.
        If tb.Enabled Then
            Me.UpdateNumericUpDownTargetPrice()
            Me.CalculatePL()
        End If
    End Sub

    ''' <summary>
    ''' Suppresses typed characters that are not permitted in price input fields.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The price text box receiving the keystroke.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The keystroke event data, including the typed character and the handled flag.
    ''' </param>
    Private Sub PriceTextBox_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextBoxCurrentPrice.KeyPress, TextBoxTargetPrice.KeyPress
        If Not Form1.IsAllowedPriceChar(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

    ''' <summary>
    ''' Formats valid price text when either price input loses focus.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The price text box losing focus.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The focus loss event data.
    ''' </param>
    Private Sub PriceTextBox_Leave(sender As Object, e As EventArgs) Handles TextBoxCurrentPrice.Leave, TextBoxTargetPrice.Leave
        Me.FormatPriceText(DirectCast(sender, TextBox))
    End Sub

    ''' <summary>
    ''' Determines whether the specified character can be typed in a price text box:
    ''' digits, the dot and the comma (decimal and thousands separators) and control characters
    ''' (e.g. backspace, or Ctrl+C / Ctrl+V / Ctrl+X / Ctrl+Z / Ctrl+A).
    ''' <para />
    ''' This only prevents obviously wrong characters: a text made of allowed characters can still be invalid
    ''' (e.g. "3.00.33.3.88"), and a pasted text is not filtered; those cases are reported as input errors.
    ''' </summary>
    '''
    ''' <param name="c">
    ''' The typed character.
    ''' </param>
    '''
    ''' <returns>
    ''' <see langword="True" /> if the character can be typed; otherwise, <see langword="False" />.
    ''' </returns>
    Friend Shared Function IsAllowedPriceChar(c As Char) As Boolean
        Return Char.IsControl(c) OrElse (c >= "0"c AndAlso c <= "9"c) OrElse c = "."c OrElse c = ","c
    End Function

    ''' <summary>
    ''' Determines whether nonempty input that failed parsing must be reported as invalid.
    ''' </summary>
    '''
    ''' <param name="text">
    ''' The text of the input field.
    ''' </param>
    '''
    ''' <param name="isParsed">
    ''' <see langword="True" /> if the text was parsed successfully; otherwise, <see langword="False" />.
    ''' </param>
    '''
    ''' <returns>
    ''' <see langword="True" /> if the text is not empty and could not be parsed; otherwise, <see langword="False" />.
    ''' </returns>
    '''
    ''' <remarks>
    ''' Empty or whitespace-only input is treated as missing rather than malformed.
    ''' </remarks>
    Friend Shared Function IsInvalidInput(text As String, isParsed As Boolean) As Boolean
        Return Not isParsed AndAlso Not String.IsNullOrWhiteSpace(text)
    End Function

    ''' <summary>
    ''' Formats the price of the specified text box with thousands separators and decimals (e.g. "1,344.00").
    ''' <para />
    ''' Empty or invalid text is left unchanged, so the user can see and fix it.
    ''' </summary>
    '''
    ''' <param name="textBox">
    ''' The text box that contains the price.
    ''' </param>
    '''
    ''' <exception cref="ArgumentNullException">
    ''' Thrown when <paramref name="textBox"/> is <see langword="Nothing"/>.
    ''' </exception>
    Friend Sub FormatPriceText(textBox As TextBox)

#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(textBox)
#Else
        If textBox Is Nothing Then
            Throw New ArgumentNullException(NameOf(textBox))
        End If
#End If

        Dim price As Double
        If ProfitLossCalculator.TryParsePrice(textBox.Text, Me.displayFormatField, price) Then
            Dim formatted As String = ProfitLossCalculator.FormatPrice(price, Me.displayFormatField)
            If Not String.Equals(textBox.Text, formatted, StringComparison.Ordinal) Then
                textBox.Text = formatted
            End If
        End If
    End Sub

    ''' <summary>
    ''' Reads the live leverage multiplier without forcing edit validation, updates its error indicator and recalculates the result.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The leverage numeric input control.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The text change or value change event data.
    ''' </param>
    '''
    ''' <remarks>
    ''' The live edit text is read rather than the Value property to avoid formatting the input and moving the caret during typing.
    ''' </remarks>
    Private Sub NumericUpDownLeverage_TextChanged(sender As Object, e As EventArgs) Handles NumericUpDownLeverage.TextChanged, NumericUpDownLeverage.ValueChanged
        ' Value is not read here: reading it while typing reformats the text and moves the caret to the beginning.
        Dim value As Decimal
        Dim isValid As Boolean = Me.NumericUpDownLeverage.TryGetEditValue(value)
        Me.leverage = CDbl(value)
        Me.FrameLeverage.HasError = Form1.IsInvalidInput(Me.NumericUpDownLeverage.Text, isValid)
        Me.CalculatePL()
    End Sub

    ''' <summary>
    ''' Restores the minimum leverage when the control loses focus with an empty or whitespace-only edit.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The leverage numeric input control that lost focus.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The focus loss event data.
    ''' </param>
    Private Sub NumericUpDownLeverage_LostFocus(sender As Object, e As EventArgs) Handles NumericUpDownLeverage.LostFocus
        Dim num As NumericUpDown = DirectCast(sender, NumericUpDown)
        If String.IsNullOrWhiteSpace(num.Text) Then
            num.Text = num.Minimum
        End If
    End Sub

    ''' <summary>
    ''' Regenerates the target price from the edited percentage and recalculates the result when the percentage input is enabled.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The target percentage numeric input control.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The text change or value change event data.
    ''' </param>
    Private Sub NumericUpDownTargetPrice_TextChanged(sender As Object, e As EventArgs) Handles NumericUpDownTargetPrice.TextChanged, NumericUpDownTargetPrice.ValueChanged
        If Me.NumericUpDownTargetPrice.Enabled Then
            Me.UpdateTargetPriceFromPercent()
            Me.CalculatePL()
        End If
    End Sub

    ''' <summary>
    ''' In "Percent" mode, calculates the target price from the entry price and the percentage typed by the user.
    ''' </summary>
    Private Sub UpdateTargetPriceFromPercent()
        ' Value is not read here: reading it while typing reformats the text and moves the caret to the beginning.
        Dim percent As Decimal
        Dim isValid As Boolean = Me.NumericUpDownTargetPrice.TryGetEditValue(percent)
        Me.FrameTargetPercent.HasError = Form1.IsInvalidInput(Me.NumericUpDownTargetPrice.Text, isValid)

        If isValid Then
            Me.TextBoxTargetPrice.Text = ProfitLossCalculator.FormatPrice(ProfitLossCalculator.CalculateTargetPrice(Me.currentPrice, CDbl(percent)), Me.displayFormatField)
        End If
    End Sub

    ''' <summary>
    ''' Enables the target price input, disables the percentage input, updates the segmented buttons and recalculates the result.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The target price mode radio button.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The checked-state change event data.
    ''' </param>
    Private Sub RadioButtonTargetPriceFixed_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonTargetPriceFixed.CheckedChanged
        Me.TextBoxTargetPrice.Enabled = True
        Me.NumericUpDownTargetPrice.Enabled = False
        Me.UpdateTargetModeButtonColors()
        Me.CalculatePL()
    End Sub

    ''' <summary>
    ''' Disables the target price input, enables the percentage input, updates the segmented buttons and recalculates the result.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The target percentage mode radio button.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The checked-state change event data.
    ''' </param>
    Private Sub RadioButtonTargetPricePercent_CheckedChanged(sender As Object, e As EventArgs) Handles RadioButtonTargetPricePercent.CheckedChanged
        Me.TextBoxTargetPrice.Enabled = False
        Me.NumericUpDownTargetPrice.Enabled = True
        Me.UpdateTargetModeButtonColors()
        Me.CalculatePL()
    End Sub

    ''' <summary>
    ''' Resets the invested amount and leverage, clears both price inputs and disables screenshot capture.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The reset button.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The click event data.
    ''' </param>
    Private Sub ButtonClear_Click(sender As Object, e As EventArgs) Handles ButtonClear.Click
        Me.NumericUpDownInvestedMoney.Value = 0
        Me.TextBoxCurrentPrice.Clear()
        Me.TextBoxTargetPrice.Clear()
        Me.NumericUpDownLeverage.Value = 1
        Me.ButtonMakeScreenshot.Enabled = False
    End Sub

    ''' <summary>
    ''' Synchronizes the window's topmost state and the check box border with the selected preference.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The always-on-top check box.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The checked-state change event data.
    ''' </param>
    Private Sub CheckBoxAlwaysOnTop_CheckedChanged(sender As Object, e As EventArgs) Handles CheckBoxAlwaysOnTop.CheckedChanged
        Me.TopMost = DirectCast(sender, CheckBox).Checked
        Me.UpdateAlwaysOnTopCheckBoxColors()
    End Sub

    ''' <summary>
    ''' Updates the percentage input from the current entry and target prices. A NaN change is replaced with zero; exceptions raised while assigning other values are ignored.
    ''' </summary>
    '''
    ''' <remarks>
    ''' If assigning the calculated percentage fails, the exception is caught and no alternative value is assigned.
    ''' </remarks>
    Private Sub UpdateNumericUpDownTargetPrice()
        Dim change As Double = ProfitLossCalculator.CalculatePriceChangePercent(Me.currentPrice, Me.targetPrice)
        If Double.IsNaN(change) Then
            Me.NumericUpDownTargetPrice.Value = 0
        Else
            Try
                Me.NumericUpDownTargetPrice.Value = change
            Catch ex As Exception
            End Try
        End If
    End Sub

    ''' <summary>
    ''' Gets the diagnostic for the first input frame reporting an error, considering only the selected target mode.
    ''' </summary>
    '''
    ''' <returns>
    ''' The error message, or <see langword="Nothing" /> if all the input fields are valid.
    ''' </returns>
    Friend Function GetInputErrorMessage() As String

        If Me.FrameInvestedMoney.HasError Then
            Return "Invalid amount invested"
        End If
        If Me.FrameLeverage.HasError Then
            Return "Invalid leverage"
        End If
        If Me.FrameCurrentPrice.HasError Then
            Return "Invalid entry price"
        End If
        If Me.RadioButtonTargetPriceFixed.Checked AndAlso Me.FrameTargetPrice.HasError Then
            Return "Invalid target price"
        End If
        If Me.RadioButtonTargetPricePercent.Checked AndAlso Me.FrameTargetPercent.HasError Then
            Return "Invalid percentage"
        End If

        Return Nothing
    End Function

    ''' <summary>
    ''' Validates the current input state, calculates and displays the available profit or loss result, applies its semantic color and updates screenshot availability.
    ''' </summary>
    Private Sub CalculatePL()

        Dim errorMessage As String = Me.GetInputErrorMessage()
        If errorMessage IsNot Nothing Then
            Me.LabelProfitValue.Text = errorMessage
            Me.LabelProfitValue.ForeColor = Me.currentPaletteField.ErrorColor
            Me.ButtonMakeScreenshot.Enabled = False
            Return
        End If

        Dim result As ProfitLossResult
        If String.IsNullOrEmpty(Me.TextBoxTargetPrice.Text) OrElse Me.leverage <= 0 Then
            result = ProfitLossResult.NotAvailable
        Else
            result = ProfitLossCalculator.Calculate(Me.invested, Me.currentPrice, Me.targetPrice, Me.leverage)
        End If

        Me.LabelProfitValue.Text = result.ToDisplayText(Me.displayFormatField)

        Select Case result.Kind
            Case ProfitLossKind.Profit
                Me.LabelProfitValue.ForeColor = Me.currentPaletteField.ProfitColor

            Case ProfitLossKind.Loss
                Me.LabelProfitValue.ForeColor = Me.currentPaletteField.LossColor

            Case Else ' NotAvailable, BreakEven
                Me.LabelProfitValue.ForeColor = Me.currentPaletteField.NeutralResultColor

        End Select

        Me.ButtonMakeScreenshot.Enabled = result.IsAvailable

    End Sub

    ''' <summary>
    ''' Captures the visible window before opening the save dialog and saves the captured image as a JPEG when the user confirms a destination.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The screenshot capture button.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The click event data.
    ''' </param>
    '''
    ''' <remarks>
    ''' The capture contains the actual visible window, including its non-client area. Canceling the save dialog does not write a file.
    ''' </remarks>
    Private Sub ButtonMakeScreenshot_Click(sender As Object, e As EventArgs) Handles ButtonMakeScreenshot.Click

        ' The window is captured from the screen (with its real, themed title bar) before showing the dialog,
        ' because the dialog would cover the window.
        Me.Update()
        Using screenshot As Bitmap = WindowCapture.CaptureFromScreen(Me.Handle),
              dlg As New SaveFileDialog With {
                .DefaultExt = "jpg",
                .FileName = $"P&L {Date.Now:dd-MMM-yyyy hh꞉mm꞉ss}",
                .Title = "Select where to save the screenshot file...",
                .AddExtension = True,
                .CheckPathExists = True,
                .OverwritePrompt = True,
                .SupportMultiDottedExtensions = True,
                .Filter = "Jpg Files (*.jpg)|*.jpg",
                .RestoreDirectory = True
            }

            If dlg.ShowDialog(Me) = DialogResult.OK Then
                screenshot.Save(dlg.FileName, ImageFormat.Jpeg)
            End If
        End Using

    End Sub

End Class

#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Drawing
Imports System.Windows.Forms

Imports Core

#End Region

#Region " Form1 "

Partial Public Class Form1 ' NOSONAR

    ''' <summary>Button that opens the optional advanced calculator; created at form load.</summary>
    Private advancedButton As Button

    ''' <summary>Adds the advanced calculator entry point below the existing footer, using the scaled control dimensions.</summary>
    Private Sub InitializeAdvancedTools(sender As Object, e As EventArgs) Handles MyBase.Load
        If Me.advancedButton IsNot Nothing Then Return
        Dim gap As Integer = Math.Max(6, Me.ButtonClear.Height \ 4)
        Dim buttonHeight As Integer = Me.ButtonClear.Height
        Me.advancedButton = New Button With {
            .Name = "ButtonAdvancedCalculations",
            .Text = "Advanced calculations...",
            .TabIndex = Me.ButtonGitHub.TabIndex + 1,
            .Bounds = New Rectangle(Me.ButtonClear.Left, Me.ButtonGitHub.Bottom + gap,
                                    Me.ButtonGitHub.Right - Me.ButtonClear.Left, buttonHeight),
            .Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        }
        Me.SuspendLayout()
        Try
            Form1.ApplyFlatButtonColors(Me.advancedButton, Me.currentPaletteField)
            Me.ClientSize = New Size(Me.ClientSize.Width, Math.Max(Me.ClientSize.Height, Me.advancedButton.Bottom + gap))
            Me.Controls.Add(Me.advancedButton)
            Me.ToolTipMain.SetToolTip(Me.advancedButton, "Long/short, inverse targets, risk/reward, scenarios and average entry price.")
            AddHandler Me.advancedButton.Click, AddressOf Me.OpenAdvancedTools
        Finally
            Me.ResumeLayout(True)
        End Try
    End Sub

    ''' <summary>Synchronizes the new command with the main form's existing theme changes.</summary>
    Private Sub AdvancedToolsThemeChanged(sender As Object, e As EventArgs) Handles MyBase.BackColorChanged
        ' BackColorChanged also fires during InitializeComponent, before the runtime button exists.
        If Me.advancedButton Is Nothing Then Return
        Form1.ApplyFlatButtonColors(Me.advancedButton, Me.currentPaletteField)
    End Sub

    ''' <summary>Opens the advanced tools with a snapshot of the current inputs, without modifying the main calculation.</summary>
    Private Sub OpenAdvancedTools(sender As Object, e As EventArgs)
        Dim capital As Decimal
        Dim leverage As Decimal
        Dim capitalText As String = If(Me.NumericUpDownInvestedMoney.TryGetEditValue(capital), capital.ToString(Me.displayFormatField.Culture), String.Empty)
        Dim leverageText As String = If(Me.NumericUpDownLeverage.TryGetEditValue(leverage), leverage.ToString(Me.displayFormatField.Culture), String.Empty)
        Dim entryText As String = Me.TextBoxCurrentPrice.Text
        Dim targetText As String = Me.TextBoxTargetPrice.Text

        If Me.RadioButtonTargetPricePercent.Checked Then
            ' Never import a stale or rounded target from the inactive price field.
            Dim entry As Double
            Dim percent As Decimal
            targetText = String.Empty
            If ProfitLossCalculator.TryParsePrice(entryText, Me.displayFormatField, entry) AndAlso
               Me.NumericUpDownTargetPrice.TryGetEditValue(percent) Then
                Dim target As Double = ProfitLossCalculator.CalculateTargetPrice(entry, CDbl(percent))
                If Not Double.IsNaN(target) AndAlso Not Double.IsInfinity(target) Then
                    targetText = target.ToString("G17", Me.displayFormatField.Culture)
                End If
            End If
        End If

        Using dialog As New AdvancedCalculationsForm(Me.displayFormatField, Me.currentPaletteField, capitalText, leverageText, entryText, targetText)
            dialog.ShowDialog(Me)
        End Using
    End Sub
End Class

#End Region

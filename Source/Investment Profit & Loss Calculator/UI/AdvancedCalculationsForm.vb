#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Windows.Forms

Imports Core

Imports Theming

#End Region

#Region " AdvancedCalculationsForm "

''' <summary>
''' Provides offline tools for position estimation, risk and reward analysis, scenario analysis and weighted average acquisition prices.
''' </summary>
Public NotInheritable Class AdvancedCalculationsForm ' NOSONAR

    ''' <summary>
    ''' The currency and number display format inherited from the main calculator.
    ''' </summary>
    Private ReadOnly displayFormat As DisplayFormat = DisplayFormat.Default

    ''' <summary>
    ''' The theme palette currently applied to the form.
    ''' </summary>
    Private palette As ThemePalette = ThemePalette.Dark

    ''' <summary>
    ''' The tool page controls, in navigation order.
    ''' </summary>
    Private ReadOnly pages As New List(Of Control)()

    ''' <summary>
    ''' The navigation buttons, in the same order as the tool pages.
    ''' </summary>
    Private ReadOnly pageButtons As New List(Of Button)()

    ''' <summary>
    ''' The committed asset purchases used to calculate the weighted average entry price.
    ''' </summary>
    Private ReadOnly purchases As New List(Of AssetPurchase)()

    ''' <summary>
    ''' The latest valid scenario estimates used for export and navigation to the target calculator.
    ''' </summary>
    Private ReadOnly scenarios As New List(Of PositionEstimate)()

    ''' <summary>
    ''' The latest valid weighted average entry estimate, or <see langword="Nothing"/> when no estimate is available.
    ''' </summary>
    Private average As AverageEntryEstimate

    ''' <summary>
    ''' The zero-based index of the currently displayed tool page.
    ''' </summary>
    Private activePage As Integer

    ''' <summary>
    ''' Indicates whether intermediate result refreshes are suppressed during initialization or coordinated input updates.
    ''' </summary>
    Private updating As Boolean = True

    ''' <summary>
    ''' Indicates whether the active tool has a valid result available to copy to the clipboard.
    ''' </summary>
    Private canCopy As Boolean

    ''' <summary>
    ''' Indicates whether runtime controls, navigation collections and event handlers have been initialized.
    ''' </summary>
    Private runtimeInitialized As Boolean

    ''' <summary>
    ''' Initializes a new instance of the <see cref="AdvancedCalculationsForm"/> class.
    ''' </summary>
    '''
    ''' <remarks>
    ''' This parameterless constructor initializes the designer-defined controls without configuring the runtime calculation workflow.
    ''' </remarks>
    Public Sub New()
        Me.InitializeComponent()
    End Sub

    ''' <summary>
    ''' Initializes a new instance of the <see cref="AdvancedCalculationsForm"/> class.
    ''' </summary>
    '''
    ''' <param name="format">
    ''' The currency and number display format of the main calculator.
    ''' </param>
    '''
    ''' <param name="initialPalette">
    ''' The theme palette of the main calculator.
    ''' </param>
    '''
    ''' <param name="initialCapital">
    ''' The initial invested capital as text, or an empty string.
    ''' </param>
    '''
    ''' <param name="initialLeverage">
    ''' The initial leverage multiplier as text, or an empty string.
    ''' </param>
    '''
    ''' <param name="initialEntry">
    ''' The initial asset entry price as text, or an empty string.
    ''' </param>
    '''
    ''' <param name="initialTarget">
    ''' The initial target price as text, or an empty string.
    ''' </param>
    '''
    ''' <exception cref="ArgumentNullException">Thrown when <paramref name="format"/> or <paramref name="initialPalette"/> is <see langword="Nothing"/>.</exception>
    Public Sub New(format As DisplayFormat, initialPalette As ThemePalette, initialCapital As String,
                   initialLeverage As String, initialEntry As String, initialTarget As String)
#If NETCOREAPP Then
        ArgumentNullException.ThrowIfNull(format)
        ArgumentNullException.ThrowIfNull(initialPalette)
#Else
        If format Is Nothing Then Throw New ArgumentNullException(NameOf(format))
        If initialPalette Is Nothing Then Throw New ArgumentNullException(NameOf(initialPalette))
#End If
        Me.displayFormat = format
        Me.palette = initialPalette
        Me.SuspendLayout()
        Try
            Me.InitializeComponent()
            ' The original programmatic layout used current-font pixel dimensions.
            ' Keep those dimensions rather than scaling the layout a second time.
            Me.AutoScaleDimensions = Me.CurrentAutoScaleDimensions
            Me.capitalLabel.Text = $"Capital ({Me.displayFormat.CurrencySymbol})"
            Me.riskBudgetLabel.Text = $"Loss budget ({Me.displayFormat.CurrencySymbol}, optional)"
            Me.purchaseAmountLabel.Text = $"Amount spent ({Me.displayFormat.CurrencySymbol})"
            Me.pages.AddRange(New Control() {Me.targetLayout, Me.riskLayout, Me.scenarioLayout, Me.averageLayout})
            Me.pageButtons.AddRange(New Button() {Me.targetPageButton, Me.riskPageButton, Me.scenarioPageButton, Me.averagePageButton})
            Me.capitalBox.Text = initialCapital
            Me.leverageBox.Text = initialLeverage
            Me.entryBox.Text = initialEntry
            Me.targetBox.Text = initialTarget
            Me.scenarioStepBox.Text = "5"
            Me.sideBox.SelectedIndex = 0
            Me.modeBox.SelectedIndex = 0
            Me.AttachEvents()
            Me.runtimeInitialized = True
            Me.ShowPage(0)
        Finally
            Me.updating = False
            Me.ResumeLayout(True)
        End Try
        Me.RefreshActivePage()
        If Me.IsHandleCreated AndAlso Me.palette.IsDark Then WindowsTheme.SetImmersiveDarkMode(Me.Handle, True)
    End Sub

    ''' <summary>
    ''' Displays the tool page associated with the navigation button that was clicked, preserving the existing input values.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The navigation button that raised the event.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub NavigateToPage(sender As Object, e As EventArgs)
        Me.ShowPage(Me.pageButtons.IndexOf(DirectCast(sender, Button)))
    End Sub

    ''' <summary>
    ''' Displays the specified tool page, updates the visibility of the shared position inputs, applies the theme and refreshes the active result.
    ''' </summary>
    '''
    ''' <param name="index">
    ''' The zero-based index of the tool page to display.
    ''' </param>
    Private Sub ShowPage(index As Integer)
        Me.activePage = index
        For i As Integer = 0 To Me.pages.Count - 1
            Me.pages(i).Visible = (i = index)
        Next
        Me.positionInputs.Visible = (index <> 3)
        Me.ApplyPalette()
        Me.RefreshActivePage()
    End Sub

    ''' <summary>
    ''' Registers the event handlers for navigation, live input changes, purchase management, scenario selection, export, clipboard copying and grid formatting.
    ''' </summary>
    Private Sub AttachEvents()
        For Each button As Button In Me.pageButtons
            AddHandler button.Click, AddressOf Me.NavigateToPage
        Next
        AddHandler Me.addButton.Click, AddressOf Me.AddPurchase
        AddHandler Me.scenarioGrid.RowsAdded, AddressOf Me.GridRowsAdded
        AddHandler Me.purchaseGrid.RowsAdded, AddressOf Me.GridRowsAdded
        AddHandler Me.scenarioGrid.CellFormatting, AddressOf Me.GridCellFormatting
        AddHandler Me.purchaseGrid.CellFormatting, AddressOf Me.GridCellFormatting
        For Each box As TextBox In New TextBox() {Me.capitalBox, Me.leverageBox, Me.entryBox, Me.targetBox,
                                                  Me.takeProfitBox, Me.stopLossBox, Me.riskBudgetBox, Me.scenarioStepBox}
            AddHandler box.TextChanged, AddressOf Me.InputChanged
        Next
        AddHandler Me.sideBox.SelectedIndexChanged, AddressOf Me.InputChanged
        AddHandler Me.modeBox.SelectedIndexChanged, AddressOf Me.TargetModeChanged
        AddHandler Me.exportButton.Click, AddressOf Me.ExportScenarios
        AddHandler Me.scenarioGrid.CellDoubleClick, AddressOf Me.UseScenario
        AddHandler Me.removePurchaseButton.Click, AddressOf Me.RemovePurchase
        AddHandler Me.purchaseGrid.SelectionChanged, AddressOf Me.PurchaseSelectionChanged
        AddHandler Me.useAverageButton.Click, AddressOf Me.UseAverage
        AddHandler Me.copyButton.Click, AddressOf Me.CopySummary
    End Sub

    ''' <summary>
    ''' Refreshes the active calculation after a position or tool input changes.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The input control that raised the event.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub InputChanged(sender As Object, e As EventArgs)
        Me.RefreshActivePage()
    End Sub

    ''' <summary>
    ''' Refreshes the active calculation using the selected target mode without clearing or converting the existing target value.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The target mode selector that raised the event.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub TargetModeChanged(sender As Object, e As EventArgs)
        If Me.updating Then Return
        Me.RefreshActivePage()
    End Sub

    ''' <summary>
    ''' Invalidates the previous result, refreshes the active tool and updates the availability of the copy command.
    ''' </summary>
    '''
    ''' <remarks>
    ''' Argument and arithmetic errors are displayed in the active tool. No refresh is performed while coordinated updates are in progress.
    ''' </remarks>
    Private Sub RefreshActivePage()
        If Me.updating Then Return
        Me.canCopy = False
        Try
            Select Case Me.activePage
                Case 0
                    Me.RefreshTarget()
                Case 1
                    Me.RefreshRisk()
                Case 2
                    Me.RefreshScenarios()
                Case 3
                    Me.RefreshAverage()
            End Select
        Catch ex As ArgumentException
            Me.ShowError(ex.Message)
        Catch ex As ArithmeticException
            Me.ShowError(ex.Message)
        Finally
            Me.copyButton.Enabled = Me.canCopy
        End Try
    End Sub

    ''' <summary>
    ''' Gets the position direction represented by the current direction selector.
    ''' </summary>
    '''
    ''' <returns>
    ''' The <see cref="PositionSide.[Short]"/> value when the short position is selected; otherwise, <see cref="PositionSide.[Long]"/>.
    ''' </returns>
    Private Function ReadSide() As PositionSide
        Return If(Me.sideBox.SelectedIndex = 1, PositionSide.[Short], PositionSide.[Long])
    End Function

    ''' <summary>
    ''' Parses the contents of an input field using the same numeric grammar and display preferences as the main calculator.
    ''' </summary>
    '''
    ''' <param name="box">
    ''' The text box containing the numeric input.
    ''' </param>
    '''
    ''' <param name="caption">
    ''' The human-readable name of the input, used in validation messages.
    ''' </param>
    '''
    ''' <returns>
    ''' The parsed numeric value.
    ''' </returns>
    '''
    ''' <exception cref="ArgumentException">Thrown when the input is missing, malformed or cannot be parsed as a finite number.</exception>
    Private Function ReadNumber(box As TextBox, caption As String) As Double
        Dim result As Double
        If Not ProfitLossCalculator.TryParsePrice(box.Text, Me.displayFormat, result) Then
            Throw New ArgumentException($"Enter a valid {caption}.")
        End If
        Return result
    End Function

    ''' <summary>
    ''' Calculates the position estimate using the selected target mode and displays the target price, profit or loss, return on investment, exposure, quantity and theoretical margin exhaustion price.
    ''' </summary>
    '''
    ''' <exception cref="ArgumentException">Thrown when a required numeric input is missing or malformed.</exception>
    ''' <exception cref="ArgumentOutOfRangeException">Thrown when a position input or the implied target price is outside the supported calculation domain.</exception>
    ''' <exception cref="ArithmeticException">Thrown when a derived result cannot be represented within the supported numerical range.</exception>
    Private Sub RefreshTarget()
        Dim capital As Double = Me.ReadNumber(Me.capitalBox, "capital")
        Dim leverage As Double = Me.ReadNumber(Me.leverageBox, "leverage")
        Dim entry As Double = Me.ReadNumber(Me.entryBox, "entry price")
        Dim side As PositionSide = Me.ReadSide()
        Dim target As Double = Me.ReadNumber(Me.targetBox, "target value")
        Dim result As PositionEstimate = PositionCalculator.Calculate(capital, leverage, entry, side,
                                                                      CType(Me.modeBox.SelectedIndex, PositionTargetMode), target)
        Dim exhaustion As Double = PositionCalculator.CalculateMarginExhaustionPrice(entry, leverage, side)
        Dim lines As String() = {$"Direction: {Me.sideBox.Text}", $"Capital: {Me.Money(capital)}   |   Leverage: {Me.Number(leverage)}×",
            $"Entry price: {Me.Price(entry)}", $"Target price: {Me.Price(result.TargetPrice)}",
            $"Estimated P/L: {Me.SignedMoney(result.ProfitLoss)}", $"Price change: {Me.Percent(result.PriceChangePercent)}",
            $"ROI: {Me.Percent(result.RoiPercent)}", $"Position value: {Me.Money(result.Notional)}",
            $"Asset quantity: {Me.Price(result.Quantity)}", $"Margin exhaustion price (theoretical): {Me.Price(exhaustion)}",
            "Not a liquidation price. Losses may exceed the initial capital in this model."}
        Me.SetOutput(Me.targetOutput, String.Join(Environment.NewLine, lines), result.ProfitLoss)
        Me.canCopy = True
    End Sub

    ''' <summary>
    ''' Calculates potential risk and reward, the break-even win rate and optional capital sizing from the specified exit prices and loss budget.
    ''' </summary>
    '''
    ''' <exception cref="ArgumentException">Thrown when a required numeric input is missing or malformed, or when neither a take profit price nor a loss budget is supplied.</exception>
    ''' <exception cref="ArgumentOutOfRangeException">Thrown when an input is outside the supported domain or an exit price is on the wrong side of the entry price.</exception>
    ''' <exception cref="ArithmeticException">Thrown when a derived risk, reward or capital value cannot be represented.</exception>
    Private Sub RefreshRisk()
        Dim leverage As Double = Me.ReadNumber(Me.leverageBox, "leverage")
        Dim entry As Double = Me.ReadNumber(Me.entryBox, "entry price")
        Dim side As PositionSide = Me.ReadSide()
        Dim stopPrice As Double = Me.ReadNumber(Me.stopLossBox, "stop loss price")
        Dim lines As New List(Of String) From {$"Direction: {Me.sideBox.Text}", $"Entry: {Me.Price(entry)}   |   Stop: {Me.Price(stopPrice)}",
                                              $"Leverage: {Me.Number(leverage)}×"}
        If Not String.IsNullOrWhiteSpace(Me.riskBudgetBox.Text) Then
            Dim budget As Double = Me.ReadNumber(Me.riskBudgetBox, "loss budget")
            Dim required As Double = PositionCalculator.CalculateCapitalForRisk(budget, leverage, entry, side, stopPrice)
            lines.Add($"Capital for a {Me.Money(budget)} loss: {Me.Money(required)}")
        End If
        If Not String.IsNullOrWhiteSpace(Me.takeProfitBox.Text) Then
            Dim capital As Double = Me.ReadNumber(Me.capitalBox, "capital")
            Dim takePrice As Double = Me.ReadNumber(Me.takeProfitBox, "take profit price")
            Dim result As RiskRewardEstimate = PositionCalculator.CalculateRiskReward(capital, leverage, entry, side, takePrice, stopPrice)
            lines.Add($"Take profit: {Me.Price(takePrice)}   |   Capital: {Me.Money(capital)}")
            lines.Add($"Potential reward: {Me.SignedMoney(result.Reward)}")
            lines.Add($"Potential loss: {Me.SignedMoney(-result.Risk)}")
            lines.Add($"Risk / reward: 1 : {Me.Number(result.RewardToRisk)}")
            lines.Add($"Break-even win rate: {Me.Number(result.BreakEvenWinRate)}%")
            lines.Add("Win rate assumes only the two specified exit outcomes.")
        ElseIf String.IsNullOrWhiteSpace(Me.riskBudgetBox.Text) Then
            Throw New ArgumentException("Enter a take profit price or a loss budget.")
        End If
        Me.SetOutput(Me.riskOutput, String.Join(Environment.NewLine, lines), 0)
        Me.canCopy = True
    End Sub

    ''' <summary>
    ''' Regenerates eleven evenly spaced price-change scenarios centered on the entry price and updates the scenario table and export availability.
    ''' </summary>
    '''
    ''' <exception cref="ArgumentException">Thrown when a required numeric input is missing or malformed, or when the scenario step is zero, negative or greater than 20 percent.</exception>
    ''' <exception cref="ArgumentOutOfRangeException">Thrown when a position input or a generated target price is outside the supported domain.</exception>
    ''' <exception cref="ArithmeticException">Thrown when a generated scenario contains a derived value that cannot be represented.</exception>
    Private Sub RefreshScenarios()
        Me.scenarios.Clear()
        Me.scenarioGrid.Rows.Clear()
        Me.exportButton.Enabled = False
        Dim capital As Double = Me.ReadNumber(Me.capitalBox, "capital")
        Dim leverage As Double = Me.ReadNumber(Me.leverageBox, "leverage")
        Dim entry As Double = Me.ReadNumber(Me.entryBox, "entry price")
        Dim stepValue As Double = Me.ReadNumber(Me.scenarioStepBox, "price change step")
        If stepValue <= 0 OrElse stepValue > 20 Then Throw New ArgumentException("Step must be greater than zero and at most 20%.")
        Dim side As PositionSide = Me.ReadSide()
        Dim pending As New List(Of PositionEstimate)()
        For i As Integer = -5 To 5
            pending.Add(PositionCalculator.Calculate(capital, leverage, entry, side, PositionTargetMode.PriceChange, i * stepValue))
        Next
        For Each result As PositionEstimate In pending
            Dim index As Integer = Me.scenarioGrid.Rows.Add(Me.Percent(result.PriceChangePercent), Me.Price(result.TargetPrice),
                                                           Me.SignedMoney(result.ProfitLoss), Me.Percent(result.RoiPercent))
            Me.scenarioGrid.Rows(index).Cells(2).Style.ForeColor = Me.OutcomeColor(result.ProfitLoss)
            Me.scenarioGrid.Rows(index).Cells(3).Style.ForeColor = Me.OutcomeColor(result.ProfitLoss)
        Next
        Me.scenarios.AddRange(pending)
        Me.scenarioStatus.Text = "Double-click a row to use its target in the calculator. Losses may exceed capital; no liquidation is modeled."
        Me.scenarioStatus.ForeColor = Me.palette.SecondaryTextColor
        Me.exportButton.Enabled = True
        Me.canCopy = True
    End Sub

    ''' <summary>
    ''' Transfers the selected scenario's price change to the target calculator using the price-change mode and displays that calculator.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The scenario grid that raised the event.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The double-click event data containing the row and column indices.
    ''' </param>
    '''
    ''' <remarks>
    ''' Clicks outside the available scenario rows are ignored. The transferred percentage is formatted without the normal display rounding.
    ''' </remarks>
    Private Sub UseScenario(sender As Object, e As DataGridViewCellEventArgs)
        If e.RowIndex < 0 OrElse e.RowIndex >= Me.scenarios.Count Then Return
        Dim selected As PositionEstimate = Me.scenarios(e.RowIndex)
        Me.updating = True
        Try
            Me.modeBox.SelectedIndex = CInt(PositionTargetMode.PriceChange)
            Me.targetBox.Text = Me.RoundTrip(selected.PriceChangePercent)
        Finally
            Me.updating = False
        End Try
        Me.ShowPage(0)
    End Sub

    ''' <summary>
    ''' Validates and adds a purchase to the committed purchase collection and grid, then updates the weighted average entry estimate.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The add purchase button that raised the event.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    '''
    ''' <remarks>
    ''' Invalid purchase inputs and unrepresentable calculations are reported through a warning dialog.
    ''' </remarks>
    Private Sub AddPurchase(sender As Object, e As EventArgs)
        Try
            Dim purchase As New AssetPurchase(Me.ReadNumber(Me.purchaseAmountBox, "amount spent"),
                                              Me.ReadNumber(Me.purchasePriceBox, "purchase price"))
            Dim candidate As New List(Of AssetPurchase)(Me.purchases) From {purchase}
            Dim estimate As AverageEntryEstimate = PositionCalculator.CalculateAverageEntry(candidate)
            Me.purchases.Add(purchase)
            Me.purchaseGrid.Rows.Add(Me.Money(purchase.Amount), Me.Price(purchase.Price), Me.Price(purchase.Amount / purchase.Price))
            Me.purchaseAmountBox.Clear()
            Me.purchasePriceBox.Clear()
            Me.ApplyAverageResult(estimate)
            Me.copyButton.Enabled = Me.canCopy
            Me.purchaseAmountBox.Focus()
        Catch ex As ArgumentException
            MessageBox.Show(Me, ex.Message, "Invalid purchase", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        Catch ex As ArithmeticException
            MessageBox.Show(Me, ex.Message, "Invalid purchase", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ''' <summary>
    ''' Removes the selected purchase from the committed collection and grid, then refreshes the active calculation.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The remove purchase button that raised the event.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    '''
    ''' <remarks>
    ''' No action is taken when no purchase row is selected.
    ''' </remarks>
    Private Sub RemovePurchase(sender As Object, e As EventArgs)
        If Me.purchaseGrid.SelectedRows.Count = 0 Then Return
        Dim index As Integer = Me.purchaseGrid.SelectedRows(0).Index
        Me.purchases.RemoveAt(index)
        Me.purchaseGrid.Rows.RemoveAt(index)
        Me.RefreshActivePage()
    End Sub

    ''' <summary>
    ''' Updates the enabled state of the remove purchase button to reflect the current grid selection.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The purchase grid that raised the event.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Private Sub PurchaseSelectionChanged(sender As Object, e As EventArgs)
        Me.removePurchaseButton.Enabled = (Me.purchaseGrid.SelectedRows.Count > 0)
    End Sub

    ''' <summary>
    ''' Recalculates the weighted average entry price from the committed purchases and updates the result and transfer command.
    ''' </summary>
    '''
    ''' <exception cref="ArithmeticException">Thrown when an aggregate purchase value or derived average cannot be represented.</exception>
    '''
    ''' <remarks>
    ''' When no purchases are available, the previous estimate is discarded and the transfer command is disabled.
    ''' </remarks>
    Private Sub RefreshAverage()
        Me.average = Nothing
        Me.useAverageButton.Enabled = False
        Me.PurchaseSelectionChanged(Me.purchaseGrid, EventArgs.Empty)
        If Me.purchases.Count = 0 Then
            Me.SetOutput(Me.purchaseOutput, "Add at least one purchase to calculate the weighted average.", 0)
            Return
        End If
        Me.ApplyAverageResult(PositionCalculator.CalculateAverageEntry(Me.purchases))
    End Sub

    ''' <summary>
    ''' Stores and displays a validated weighted average entry estimate and enables the result transfer and copy commands.
    ''' </summary>
    '''
    ''' <param name="estimate">
    ''' The validated average entry estimate to display.
    ''' </param>
    Private Sub ApplyAverageResult(estimate As AverageEntryEstimate)
        Me.average = estimate
        Me.PurchaseSelectionChanged(Me.purchaseGrid, EventArgs.Empty)
        Me.SetOutput(Me.purchaseOutput, String.Join(Environment.NewLine, New String() {
            $"Total invested: {Me.Money(Me.average.TotalAmount)}", $"Total quantity: {Me.Price(Me.average.TotalQuantity)}",
            $"Average entry price: {Me.Price(Me.average.AveragePrice)}"}), 0)
        Me.useAverageButton.Enabled = True
        Me.canCopy = True
    End Sub

    ''' <summary>
    ''' Transfers the total invested amount and weighted average entry price to the target calculator, then displays and refreshes that calculator.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The average entry transfer button that raised the event.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    '''
    ''' <remarks>
    ''' The existing target value, target mode, leverage and position direction are preserved. No transfer is performed when an average entry estimate is unavailable.
    ''' </remarks>
    Private Sub UseAverage(sender As Object, e As EventArgs)
        If Me.average Is Nothing Then Return

        Me.updating = True
        Try
            Me.capitalBox.Text = Me.RoundTrip(Me.average.TotalAmount)
            Me.entryBox.Text = Me.RoundTrip(Me.average.AveragePrice)
        Finally
            Me.updating = False
        End Try

        Me.ShowPage(0)
    End Sub

    ''' <summary>
    ''' Displays a diagnostic in the active tool and clears invalid scenario or average entry data where applicable.
    ''' </summary>
    '''
    ''' <param name="message">
    ''' The validation or calculation error message to display.
    ''' </param>
    Private Sub ShowError(message As String)
        Select Case Me.activePage
            Case 0
                Me.targetOutput.Text = message
                Me.targetOutput.ForeColor = Me.palette.ErrorColor
            Case 1
                Me.riskOutput.Text = message
                Me.riskOutput.ForeColor = Me.palette.ErrorColor
            Case 2
                Me.scenarios.Clear()
                Me.scenarioGrid.Rows.Clear()
                Me.exportButton.Enabled = False
                Me.scenarioStatus.Text = message
                Me.scenarioStatus.ForeColor = Me.palette.ErrorColor
            Case 3
                Me.average = Nothing
                Me.useAverageButton.Enabled = False
                Me.purchaseOutput.Text = message
                Me.purchaseOutput.ForeColor = Me.palette.ErrorColor
        End Select
    End Sub

    ''' <summary>
    ''' Builds a comma-separated representation of the current scenario estimates using culture-invariant numeric values and an explicit currency and direction.
    ''' </summary>
    '''
    ''' <returns>
    ''' An array containing the CSV header followed by one line for each available scenario.
    ''' </returns>
    '''
    ''' <exception cref="ArgumentException">Thrown when a required position input is missing or malformed.</exception>
    Private Function ScenarioCsv() As String()
        Dim rows As New List(Of String) From {"Currency,Direction,Capital,Leverage,Entry price,Price change (%),Target price,Profit loss,ROI (%)"}
        Dim culture As CultureInfo = CultureInfo.InvariantCulture
        Dim capital As Double = Me.ReadNumber(Me.capitalBox, "capital")
        Dim leverage As Double = Me.ReadNumber(Me.leverageBox, "leverage")
        Dim entry As Double = Me.ReadNumber(Me.entryBox, "entry price")
        Dim currency As String = If(Me.displayFormat.Currency = CurrencyKind.Euro, "EUR", "USD")
        For Each result As PositionEstimate In Me.scenarios
            rows.Add(String.Join(","c, New String() {currency, Me.sideBox.Text, capital.ToString("R", culture), leverage.ToString("R", culture),
                entry.ToString("R", culture), result.PriceChangePercent.ToString("R", culture), result.TargetPrice.ToString("R", culture),
                result.ProfitLoss.ToString("R", culture), result.RoiPercent.ToString("R", culture)}))
        Next
        Return rows.ToArray()
    End Function

    ''' <summary>
    ''' Prompts for a destination and writes the current scenario data to a UTF-8 CSV file with a byte order mark.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The export scenarios button that raised the event.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    '''
    ''' <remarks>
    ''' No file is written when there are no scenarios or the dialog is cancelled. I/O and access errors are reported through an error dialog.
    ''' </remarks>
    Private Sub ExportScenarios(sender As Object, e As EventArgs)
        If Me.scenarios.Count = 0 Then Return
        Using dialog As New SaveFileDialog With {.Filter = "CSV files (*.csv)|*.csv", .DefaultExt = "csv", .AddExtension = True,
                                                .FileName = "investment-scenarios.csv", .OverwritePrompt = True, .RestoreDirectory = True}
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                File.WriteAllLines(dialog.FileName, Me.ScenarioCsv(), New System.Text.UTF8Encoding(True))
            Catch ex As IOException
                MessageBox.Show(Me, ex.Message, "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Catch ex As UnauthorizedAccessException
                MessageBox.Show(Me, ex.Message, "Export failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End Try
        End Using
    End Sub

    ''' <summary>
    ''' Copies the active tool result, or the scenario CSV data, to the system clipboard.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The copy summary button that raised the event.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    '''
    ''' <remarks>
    ''' No action is taken when the active result is unavailable. Clipboard access failures represented by <see cref="ExternalException"/> are reported through a warning dialog.
    ''' </remarks>
    Private Sub CopySummary(sender As Object, e As EventArgs)
        If Not Me.canCopy Then Return
        Dim summary As String
        Select Case Me.activePage
            Case 0 : summary = Me.targetOutput.Text
            Case 1 : summary = Me.riskOutput.Text
            Case 2 : summary = String.Join(Environment.NewLine, Me.ScenarioCsv())
            Case Else : summary = Me.purchaseOutput.Text
        End Select
        Try
            Clipboard.SetText(summary)
        Catch ex As ExternalException
            MessageBox.Show(Me, "The clipboard is unavailable. Try again.", "Copy failed", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End Try
    End Sub

    ''' <summary>
    ''' Formats a floating-point value with seventeen significant digits using the selected numeric culture, without applying the normal display rounding.
    ''' </summary>
    '''
    ''' <param name="value">
    ''' The numeric value to format.
    ''' </param>
    '''
    ''' <returns>
    ''' The round-trip numeric representation.
    ''' </returns>
    Private Function RoundTrip(value As Double) As String
        Return value.ToString("G17", Me.displayFormat.Culture)
    End Function

    ''' <summary>
    ''' Formats a price or asset quantity using the selected display format, preserving very small nonzero values through round-trip formatting.
    ''' </summary>
    '''
    ''' <param name="value">
    ''' The price or quantity to format.
    ''' </param>
    '''
    ''' <returns>
    ''' The formatted price or quantity.
    ''' </returns>
    '''
    ''' <exception cref="ArgumentOutOfRangeException">Thrown when the value is not finite.</exception>
    Private Function Price(value As Double) As String
        If value <> 0 AndAlso Math.Abs(value) < 0.0000000001R Then Return Me.RoundTrip(value)
        Return ProfitLossCalculator.FormatPrice(value, Me.displayFormat)
    End Function

    ''' <summary>
    ''' Formats a monetary amount using the selected currency and two decimal places.
    ''' </summary>
    '''
    ''' <param name="value">
    ''' The monetary amount to format.
    ''' </param>
    '''
    ''' <returns>
    ''' The formatted monetary amount.
    ''' </returns>
    Private Function Money(value As Double) As String
        Return Me.displayFormat.FormatCurrency(value, 2)
    End Function

    ''' <summary>
    ''' Formats a monetary outcome and explicitly prefixes positive amounts with a plus sign.
    ''' </summary>
    '''
    ''' <param name="value">
    ''' The signed monetary outcome to format.
    ''' </param>
    '''
    ''' <returns>
    ''' The formatted monetary outcome.
    ''' </returns>
    Private Function SignedMoney(value As Double) As String
        Return If(value > 0, $"+{Me.Money(value)}", Me.Money(value))
    End Function

    ''' <summary>
    ''' Formats a dimensionless number with grouping and up to six fractional digits, using round-trip formatting for very small nonzero values.
    ''' </summary>
    '''
    ''' <param name="value">
    ''' The numeric value to format.
    ''' </param>
    '''
    ''' <returns>
    ''' The formatted numeric value.
    ''' </returns>
    Private Function Number(value As Double) As String
        If value <> 0 AndAlso Math.Abs(value) < 0.000001R Then Return Me.RoundTrip(value)
        Return Me.displayFormat.FormatNumber(value, "#,##0.######")
    End Function

    ''' <summary>
    ''' Formats a percentage with a percent suffix and an explicit plus sign for positive values.
    ''' </summary>
    '''
    ''' <param name="value">
    ''' The percentage value to format, expressed in percentage points rather than as a fractional ratio.
    ''' </param>
    '''
    ''' <returns>
    ''' The formatted signed percentage.
    ''' </returns>
    Private Function Percent(value As Double) As String
        Return $"{If(value > 0, "+", String.Empty)}{Me.Number(value)}%"
    End Function

    ''' <summary>
    ''' Gets the semantic theme color associated with the sign of a calculation outcome.
    ''' </summary>
    '''
    ''' <param name="value">
    ''' The signed numeric outcome used to determine the color.
    ''' </param>
    '''
    ''' <returns>
    ''' The profit color for positive values, the loss color for negative values, or the neutral result color otherwise.
    ''' </returns>
    Private Function OutcomeColor(value As Double) As Color
        Return If(value > 0, Me.palette.ProfitColor, If(value < 0, Me.palette.LossColor, Me.palette.NeutralResultColor))
    End Function

    ''' <summary>
    ''' Displays a valid tool result, applies the appropriate text color and resets the text selection to the beginning.
    ''' </summary>
    '''
    ''' <param name="box">
    ''' The output text box to update.
    ''' </param>
    '''
    ''' <param name="value">
    ''' The formatted result text to display.
    ''' </param>
    '''
    ''' <param name="outcome">
    ''' The signed outcome used to determine the text color. A value of zero uses the normal text color.
    ''' </param>
    Private Sub SetOutput(box As TextBox, value As String, outcome As Double)
        box.Text = value
        box.ForeColor = If(outcome = 0, Me.palette.TextColor, Me.OutcomeColor(outcome))
        box.SelectionStart = 0
        box.SelectionLength = 0
    End Sub

    ''' <summary>
    ''' Applies the current theme palette to the form and its controls using an iterative traversal, then highlights the active navigation button.
    ''' </summary>
    Private Sub ApplyPalette()
        Me.BackColor = Me.palette.WindowBackColor
        Me.ForeColor = Me.palette.TextColor
        Dim pending As New Stack(Of Control)()
        pending.Push(Me.root)
        While pending.Count > 0
            Dim control As Control = pending.Pop()
            If TypeOf control Is DataGridView Then
                Me.ApplyGridPalette(DirectCast(control, DataGridView))
                Continue While
            End If
            control.ForeColor = Me.palette.TextColor
            control.BackColor = Me.palette.WindowBackColor
            If TypeOf control Is ThemedComboBox Then
                DirectCast(control, ThemedComboBox).ApplyPalette(Me.palette)
            ElseIf TypeOf control Is TextBox OrElse TypeOf control Is ComboBox Then
                control.BackColor = Me.palette.InputBackColor
            ElseIf TypeOf control Is Button Then
                Dim button As Button = DirectCast(control, Button)
                button.BackColor = Me.palette.ButtonBackColor
                button.FlatAppearance.BorderColor = Me.palette.ButtonBorderColor
                button.FlatAppearance.MouseOverBackColor = Me.palette.ButtonHoverBackColor
                button.FlatAppearance.MouseDownBackColor = Me.palette.ButtonPressedBackColor
            ElseIf TypeOf control Is Label Then
                control.ForeColor = Me.palette.SecondaryTextColor
            End If
            If TypeOf control Is Panel OrElse TypeOf control Is TableLayoutPanel OrElse TypeOf control Is FlowLayoutPanel Then
                For Each child As Control In control.Controls
                    pending.Push(child)
                Next
            End If
        End While
        Dim selected As Button = Me.pageButtons(Me.activePage)
        selected.BackColor = Me.palette.AccentColor
        selected.ForeColor = Me.palette.AccentTextColor
        selected.FlatAppearance.BorderColor = Me.palette.AccentColor
        selected.FlatAppearance.MouseOverBackColor = Me.palette.AccentColor
        selected.FlatAppearance.MouseDownBackColor = Me.palette.AccentColor
    End Sub

    ''' <summary>
    ''' Applies the current theme palette to the grid, its headers, default styles, columns and existing rows.
    ''' </summary>
    '''
    ''' <param name="grid">
    ''' The data grid to recolor.
    ''' </param>
    Private Sub ApplyGridPalette(grid As DataGridView)
        grid.EnableHeadersVisualStyles = False
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        grid.BackgroundColor = Me.palette.CardBackColor
        grid.GridColor = Me.palette.CardBorderColor
        AdvancedCalculationsForm.SetGridStyleColors(grid.DefaultCellStyle, Me.palette.InputBackColor, Me.palette.TextColor,
                              Me.palette.AccentColor, Me.palette.AccentTextColor)
        AdvancedCalculationsForm.SetGridStyleColors(grid.RowsDefaultCellStyle, Me.palette.InputBackColor, Me.palette.TextColor,
                              Me.palette.AccentColor, Me.palette.AccentTextColor)
        AdvancedCalculationsForm.SetGridStyleColors(grid.AlternatingRowsDefaultCellStyle, Me.palette.InputBackColor, Me.palette.TextColor,
                              Me.palette.AccentColor, Me.palette.AccentTextColor)
        AdvancedCalculationsForm.SetGridStyleColors(grid.RowTemplate.DefaultCellStyle, Me.palette.InputBackColor, Me.palette.TextColor,
                              Me.palette.AccentColor, Me.palette.AccentTextColor)
        AdvancedCalculationsForm.SetGridStyleColors(grid.ColumnHeadersDefaultCellStyle, Me.palette.ButtonBackColor, Me.palette.TextColor,
                              Me.palette.ButtonBackColor, Me.palette.TextColor)
        For Each column As DataGridViewColumn In grid.Columns
            AdvancedCalculationsForm.SetGridStyleColors(column.DefaultCellStyle, Me.palette.InputBackColor, Me.palette.TextColor,
                                  Me.palette.AccentColor, Me.palette.AccentTextColor)
        Next
        For Each row As DataGridViewRow In grid.Rows
            Me.ApplyGridRowPalette(grid, row)
        Next
        grid.Invalidate()
    End Sub

    ''' <summary>
    ''' Sets the normal and selected colors of a cell style without changing its layout or value formatting.
    ''' </summary>
    '''
    ''' <param name="style">
    ''' The cell style to update.
    ''' </param>
    '''
    ''' <param name="background">
    ''' The normal background color.
    ''' </param>
    '''
    ''' <param name="foreground">
    ''' The normal text color.
    ''' </param>
    '''
    ''' <param name="selectionBackground">
    ''' The background color used when the cell is selected.
    ''' </param>
    '''
    ''' <param name="selectionForeground">
    ''' The text color used when the cell is selected.
    ''' </param>
    Private Shared Sub SetGridStyleColors(style As DataGridViewCellStyle, background As Color, foreground As Color,
                                           selectionBackground As Color, selectionForeground As Color)
        style.BackColor = background
        style.ForeColor = foreground
        style.SelectionBackColor = selectionBackground
        style.SelectionForeColor = selectionForeground
    End Sub

    ''' <summary>
    ''' Applies explicit colors to a grid row and its cells while preserving existing semantic outcome colors in the scenario result columns.
    ''' </summary>
    '''
    ''' <param name="grid">
    ''' The data grid that owns the row.
    ''' </param>
    '''
    ''' <param name="row">
    ''' The row whose cell styles are to be updated.
    ''' </param>
    Private Sub ApplyGridRowPalette(grid As DataGridView, row As DataGridViewRow)
        AdvancedCalculationsForm.SetGridStyleColors(row.DefaultCellStyle, Me.palette.InputBackColor, Me.palette.TextColor,
                              Me.palette.AccentColor, Me.palette.AccentTextColor)
        For Each cell As DataGridViewCell In row.Cells
            Dim foreground As Color = Me.palette.TextColor
            If grid Is Me.scenarioGrid AndAlso (cell.ColumnIndex = 2 OrElse cell.ColumnIndex = 3) AndAlso
               cell.HasStyle AndAlso Not cell.Style.ForeColor.IsEmpty Then
                foreground = cell.Style.ForeColor
            End If
            AdvancedCalculationsForm.SetGridStyleColors(cell.Style, Me.palette.InputBackColor, foreground,
                                  Me.palette.AccentColor, Me.palette.AccentTextColor)
        Next
    End Sub

    ''' <summary>
    ''' Applies the current palette to newly inserted grid rows before semantic outcome colors are assigned.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The data grid that received new rows.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The event data containing the starting row index and number of inserted rows.
    ''' </param>
    Private Sub GridRowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs)
        Dim grid As DataGridView = DirectCast(sender, DataGridView)
        For index As Integer = e.RowIndex To e.RowIndex + e.RowCount - 1
            Me.ApplyGridRowPalette(grid, grid.Rows(index))
        Next
    End Sub

    ''' <summary>
    ''' Applies the current palette to the effective cell style used by WinForms, preserving scenario outcome colors where available.
    ''' </summary>
    '''
    ''' <param name="sender">
    ''' The data grid formatting the cell.
    ''' </param>
    '''
    ''' <param name="e">
    ''' The formatting event data containing the cell indices and effective cell style.
    ''' </param>
    Private Sub GridCellFormatting(sender As Object, e As DataGridViewCellFormattingEventArgs)
        If e.RowIndex < 0 OrElse e.ColumnIndex < 0 Then Return
        Dim grid As DataGridView = DirectCast(sender, DataGridView)
        Dim foreground As Color = Me.palette.TextColor
        If grid Is Me.scenarioGrid AndAlso (e.ColumnIndex = 2 OrElse e.ColumnIndex = 3) Then
            Dim cell As DataGridViewCell = grid.Rows(e.RowIndex).Cells(e.ColumnIndex)
            If cell.HasStyle AndAlso Not cell.Style.ForeColor.IsEmpty Then foreground = cell.Style.ForeColor
        End If
        AdvancedCalculationsForm.SetGridStyleColors(e.CellStyle, Me.palette.InputBackColor, foreground,
                              Me.palette.AccentColor, Me.palette.AccentTextColor)
    End Sub

    ''' <summary>
    ''' Raises the <see cref="Control.HandleCreated"/> event and applies the native dark title bar when runtime initialization is complete and the current theme is dark.
    ''' </summary>
    '''
    ''' <param name="e">
    ''' The event data.
    ''' </param>
    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If Me.runtimeInitialized AndAlso Me.palette.IsDark Then WindowsTheme.SetImmersiveDarkMode(Me.Handle, True)
    End Sub

    ''' <summary>
    ''' Processes Windows messages and updates the form palette, active result and native title bar when the Windows application theme changes.
    ''' </summary>
    '''
    ''' <param name="m">
    ''' The Windows message to process.
    ''' </param>
    Protected Overrides Sub WndProc(ByRef m As Message)
        MyBase.WndProc(m)
        If Not Me.runtimeInitialized OrElse Not WindowsTheme.IsColorModeChangeMessage(m.Msg, m.LParam) Then Return
        Dim dark As Boolean = WindowsTheme.IsAppDarkModeEnabled()
        If dark = Me.palette.IsDark Then Return
        Me.palette = ThemePalette.FromDarkMode(dark)
        Me.ApplyPalette()
        Me.RefreshActivePage()
        If WindowsTheme.SetImmersiveDarkMode(Me.Handle, dark) Then
            WindowsTheme.RedrawNonClientArea(Me.Handle, isActive:=Form.ActiveForm Is Me)
        End If
    End Sub
End Class

#End Region

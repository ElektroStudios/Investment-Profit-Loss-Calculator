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

''' <summary>Provides optional offline position, risk, scenario and acquisition calculations.</summary>
Partial Friend NotInheritable Class AdvancedCalculationsForm

    ''' <summary>Number and currency presentation inherited from the main calculator.</summary>
    Private ReadOnly displayFormat As DisplayFormat = DisplayFormat.Default
    ''' <summary>Current shared theme palette.</summary>
    Private palette As ThemePalette = ThemePalette.Dark
    ''' <summary>Tool pages in navigation order.</summary>
    Private ReadOnly pages As New List(Of Control)()
    ''' <summary>Navigation buttons in page order.</summary>
    Private ReadOnly pageButtons As New List(Of Button)()
    ''' <summary>Committed purchases.</summary>
    Private ReadOnly purchases As New List(Of AssetPurchase)()
    ''' <summary>Latest valid position estimates used for export and scenario navigation.</summary>
    Private ReadOnly scenarios As New List(Of PositionEstimate)()
    ''' <summary>Current valid weighted average, if available.</summary>
    Private average As AverageEntryEstimate
    ''' <summary>Index of the active page.</summary>
    Private activePage As Integer
    ''' <summary>Suppresses intermediate refreshes during construction and coordinated updates.</summary>
    Private updating As Boolean = True
    ''' <summary>Whether the active result can be copied.</summary>
    Private canCopy As Boolean

    ''' <summary>Indicates that the runtime controls and page collections are initialized.</summary>
    Private runtimeInitialized As Boolean

    ''' <summary>Initializes a new instance of the <see cref="AdvancedCalculationsForm"/> class.</summary>
    Public Sub New()
        Me.InitializeComponent()
    End Sub

    ''' <summary>Initializes a new instance of the <see cref="AdvancedCalculationsForm"/> class.</summary>
    ''' <param name="format">The main calculator's presentation format.</param>
    ''' <param name="initialPalette">The main calculator's palette.</param>
    ''' <param name="initialCapital">Initial capital text, or empty.</param>
    ''' <param name="initialLeverage">Initial leverage text, or empty.</param>
    ''' <param name="initialEntry">Initial entry text, or empty.</param>
    ''' <param name="initialTarget">Initial target price text, or empty.</param>
    ''' <exception cref="ArgumentNullException">The format or palette is null.</exception>
    Public Sub New(format As DisplayFormat, initialPalette As ThemePalette, initialCapital As String,
                   initialLeverage As String, initialEntry As String, initialTarget As String)
        If format Is Nothing Then Throw New ArgumentNullException(NameOf(format))
        If initialPalette Is Nothing Then Throw New ArgumentNullException(NameOf(initialPalette))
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

    ''' <summary>Handles navigation without disturbing the current input values.</summary>
    Private Sub NavigateToPage(sender As Object, e As EventArgs)
        Me.ShowPage(Me.pageButtons.IndexOf(DirectCast(sender, Button)))
    End Sub

    ''' <summary>Displays exactly one tool and updates the shared position input visibility.</summary>
    Private Sub ShowPage(index As Integer)
        Me.activePage = index
        For i As Integer = 0 To Me.pages.Count - 1
            Me.pages(i).Visible = (i = index)
        Next
        Me.positionInputs.Visible = (index <> 3)
        Me.ApplyPalette()
        Me.RefreshActivePage()
    End Sub

    ''' <summary>Connects all live input and explicit command events.</summary>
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

    ''' <summary>Refreshes the active result after an input change.</summary>
    Private Sub InputChanged(sender As Object, e As EventArgs)
        Me.RefreshActivePage()
    End Sub

    ''' <summary>Clears the previous value when its unit changes to avoid reinterpreting a price as a percentage or amount.</summary>
    Private Sub TargetModeChanged(sender As Object, e As EventArgs)
        If Me.updating Then Return
        Me.targetBox.Clear()
        Me.RefreshActivePage()
    End Sub

    ''' <summary>Refreshes the active tool, invalidating stale results before processing input.</summary>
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

    ''' <summary>Reads the currently selected position direction.</summary>
    Private Function ReadSide() As PositionSide
        Return If(Me.sideBox.SelectedIndex = 1, PositionSide.[Short], PositionSide.[Long])
    End Function

    ''' <summary>Parses an input using the same numeric grammar as the main window.</summary>
    ''' <exception cref="ArgumentException">The value is absent or malformed.</exception>
    Private Function ReadNumber(box As TextBox, caption As String) As Double
        Dim result As Double
        If Not ProfitLossCalculator.TryParsePrice(box.Text, Me.displayFormat, result) Then
            Throw New ArgumentException($"Enter a valid {caption}.")
        End If
        Return result
    End Function

    ''' <summary>Calculates the target estimate and formats all independent result quantities.</summary>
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

    ''' <summary>Calculates risk, reward and optional capital sizing.</summary>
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

    ''' <summary>Generates eleven evenly spaced scenarios centered on the entry price.</summary>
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

    ''' <summary>Transfers the selected scenario's price change without rounding the derived price.</summary>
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

    ''' <summary>Adds a validated purchase and refreshes the weighted average.</summary>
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

    ''' <summary>Removes the selected committed purchase.</summary>
    Private Sub RemovePurchase(sender As Object, e As EventArgs)
        If Me.purchaseGrid.SelectedRows.Count = 0 Then Return
        Dim index As Integer = Me.purchaseGrid.SelectedRows(0).Index
        Me.purchases.RemoveAt(index)
        Me.purchaseGrid.Rows.RemoveAt(index)
        Me.RefreshActivePage()
    End Sub

    ''' <summary>Updates the remove command to reflect the current selection.</summary>
    Private Sub PurchaseSelectionChanged(sender As Object, e As EventArgs)
        Me.removePurchaseButton.Enabled = (Me.purchaseGrid.SelectedRows.Count > 0)
    End Sub

    ''' <summary>Recalculates the weighted acquisition cost from committed rows.</summary>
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

    ''' <summary>Displays an already validated acquisition estimate.</summary>
    Private Sub ApplyAverageResult(estimate As AverageEntryEstimate)
        Me.average = estimate
        Me.PurchaseSelectionChanged(Me.purchaseGrid, EventArgs.Empty)
        Me.SetOutput(Me.purchaseOutput, String.Join(Environment.NewLine, New String() {
            $"Total invested: {Me.Money(Me.average.TotalAmount)}", $"Total quantity: {Me.Price(Me.average.TotalQuantity)}",
            $"Average entry price: {Me.Price(Me.average.AveragePrice)}"}), 0)
        Me.useAverageButton.Enabled = True
        Me.canCopy = True
    End Sub

    ''' <summary>Transfers only the total amount spent and weighted average entry price, then refreshes the target calculation.</summary>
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

    ''' <summary>Invalidates the active result and shows its diagnostic.</summary>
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

    ''' <summary>Returns a scenario CSV with invariant numeric values and an explicit currency and direction.</summary>
    Private Function ScenarioCsv() As String()
        Dim rows As New List(Of String) From {"Currency,Direction,Capital,Leverage,Entry price,Price change (%),Target price,Profit loss,ROI (%)"}
        Dim culture As CultureInfo = CultureInfo.InvariantCulture
        Dim capital As Double = Me.ReadNumber(Me.capitalBox, "capital")
        Dim leverage As Double = Me.ReadNumber(Me.leverageBox, "leverage")
        Dim entry As Double = Me.ReadNumber(Me.entryBox, "entry price")
        Dim currency As String = If(Me.displayFormat.Currency = CurrencyKind.Euro, "EUR", "USD")
        For Each result As PositionEstimate In Me.scenarios
            rows.Add(String.Join(",", New String() {currency, Me.sideBox.Text, capital.ToString("R", culture), leverage.ToString("R", culture),
                entry.ToString("R", culture), result.PriceChangePercent.ToString("R", culture), result.TargetPrice.ToString("R", culture),
                result.ProfitLoss.ToString("R", culture), result.RoiPercent.ToString("R", culture)}))
        Next
        Return rows.ToArray()
    End Function

    ''' <summary>Writes the current scenario table only after explicit file selection.</summary>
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

    ''' <summary>Copies the active valid output, or the scenario CSV, to the clipboard.</summary>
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

    ''' <summary>Formats a number with sufficient precision to reparse it without display rounding.</summary>
    Private Function RoundTrip(value As Double) As String
        Return value.ToString("G17", Me.displayFormat.Culture)
    End Function

    ''' <summary>Formats prices and quantities, retaining very small nonzero values.</summary>
    Private Function Price(value As Double) As String
        If value <> 0 AndAlso Math.Abs(value) < 0.0000000001R Then Return Me.RoundTrip(value)
        Return ProfitLossCalculator.FormatPrice(value, Me.displayFormat)
    End Function

    ''' <summary>Formats a monetary amount in the selected display currency.</summary>
    Private Function Money(value As Double) As String
        Return Me.displayFormat.FormatCurrency(value, 2)
    End Function

    ''' <summary>Formats a signed monetary outcome.</summary>
    Private Function SignedMoney(value As Double) As String
        Return If(value > 0, $"+{Me.Money(value)}", Me.Money(value))
    End Function

    ''' <summary>Formats a dimensionless number.</summary>
    Private Function Number(value As Double) As String
        If value <> 0 AndAlso Math.Abs(value) < 0.000001R Then Return Me.RoundTrip(value)
        Return Me.displayFormat.FormatNumber(value, "#,##0.######")
    End Function

    ''' <summary>Formats a signed percentage.</summary>
    Private Function Percent(value As Double) As String
        Return $"{If(value > 0, "+", String.Empty)}{Me.Number(value)}%"
    End Function

    ''' <summary>Gets the semantic palette color of an outcome.</summary>
    Private Function OutcomeColor(value As Double) As Color
        Return If(value > 0, Me.palette.ProfitColor, If(value < 0, Me.palette.LossColor, Me.palette.NeutralResultColor))
    End Function

    ''' <summary>Displays a valid tool result.</summary>
    Private Sub SetOutput(box As TextBox, value As String, outcome As Double)
        box.Text = value
        box.ForeColor = If(outcome = 0, Me.palette.TextColor, Me.OutcomeColor(outcome))
        box.SelectionStart = 0
        box.SelectionLength = 0
    End Sub

    ''' <summary>Applies the shared palette to all controls without recursive traversal.</summary>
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
            If TypeOf control Is TextBox OrElse TypeOf control Is ComboBox Then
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

    ''' <summary>Applies the original palette to a grid and all existing rows.</summary>
    ''' <param name="grid">The grid to recolor.</param>
    Private Sub ApplyGridPalette(grid As DataGridView)
        grid.EnableHeadersVisualStyles = False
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

    ''' <summary>Sets the colors of a cell style without changing its layout or formatting.</summary>
    ''' <param name="style">The style to update.</param>
    ''' <param name="background">The normal background color.</param>
    ''' <param name="foreground">The normal text color.</param>
    ''' <param name="selectionBackground">The selected background color.</param>
    ''' <param name="selectionForeground">The selected text color.</param>
    Private Shared Sub SetGridStyleColors(style As DataGridViewCellStyle, background As Color, foreground As Color,
                                           selectionBackground As Color, selectionForeground As Color)
        style.BackColor = background
        style.ForeColor = foreground
        style.SelectionBackColor = selectionBackground
        style.SelectionForeColor = selectionForeground
    End Sub

    ''' <summary>Applies explicit colors to actual cells, avoiding designer-generated style inheritance.</summary>
    ''' <param name="grid">The owning grid.</param>
    ''' <param name="row">The row to recolor.</param>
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

    ''' <summary>Colors newly created rows before the calculation assigns semantic outcome colors.</summary>
    ''' <param name="sender">The grid that received new rows.</param>
    ''' <param name="e">The inserted row range.</param>
    Private Sub GridRowsAdded(sender As Object, e As DataGridViewRowsAddedEventArgs)
        Dim grid As DataGridView = DirectCast(sender, DataGridView)
        For index As Integer = e.RowIndex To e.RowIndex + e.RowCount - 1
            Me.ApplyGridRowPalette(grid, grid.Rows(index))
        Next
    End Sub

    ''' <summary>Enforces the original colors on the effective style WinForms uses to display each data cell.</summary>
    ''' <param name="sender">The grid formatting a cell.</param>
    ''' <param name="e">The cell and its effective style.</param>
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

    ''' <summary>Applies the native title-bar theme when the handle is created.</summary>
    Protected Overrides Sub OnHandleCreated(e As EventArgs)
        MyBase.OnHandleCreated(e)
        If Me.runtimeInitialized AndAlso Me.palette.IsDark Then WindowsTheme.SetImmersiveDarkMode(Me.Handle, True)
    End Sub

    ''' <summary>Refreshes the palette and title bar when the Windows app theme changes.</summary>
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

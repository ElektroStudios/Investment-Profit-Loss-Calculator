#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports System.Collections.Generic

#End Region

#Region " PositionCalculator "

Namespace Core

    ''' <summary>Specifies the direction of a linear position.</summary>
    Public Enum PositionSide As Integer
        ''' <summary>Profits when the asset price increases.</summary>
        [Long] = 0
        ''' <summary>Profits when the asset price decreases.</summary>
        [Short] = 1
    End Enum

    ''' <summary>Specifies which quantity determines the target price.</summary>
    Public Enum PositionTargetMode As Integer
        ''' <summary>An absolute asset price.</summary>
        Price = 0
        ''' <summary>A signed change in the underlying asset price, in percent.</summary>
        PriceChange = 1
        ''' <summary>A signed monetary profit or loss.</summary>
        ProfitLoss = 2
        ''' <summary>A signed return on the initial capital, in percent.</summary>
        ReturnOnInvestment = 3
    End Enum

    ''' <summary>Represents a hypothetical linear position at a target price.</summary>
    Public NotInheritable Class PositionEstimate

        ''' <summary>Gets the initial notional value.</summary>
        Public ReadOnly Property Notional As Double
        ''' <summary>Gets the positive quantity of asset units.</summary>
        Public ReadOnly Property Quantity As Double
        ''' <summary>Gets the target asset price.</summary>
        Public ReadOnly Property TargetPrice As Double
        ''' <summary>Gets the signed change in the underlying price, in percent.</summary>
        Public ReadOnly Property PriceChangePercent As Double
        ''' <summary>Gets the signed monetary profit or loss.</summary>
        Public ReadOnly Property ProfitLoss As Double
        ''' <summary>Gets the signed return on initial capital, in percent.</summary>
        Public ReadOnly Property RoiPercent As Double

        ''' <summary>Initializes a new instance of the <see cref="PositionEstimate"/> class.</summary>
        Friend Sub New(notional As Double, quantity As Double, targetPrice As Double,
                       priceChangePercent As Double, profitLoss As Double, roiPercent As Double)
            Me.Notional = notional
            Me.Quantity = quantity
            Me.TargetPrice = targetPrice
            Me.PriceChangePercent = priceChangePercent
            Me.ProfitLoss = profitLoss
            Me.RoiPercent = roiPercent
        End Sub
    End Class

    ''' <summary>Represents hypothetical outcomes at a profit target and a stop price.</summary>
    Public NotInheritable Class RiskRewardEstimate
        ''' <summary>Gets the positive potential reward.</summary>
        Public ReadOnly Property Reward As Double
        ''' <summary>Gets the positive potential loss.</summary>
        Public ReadOnly Property Risk As Double
        ''' <summary>Gets the reward per unit of risk.</summary>
        Public ReadOnly Property RewardToRisk As Double
        ''' <summary>Gets the break-even win rate in percent, assuming only these two outcomes.</summary>
        Public ReadOnly Property BreakEvenWinRate As Double

        ''' <summary>Initializes a new instance of the <see cref="RiskRewardEstimate"/> class.</summary>
        Friend Sub New(reward As Double, risk As Double, ratio As Double, winRate As Double)
            Me.Reward = reward
            Me.Risk = risk
            Me.RewardToRisk = ratio
            Me.BreakEvenWinRate = winRate
        End Sub
    End Class

    ''' <summary>Represents an unleveraged purchase of an asset.</summary>
    Public NotInheritable Class AssetPurchase
        ''' <summary>Gets the monetary amount spent.</summary>
        Public ReadOnly Property Amount As Double
        ''' <summary>Gets the price per unit.</summary>
        Public ReadOnly Property Price As Double

        ''' <summary>Initializes a new instance of the <see cref="AssetPurchase"/> class.</summary>
        ''' <param name="amount">The positive monetary amount spent.</param>
        ''' <param name="price">The positive price per unit.</param>
        ''' <exception cref="ArgumentOutOfRangeException">An argument is nonpositive or nonfinite.</exception>
        Public Sub New(amount As Double, price As Double)
            PositionCalculator.RequirePositive(amount, NameOf(amount))
            PositionCalculator.RequirePositive(price, NameOf(price))
            Me.Amount = amount
            Me.Price = price
        End Sub
    End Class

    ''' <summary>Represents the weighted average cost of several purchases of one asset.</summary>
    Public NotInheritable Class AverageEntryEstimate
        ''' <summary>Gets the total amount spent.</summary>
        Public ReadOnly Property TotalAmount As Double
        ''' <summary>Gets the total quantity purchased.</summary>
        Public ReadOnly Property TotalQuantity As Double
        ''' <summary>Gets the average cost per unit.</summary>
        Public ReadOnly Property AveragePrice As Double

        ''' <summary>Initializes a new instance of the <see cref="AverageEntryEstimate"/> class.</summary>
        Friend Sub New(amount As Double, quantity As Double, price As Double)
            Me.TotalAmount = amount
            Me.TotalQuantity = quantity
            Me.AveragePrice = price
        End Sub
    End Class

    ''' <summary>
    ''' Provides offline, fee-free estimates for linear positions. These calculations do not model
    ''' liquidation, order execution, contract-specific rules or currency conversion.
    ''' </summary>
    Public NotInheritable Class PositionCalculator

        ''' <summary>Prevents a default instance of the <see cref="PositionCalculator"/> class from being created.</summary>
        Private Sub New()
        End Sub

        ''' <summary>Calculates a position estimate from an absolute price or an inverse target.</summary>
        ''' <param name="capital">Positive initial capital.</param>
        ''' <param name="leverage">Finite leverage of at least one.</param>
        ''' <param name="entryPrice">Positive entry price.</param>
        ''' <param name="side">Position direction.</param>
        ''' <param name="mode">The meaning of the target input.</param>
        ''' <param name="target">The target in the units selected by <paramref name="mode"/>.</param>
        ''' <returns>The hypothetical position outcome.</returns>
        ''' <exception cref="ArgumentOutOfRangeException">An argument or implied target is outside the supported domain.</exception>
        ''' <exception cref="ArithmeticException">A derived value is nonfinite or a nonzero magnitude underflows.</exception>
        Public Shared Function Calculate(capital As Double, leverage As Double, entryPrice As Double,
                                         side As PositionSide, mode As PositionTargetMode, target As Double) As PositionEstimate
            RequirePositive(capital, NameOf(capital))
            ValidateLeverage(leverage)
            RequirePositive(entryPrice, NameOf(entryPrice))
            Dim direction As Double = GetDirection(side)
            RequireFiniteArgument(target, NameOf(target))

            Dim notional As Double = RequirePositiveResult(capital * leverage)
            Dim quantity As Double = RequirePositiveResult(notional / entryPrice)
            Dim price As Double
            Dim change As Double

            Select Case mode
                Case PositionTargetMode.Price
#If NETCOREAPP Then
                    ArgumentOutOfRangeException.ThrowIfNegative(target)
#Else
                    If target < 0 Then
                        Throw New ArgumentOutOfRangeException(NameOf(target), "Target price cannot be negative.")
                    End If
#End If
                    price = target
                    ' Subtract prices first to avoid cancellation from subtracting nearly equal notionals.
                    change = RequireFiniteResult((price - entryPrice) / entryPrice)
                Case PositionTargetMode.PriceChange
                    change = target / 100.0R
                    price = PriceFromChange(entryPrice, change)
                Case PositionTargetMode.ProfitLoss
                    change = RequireFiniteResult((target / notional) * direction)
                    price = PriceFromChange(entryPrice, change)
                Case PositionTargetMode.ReturnOnInvestment
                    change = RequireFiniteResult(((target / 100.0R) / leverage) * direction)
                    price = PriceFromChange(entryPrice, change)
                Case Else
                    Throw New ArgumentOutOfRangeException(NameOf(mode))
            End Select

            If mode <> PositionTargetMode.Price AndAlso target <> 0 AndAlso change = 0 Then
                Throw New ArithmeticException("The requested price change is too small to represent.")
            End If

            ' Preserve the authoritative inverse input instead of parsing a rounded displayed price.
            Dim profit As Double = RequireFiniteResult((change * direction) * notional)
            Dim roi As Double = RequireFiniteResult(((change * direction) * leverage) * 100.0R)
            Dim percent As Double = RequireFiniteResult(change * 100.0R)
            If change <> 0 AndAlso (profit = 0 OrElse roi = 0 OrElse percent = 0) Then
                Throw New ArithmeticException("A derived position value is too small to represent.")
            End If
            Return New PositionEstimate(notional, quantity, price, percent, profit, roi)
        End Function

        ''' <summary>Calculates risk and reward at two prices on opposite sides of the entry.</summary>
        ''' <param name="capital">Positive initial capital.</param>
        ''' <param name="leverage">Finite leverage of at least one.</param>
        ''' <param name="entryPrice">Positive entry price.</param>
        ''' <param name="side">Position direction.</param>
        ''' <param name="takeProfit">A favorable exit price.</param>
        ''' <param name="stopLoss">An unfavorable exit price.</param>
        ''' <returns>The potential risk, reward, ratio and break-even win rate.</returns>
        ''' <exception cref="ArgumentOutOfRangeException">An input is invalid, or the exits are not on the required sides of the entry.</exception>
        ''' <exception cref="ArithmeticException">A derived quantity cannot be represented.</exception>
        Public Shared Function CalculateRiskReward(capital As Double, leverage As Double, entryPrice As Double,
                                                   side As PositionSide, takeProfit As Double, stopLoss As Double) As RiskRewardEstimate
            Dim reward As Double = Calculate(capital, leverage, entryPrice, side, PositionTargetMode.Price, takeProfit).ProfitLoss
            Dim risk As Double = -Calculate(capital, leverage, entryPrice, side, PositionTargetMode.Price, stopLoss).ProfitLoss
            If reward <= 0 Then
                Throw New ArgumentOutOfRangeException(NameOf(takeProfit), "Take profit must be on the profitable side of entry.")
            End If
            If risk <= 0 Then
                Throw New ArgumentOutOfRangeException(NameOf(stopLoss), "Stop loss must be on the losing side of entry.")
            End If
            Dim ratio As Double = RequirePositiveResult(reward / risk)
            Return New RiskRewardEstimate(reward, risk, ratio, 100.0R / (1.0R + ratio))
        End Function

        ''' <summary>Calculates the capital that would produce a given loss at a hypothetical stop price.</summary>
        ''' <param name="maximumLoss">Positive monetary loss budget.</param>
        ''' <param name="leverage">Finite leverage of at least one.</param>
        ''' <param name="entryPrice">Positive entry price.</param>
        ''' <param name="side">Position direction.</param>
        ''' <param name="stopLoss">An unfavorable exit price.</param>
        ''' <returns>Required initial capital, without account balance or execution constraints.</returns>
        ''' <exception cref="ArgumentOutOfRangeException">An input is invalid or the stop is not on the losing side.</exception>
        ''' <exception cref="ArithmeticException">The result cannot be represented.</exception>
        Public Shared Function CalculateCapitalForRisk(maximumLoss As Double, leverage As Double, entryPrice As Double,
                                                       side As PositionSide, stopLoss As Double) As Double
            RequirePositive(maximumLoss, NameOf(maximumLoss))
            ValidateLeverage(leverage)
            RequirePositive(entryPrice, NameOf(entryPrice))
            RequireFiniteArgument(stopLoss, NameOf(stopLoss))
            Dim direction As Double = GetDirection(side)
            If stopLoss < 0 OrElse (stopLoss - entryPrice) * direction >= 0 Then
                Throw New ArgumentOutOfRangeException(NameOf(stopLoss), "Stop loss must be on the losing side of entry.")
            End If
            Dim lossFraction As Double = RequirePositiveResult((Math.Abs(stopLoss - entryPrice) / entryPrice) * leverage)
            Return RequirePositiveResult(maximumLoss / lossFraction)
        End Function

        ''' <summary>Calculates the theoretical price at which the initial capital is exhausted.</summary>
        ''' <param name="entryPrice">Positive entry price.</param>
        ''' <param name="leverage">Finite leverage of at least one.</param>
        ''' <param name="side">Position direction.</param>
        ''' <returns>The price corresponding to a negative one hundred percent ROI, not a liquidation price.</returns>
        ''' <exception cref="ArgumentOutOfRangeException">An input is outside the supported domain.</exception>
        ''' <exception cref="ArithmeticException">The derived price cannot be represented.</exception>
        Public Shared Function CalculateMarginExhaustionPrice(entryPrice As Double, leverage As Double, side As PositionSide) As Double
            RequirePositive(entryPrice, NameOf(entryPrice))
            ValidateLeverage(leverage)
            Return PriceFromChange(entryPrice, -GetDirection(side) / leverage)
        End Function

        ''' <summary>Calculates weighted acquisition cost using total spend divided by total units.</summary>
        ''' <param name="purchases">One or more purchases of the same asset and currency.</param>
        ''' <returns>The combined cost, quantity and average price.</returns>
        ''' <exception cref="ArgumentNullException">The collection is null.</exception>
        ''' <exception cref="ArgumentException">The collection is empty or contains a null purchase.</exception>
        ''' <exception cref="ArithmeticException">A total or derived quantity cannot be represented.</exception>
        Public Shared Function CalculateAverageEntry(purchases As IEnumerable(Of AssetPurchase)) As AverageEntryEstimate
#If NETCOREAPP Then
            ArgumentNullException.ThrowIfNull(purchases)
#Else
            If purchases Is Nothing Then Throw New ArgumentNullException(NameOf(purchases))
#End If
            Dim amount As Double = 0
            Dim quantity As Double = 0
            For Each purchase As AssetPurchase In purchases
                If purchase Is Nothing Then Throw New ArgumentException("A purchase cannot be null.", NameOf(purchases))
                amount = RequirePositiveResult(amount + purchase.Amount)
                quantity = RequirePositiveResult(quantity + RequirePositiveResult(purchase.Amount / purchase.Price))
            Next
            If amount = 0 Then Throw New ArgumentException("At least one purchase is required.", NameOf(purchases))
            Return New AverageEntryEstimate(amount, quantity, RequirePositiveResult(amount / quantity))
        End Function

        ''' <summary>Rejects nonpositive or nonfinite input.</summary>
        ''' <exception cref="ArgumentOutOfRangeException">The value is nonpositive or nonfinite.</exception>
        Friend Shared Sub RequirePositive(value As Double, parameterName As String)
            RequireFiniteArgument(value, parameterName)
            If value <= 0 Then Throw New ArgumentOutOfRangeException(parameterName, "Value must be greater than zero.")
        End Sub

        ''' <summary>Rejects nonfinite input.</summary>
        ''' <exception cref="ArgumentOutOfRangeException">The value is nonfinite.</exception>
        Private Shared Sub RequireFiniteArgument(value As Double, parameterName As String)
            If Double.IsNaN(value) OrElse Double.IsInfinity(value) Then
                Throw New ArgumentOutOfRangeException(parameterName, "Value must be finite.")
            End If
        End Sub

        ''' <summary>Validates the supported leverage domain.</summary>
        ''' <exception cref="ArgumentOutOfRangeException">Leverage is nonfinite or less than one.</exception>
        Private Shared Sub ValidateLeverage(leverage As Double)
            RequireFiniteArgument(leverage, NameOf(leverage))
#If NETCOREAPP Then
            ArgumentOutOfRangeException.ThrowIfLessThan(leverage, 1)
#Else
            If leverage < 1 Then Throw New ArgumentOutOfRangeException(NameOf(leverage), "Leverage must be at least one.")
#End If
        End Sub

        ''' <summary>Returns the signed exposure multiplier for the specified side.</summary>
        ''' <exception cref="ArgumentOutOfRangeException">The side is undefined.</exception>
        Private Shared Function GetDirection(side As PositionSide) As Double
            Select Case side
                Case PositionSide.[Long]
                    Return 1
                Case PositionSide.[Short]
                    Return -1
                Case Else
                    Throw New ArgumentOutOfRangeException(NameOf(side))
            End Select
        End Function

        ''' <summary>Calculates a nonnegative target price without rounding to display precision.</summary>
        ''' <exception cref="ArgumentOutOfRangeException">The implied price would be negative.</exception>
        ''' <exception cref="ArithmeticException">The implied price is outside representable range.</exception>
        Private Shared Function PriceFromChange(entryPrice As Double, change As Double) As Double
            If change < -1 Then Throw New ArgumentOutOfRangeException("target", "The implied target price would be negative.")
            Dim factor As Double = 1.0R + change
            Dim price As Double = RequireFiniteResult(entryPrice * factor)
            If factor > 0 AndAlso price = 0 Then Throw New ArithmeticException("The target price is too small to represent.")
            If change <> 0 AndAlso price = entryPrice Then
                Throw New ArithmeticException("The target price is too close to the entry price to represent.")
            End If
            Return price
        End Function

        ''' <summary>Returns a finite derived value or reports a numerical range failure.</summary>
        ''' <exception cref="ArithmeticException">The value is nonfinite.</exception>
        Private Shared Function RequireFiniteResult(value As Double) As Double
            If Double.IsNaN(value) OrElse Double.IsInfinity(value) Then Throw New ArithmeticException("The calculation exceeds the supported numerical range.")
            Return value
        End Function

        ''' <summary>Returns a strictly positive finite derived value.</summary>
        ''' <exception cref="ArithmeticException">The value is nonpositive or nonfinite.</exception>
        Private Shared Function RequirePositiveResult(value As Double) As Double
            RequireFiniteResult(value)
            If value <= 0 Then Throw New ArithmeticException("A derived value is too small to represent.")
            Return value
        End Function
    End Class
End Namespace

#End Region

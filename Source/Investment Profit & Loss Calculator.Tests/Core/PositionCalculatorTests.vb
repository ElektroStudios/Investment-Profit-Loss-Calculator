#Region " Option Statements "

Option Strict On
Option Explicit On
Option Infer Off

#End Region

#Region " Imports "

Imports Core

Imports Microsoft.VisualStudio.TestTools.UnitTesting

#End Region

#Region " PositionCalculatorTests "

Namespace Core

    ''' <summary>Exercises the advanced linear model, inverse calculations and numerical boundaries.</summary>
    <TestClass>
    Public NotInheritable Class PositionCalculatorTests

        ''' <summary>Initializes a new instance of the <see cref="PositionCalculatorTests"/> class.</summary>
        Public Sub New()
        End Sub

        ''' <summary>Verifies that market change and capital return are distinct for both sides.</summary>
        <TestMethod>
        <DataRow(0, 110.0R, 500.0R, 50.0R, 10.0R)>
        <DataRow(1, 110.0R, -500.0R, -50.0R, 10.0R)>
        <DataRow(0, 90.0R, -500.0R, -50.0R, -10.0R)>
        <DataRow(1, 90.0R, 500.0R, 50.0R, -10.0R)>
        <DataRow(0, 0.0R, -5000.0R, -500.0R, -100.0R)>
        <DataRow(1, 0.0R, 5000.0R, 500.0R, -100.0R)>
        <DataRow(0, 100.0R, 0.0R, 0.0R, 0.0R)>
        Public Sub PriceTarget_ReportsIndependentReturn(side As Integer, target As Double, expectedProfit As Double,
                                                       expectedRoi As Double, expectedChange As Double)
            Dim result As PositionEstimate = PositionCalculator.Calculate(1000, 5, 100, CType(side, PositionSide), PositionTargetMode.Price, target)
            Assert.AreEqual(expectedProfit, result.ProfitLoss, 0.000000001R)
            Assert.AreEqual(expectedRoi, result.RoiPercent, 0.000000001R)
            Assert.AreEqual(expectedChange, result.PriceChangePercent, 0.000000001R)
            Assert.AreEqual(5000.0R, result.Notional)
            Assert.AreEqual(50.0R, result.Quantity)
        End Sub

        ''' <summary>Checks fractional leverage and inverse target sign conventions.</summary>
        <TestMethod>
        <DataRow(0, 2, 250.0R, 110.0R, 250.0R, 25.0R)>
        <DataRow(1, 2, 250.0R, 90.0R, 250.0R, 25.0R)>
        <DataRow(0, 2, -250.0R, 90.0R, -250.0R, -25.0R)>
        <DataRow(1, 2, -250.0R, 110.0R, -250.0R, -25.0R)>
        <DataRow(0, 3, 25.0R, 110.0R, 250.0R, 25.0R)>
        <DataRow(1, 3, 25.0R, 90.0R, 250.0R, 25.0R)>
        <DataRow(1, 3, -25.0R, 110.0R, -250.0R, -25.0R)>
        <DataRow(1, 1, 10.0R, 110.0R, -250.0R, -25.0R)>
        <DataRow(0, 1, -100.0R, 0.0R, -2500.0R, -250.0R)>
        Public Sub InverseTarget_UsesCorrectSideAndUnit(side As Integer, mode As Integer, target As Double,
                                                        expectedPrice As Double, expectedProfit As Double, expectedRoi As Double)
            Dim result As PositionEstimate = PositionCalculator.Calculate(1000, 2.5R, 100, CType(side, PositionSide), CType(mode, PositionTargetMode), target)
            Assert.AreEqual(expectedPrice, result.TargetPrice, 0.000000001R)
            Assert.AreEqual(expectedProfit, result.ProfitLoss, 0.000000001R)
            Assert.AreEqual(expectedRoi, result.RoiPercent, 0.000000001R)
        End Sub

        ''' <summary>Verifies that tiny prices are not rounded to the old ten-decimal display before calculation.</summary>
        <TestMethod>
        Public Sub TinyPrice_InverseTargetRetainsAuthoritativeChange()
            Dim result As PositionEstimate = PositionCalculator.Calculate(100, 2, 0.000000000001R, PositionSide.[Long], PositionTargetMode.PriceChange, 10)
            Assert.AreEqual(0.0000000000011R, result.TargetPrice, 0.000000000000000001R)
            Assert.AreEqual(20.0R, result.ProfitLoss, 0.000000001R)
        End Sub

        ''' <summary>Rejects impossible negative prices, including inverse targets beyond the possible gain or loss.</summary>
        <TestMethod>
        <DataRow(0, 0, -1.0R)>
        <DataRow(0, 1, -101.0R)>
        <DataRow(0, 2, -501.0R)>
        <DataRow(1, 2, 501.0R)>
        <DataRow(1, 3, 501.0R)>
        Public Sub InvalidTarget_IsRejected(side As Integer, mode As Integer, target As Double)
            Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Function() PositionCalculator.Calculate(100, 5, 100,
                CType(side, PositionSide), CType(mode, PositionTargetMode), target))
        End Sub

        ''' <summary>Rejects nonpositive capital, invalid leverage and nonpositive entry prices.</summary>
        <TestMethod>
        <DataRow(0.0R, 1.0R, 100.0R)>
        <DataRow(-1.0R, 1.0R, 100.0R)>
        <DataRow(100.0R, 0.5R, 100.0R)>
        <DataRow(100.0R, 0.0R, 100.0R)>
        <DataRow(100.0R, 1.0R, 0.0R)>
        <DataRow(100.0R, 1.0R, -1.0R)>
        Public Sub InvalidPositionInputs_AreRejected(capital As Double, leverage As Double, entry As Double)
            Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Function() PositionCalculator.Calculate(capital, leverage, entry,
                PositionSide.[Long], PositionTargetMode.Price, 100))
        End Sub

        ''' <summary>Rejects undefined enum values instead of using an arbitrary default.</summary>
        <TestMethod>
        Public Sub UndefinedEnums_AreRejected()
            Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Function() PositionCalculator.Calculate(100, 1, 100,
                CType(99, PositionSide), PositionTargetMode.Price, 100))
            Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Function() PositionCalculator.Calculate(100, 1, 100,
                PositionSide.[Long], CType(99, PositionTargetMode), 100))
        End Sub

        ''' <summary>Rejects nonfinite arguments and nonfinite intermediate position quantities.</summary>
        <TestMethod>
        Public Sub NonFiniteInputsAndDerivedValues_AreRejected()
            Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Function() PositionCalculator.Calculate(Double.NaN, 1, 100,
                PositionSide.[Long], PositionTargetMode.Price, 100))
            Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Function() PositionCalculator.Calculate(100, Double.PositiveInfinity, 100,
                PositionSide.[Long], PositionTargetMode.Price, 100))
            Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Function() PositionCalculator.Calculate(100, 1, 100,
                PositionSide.[Long], PositionTargetMode.Price, Double.NegativeInfinity))
            Assert.ThrowsExactly(Of ArithmeticException)(Function() PositionCalculator.Calculate(Double.MaxValue, 2, 100,
                PositionSide.[Long], PositionTargetMode.Price, 100))
            Assert.ThrowsExactly(Of ArithmeticException)(Function() PositionCalculator.Calculate(100, 1, Double.Epsilon,
                PositionSide.[Long], PositionTargetMode.Price, 100))
            Assert.ThrowsExactly(Of ArithmeticException)(Function() PositionCalculator.Calculate(100, 1, 100,
                PositionSide.[Long], PositionTargetMode.PriceChange, Double.Epsilon))
            Assert.ThrowsExactly(Of ArithmeticException)(Function() PositionCalculator.Calculate(100, 1, 100,
                PositionSide.[Long], PositionTargetMode.PriceChange, 0.0000000000000001R))
        End Sub

        ''' <summary>Confirms that near-equal prices do not lose the entire difference through notional subtraction.</summary>
        <TestMethod>
        Public Sub NearEqualPrices_PreserveNonzeroResult()
            Dim result As PositionEstimate = PositionCalculator.Calculate(1.0E+16R, 1, 1, PositionSide.[Long], PositionTargetMode.Price, 1.0000000000000002R)
            Assert.AreEqual(2.220446049250313R, result.ProfitLoss, 0.000000000001R)
        End Sub

        ''' <summary>Checks direction-dependent risk/reward and the two-outcome break-even win rate.</summary>
        <TestMethod>
        <DataRow(0, 115.0R, 95.0R)>
        <DataRow(1, 85.0R, 105.0R)>
        Public Sub RiskReward_UsesActualPositionDirection(side As Integer, takeProfit As Double, stopLoss As Double)
            Dim result As RiskRewardEstimate = PositionCalculator.CalculateRiskReward(1000, 5, 100, CType(side, PositionSide), takeProfit, stopLoss)
            Assert.AreEqual(750.0R, result.Reward, 0.000000001R)
            Assert.AreEqual(250.0R, result.Risk, 0.000000001R)
            Assert.AreEqual(3.0R, result.RewardToRisk, 0.000000001R)
            Assert.AreEqual(25.0R, result.BreakEvenWinRate, 0.000000001R)
        End Sub

        ''' <summary>Rejects exits on the wrong side or exactly at entry.</summary>
        <TestMethod>
        <DataRow(0, 90.0R, 95.0R)>
        <DataRow(0, 115.0R, 100.0R)>
        <DataRow(1, 85.0R, 95.0R)>
        <DataRow(1, 100.0R, 105.0R)>
        Public Sub RiskReward_InvalidExit_IsRejected(side As Integer, takeProfit As Double, stopLoss As Double)
            Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Function() PositionCalculator.CalculateRiskReward(100, 2, 100,
                CType(side, PositionSide), takeProfit, stopLoss))
        End Sub

        ''' <summary>Checks capital sizing independently for both directions.</summary>
        <TestMethod>
        <DataRow(0, 95.0R)>
        <DataRow(1, 105.0R)>
        Public Sub CapitalForRisk_UsesLossBudget(side As Integer, stopLoss As Double)
            Assert.AreEqual(400.0R, PositionCalculator.CalculateCapitalForRisk(100, 5, 100, CType(side, PositionSide), stopLoss), 0.000000001R)
        End Sub

        ''' <summary>Rejects nonlosing stops and zero loss budgets.</summary>
        <TestMethod>
        Public Sub CapitalForRisk_RejectsInvalidInputs()
            Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Function() PositionCalculator.CalculateCapitalForRisk(100, 5, 100, PositionSide.[Long], 100))
            Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Function() PositionCalculator.CalculateCapitalForRisk(100, 5, 100, PositionSide.[Short], 99))
            Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Function() PositionCalculator.CalculateCapitalForRisk(0, 5, 100, PositionSide.[Long], 95))
        End Sub

        ''' <summary>Checks the theoretical exhaustion price without liquidation assumptions.</summary>
        <TestMethod>
        <DataRow(0, 1.0R, 0.0R)>
        <DataRow(1, 1.0R, 200.0R)>
        <DataRow(0, 5.0R, 80.0R)>
        <DataRow(1, 5.0R, 120.0R)>
        Public Sub MarginExhaustion_UsesInitialCapital(side As Integer, leverage As Double, expected As Double)
            Assert.AreEqual(expected, PositionCalculator.CalculateMarginExhaustionPrice(100, leverage, CType(side, PositionSide)), 0.000000001R)
        End Sub

        ''' <summary>Verifies a weighted acquisition price rather than an arithmetic mean of prices.</summary>
        <TestMethod>
        Public Sub AverageEntry_UsesTotalUnits()
            Dim purchases As AssetPurchase() = {New AssetPurchase(1000, 50000), New AssetPurchase(500, 40000), New AssetPurchase(500, 25000)}
            Dim result As AverageEntryEstimate = PositionCalculator.CalculateAverageEntry(purchases)
            Assert.AreEqual(2000.0R, result.TotalAmount)
            Assert.AreEqual(0.0525R, result.TotalQuantity, 0.000000000001R)
            Assert.AreEqual(38095.2380952381R, result.AveragePrice, 0.000000001R)
        End Sub

        ''' <summary>Rejects empty or malformed purchase collections and overflow.</summary>
        <TestMethod>
        Public Sub AverageEntry_RejectsInvalidCollections()
            Assert.ThrowsExactly(Of ArgumentNullException)(Function() PositionCalculator.CalculateAverageEntry(Nothing))
            Assert.ThrowsExactly(Of ArgumentException)(Function() PositionCalculator.CalculateAverageEntry(New AssetPurchase() {}))
            Assert.ThrowsExactly(Of ArgumentException)(Function() PositionCalculator.CalculateAverageEntry(New AssetPurchase() {Nothing}))
            Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Function() New AssetPurchase(100, 0))
            Assert.ThrowsExactly(Of ArgumentOutOfRangeException)(Function() New AssetPurchase(-100, 10))
            Assert.ThrowsExactly(Of ArithmeticException)(Function() PositionCalculator.CalculateAverageEntry(New AssetPurchase() {
                New AssetPurchase(Double.MaxValue, 1), New AssetPurchase(Double.MaxValue, 1)}))
        End Sub
    End Class
End Namespace

#End Region

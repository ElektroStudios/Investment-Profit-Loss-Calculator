# Advanced investment calculations

Open **Advanced calculations...** at the bottom of the main calculator. The optional window starts with a snapshot of the main inputs and follows its currency and decimal separator preferences. The original calculator is unchanged apart from the new command and version number; editing the advanced inputs does not overwrite the original values.

## Target P/L

Enter capital, leverage (including fractional values of at least 1), a positive entry price and a position direction. Choose one target mode:

| Target mode | Input |
| --- | --- |
| Target price | Absolute exit price, zero or greater |
| Price change (%) | Signed change in the underlying asset price |
| Desired P/L | Signed monetary gain or loss |
| Desired ROI (%) | Signed percentage return on the initial capital |

Changing modes preserves the target field exactly as entered and recalculates the result using the newly selected mode. For example, a target value of `11` remains `11` when switching between target price, price change, desired P/L and desired ROI. No automatic conversion, rounding or clearing is performed. The result includes the derived target price, P/L, price change, ROI, initial position value, quantity and theoretical margin exhaustion price.

For positive capital `C`, leverage `L`, entry price `E`, target price `T`, and direction `D` (+1 for long, -1 for short):

- Notional = `C × L`
- Quantity = `Notional / E`
- Price change (%) = `(T - E) / E × 100`
- P/L = `D × (T - E) / E × Notional`
- ROI (%) = `P/L / C × 100`
- Target price from desired P/L `P` = `E × (1 + D × P / Notional)`
- Target price from desired ROI `R` = `E × (1 + D × R / (100 × L))`
- Theoretical margin exhaustion price = `E × (1 - D / L)`

For example, 1,000 in capital at 5× leverage, entry price 100 and a long target of 110 produces a P/L of +500, a price change of +10%, and an ROI of +50%. The same target for a short position produces a P/L of -500 and an ROI of -50%, while the market price change remains +10%.

The advanced model uses finite `Double` values, keeps inverse input authoritative rather than reparsing rounded display text, and rejects nonrepresentable calculations and impossible negative target prices. Monetary amounts are displayed to cents; this display is not an exact decimal accounting ledger.

## Risk / Reward

Enter an unfavorable stop price and either a favorable take-profit price or a positive loss budget (or both). For the risk/reward analysis, capital must also be positive. The tool calculates potential gain and loss, risk/reward (1 : reward/risk), and the theoretical break-even win rate for only those two outcomes. It also calculates required initial capital for a specified monetary loss at the stop price. Position sizing can work with an empty capital or take-profit field when the loss budget is entered.

Example: with entry 100, leverage 5×, long direction, take profit 115 and stop 95, initial capital of 1,000 gives potential reward 750 and potential loss 250. Risk/reward is 1:3; the two-outcome break-even win rate is 25%. A loss budget of 100 at the same stop corresponds to 400 of initial capital in this model.

## Scenarios

Enter a price-change step greater than zero and at most 20%. Eleven scenarios (five below entry, entry itself, five above entry) are generated automatically. Each shows the price change, target, monetary P/L and ROI. Double-click a row to open Target P/L, select Price change (%) mode and transfer that row’s price change without display rounding. The other position inputs are preserved. Copy summary copies CSV text, and Export CSV writes the same table with invariant decimal formatting, currency code, direction and position parameters. The export is a snapshot, not market data.

## Average entry

Add unleveraged purchases of the same asset in the same currency using the amount spent and purchase price. Only purchases committed with Add purchase contribute to the average; pending input is not included. Each row represents actual asset quantity `amount / price`. Remove any selected purchase as needed. The average is `total amount spent / total asset quantity`, not the arithmetic mean of the purchase prices.

For purchases of 1,000 at 50,000, 500 at 40,000 and 500 at 25,000, the combined quantity is 0.0525, total spend is 2,000, and average entry is approximately 38,095.24. **Use average entry in Target P/L** transfers only the total amount spent and weighted average entry price, then opens Target P/L and refreshes the calculation. The target value (including empty or invalid text), target mode, leverage and direction are preserved exactly. A result is available when the remaining inputs are valid.

## Model limitations

All tools are offline hypothetical estimates for a linear position with nonnegative asset prices. There are no broker-specific rules, commissions, financing costs, account balance constraints, conversion rates, taxes, live market data or order execution. The theoretical exhaustion price is **not** a broker's liquidation price, and modeled losses can exceed initial capital. A hypothetical stop price does not guarantee that an order executes at that price. Currency selection changes presentation, not numerical values.

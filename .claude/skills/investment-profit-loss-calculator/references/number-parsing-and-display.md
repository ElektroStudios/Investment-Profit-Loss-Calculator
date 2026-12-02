# Number grammar, display format and persistence

## Normalization and parsing
- `NumberTextParser.TryNormalize` trims text and normalizes separators; it is deliberately not a full numerical grammar validator. `TryParseDouble` then uses NumberStyles.Float + InvariantCulture and rejects NaN, infinity and parse failure; `TryParseDecimal` uses the same normalized style. On parse failure reset the ByRef result to zero and return False. Null text throws ArgumentNullException; preferred separator other than dot/comma throws ArgumentOutOfRangeException. Do not add a silent null fallback.
- Grouping uses the actual `IsGroupedInteger` pattern: optional sign, 1–3 leading ASCII digits with first digit nonzero, followed by exact three-digit groups. Use ordinal character checks, regex CultureInvariant and an explicit timeout (current commit `4a29b77` sets 60 seconds). A regex timeout is not a promise of UI responsiveness; if modifying parser performance, use bounded validation and tests. Do not broaden grouping to permissive NumberStyles.AllowThousands that accepts malformed groups.
- If both `.` and `,` occur, the rightmost kind is decimal and the other is grouping. Validate the groups and fraction; final numeric parser rejects any remaining malformed decimal structure. Thus `1,000.50` and `1.000,50` parse as 1000.5 in both preferences.
- With only one separator kind, group interpretation depends on preference. For the nonpreferred separator, one or more valid three-digit groups mean thousands; otherwise one occurrence may be decimal. For the preferred separator, two or more valid three-digit groups mean thousands; one occurrence is decimal even when followed by three digits. Multiple invalid groups fail. No-separator text goes straight to the final numeric parser.

| Text | Dot preferred | Comma preferred |
|---|---:|---:|
| `1,500` | 1500 | 1.5 |
| `1.500` | 1.5 | 1500 |
| `1,000,000` | 1000000 | 1000000 |
| `1.000.000` | 1000000 | 1000000 |
| `1000,50` / `1000.50` | 1000.5 | 1000.5 |
| `0,123` / `0.123` | 0.123 | 0.123 |
| `1,2,3` / `3.00.33.3.88` | invalid | invalid |
| `1000,` / `1000.` | 1000 | 1000 |

- Preserve valid partial edits, pasted text, both decimal separators, both grouping conventions and the distinction between incomplete and invalid. KeyPress permits only ASCII digits, dot/comma and control characters for normal price typing, but paste/programmatic input may bypass this filter. NumberStyles.Float permits signs and exponents; do not infer a stricter core grammar from KeyPress alone. Test malformed grouping, signs, exponents, whitespace, empty input, overflows, NaN and infinity with explicit contract.

## Independent formatting preferences
- `DisplayFormat` default is `CurrencyKind.UsDollar` + `DecimalSeparatorKind.Dot`. Both enums are independent; `WithCurrency` retains separator and `WithDecimalSeparator` retains currency. Support all four combinations, not two locale presets. This is number presentation, not a change of language or monetary conversion.
- Culture and NumberFormatInfo are read-only invariant-derived instances with explicit decimal/group characters and groups of three; not CurrentCulture defaults or user-specific en-US/es-ES settings. USD positive `$1,000.50`, negative `-$50.00`; EUR positive `1.000,50 €`, negative `-50,00 €` with comma preferred. With dot preferred EUR is `1,000.50 €`; with comma preferred USD is `$1.000,50`. Sign and symbol position are fixed independently of grouping.
- `ProfitLossCalculator.PriceDisplayFormat = "#,##0.00########"` (minimum two, maximum ten fractional digits). `FormatPrice` rejects nonfinite inputs and uses specified DisplayFormat; its round trip is only as exact as its formatting precision allows. Do not claim arbitrary Double round-trips exactly or round tiny asset prices to cents. Format percentage with `0.##` and selected separator, no extra currency formatting. NumericUpDown investment has DecimalPlaces=2 and grouping; leverage has integral presentation, minimum 1 and maximum 5000; percentage has DecimalPlaces=2 and minimum -100. Preserve actual designer ranges, not historical assumptions.
- `My.Settings.Currency` and `.DecimalSeparator` store exact enum names (`UsDollar`/`Euro`, `Dot`/`Comma`). `ParseDisplayFormat` is case-sensitive and checks enum definition and canonical string equality; rejects numeric aliases, wrong case and invalid names with InvalidOperationException. Missing/invalid settings are not silently replaced. If changing recovery UX, obtain the owner's approval.
- `ApplyDisplayFormat` parses text using the **previous** format before changing the preference, switches Application.CurrentCulture for native NumericUpDown rendering, refreshes numeric text and reformats prices, hint, amount caption, selector examples/tooltips and result. In Percent mode regenerate the target from entry and selected percent, do not overwrite with stale converted target. Empty/invalid price text is kept by `ConvertPriceText`. Do not parse a previously formatted ambiguous `1,500` using the new separator or accidentally convert money values when switching symbol.
- On user toggles, save settings immediately (`SaveMySettingsOnExit=False` in MyApplication). Respect `persist:=False` in tests and programmatic updates. Test round trips of all four display combinations, culture independence, persistence and recovery from invalid edits; explicitly restore the test thread culture and isolate any settings write.

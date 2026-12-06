---
name: investment-profit-loss-calculator
description: "Mandatory engineering skill for Investment Profit & Loss Calculator, a VB.NET net48 WinForms offline investment estimator. Use for any work on P&L, leverage, numerical parsing, currency and separators, Price/Percent editing, advanced long/short and inverse targets, risk/reward, scenarios, weighted average entry, NumericUpDown, live Windows themes, DWM screenshots, settings, MSTest, reviews, packaging or releases. Activar también para correcciones, pruebas, mejoras y auditorías del repositorio."
---

# Investment Profit & Loss Calculator engineering protocol

## Mandatory workflow
1. Identify the actual working tree and the requested scope. Read current source, projects, tests, and applicable history; do not restore obsolete implementations from historical transcripts. Explicit current instructions take precedence. Never import project-specific rules from another repository.
2. Read [coding-standards.md](references/coding-standards.md) completely before writing or editing code, tests or scripts. Read [repository-and-standards.md](references/repository-and-standards.md) and [lessons-and-regressions.md](references/lessons-and-regressions.md), then every reference relevant to the task.
3. Preserve calculation semantics, both independent display preferences, exact parser ambiguity rules, native editing, live results, validation and the current approved UI. Treat mathematical precision, financial-model extensions and changes of parser policy as deliberate contract changes, not incidental refactoring.
4. Analyze the dependency graph between Price/Percent mode, displayed text, parsed values, numeric edit state and result before changing event handlers. Do not read NumericUpDown.Value while UserEdit is true. Do not let formatting, focus, currency, separator or theme changes feed rounded values back into the authoritative calculation unnoticed.
5. For advanced tools, preserve exact target text on mode changes, scoped transfers between pages and independent main/advanced inputs. Keep the advanced dialog designer-editable and avoid unrelated redesign. Read the advanced sections of the calculation and UI workflow references.
6. Keep calculation and presentation policy in Core, and UI coordination in Form1, AdvancedCalculationsForm and their controls. Make targeted changes, preserve all functional features, and add relevant functional regression tests without weakening legitimate existing assertions; do not add appearance-only/theming tests without an explicit request. Existing bugs and unverified assumptions are not mandatory contracts.
7. Follow [testing-and-verification.md](references/testing-and-verification.md). Respect static-only requests; otherwise verify with the actual tools available. Keep registry/settings and screen-capture tests isolated. Do not execute real financial transactions or require live market data: this application is an offline estimator.
8. Deliver using [delivery-and-release.md](references/delivery-and-release.md). English code, documentation and proposed commit title/body; report in Spanish. Never commit, push or release without explicit authorization.

## Reference map
| Topic | Reference |
|---|---|
| Complete standing engineering conventions | [coding-standards.md](references/coding-standards.md) |
| Actual architecture, targets and resources | [repository-and-standards.md](references/repository-and-standards.md) |
| Financial calculation, numerical accuracy and limitations | [calculation-semantics.md](references/calculation-semantics.md) |
| Input grammar, independent display settings and formatting | [number-parsing-and-display.md](references/number-parsing-and-display.md) |
| Edit state, caret, event ordering, validation and modes | [ui-and-input-workflow.md](references/ui-and-input-workflow.md) |
| Windows themes, custom controls, capture and DPI | [theming-and-window-capture.md](references/theming-and-window-capture.md) |
| MSTest, native UI checks, build and CI | [testing-and-verification.md](references/testing-and-verification.md) |
| Verified history, rejected workarounds and audit candidates | [lessons-and-regressions.md](references/lessons-and-regressions.md) |
| Git, versioning, artifacts and delivery | [delivery-and-release.md](references/delivery-and-release.md) |

## Definition of done
- Actual project registration, source, resource dependencies and tests checked; no foreign-project instructions or unrequested migrations.
- Advanced target modes, direction, inverse calculations, risk sizing, scenario/average transfer boundaries and stale results considered when affected.
- Both Price and Percent modes, all four currency/separator combinations, partial input, invalid input, focus transitions and result availability considered. No changes to financial semantics or rounding disguised as UI fixes.
- Light/dark and live theme changes, title bar, designer, DPI and screenshot behavior preserved when affected. Distinguish logical tests, native integration and visual inspection.
- Appropriate functional tests added or updated when warranted; no new appearance-only tests unless requested; exact checks, failures, skips and limitations reported. No invented passing counts or guarantees.
- Version/changelog handled only where appropriate. Preserve unrelated work, settings and private notes.

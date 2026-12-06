# Investment Profit & Loss Calculator

## Mandatory project skill
Use `investment-profit-loss-calculator` for all work on this repository: implementation, review, bug fixes, refactoring, tests, UI, documentation, build, and release preparation.
Select exactly one local copy, using native discovery when available:
- OpenAI Codex and compatible agents: `.agents/skills/investment-profit-loss-calculator/SKILL.md`.
- Claude Code: `.claude/skills/investment-profit-loss-calculator/SKILL.md`.
- Other agents: use their supported discovery mechanism or the `.agents/skills/` copy.
If the preferred copy is unavailable, use the identical alternative. Never combine copies. Resolve references relative to the selected SKILL.md. Report missing instructions instead of inventing compliance.

## Non-negotiable requirements
- Read the complete coding standards and relevant project references before editing. Explicit user requirements and specific project contracts override generic defaults.
- Preserve the offline P&L model, independent currency/separator settings, Price/Percent mode semantics, native text editing, valid/invalid/missing distinctions, approved light/dark UI and genuine DWM screenshot behavior unless asked to change them. Avoid stale or rounded-value feedback; distinguish intended behavior from known limitations.
- Preserve the advanced tools as a separate offline model: target mode changes retain the exact target text; average-entry transfer changes only capital and entry price; scenario transfer explicitly changes the target mode and value. Read the advanced workflow and calculation contracts before editing these tools.
- Keep advanced form controls editable in the WinForms designer. Preserve the existing layout and native interactions during scoped fixes; appearance values are design choices, not permanent test contracts. Do not add appearance-only/theming tests without an explicit request.
- Complete English XML documentation for all affected members (including private members), with a blank source line before each documentation block and accurate parameter/return/exception tags. Documentation-only tasks must not alter executable code.
- Preserve net48, current MSTest and resource configuration; do not restore historical System.Resources.Extensions workarounds. Treat the current working tree as authoritative and preserve unrelated uncommitted changes. Respect static-only tasks.
- Keep tests isolated from real user settings, registry writes and private desktop content. Report only checks actually performed, including failed, skipped, inconclusive or blocked checks. Do not claim native or visual verification from Linux/portable tests.
- Never commit, push, publish or release without explicit authorization. Keep both technical skill copies byte-identical. Private NOTES.md is local only: never copy its contents to shared instructions, stage it, or include it in public deliverables. Do not edit .gitignore for it.

# Testing and verification

## Actual suite
- `Source/Investment Profit & Loss Calculator.Tests` is SDK-style MSTest 4.5.2, net48, with `Microsoft.NETFramework.ReferenceAssemblies` 1.0.3. It references the real application; preserve `InternalsVisibleTo("InvestmentProfitLossCalculator.Tests")`. Do not add xUnit or force a different target/runtime for the delivered project.
- `Core/{DisplayFormatTests,NumberTextParserTests,ProfitLossCalculatorTests,ProfitLossResultTests,PositionCalculatorTests}.vb` cover all core contracts. `Extensions/FormExtensionsTests.vb`, `UI/Form1Tests.vb`, `UserControls/UserControlsTests.vb` exercise STA forms/controls and are categorized UI. `Theming/ThemePaletteTests.vb` verifies palette/contrast; `Theming/WindowsThemeTests.vb` includes pure registry-value/message checks and UI-category native integration (real window DWM uses STATestMethod). `Helpers/CultureScope.vb` restores culture. `MSTestSettings.vb` applies assembly DoNotParallelize for culture and WinForms; retain it unless isolation is demonstrably improved.
- Use existing MSTest idioms, TestMethod/DataRow, Assert.AreEqual/IsTrue/ThrowsExactly as appropriate. Do not call an assertion with expected value computed by the same production method for the behavior under test. Avoid trivial assertions (MSTEST0032); don't weaken assertions to make a run green. Update obsolete assertions only when an explicitly authorized behavior change has corresponding positive and negative regression coverage.
- Tests of typing must assign text to the internal TextBox (as real typing does), not exclusively to NumericUpDown.Text (setter may validate immediately). Avoid reading Value to inspect an ongoing edit. Check text/caret/selection before and after each character, focus loss, paste, spin buttons, and the actual result. A test of `ValidateEditText` must genuinely traverse the reentrant setter path.
- Existing Form1Tests shows a form off-screen and applies default DisplayFormat with persist=False. The constructor still reads saved settings first. Isolate user.config/test host settings; preserve original culture and settings on all paths, including exceptions/failed initialization. `DisplayFormatButtons_ToggleAndPersist` currently saves and restores actual test-host settings in Finally; do not run it against the owner's application config or concurrent live app. Prefer isolated config/temp fixtures when evolving it. Never write the actual Windows theme registry; simulate `ApplyThemeMode` or send a controlled WM_SETTINGCHANGE with valid allocated section string.
- Screen capture test moves the form on-screen, TopMost, Activate and refreshes; its current bounds assertions do not prove title-bar color or exact screenshot fidelity. Run this only on a controlled interactive Windows desktop. Do not claim a headless or offscreen test captures the real title bar. Use synthetic values and temporary outputs, never user screenshots.

## Verification matrix
- Core: all four display formats, mixed separators, grouping ambiguity, malformed groups, partial edits, invalid/null, culture (at least en-US/es-ES), rounding boundaries, signed/zero/tiny/large finite inputs, overflow/nonfinite, price/percent inverse for positive entry, leveraged amount vs unleveraged price change, N/A vs zero target, loss exceeding margin, exact display text.
- Form: typing and caret across decimal separators in invested/percent/leverage, pasted malformed input, active vs inactive errors, empty fields, percent recalculation without drift, focus formatting, round-trip toggles with entered values, reset, TopMost, result colors, screenshot enabled state, logo selection and exact settings names. Check state transitions and initial nondefault persisted format.
- Native/UI: both themes and hot-switch in both directions, handle recreation, DWM unsupported HRESULT path where testable, contrast, custom control states, tab navigation, scaling, monitor geometry and screenshot before dialog. Check visible title bar in real Windows; no invented visual inspection. Avoid new Application.DoEvents loops or arbitrary fixed sleeps in production; tests may need bounded message pumping under STA.

## Windows verification example (PowerShell 5.1, from repository root)
Use actual available full MSBuild (Visual Studio Build Tools with net48 targeting pack) and NuGet/SDK. Do not auto-install tools or clear global caches merely to run tests. Use the actual target/platform and current project settings. Do not execute any commands when static-only is requested.

```powershell
$solution = Join-Path (Get-Location).Path 'Source\Investment Profit & Loss Calculator.sln'
$tests = Join-Path (Get-Location).Path 'Source\Investment Profit & Loss Calculator.Tests\Investment Profit & Loss Calculator.Tests.vbproj'
$msbuild = Get-Command MSBuild.exe -ErrorAction SilentlyContinue
if (-not $msbuild) { throw 'Use a Visual Studio Developer PowerShell with MSBuild available.' }
& nuget.exe restore $solution
if ($LASTEXITCODE -ne 0) { throw 'NuGet restore failed.' }
& $msbuild.Source $solution /p:Configuration=Release /p:GenerateResourceUsePreserializedResources=false /m
if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
$results = Join-Path ([IO.Path]::GetTempPath()) ('iplc-tests-' + [Guid]::NewGuid().ToString('N'))
[void][IO.Directory]::CreateDirectory($results)
# Logic/non-UI run: does not establish native or visual correctness.
& dotnet test $tests -c Release --no-build --filter 'TestCategory!=UI' --logger 'trx;LogFileName=logic.trx' --results-directory $results
if ($LASTEXITCODE -ne 0) { throw 'Non-UI tests failed.' }
# Only in an isolated interactive Windows session, with capture/settings tests safe:
# & dotnet test $tests -c Release --no-build --logger 'trx;LogFileName=full.trx' --results-directory $results
# if ($LASTEXITCODE -ne 0) { throw 'Full Windows tests failed.' }
```

- Verify the actual TRX `ResultSummary/Counters`: total, executed, passed, failed, error, aborted, timeout, inconclusive, notExecuted and other reported outcomes. Treat missing results or zero executed as a failed verification. Report filtered/skipped cases distinctly; do not report all tests passed when cases are excluded. Check every exit code, including restore/build/test. A stale `--no-build` run does not verify modified code. The exact test runner count, not the number of source methods, determines executed cases.
- AppVeyor currently executes `dotnet test` for the solution without a UI-category filter. Historical recommendation `TestCategory!=UI` is a useful separate logic run, not a claim about CI. When changing CI, explicitly decide how to run native/interactive tests and record omissions, do not merely mark them successful. Sonar build uses Windows MSBuild, Release and preserialized resources=false; it is not itself a test run.
- Linux scratch net8 source-linked logic tests, if actually run, can be supplementary evidence only. Do not change project references or introduce resource workarounds to emulate a successful Windows build. Historical transcript reports 107/119/122/192/197/249 portable cases at various revisions and Windows UI tests not run there; do not repeat any of those counts as a current result.
- Static review or successful compilation is not native execution or visual verification. Report build/test limitations separately; if Windows isn't available, specify the concrete manual checks needed (caret, mixed separators, format toggle, live theme, title bar, DPI screenshot, settings) instead of promising no regressions.

## Advanced regression coverage and test scope
- `PositionCalculatorTests` covers direction, inverse units, valid/invalid targets, numerical limits, risk/reward, capital sizing, exhaustion price and average entry. Extend this MSTest suite for real mathematical defects and independent expected outcomes; do not rely on rounded display values as expected results.
- When changing advanced workflows, check target mode transitions with the exact same raw text (including `11`, empty and invalid/partial input); average transfer with a pre-existing nondefault direction, leverage, mode and target; scenario transfer of mode/value only; page navigation without input loss; uncommitted purchases excluded; invalidated copy/export states; and no write-back to the main form. Add functional regression coverage when warranted by the task, not as an automatic side effect of a styling change.
- The owner explicitly rejected new theming/appearance tests during the advanced UI fixes. Do not add tests asserting specific RGB values, border properties, control dimensions, fonts or other mutable visual design choices without an explicit request. Existing legitimate tests remain; do not delete or weaken them arbitrarily. For appearance-only work, check the actual visual behavior on Windows where possible, including transitions directly between ComboBoxes after selecting an item, and report unavailable native checks. Do not present static inspection as proof of flicker-free rendering.

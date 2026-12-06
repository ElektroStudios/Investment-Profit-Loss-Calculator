# Repository map and current configuration

## Baseline and scope
- Repository: `https://github.com/ElektroStudios/Investment-Profit-Loss-Calculator`; historical v2.0 main revision `4a29b77dd81a9889e51dacd9da126644d93df661`. Updated against the owner-supplied v2.1 source archive; no Git revision is asserted for that archive. The actual current checkout always takes precedence. No live build or Windows execution was performed for this documentation update.
- A small offline desktop what-if calculator for asset investment P&L, price changes and leverage. It is not a brokerage client, exchange-rate converter, trading automation, market-data service, tax tool or liquidation engine. Keep it lightweight and do not introduce these systems without an explicit request.
- `Source/Investment Profit & Loss Calculator.sln` contains the classic VB.NET WinForms project `Source/Investment Profit & Loss Calculator/Investment Profit & Loss Calculator.vbproj` and SDK-style `Source/Investment Profit & Loss Calculator.Tests/Investment Profit & Loss Calculator.Tests.vbproj`.
- Application: .NET Framework 4.8, WinExe, AnyCPU, blank root namespace, startup `My.MyApplication`. Project-wide legacy Option Strict Off / Option Infer On remain; new or changed hand-written code must follow the strict per-file conventions. Tests: net48, MSTest 4.5.2 aggregate package, Microsoft.NETFramework.ReferenceAssemblies 1.0.3 (PrivateAssets=all), assembly/root namespace `InvestmentProfitLossCalculator.Tests`, strict options. Keep the existing MSTest framework; do not impose xUnit.
- `My Project/AssemblyInfo.vb`: AssemblyVersion and AssemblyFileVersion `2.1.0.0`, `InternalsVisibleTo("InvestmentProfitLossCalculator.Tests")`. Preserve the exact friend assembly and blank app namespace; Form1 is `Global.Form1` in tests.

## Source layout (relative to application directory)
| Path | Responsibility |
|---|---|
| `Core/ProfitLossCalculator.vb` | Pure price parsing/formatting facade, target price, percentage and P&L calculations |
| `Core/PositionCalculator.vb` | Separate advanced linear long/short position, inverse targets, risk/reward, risk-based capital and weighted entry model; associated domain/result types |
| `Core/ProfitLossResult.vb` | Result kind, amount, price-change percent, N/A singleton, display text |
| `Core/NumberTextParser.vb` | Culture-independent normalization and finite Double / Decimal parsing |
| `Core/DisplayFormat.vb` | Independent CurrencyKind and DecimalSeparatorKind, immutable number format/culture |
| `UI/Form1.vb` | Real form: live calculations, formatting, mode transitions, settings, theme, screenshot and GitHub commands |
| `UI/Form1.Advanced.vb` | Main-form command and one-way snapshot into the optional advanced dialog |
| `UI/AdvancedCalculationsForm.vb` | Shared advanced inputs, page navigation, live results, scenario export and purchase management |
| `UI/AdvancedCalculationsForm.Designer.vb`, `UI/AdvancedCalculationsForm.resx` | Designer-owned advanced dialog layout and resources |
| `UI/Form1.Designer.vb`, `UI/Form1.resx` | Designer layout and component resources |
| `UI/Theming/ThemePalette.vb` | Shared light/dark palette; profit/loss/neutral/error and control colors |
| `UI/Theming/WindowsTheme.vb` | Registry read, DWM attributes, WM_SETTINGCHANGE filter and non-client repaint |
| `UI/Theming/WindowCapture.vb` | Visible bounds, thread DPI context and physical screen capture |
| `User Controls/{InputFrame,CardPanel,CustomTextBox,ThemedNumericUpDown,ThemedComboBox}.vb` | Input borders/state, result surface, hint text and native spin edit and themed combo box with custom painting |
| `Extensions/FormExtensions.vb` | Generic focus navigation helper; not the main calculation path |
| `My Project/Settings.settings`, `Settings.Designer.vb`, `App.config` | Currency and DecimalSeparator persisted as exact enum names |
| `Resources/GitHub_Invertocat_Black.png`, `Resources/GitHub_Invertocat_White.png`, `My Project/Resources.resx` | Local embedded GitHub marks; designer-generated strongly typed resources |

## Dependencies and project registration
- Current main vbproj explicitly sets `GenerateResourceUsePreserializedResources=false`; it contains framework references (including System.ValueTuple), no active PackageReference and no packages.config item or legacy HintPath imports. `packages.config` still exists in the supplied and remote trees as an old manifest (including System.Resources.Extensions 10.0.9 and related packages), not evidence that the application currently links those packages. NuGet restore may still encounter that file. Do not revive its dependencies or silently delete it; confirm actual restore/project behavior before any requested cleanup.
- Commit `e468a1a` deliberately removed System.Resources.Extensions PackageReference, changed resource flag to false and switched CI resource compilation to full MSBuild. Do not re-add that package, its resolver, binding redirects or old NuGet imports to work around an auxiliary Linux build. App.config does not require the historical resource redirect workaround.
- Main project is classic: register new `.vb` using `Compile Include`, retain DependentUpon/SubType, embedded resources and generator metadata. Tests use SDK default compile globs. Never overwrite the owner's migrated project with an older project file. Check `.sln` mappings and current configuration, use full Windows MSBuild for net48 non-string resources.
- Preserve source encodings and line endings (hand-written VB uses BOM and CRLF here), exact folder names including spaces and `&`, XML escaping (`&amp;`), public signatures, resource images and original designer conventions. Do not hardcode a personal source path or translate the application strings into Spanish.
- No static dependency on a finance API or external image library is required. Existing `NOSONAR` on specific WinForms subclass declarations in `49c706a` is historical scoped suppression, not license to suppress unrelated findings.

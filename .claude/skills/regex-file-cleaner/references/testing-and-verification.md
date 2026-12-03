# Test strategy and verification

- Existing suites use xunit.v3 4.0.3, xunit.runner.visualstudio 4.0.1, Microsoft.NET.Test.Sdk 18.12.0. Portable net8 references actual netstandard2.0 Core and links ColumnDrag, RowClicks, ClickCounter, InteractionBounds, RuleDefaults and TransferText; desktop net48 suite references actual app and linked TEST_NATIVE imports. Do not substitute duplicate production algorithms or retarget tests/app to net10 without authorization.
- `RegexFileCleaner.Tests` includes 46 Fact methods, 19 Theory methods and 72 InlineData attributes (118 estimated inline cases); Windows suite 20 Facts, 2 Theories and 6 InlineData (26 estimated inline cases), not an actual discovery or run. Historical transcript reports 118/118 portable, native tests compiled; no fresh execution in this documentation task. Test .editorconfig files disable DCA001 through DCA100 within each test project; preserve those scopes, do not suppress production diagnostics. Test members exempt from XML summaries. Follow existing test traits and runner conventions; new tests must exercise meaningful behavior.
- Owner explicitly removed tests `LabelsUseContentBoundsAndTransferTabOrderMatchesRows`, `ColoredHeadingsSpanTheClientWidthWithoutCoveringContent`, `RuleColumnOrderAndDialogDefaults`, `AlternatingRulesRemainLegibleAfterThemeChanges`, `MissingRootIsReportedAsAnError` as part of pruning cosmetic/trivial tests. Do not resurrect them solely to increase counts. Behavioral no-overlap, keyboard and resource regressions remain valuable even when UI involved. Do not assert exact BackColor/AutoSize, magic width/height or harmless cosmetic choices as unrelated contracts. Do not delete a failing functional test just to make suite green.

## Regression matrix
| Area | Required meaningful cases for related changes |
|---|---|
| SearchOptions / RuleValidation | malformed/blank/whitespace tokens; wildcard mixed; optional dot; case-insensitive extensions but case-sensitive regex; dotfiles; duplicate exact pattern; invalid and whitespace-only lines; environment paths; folder/file mode |
| FileScanner / MultipleRuleTests | all rules even after first match; one item, stable numeric labels/primary order; repeated named/sparse groups, overlapping/zero-width/multiple matches; Unicode offsets; timeout/cancel and recoverable access errors; missing root; nested reparse points |
| DirectorySnapshotTests / RecyclePlanTests | refreshed timestamps vs actual mutation; missing/type-changed item; unchecked nested selection conflict; selected roots collapse; no callback for rejected item; cancellation and errors, no silent permanent fallback |
| TransferTests / TreeTransferTests | own/descendant/alias destination rejected; sibling prefix allowed; preserve original scan root, both structure modes; empty dirs; merge, duplicate leaf names, read-only/overwrite changes; metadata choices; reparse/short names; source/destination change after preflight; cancellation and partial commit, no destructive pre-delete; verify file bytes, source existence, previous output and cleanup |
| PreviewTests / ViewRegressionTests | old snapshot retained on edits; new search clears; retire only committed ids; check/selection identity under sorting/filtering, duplicate names, next/previous selection fallback; viewport and Unicode letter cycling |
| InteractionTests / ActionAndSummaryTests | click timing per row, wheel endpoints, column drag beyond bounds; truthful file/folder/replacement counts and state transitions |
| WindowsResourceTests partials | actual STA control behavior; clipped tooltips and independent double clicks; scrolling and wrap/native wheel; tab navigation; splitter/narrow toolbar geometry no overlap; shared details editor, all capture styles, theme change; dialog plan stale completion; close cancellation and designer smoke; native resources per lifecycle |

## Commands and evidence
From repository root, actual solution path contains spaces. On Windows with required SDK/reference assemblies:
```powershell
 dotnet restore "Source\Regex File Cleaner.sln"
 dotnet build "Source\Regex File Cleaner.sln" -c Debug --no-restore
 dotnet build "Source\Regex File Cleaner.sln" -c Release --no-restore
 dotnet test "Source\RegexFileCleaner.Tests\RegexFileCleaner.Tests.vbproj" -c Release --no-build
 dotnet test "Source\RegexFileCleaner.Windows.Tests\RegexFileCleaner.Windows.Tests.vbproj" -c Release --no-build
```
- Inspect runner output and TRX when available, use actual net48 xUnit standalone executable if needed. On non-Windows only portable tests execute normally; Windows project intentionally IsTestProject=false there. A cross-build is not Windows execution. Do not rely on `dotnet test` success with no discovered tests. If unavailable, report exact limitation. Native tests run serialized/STA as implemented and use temp folders; preserve thread exception propagation and ownership. Real recycle-bin tests only in isolated disposable Windows environment with explicit approval. Avoid real settings and arbitrary paths even in negative fixtures.
- For resource regressions retain native counts/warmup and repeat actual Windows tests; no GC.Collect hiding leaks. For layout, open the real WinForms designer, run both themes, resize live, exercise 110% text size and DPI, tab/accelerators, scrollbars, long Unicode, rapid row switches; record observations distinct from automated results. Do not claim no leaks or visual correctness based solely on portable tests.

# Round 1 — general
**Date:** 2026-12-07
**Scope reviewed:** branch `task/019-adopt-time-warp-source-generators-1-0-0-beta-21` vs `master` (three-dot). Product files: `.editorconfig`, `Directory.Packages.props`. Baseline read at `.timewarp/suppression-baseline.json` (unchanged on this branch).

## Summary

The pin move and the opt-out block match the task. `Directory.Packages.props` sets `TimeWarp.SourceGenerators` to 1.0.0-beta.21. The three `dotnet_diagnostic.TWA0023` / `TWA0053` / `TWA0054` lines sit in the `[*.cs]` section, match the block in the task, name task 020, and have no older duplicate. No source file changed. Amuru beta.12, Jaribu beta.20, and Nuru / Nuru.DevCli beta.20 ride along, which the task Notes allow. `## Results` records `./bin/dev build` (0 errors, beta.21 restored, those three diagnostics absent) and the repo's only test file, `tests/dev-cli/heroicons-version.extract-upstream.cs`, at 6/6. The implementer restatement matches the original task; no misread.

The gap is the suppression ratchet. Those three `severity = none` lines are new downgrades, and `.timewarp/suppression-baseline.json` has no row for them. `analyzer-suppressions` treats a new (file, id) as a rise, and `ganda repo audit --fix` never adds or raises a baseline entry. The host audit node cannot clear this. The task's approval of the opt-out is the reason to record the rows, and task 020 is still the place that removes the lines and the findings.

## Issues

### Issue 1 — Severity: bug
- File: .timewarp/suppression-baseline.json:23
- Description: `.editorconfig` lines 430–432 set `TWA0023`, `TWA0053`, and `TWA0054` to `none`. The working baseline's `.editorconfig` object records `TWA002` and does not record these three ids. `AnalyzerSuppressionConfigParser` counts a `dotnet_diagnostic.<id>.severity` value of `none` (the trailing `# task 020` comment is stripped before the compare). `AnalyzerSuppressionBaseline.Compare` reports each missing id as a rise (`not in the baseline`), and `Lower` never adds an entry. The check's own detail is "Fix the diagnostic instead of suppressing it. No auto-fix." This task approves the three lines and forbids fixing the findings here, so the audit stays red until the baseline records the approved counts. Confirmed by reading `analyzer-suppression-check.cs`, `analyzer-suppression-config-parser.cs`, and `analyzer-suppression-baseline.cs` in timewarp-ganda. No audit command was run.
- Suggestion: In `.timewarp/suppression-baseline.json`, under `files` → `.editorconfig`, add `"TWA0023": 1`, `"TWA0053": 1`, and `"TWA0054": 1` (ordinal key order places them after `TWA002` and before `ca1308`). Leave the three `.editorconfig` lines in place. Do not turn the rules back on and do not fix the findings; that stays task 020.
- Status: open

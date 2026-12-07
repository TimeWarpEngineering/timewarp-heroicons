# Round 1 — merged findings
**Date:** 2026-12-07
**Sources:** general

## Counts

| Severity | open | fixed | wontfix |
|----------|------|-------|---------|
| bug | 0 | 1 | 0 |
| suggestion | 0 | 0 | 0 |
| nit | 0 | 0 | 0 |

## Issues

### M1 — Severity: bug — Status: fixed
- File: .timewarp/suppression-baseline.json:23
- Description: The three new `.editorconfig` lines (430–432) set `TWA0023`, `TWA0053`, and `TWA0054` to `none`. `.timewarp/suppression-baseline.json` does not record those ids under `.editorconfig`. `analyzer-suppressions` counts each `severity = none` as a suppression and fails a new (file, id). `ganda repo audit --fix` lowers or seeds a missing file; it never adds or raises an entry on an existing baseline. The host audit node cannot clear the rise. The task approves these three lines and leaves the findings to task 020, so the baseline has to record count 1 for each id.
- Suggestion: Add `"TWA0023": 1`, `"TWA0053": 1`, and `"TWA0054": 1` to the `.editorconfig` object in `.timewarp/suppression-baseline.json`, in ordinal key order after `TWA002`. Keep the opt-out lines. Do not fix the analyzer findings in this task.
- Source: general
- Disposition notes: fixed — added `TWA0023`, `TWA0053`, `TWA0054` (count 1 each) to the `.editorconfig` object after `TWA002` in `.timewarp/suppression-baseline.json`. Opt-out lines kept; findings left to task 020.

## Duplicates / conflicts

- One reviewer. M1 is general Issue 1.

# Release pending in TimeWarpEngineering/timewarp-heroicons

## Description

Release pending in TimeWarpEngineering/timewarp-heroicons.
State: needs-release
source 2.2.0.1-beta.1 is ahead of feed 2.2.0
Release 2.2.0.1-beta.1 as already chosen. Do not mint a newer version.
An empty product diff is expected. The version is already in the tree. This pull request may change only the task kitchen. The wave releases that version after merge.

Version: keep <Version> in source/Directory.Build.props at 2.2.0.1-beta.1. Do not bump it. When this task changes no other product file, an empty product diff is correct, and the wave releases this version after merge. The prerelease suffix is -beta.N, never +beta.N. The wave releases it after merge.

## Goal (implementer restatement)

Ship the version already chosen for this repo. `source/Directory.Build.props` already pins `<Version>` to `2.2.0.1-beta.1`, which sorts after the feed's `2.2.0`. Leave that pin alone. Do not mint a newer version, and do not rewrite the prerelease as `+beta.N`.

Acceptance:
- `<Version>` in `source/Directory.Build.props` stays `2.2.0.1-beta.1` (hyphen prerelease, not `+beta`).
- No other product file changes. An empty product diff is correct.
- The wave publishes `2.2.0.1-beta.1` after this kitchen-only change merges. This task does not cut the release.

## Session

- Minted by ganda task wave run 20261128T201439Z-9785fe
- Implementer: confirmed `<Version>` is already `2.2.0.1-beta.1`. NuGet lists through `2.2.0` and does not list `2.2.0.1-beta.1`. No product file changed. The wave publishes this pin after merge.
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-11-28T20:36:24Z

## Results

No product change: `<Version>` in `source/Directory.Build.props` is already `2.2.0.1-beta.1` (hyphen prerelease), which sorts after the feed's `2.2.0` and is not published yet. The wave releases that version after merge.

Gates:
- `./bin/dev build`: success, 0 errors, 9 warnings (pre-existing TWA0004, RS0030, and sample-app IL trim warnings). Packed `timewarp-heroicons.2.2.0.1-beta.1.nupkg`.
- No test file added or edited, and no production code changed, so no test runfile was run. `./bin/dev test` takes no file argument; CI runs the suite.
- `ganda repo audit`: exit 0 (41 passed, 0 failed, 2 warnings). Warnings left as pre-existing: `ci-code-coverage`, `vscode-window-icon`.

### How to validate

Smoke: read `<Version>` in `source/Directory.Build.props`, then `curl -fsSL https://api.nuget.org/v3-flatcontainer/timewarp-heroicons/index.json`.
Expect: the pin is `2.2.0.1-beta.1` (hyphen, not `+beta`), the feed lists `2.2.0` and does not list `2.2.0.1-beta.1`, and the branch diff against master changes only this task kitchen.

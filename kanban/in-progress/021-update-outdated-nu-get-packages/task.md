# Update outdated NuGet packages

## Description

`ganda nuget outdated` on 2026-12-09 reports seven packages behind, all patch-level.
Bump each pin in `Directory.Packages.props` to the version below.

| Package | Current | Target | Use |
|---------|---------|--------|-----|
| Microsoft.AspNetCore.Components.Web | 11.0.0 | 11.0.1 | library dependency of `source/timewarp-heroicons/timewarp-heroicons.csproj` |
| Microsoft.AspNetCore.Components.WebAssembly | 11.0.0 | 11.0.1 | dev-only, `tests/sample-app` |
| Microsoft.AspNetCore.Components.WebAssembly.DevServer | 11.0.0 | 11.0.1 | dev-only, `tests/sample-app` |
| TimeWarp.Build.Tasks | 2.0.1-beta.2 | 2.0.1-beta.3 | dev-only, `Directory.Build.props` |
| TimeWarp.Nuru | 4.0.0-beta.20 | 4.0.0-beta.21 | dev-only, `tools/dev-cli` |
| TimeWarp.Nuru.DevCli | 4.0.0-beta.20 | 4.0.0-beta.21 | dev-only, `tools/dev-cli` |
| TimeWarp.SourceGenerators | 1.0.0-beta.21 | 1.0.0-beta.22 | dev-only, `Directory.Build.props` |

## Requirements

- All seven pins are in `Directory.Packages.props`. No other file carries a version.
- `Microsoft.AspNetCore.Components.Web` is the only one that ships to consumers of the
  TimeWarp.Heroicons package. The other six are dev-only.
- TimeWarp.SourceGenerators beta.22 and TimeWarp.Build.Tasks beta.3 may add or change
  analyzers. Task 019 turned TWA0023, TWA0053, and TWA0054 off until a cleanup task. Keep
  those off. If the new versions raise new diagnostics, fix them when the fix is small;
  otherwise turn the rule off in `.editorconfig` with a reason and name a follow-up task
  in Results.
- After changing the Nuru pins, rebuild the dev CLI (self-install) before using `./bin/dev`.
- Bump the package version in `source/Directory.Build.props` from `2.2.0.1-beta.1` to
  `2.2.0.1-beta.2`. Tag `v2.2.0.1-beta.1` is already released. Do not tag or release here.

## Goal (implementer restatement)

Move seven NuGet pins in `Directory.Packages.props` to their patch-level targets: the three
Microsoft.AspNetCore.Components packages to 11.0.1, TimeWarp.Build.Tasks to 2.0.1-beta.3,
TimeWarp.Nuru and TimeWarp.Nuru.DevCli to 4.0.0-beta.21, and TimeWarp.SourceGenerators to
1.0.0-beta.22. Only Components.Web ships to package consumers.

Acceptance:
- The seven pins carry the target versions, and no other file carries a version.
- The dev CLI is rebuilt (self-install) against the new Nuru pins before `./bin/dev` is used.
- `./bin/dev build` is clean. TWA0023, TWA0053, TWA0054 stay off. Any new diagnostic from
  the new analyzers is fixed if small, otherwise turned off in `.editorconfig` with a reason
  and a follow-up task named in Results.
- The test files covering the change pass (no test file edited; CI runs the full suite).
- `ganda nuget outdated` reports nothing outdated.
- `source/Directory.Build.props` carries `<Version>2.2.0.1-beta.2</Version>`.

## Checklist

- [x] Bump the seven pins in `Directory.Packages.props`
- [x] Bump `<Version>` in `source/Directory.Build.props` to `2.2.0.1-beta.2`
- [x] Rebuild the dev CLI against Nuru / DevCli beta.21
- [x] `./bin/dev build` is clean
- [x] `./bin/dev test` passes (covering test file run here; CI runs the full suite)
- [x] `ganda nuget outdated` reports nothing outdated
- [x] Record new or changed analyzer diagnostics in Results

## Results

Bumps seven NuGet pins in `Directory.Packages.props` to their latest patch releases:
Microsoft.AspNetCore.Components.Web, .WebAssembly and .WebAssembly.DevServer 11.0.0 → 11.0.1,
TimeWarp.Build.Tasks 2.0.1-beta.2 → 2.0.1-beta.3, TimeWarp.Nuru and TimeWarp.Nuru.DevCli
4.0.0-beta.20 → 4.0.0-beta.21, and TimeWarp.SourceGenerators 1.0.0-beta.21 → 1.0.0-beta.22.
Only Components.Web ships to package consumers; the rest are dev-only. The package version in
`source/Directory.Build.props` moves from `2.2.0.1-beta.1` to `2.2.0.1-beta.2` (no tag or
release). The new analyzer versions raise no new diagnostics: a build of the merge base gives
the same warning set (TWA0004, TW0007, RS0030 in `tools/transform` and `HeroIconBase.cs`,
IL2110/IL2111 in the sample app's generated Razor code), and TWA0023, TWA0053 and TWA0054 stay
off. The dev CLI had three TW0007 warnings on master too (`System.Net` and
`System.Net.Http.Headers` usings in `update-icons-lookups.cs` and
`workflow-keepalive-command.cs`); those usings moved to `tools/dev-cli/global-usings.cs`, so
the dev CLI now compiles with no warnings. No `.editorconfig` change and no follow-up task.

### Review

Rounds: 1. Roster: general. Effort: 1. Round 1 raised no issues. Final counts: bug 0 open / 0 fixed / 0 wontfix; suggestion 0; nit 0. Disposition: clean. No wontfix and no escalation. Paths: `review/review-framework.md`, `review/round-1/merged.md`, `review/disposition.md`.

### How to validate

Smoke:
- `dotnet run --file tools/dev-cli/dev.cs -- self-install`
- `./bin/dev build`
- `dotnet run --file tests/dev-cli/heroicons-version.extract-upstream.cs`
- `ganda nuget outdated`
- `./bin/dev check-version`

Expect:
- self-install compiles the dev CLI with no warnings and installs `bin/dev`.
- build succeeds with 0 errors and the same 15 warnings as master (none new).
- the test file reports 6 passed.
- `ganda nuget outdated` prints "All packages are up to date!".
- check-version reports source is one prerelease increment ahead of v2.2.0.1-beta.1.

Gate record (2026-12-09):
- `dotnet run --file tools/dev-cli/dev.cs -- self-install`: success, no warnings (after the using move)
- `./bin/dev build`: Build succeeded, 0 errors, 15 warnings, all also present at the merge base
- `dotnet run --file tests/dev-cli/heroicons-version.extract-upstream.cs`: 6/6 passed (`./bin/dev test` here takes no file argument)
- `./bin/dev deps check`: not run; this dev CLI has no `deps` command
- `ganda nuget outdated`: all 13 packages up to date
- `./bin/dev check-version`: version in source is new, safe to release

## Session

- Created: 16471ce3-7262-4093-81f4-c2c1441a8f3e (2026-12-09)
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session e40d7a7c-90bd-4bdb-b634-e8d0ac7bc7b2, max-turns 500, Done — 2026-12-09T08:42:33Z
- Review oracle: round 1 by general (grok, vendor xai, model grok-4.7), print-mode, session id not exposed by this launch, effort 1, turn cap 80, disposition clean (0 findings) — 2026-12-09
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7-build), session 01a259f7-fbbe-7833-b5d2-1c98d1b683a9, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-12-09T08:45:52Z

## Review

- Round 1: Done

## Notes

Source: `ganda nuget outdated` run by Steven on 2026-12-09.

Version bump added by Steven on 2026-12-09 ("bump the version as part of it"), after the
first walk started. That walk was stopped 38s into implement and relaunched with this spec.

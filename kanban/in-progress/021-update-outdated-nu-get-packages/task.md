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

- [ ] Bump the seven pins in `Directory.Packages.props`
- [ ] Bump `<Version>` in `source/Directory.Build.props` to `2.2.0.1-beta.2`
- [ ] Rebuild the dev CLI against Nuru / DevCli beta.21
- [ ] `./bin/dev build` is clean
- [ ] `./bin/dev test` passes
- [ ] `ganda nuget outdated` reports nothing outdated
- [ ] Record new or changed analyzer diagnostics in Results

## Session

- Created: 16471ce3-7262-4093-81f4-c2c1441a8f3e (2026-12-09)

## Notes

Source: `ganda nuget outdated` run by Steven on 2026-12-09.

Version bump added by Steven on 2026-12-09 ("bump the version as part of it"), after the
first walk started. That walk was stopped 38s into implement and relaunched with this spec.

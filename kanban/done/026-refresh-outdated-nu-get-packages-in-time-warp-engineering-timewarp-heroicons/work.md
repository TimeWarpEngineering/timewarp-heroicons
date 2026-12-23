## Goal (implementer restatement)

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-heroicons.
Filter: (all)
Outdated:
  Scriban 7.6.1 -> 7.7.0 (library: tools/transform/transform.csproj has no PrivateAssets=all)
  TimeWarp.Amuru 3.0.0-beta.15 -> 3.0.0-beta.17 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru.Tools 3.0.0-beta.15 -> 3.0.0-beta.17 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Jaribu 1.0.0-beta.23 -> 1.0.0-beta.25 (dev-only: tests/dev-cli/Directory.Build.props)
  TimeWarp.Nuru 4.0.0-beta.26 -> 4.0.0-beta.28 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Nuru.DevCli 4.0.0-beta.26 -> 4.0.0-beta.28 (dev-only: tools/dev-cli/Directory.Build.props)
Bump the dev-only pins in this same task, so one release carries them.
After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
Edit Directory.Packages.props in this repo only.

Version: set <Version> in source/Directory.Build.props from 2.2.0.1-beta.4 to 2.2.0.1-beta.5 in this pull request. The prerelease suffix is -beta.N, never +beta.N. The wave releases it after merge.

## Session

2026-12-23 — Implement package refresh for wave 20261223T000515Z-1aec6b.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-12-23T00:12:06Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6, response model claude-opus-5-6), session 65948221-6062-481b-898e-3a373301bc53, max-turns 80, artifacts verdict.json — 2026-12-23T00:13:32Z

## Results

Updated Scriban to 7.7.0, Amuru and Amuru.Tools to 3.0.0-beta.17, Jaribu to 1.0.0-beta.25, and Nuru and Nuru.DevCli to 4.0.0-beta.28. Set the Heroicons package version to 2.2.0.1-beta.5 for the release wave. The 15 build warnings match the baseline recorded in task 021 (TWA0004, TW0007, RS0030, IL2110 and IL2111). No new diagnostic IDs required fixes.

### Review

Rounds: 1. Roster: general. Effort: 1. Round 1 raised no findings. Final counts: bug 0, suggestion 0, nit 0. Disposition: clean. The reviewer ran one targeted check of Scriban 7.7.0 rendering: the built transform tool reproduced all 1288 committed icons byte for byte (ignoring a BOM). Paths: `review/review-framework.md`, `review/round-1/merged.md`.

### How to validate

- Smoke — Run `./bin/dev build`. Expect a successful build and `artifacts/packages/timewarp-heroicons.2.2.0.1-beta.5.nupkg`. Passed with 0 errors and 15 existing warnings.
- Smoke — Run `dotnet run --file tools/dev-cli/dev.cs -- --help`. Expect the development CLI command list. Passed.
- Smoke — Run `dotnet run --file tests/dev-cli/heroicons-version.extract-upstream.cs`. Expect all six version extraction cases to pass. Passed 6/6.
- Smoke — Run `ganda repo audit --fix`. Expect zero failures. Passed with 44 checks passed and one warning that CI does not collect code coverage. The audit could not edit the MTP invocation.

## Review

- Round 1: Done

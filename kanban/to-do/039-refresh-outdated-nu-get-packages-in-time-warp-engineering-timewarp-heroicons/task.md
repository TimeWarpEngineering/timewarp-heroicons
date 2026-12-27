# Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-heroicons

## Description

Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-heroicons.
Filter: TimeWarp.*
Outdated:
  TimeWarp.Amuru 3.0.0-beta.17 -> 3.0.0-beta.19 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Amuru.Tools 3.0.0-beta.17 -> 3.0.0-beta.19 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Build.Tasks 2.0.1-beta.4 -> 2.0.1-beta.5 (dev-only: PrivateAssets=all on Directory.Build.props)
  TimeWarp.Jaribu 1.0.0-beta.25 -> 1.0.0-beta.27 (dev-only: tests/dev-cli/Directory.Build.props)
  TimeWarp.Nuru 4.0.0-beta.28 -> 4.0.0-beta.31 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.Nuru.DevCli 4.0.0-beta.28 -> 4.0.0-beta.31 (dev-only: tools/dev-cli/Directory.Build.props)
  TimeWarp.SourceGenerators 1.0.0-beta.23 -> 1.0.0-beta.24 (dev-only: PrivateAssets=all on Directory.Build.props)
Every outdated pin is dev-only. Bump them. Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
After the bump, build. Commit the bump, then for each new diagnostic id run `ganda repo fix <ID> --dry-run`. When it applies a code fix the bumped analyzer package ships, run `ganda repo fix <ID>` and commit that diff. Hand-fix only the ids it reports with no code fix and the sites it leaves. Do not name an id whose fix deletes text (TWA0053 deletes every comment it reports); hand-fix those.
Edit Directory.Packages.props in this repo only.

## Session

- Minted by ganda task wave run 20261227T201055Z-924303
- Wave plan: dev-only, no release

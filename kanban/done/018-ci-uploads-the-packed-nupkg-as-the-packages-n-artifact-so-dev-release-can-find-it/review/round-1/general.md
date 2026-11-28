# Round 1 — general
**Date:** 2026-11-29
**Scope reviewed:** branch `task/018-ci-uploads-the-packed-nupkg-as-the-packages-n` vs `master`
(`.github/workflows/workflow.yml`, `source/Directory.Build.props`, `Directory.Packages.props`,
`tools/dev-cli/endpoints/workflow-command.cs`, task.md record)

## Summary

The change points `PackageOutputPath` at `$(PackagesDirectory)` (`msbuild/repository.props:13`,
`artifacts/packages/`). It also limits `GeneratePackageOnBuild` to Release builds, so the Release
build that `dev workflow` runs on push leaves the nupkg where the upload step looks. A Debug build
of `tests/sample-app` cannot overwrite that nupkg. The upload now runs only on a green master push
(`success() && push && refs/heads/master`) with `if-no-files-found: error`. That matches the
timewarp-terminal and timewarp-amuru workflows, which use the same gate, the same `error` setting,
and the same `actions: write` job permission. The goal restatement matches the task. Risk is low.

Checks made while reading:
- Release mode still runs `PackAsync` with `--output artifacts/packages`
  (`workflow-command.cs:206-214`). The build has already packed the same file there, so the pack
  step overwrites an identical package and `PushAsync` still finds `timewarp-heroicons.{version}.nupkg`.
- The push paths filter (`source/**` and others) is unchanged. A version-bump commit touches
  `source/Directory.Build.props`, so the release commit gets a push run that carries the artifact.
- The pin bump in `Directory.Packages.props` changes only dev-only packages and is outside the
  task's scope. task.md Results records why: the attest `package-pin-currency` Error. Library
  `<Version>` is unchanged.
- Recorded gates cover the change: Release build output path, the sample-app Debug hash check,
  and an audit pass. No test covers MSBuild or workflow YAML, and task.md says so. The final
  checklist item (artifact on the master push) can only be seen after merge, as stated.

No targeted command was run.

## Issues

None.

# CI uploads the packed nupkg as the Packages-N artifact so dev release can find it

## Description

The release-pending wave `20261128T201439Z-9785fe` parked heroicons task 017 on 2026-11-28:

> Release 2.2.0.1-beta.1 refused: dev release --dry-run refused: Error: no successful CI run
> of workflow.yml with a Packages-* artifact exists for de85c63

The push run on master is green but carries no artifact. Run 46103675332 (commit ee3479b) logs:

> Successfully created package '…/source/timewarp-heroicons/bin/Release/timewarp-heroicons.2.2.0.1-beta.1.nupkg'.
> No files were found with the provided path: artifacts/packages/*.nupkg. No artifacts will be uploaded.

`.github/workflows/workflow.yml` uploads `artifacts/packages/*.nupkg` as
`Packages-${{ github.run_number }}`, with `if-no-files-found: ignore`. On a push or pull-request
run, `dev workflow` leaves the package under `source/timewarp-heroicons/bin/Release/`. Only
release mode packs into `artifacts/packages` (`tools/dev-cli/endpoints/workflow-command.cs:206`).
So the artifact is never uploaded on the run the release guard reads.

Make the push run on master put the nupkg in `artifacts/packages` so the upload step finds it.
Follow how timewarp-terminal and timewarp-amuru do it; their master runs carry `Packages-N`.

Blocks: the wave's heroicons 2.2.0.1-beta.1 release, and behind it timewarp-architecture
2.0.0-beta.33 and timewarp-ganda 1.0.0-beta.39.

## Goal (implementer restatement)

A master push of `dev workflow` must leave `timewarp-heroicons.<version>.nupkg` in
`artifacts/packages`, and the workflow upload must publish that file as `Packages-<run>`
or fail the run. Today the Release build already packs the library, but into
`source/timewarp-heroicons/bin/Release/`, and the upload uses `if-no-files-found: ignore`,
so a green push has no artifact and `dev release` refuses the commit.

Acceptance:
- The same Release build `dev workflow` runs on push writes the nupkg to `artifacts/packages` (the path terminal and amuru use via `PackageOutputPath`).
- The upload step on a green master push uses `if-no-files-found: error`, so a push that produced no nupkg fails. Runs that are not that push (pull requests, the trusted-publishing probe, the release event) do not upload.
- `ganda repo audit` passes.
- After this merges, the master push run carries `Packages-*`. That is what lets `dev release --dry-run` pass; it cannot be observed until the merge.

## Checklist

- [x] A push run of `dev workflow` leaves the nupkg in `artifacts/packages`
- [x] The upload step fails the run when no nupkg is found, instead of `ignore`
- [x] `ganda repo audit` passes
- [ ] After merge, the master push run carries a `Packages-*` artifact and `dev release --dry-run` passes

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-11-28), filed from the jenzi session while running the release-pending wave for Steven
- Implementer: Release builds pack into `artifacts/packages`; the master push upload fails when that nupkg is missing. The commit attest then failed `package-pin-currency` (Error). Boy-scout: bumped the five dev-only pins it named. Warnings `ci-code-coverage` and `vscode-window-icon` were already present and were left (exit 0).
- Implement oracle: implemented by implementer-cursor (cursor, vendor xai, model grok-4.7-high), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2026-11-28T21:36:23Z
- Review oracle: claude (Claude Code, model claude-opus-5-5), effort 1, roster general, turn cap 80, round 1, disposition clean (0 findings) — 2026-11-29
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session c1dbd0e0-86d2-452c-b3b2-87b1e06af0f8, max-turns 80, artifacts general.md, merged.md, disposition.md — 2026-11-28T21:37:44Z

## Review

- Round 1: Done

## Notes

Same class of gap as timewarp-build-tasks 015, where the artifact had the wrong name.
After this merges and master CI is green, resume the wave:
`ganda task wave --resume 20261128T201439Z-9785fe`.

## Results

The Release build (`./bin/dev build` and the `dev workflow` build step, both `-c Release`) now writes the nupkg to `artifacts/packages` via `PackageOutputPath`. `GeneratePackageOnBuild` is Release-only, so a Debug build of `tests/sample-app` does not replace that package. The workflow uploads `artifacts/packages/*.nupkg` as `Packages-<run>` on a green master push, with `if-no-files-found: error`. Pull requests, the probe dispatch, and the release event do not upload. The job token has `actions: write` so the upload can publish the file.

No test file covers `PackageOutputPath`, the workflow upload, or `WorkflowCommand`. None was added. CI runs the suite on the pull request.

Boy-scout, after the first commit's attest failed `package-pin-currency`: `Directory.Packages.props` now pins TimeWarp.Amuru and TimeWarp.Amuru.Tools at 3.0.0-beta.11, TimeWarp.Build.Tasks at 2.0.1-beta.2, and TimeWarp.Nuru and TimeWarp.Nuru.DevCli at 4.0.0-beta.18. Library `<Version>` is unchanged. `dotnet run --file tools/dev-cli/dev.cs -- --help` compiled and printed the command list.

Gates:
- `./bin/dev build`: pass, 0 errors, 9 pre-existing warnings. Packed `artifacts/packages/timewarp-heroicons.2.2.0.1-beta.1.nupkg`. No nupkg under `source/timewarp-heroicons/bin/Release/`. Rerun after the pin bump: pass, same package path.
- Test files: none added or edited, and no test names the type, the workflow upload, or the pin bump. Not run here.
- `ganda repo audit`: the commit attest failed `package-pin-currency` (Error). After the pin bump: pass, exit 0, 42 passed, 0 failed, 2 pre-existing warnings (`ci-code-coverage`, `vscode-window-icon`).

Smoke check beside the build: `dotnet build tests/sample-app/sample-app.csproj -c Debug` left the Release nupkg hash unchanged (`ad5164933767e197926b449c38994b2dcdc1ed10339b7be22cbc6b889f23fb95`).

The last checklist item waits on merge. This walk does not merge.

### Review

- Rounds: 1. Roster: general. Effort: 1 (by-diff, 159 lines).
- Final counts: 0 bug, 0 suggestion, 0 nit (0 open, 0 fixed, 0 wontfix).
- Disposition: **clean**.
- Paths: `review/review-framework.md`, `review/round-1/general.md`, `review/round-1/merged.md`, `review/disposition.md`.

### How to validate

Smoke: `./bin/dev build && ls artifacts/packages/*.nupkg`

Expect: the Release build prints `Successfully created package '…/artifacts/packages/timewarp-heroicons.2.2.0.1-beta.1.nupkg'`, that file is the only `*.nupkg` under `artifacts/packages`, and a later Debug build of `tests/sample-app` does not change its hash. After merge, the master push run of `workflow.yml` uploads `Packages-<run number>` (`if-no-files-found: error`), and `dev release --dry-run` for `2.2.0.1-beta.1` finds that artifact.

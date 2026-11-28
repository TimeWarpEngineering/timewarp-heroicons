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

## Checklist

- [ ] A push run of `dev workflow` leaves the nupkg in `artifacts/packages`
- [ ] The upload step fails the run when no nupkg is found, instead of `ignore`
- [ ] `ganda repo audit` passes
- [ ] After merge, the master push run carries a `Packages-*` artifact and `dev release --dry-run` passes

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-11-28), filed from the jenzi session while running the release-pending wave for Steven

## Notes

Same class of gap as timewarp-build-tasks 015, where the artifact had the wrong name.
After this merges and master CI is green, resume the wave:
`ganda task wave --resume 20261128T201439Z-9785fe`.

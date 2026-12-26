# Make the pipeline commands honest

## Description

The release step can publish without running the tests, reports success when it has no key, and accepts a misspelled mode. Several steps and files do nothing.

## Checklist

- [ ] **RR-pipeline-01:** Two solution files in the root: dev build --clean and bare dotnet commands always fail with MSB1011.
- [ ] **RR-pipeline-03:** verify-samples and keyless release mode report success for work not done.
- [ ] **RR-pipeline-04:** Release mode publishes a fresh build with no test run.
- [ ] **RR-pipeline-06:** Clean, dotnet test, and pack steps do no useful work.
- [ ] **RR-icon-sync-02:** Dev CLI keeps local copies of DevCli helpers and of its own build and test steps.

## What to do

Delete:

- `timewarp-heroicons.sln`
- `--clean` and `CleanAsync` in `endpoints/build-command.cs`; the shared `dev clean` already does this job
- `endpoints/verify-samples-command.cs`; every build already compiles the sample
- the clean, `dotnet test`, and pack steps, in every command that has them
- the local `CiMode` and `DetermineMode` in `endpoints/workflow-command.cs`; call `CiModeDetector`, which
  rejects an unknown mode

Change:

- Put the build step and the test step in one helper beside `services/runfile-tests.cs`. Use it from
  `build`, `test`, `workflow`, and `update-icons`.
- Run the test step in release mode, before the push.
- Return a failure from `PushAsync` when there is no API key.
- Correct the text that describes the old steps: the Design region of `workflow-command.cs`, the Design
  region of `runfile-tests.cs`, and the header of `workflow.yml`.

**Done when:** `dotnet build` in the root finds one solution, `--mode relase` stops with an error, release mode
without a key exits non-zero, and CI is green. Check the missing-key case locally with a matching
`--release-tag` and no `--api-key`; that path cannot publish.

## Findings

### RR-pipeline-01

- **Where:** `timewarp-heroicons.sln:8,14-15`; `tools/dev-cli/endpoints/build-command.cs:65-68`
- **Fix:** delete the `.sln`. Delete the `--clean` option too, because with the `.sln` gone it would run
  but clean only Debug output, while the build is Release.

### RR-pipeline-03

- **Where:** `tools/dev-cli/endpoints/verify-samples-command.cs:24-26`; `tools/dev-cli/endpoints/workflow-command.cs:165-168,233-237`
- **Fix:** delete `verify-samples-command.cs`. `sample-app` is in the `.slnx`, so every build already
  compiles it. In release mode, treat a missing key as a failure.

### RR-pipeline-04

- **Where:** `tools/dev-cli/endpoints/workflow-command.cs:9,157-169`; `.github/workflows/workflow.yml:82-83`
- **Fix:** run the same test step in release mode. It took about 6 seconds in run 51206254672, and it
  leaves one pipeline plus a push instead of two pipelines. Several siblings instead publish the tested
  artifact itself. That is the stronger guarantee, but `timewarp-multiavatar` needs about 685 lines for
  it, which is hard to justify for one package that rebuilds to identical bytes.

### RR-pipeline-06

- **Where:** `tools/dev-cli/endpoints/workflow-command.cs:171-179,194-199,206-218`; `test-command.cs:58-63`; `update-icons-regenerate.cs:134`
- **Fix:** delete all three steps. Bring `dotnet test` back if a test project is ever added to the
  `.slnx`; the test proposed in RR-library-02 is a runfile and does not need it. `PushAsync` already fails
  when the package file is missing, which covers the removed pack step.

### RR-icon-sync-02

- **Where:** `tools/dev-cli/endpoints/update-icons-command.cs:160-187`; `update-icons-lookups.cs:118-161`;
  `update-icons-regenerate.cs:111-149`; `workflow-command.cs:84-109,142,181-204,258-264,268-273`;
  `build-command.cs:73-83`; `test-command.cs:56-101`; `workflow-keepalive-command.cs:57-93`
- **Fix:** call the shared types and delete the local copies. Put the build and test steps in one local
  helper. The two hand-written GitHub requests can move to `gh api`.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 262d323df.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file every recommendation of this review. The package is hardly used, so none of them is urgent. This card is recommendation T3 of the repository review in task 027. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

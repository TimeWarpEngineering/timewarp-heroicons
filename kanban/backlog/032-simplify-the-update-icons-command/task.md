# Simplify the update-icons command

## Description

The `update-icons` command repeats helpers that shared packages have, and carries options that nothing uses.

## Depends on

- 030
- 031

## Decisions

- `releases.md` is deleted. GitHub releases are the record.

## Checklist

- [ ] **RR-icon-sync-02:** Dev CLI keeps local copies of DevCli helpers and of its own build and test steps.
- [ ] **RR-icon-sync-03:** Unused --auto-merge, BumpPackageVersion, and numeric metadata pin.
- [ ] **RR-x-01:** Sync messages tell people to release by hand, which skips the dev release guards.

## What to do

- Use `PropsVersionReader` and `NuGetVersionService`, and delete the local version reader, feed lookup, and
  version comparison. Turn a failed lookup into the current error line and exit code.
- Move the heroicons release lookup and the keepalive request to `gh api`. Check that `gh` gets a token in
  both jobs of `sync-icons.yml`, and that a local run without `--pr` may now require `gh`.
- Delete `--auto-merge`, `BumpPackageVersion`, and the numeric `+metadata` pin with its test. Remove that
  exception from `glossary.md:13` and from the Design region of `services/heroicons-version.cs`.
- With no metadata left, use the shared `TagAssertion` in `workflow-command.cs` and delete both
  `NuGetIdentity` copies. `TagAssertion` requires the `v` prefix, which `dev release` already writes.
- Say "run `dev release`" in the three places that now say to create a GitHub release:
  `update-icons-pull-request.cs:58-59`, `update-icons-lookups.cs:113-114`, `update-icons-command.cs:112`.
- **Done when:** `dev update-icons` still reports the current state correctly, and a lookup failure still exits
  non-zero.

## Findings

### RR-icon-sync-02

- **Where:** `tools/dev-cli/endpoints/update-icons-command.cs:160-187`; `update-icons-lookups.cs:118-161`;
  `update-icons-regenerate.cs:111-149`; `workflow-command.cs:84-109,142,181-204,258-264,268-273`;
  `build-command.cs:73-83`; `test-command.cs:56-101`; `workflow-keepalive-command.cs:57-93`
- **Fix:** call the shared types and delete the local copies. Put the build and test steps in one local
  helper. The two hand-written GitHub requests can move to `gh api`.

### RR-icon-sync-03

- **Where:** `tools/dev-cli/endpoints/update-icons-command.cs:44-45,142-145,189-195`; `update-icons-pull-request.cs:115-131`; `tools/dev-cli/services/heroicons-version.cs:10,29-34`
- **Fix:** delete all three, and the `NumericMetadataPin` test with the last.

### RR-x-01

- **Where:** `tools/dev-cli/endpoints/update-icons-pull-request.cs:58-59`;
  `update-icons-lookups.cs:113-114`; `update-icons-command.cs:112`; `readme.md:119-121`
- **Fix:** name `dev release` in the three messages and drop the manual command from the readme.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 262d323df.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file every recommendation of this review. The package is hardly used, so none of them is urgent. This card is recommendation T5 of the repository review in task 027. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

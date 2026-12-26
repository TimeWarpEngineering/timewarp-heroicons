# Run CI on every push except board changes

## Description

Some pushes that change the package do not start CI, and the CI job holds a permission that no step was found to need.

## Checklist

- [ ] **RR-pipeline-02:** Push paths filter omits build inputs; a readme-only merge blocks the next release.
- [ ] **RR-pipeline-07:** CI job holds actions: write that it does not appear to need.

## What to do

- In `.github/workflows/workflow.yml:16-23`, replace the `paths` list with `paths-ignore: ['kanban/**']`.
  Leave `pull_request` without a filter.
- Delete `actions: write` and its comment (lines 51-52). Add no other write scope.
- **Settle first:** that `upload-artifact@v7` works without that permission was traced in its source and not
  run. The merge itself is the test. If the upload fails, the job goes red, and `dev release` has no package
  for that commit until it is fixed.
- **Done when:** the merge to `master` uploads `Packages-*`.

## Findings

### RR-pipeline-02

- **Where:** `.github/workflows/workflow.yml:16-23`; `.tools/timewarp/dev-cli/dev.jsonc:7-12`
- **Fix:** replace the `paths` list with `paths-ignore: ['kanban/**']`. That keeps the stated reason for
  the filter (`workflow.yml:14-15`) and matches the guard's own exemption exactly.

### RR-pipeline-07

- **Where:** `.github/workflows/workflow.yml:51-52`
- **Fix:** delete the line and its comment, and add no other write scope.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 262d323df.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file every recommendation of this review. The package is hardly used, so none of them is urgent. This card is recommendation T2 of the repository review in task 027. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

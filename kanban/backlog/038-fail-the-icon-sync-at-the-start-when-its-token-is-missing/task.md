# Fail the icon sync at the start when its token is missing

## Description

When its token is missing, the sync only prints a warning, which is easy to miss. It should fail.

## Depends on

- 028
- 036

## Decisions

- The sync fails when its token is missing. This replaces the choice in task 009.

## Checklist

- [ ] **RR-icon-sync-01:** Monthly sync cannot open its PR with current repository settings.

## What to do

- At the start of a `--pr` run under GitHub Actions, exit non-zero when the token
  is missing. Making one call with the token also catches expiry.
- Delete what that replaces: the `GITHUB_TOKEN` fallback for `GH_TOKEN` in the sync job of `sync-icons.yml`, the
  warning, and the permission-error matching. Update the readme.
- **Done when:** a run without the token fails before it clones anything.

## Findings

### RR-icon-sync-01

- **Where:** `.github/workflows/sync-icons.yml:76-77`; `tools/dev-cli/endpoints/update-icons-pull-request.cs:61-85`
- **Fix:** the owner adds the secret. To stop the gap returning when the token expires, make the token
  required: check it at the start of a `--pr` run under Actions and exit non-zero without it. That
  removes the `GITHUB_TOKEN` fallback, the warning, and the permission-error matching
  (`update-icons-pull-request.cs:73-81,95-100`). It also reverses a choice in task 009 (warn, do not
  fail), so it needs the owner's agreement.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 262d323df.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file every recommendation of this review. The package is hardly used, so none of them is urgent. This card is recommendation T11 of the repository review in task 027. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

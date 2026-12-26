# Create the token that the monthly icon sync needs

## Description

The monthly icon sync needs a GitHub token that was never created. This is a step only Steven can do, and it changes no code.

## Checklist

- [ ] **RR-icon-sync-01:** Monthly sync cannot open its PR with current repository settings.

## What to do

- **Settle first:** the secret and the repository setting were last read on 2026-12-23. Check both again.
- Create the fine-grained token that `readme.md:94-101` describes, and store it as `HEROICONS_SYNC_TOKEN`.
- **Done when:** a manual run of `Sync icons` prints no missing-token warning. That shows the secret is set,
  not that it can open a pull request.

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
- Only Steven can create the token. An agent can do the check afterwards.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file every recommendation of this review. The package is hardly used, so none of them is urgent. This card is recommendation T1 of the repository review in task 027. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

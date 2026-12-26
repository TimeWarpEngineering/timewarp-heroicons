# Build the sync pull request from the base branch and say what it changes

## Description

The sync builds its pull request from whatever is checked out, and the pull request does not say which icons were added or removed.

## Depends on

- 033

## Decisions

- The beta line stays open. No stable release now.

## Checklist

- [ ] **RR-icon-sync-04:** --pr branches from the current checkout, not the base, and never restores it.
- [ ] **RR-icon-sync-06:** Sync PR does not list added or removed components.
- [ ] **RR-x-02:** Next sync turns the net11.0-only beta line into a stable release without saying so.

## What to do

- Do the `--pr` work in a temporary `git worktree` made from `origin/<base>`, and remove it at the end, also after
  a failure. This replaces `git checkout -B` in the caller's checkout.
- Put the numbers of added and removed components and the removed names in the pull request body
  (`git diff --cached --name-status --no-renames`). Fail when one of the four sets is empty.
- Pass the previous version to the code that writes the body. When it is a prerelease, add a line that the package
  becomes stable and needs `net11.0`.
- **Done when:** a failed local run leaves the caller's branch and files as they were. task 037 checks the rest.

## Findings

### RR-icon-sync-04

- **Where:** `tools/dev-cli/endpoints/update-icons-command.cs:103,116`; `update-icons-pull-request.cs:32-39`; `update-icons-regenerate.cs:48-63`
- **Fix:** run the sync in a temporary `git worktree` created from `origin/<base>`, and remove it at the
  end. That covers all three points. A smaller option is to refuse `--pr` outside GitHub Actions and
  pass `origin/<base>` as the start point.

### RR-icon-sync-06

- **Where:** `tools/dev-cli/endpoints/update-icons-pull-request.cs:52-59`; `update-icons-regenerate.cs:46-55`
- **Fix:** after `git add`, list added and deleted `.razor` files with
  `git diff --cached --name-status --no-renames`, and put the counts and removed names in the PR body.
  Fail when one of the four sets is empty.

### RR-x-02

- **Where:** `tools/dev-cli/endpoints/update-icons-command.cs:86-101,191-195`; `tools/dev-cli/endpoints/update-icons-pull-request.cs:52-59`; `source/Directory.Build.props:18`
- **Fix:** pass the previous version to the code that writes the pull request body. When that version is a prerelease, add a line saying that the package becomes stable and needs `net11.0`.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 262d323df.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file every recommendation of this review. The package is hardly used, so none of them is urgent. This card is recommendation T9 of the repository review in task 027. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

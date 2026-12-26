# Rehearse the icon sync once against a scratch repository

## Description

The path that opens the sync pull request has never been run from start to end.

## Depends on

- 036

## Decisions

- `releases.md` is deleted. GitHub releases are the record.

## Checklist

- [ ] **RR-icon-sync-05:** File-edit and PR steps untested; current --pr path has no recorded run.

## What to do

- Make a private scratch copy of this repository with `<Version>` set to an older heroicons release. Run
  `dev update-icons --pr` there, and run it a second time.
- Check the branch, the commit, the pull request body, and that the second run reports the open pull request.
- File what it finds as new tasks, and delete the scratch repository.
- **Done when:** `## Results` records both runs.

## Findings

### RR-icon-sync-05

- **Where:** `tools/dev-cli/endpoints/update-icons-regenerate.cs:75-109`; `update-icons-pull-request.cs:96-100`; `tests/dev-cli/Directory.Build.props:11`
- **Fix:** move the `releases.md` edit into a pure function in `services/` (text in, text out), as was
  done for `HeroiconsVersion`, and add a few Jaribu cases, including a second application. One rehearsal
  against a scratch repository, with the pin set to an older release, would cover the git and `gh` steps.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 262d323df.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file every recommendation of this review. The package is hardly used, so none of them is urgent. This card is recommendation T10 of the repository review in task 027. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

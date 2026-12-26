# Delete releases.md, correct the readme and remove old leftovers

## Description

`releases.md` stopped at beta.1, the readme has dead links and wrong commands, and files from 2022 are still here.

## Depends on

- 029

## Decisions

- The beta line stays open. No stable release now.
- `releases.md` is deleted. GitHub releases are the record.
- `assets/logo.svg` stays.

## Checklist

- [ ] **RR-repo-config-docs-02:** Documentation drift: readme install step, images, license link, and namespaces.
- [ ] **RR-repo-config-docs-03:** Release process and version policy duplicated; releases.md stops at beta.1.
- [ ] **RR-repo-config-docs-04:** Unused tool manifest, setup notes, and logo.svg.
- [ ] **RR-x-01:** Sync messages tell people to release by hand, which skips the dev release guards.

## What to do

- Delete `releases.md`, `UpdateReleases` and its call, the mentions in
  `endpoints/update-icons-pull-request.cs:32,56`, and the mentions in the Design regions, `glossary.md`, and
  the readme. task 029 has already removed the one in `workflow.yml`.
- Cut `readme.md:66-132` to what a person does: create the token, merge the sync pull request, run
  `dev release`, and re-enable the schedule if GitHub disables it. Keep the heading "Syncing icons and
  releasing", because both workflow files point to it. Drop the manual `gh release create` command.
- Correct the rest of the readme: `--prerelease` on the install command, `raw.githubusercontent.com` image
  links, both license badges, a `Micro` line, and the dead links on lines 63 and 142.
- Delete `.config/` and `readme.md:144-153`. Leave `assets/logo.svg`.
- **Done when:** no file outside `kanban/` names `releases.md`, and every link in the readme opens. The
  images on nuget.org can be checked only after the next release.

## Findings

### RR-repo-config-docs-02

- **Where:** `readme.md:8,18,29-33,37,45-53,57,63,142`
- **Fix:** say that `net11.0` needs `--prerelease` until 2.2.0.1 ships as stable. Use absolute
  `raw.githubusercontent.com` image links. Link the badge to `license`, add a `Micro` line, and delete
  lines 63 and 142.

### RR-repo-config-docs-03

- **Where:** `readme.md:66-132`; `releases.md:1-30`; `glossary.md:11-15`; `tools/dev-cli/endpoints/update-icons-pull-request.cs:32,56`
- **Fix:** keep the reasoning in the Design regions. Cut the readme section to what a person does: create the
  token, merge the sync pull request, run `dev release`. Delete `releases.md` and let GitHub releases be the
  record.

### RR-repo-config-docs-04

- **Where:** `.config/dotnet-tools.json:5-16`; `readme.md:144-153`; `assets/logo.svg`
- **Fix:** delete `.config/` and `readme.md:144-153`. Ask the owner before deleting `logo.svg`, because it
  could be the only editable original.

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

Steven asked on 2026-12-26 to file every recommendation of this review. The package is hardly used, so none of them is urgent. This card is recommendation T4 of the repository review in task 027. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

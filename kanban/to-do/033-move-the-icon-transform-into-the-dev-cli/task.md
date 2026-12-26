# Move the icon transform into the dev CLI

## Description

A separate project with a template engine does the work of one small function, and it guesses instead of failing when it meets something unknown.

## Depends on

- 032

## Decisions

- The transform moves into the dev CLI.
- The generated icon files are never edited by hand.

## Checklist

- [ ] **RR-generator-01:** Separate project, Scriban, and a template file do one small function's work.
- [ ] **RR-generator-02:** Transform guesses on unknown folders and SVGs without a root tag.
- [ ] **RR-generator-03:** Evidence gap: nothing marks the 1288 components as generated.

## What to do

- Write the transform as a pure function in `services/`: a relative path and SVG text in, a file name and
  content out. Use an interpolated string and the invariant culture, because the dev CLI sets
  `InvariantGlobalization`.
- Define the four icon sets once (`16/solid`, `20/solid`, `24/solid`, `24/outline`) with their namespaces. Use
  that table for the output and for the delete loop. Throw, naming the file, for any other folder and for an
  SVG without a complete root tag.
- Compute every component before deleting the old folders.
- Delete `tools/transform/`, the Scriban pin, and the entry in `timewarp-heroicons.slnx`.
- State in the Purpose and Design regions that the icon files are generated and must not be edited by hand.
  Add `generated_code = true` for the three folders to `.editorconfig`, and check that
  `ganda repo audit --fix` leaves it there.
- Add Jaribu tests for the names `Square3Stack3DIcon` and `Squares2X2Icon` and for each error.
- **Done when:** regenerating from heroicons `v2.2.0` changes no icon file.

## Findings

### RR-generator-01

- **Where:** `tools/transform/transform.csproj:1-21`; `tools/transform/Program.cs:11-16,72-98`; `tools/transform/template.scriban:1-4`; `tools/transform/Properties/launchSettings.json:5`; `Directory.Packages.props:11`
- **Fix:** move the transform into `tools/dev-cli/services/` as a pure function that takes a relative path
  and SVG text and returns a file name and content, using an interpolated string. Delete
  `tools/transform/`, the Scriban pin, and the solution entries. Two benefits follow:
  - The sync can compute every component before it deletes the old trees, which removes the failure
    window described in RR-icon-sync-04.
  - Jaribu tests can compile the file alone, as they do `heroicons-version.cs`. The transform has no test
    today.

### RR-generator-02

- **Where:** `tools/transform/Program.cs:35-37,46-70,100-117`; `tools/dev-cli/endpoints/update-icons-regenerate.cs:48`
- **Fix:** one table with the four known folders (`16/solid`, `20/solid`, `24/solid`, `24/outline`) and
  their namespaces. Throw, naming the file, for any other folder and for an SVG without a root tag. Use
  the same table for the delete loop. Delete the branch at line 102, since no upstream file contains
  `@attributes`.

### RR-generator-03

- **Where:** `tools/transform/Program.cs:1`; `tools/transform/template.scriban:1`; `.editorconfig:11-15`
- **Fix:** state the rule in a Purpose and Design region on the transform, and add an `.editorconfig`
  section for the three folders with `generated_code = true`. That avoids adding a comment to 1288 files.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 262d323df.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file every recommendation of this review. The package is hardly used, so none of them is urgent. This card is recommendation T6 of the repository review in task 027. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

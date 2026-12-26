# Synthesis

- Written by: claude-opus-5-6 / 41959661-1ec0-4b85-b34d-78caccf016ee, 2026-12-23
- Independence: the inventory and all five boundary reviews were also written by claude-opus-5-6, in
  other sessions. Agreement between those files is one model agreeing with itself, not independent
  support. The challenge phase needs a different model.
- Input: 26 findings from five boundaries. Output: 26 open findings, made of 24 that survive, 2 merged
  into survivors, and 2 new ones that span boundaries.
- Read again here: the dev CLI `build`, `test`, `verify-samples`, `workflow`, and `update-icons` files,
  both workflow files, `tools/transform/Program.cs`, `source/Directory.Build.props`, `readme.md`,
  `releases.md`, `glossary.md`, and the shared DevCli release guard, mode detector, and version reader.
  Findings that rest on other files were taken as their reviewers wrote them.
- No build, test, pack, sync, or audit was run.

**Overall:** the published icons are correct, and no finding says the current package is broken. The
problems are in the tooling around it. The monthly sync has never opened a pull request and cannot do so
today, one release guard can lock after a readme-only merge, and several commands, files, and copies can
be deleted.

## Merged findings

No two reviewers disagreed about what the code does.

### RR-pipeline-01

**Violation.** Restated to include `RR-repo-config-docs-01`.

Two solution files sit in the repository root, so any `dotnet` command that names neither one stops with
`MSB1011`. `dev build --clean` is such a command and always fails.

- **Location:** `timewarp-heroicons.sln:8,14-15`; `tools/dev-cli/endpoints/build-command.cs:65-68`
- **Trigger (produced):** run `dev build --clean`, or a bare `dotnet build` in the root.
- **Impact:** the option never works, and plain `dotnet` commands fail for people and agents. The `.sln`
  is also stale: it names `Source\`, `LICENSE`, and `README.md`, which are not the tracked names. CI names
  the `.slnx` and is not affected.
- **Fix:** delete the `.sln`. Delete the `--clean` option too, because with the `.sln` gone it would run
  but clean only Debug output, while the build is Release.
- **Recurrence:** none needed.

### RR-icon-sync-02

**Opportunity.** Restated to include `RR-pipeline-05`.

The dev CLI keeps its own copies of code it already has. Both findings have one cause: each command was
written to stand alone.

- **Location:** `tools/dev-cli/endpoints/update-icons-command.cs:160-187`; `update-icons-lookups.cs:118-161`;
  `update-icons-regenerate.cs:111-149`; `workflow-command.cs:84-109,142,181-204,258-264,268-273`;
  `build-command.cs:73-83`; `test-command.cs:56-101`; `workflow-keepalive-command.cs:57-93`
- **Evidence:**

  | Copied here | Already available |
  |-------------|-------------------|
  | `<Version>` reader, twice | `PropsVersionReader` in the DevCli package |
  | nuget.org lookup and version comparison | `NuGetVersionService` in the DevCli package |
  | `CiMode` and `DetermineMode` | `CiMode` and `CiModeDetector` in the DevCli package |
  | `NuGetIdentity`, twice | one local helper would do |
  | the build step, three times, and the test step, three times | one local helper beside `RunfileTests` |

- **Trigger (produced):** each change to one of these has to be made in every copy. Two copies have
  drifted: the shared reader trims the version and the local ones do not, and the shared detector rejects
  an unknown mode while the local one treats `--mode relase` as a pull request build.
- **Impact:** maintenance, plus that silent fallback. The workflow file passes only valid modes, and no
  wrong result was found with today's version values.
- **Fix:** call the shared types and delete the local copies. Put the build and test steps in one local
  helper. The two hand-written GitHub requests can move to `gh api`.
- **Recurrence:** none exists today.

## New findings that span boundaries

### RR-x-01

**Opportunity.** The sync tells people to publish in a way that skips the release guards.

- **Location:** `tools/dev-cli/endpoints/update-icons-pull-request.cs:58-59`;
  `update-icons-lookups.cs:113-114`; `update-icons-command.cs:112`; `readme.md:119-121`
- **Spans:** `icon-sync` (the messages), `pipeline` (what release mode checks), and `repo-config-docs`
  (the readme).
- **Evidence:** the sync pull request body, the `Release pending` error, and the "already open" message
  all say to create a GitHub release. None of them names `dev release`. That command checks for a clean
  and current `master`, a free tag, an unpublished version, and a successful CI run with a package. A
  release made by hand gets only the tag check in `workflow-command.cs:111-140`, and release mode runs no
  tests (RR-pipeline-04). The readme names `dev release` first, then gives the manual command.
- **Trigger (produced):** the next sync pull request, whose body gives this instruction. No release made
  this way on an untested commit was found.
- **Impact:** following the tool's own instruction can publish a commit that never passed CI, and a
  published version cannot be replaced.
- **Fix:** name `dev release` in the three messages and drop the manual command from the readme.
- **Recurrence:** RR-pipeline-04 closes the gap for both paths, because release mode would then run the
  tests itself.

### RR-x-02

**Opportunity.** The next sync turns the current beta line into a stable release, and nothing says so.

- **Location:** `tools/dev-cli/endpoints/update-icons-command.cs:101,191-195`;
  `update-icons-pull-request.cs:52-59`; `source/Directory.Build.props:18`
- **Spans:** `icon-sync` (the version it writes and the pull request body) and `library` (what the package
  now contains).
- **Evidence:** `<Version>` is `2.2.0.1-beta.5`. A sync always writes the plain upstream version, which is
  the recorded policy (`update-icons-command.cs:17`) and is not questioned here. The latest stable
  package, 2.2.0, targets `net10.0`; every version since targets only `net11.0`, which task 012 recorded
  as a breaking change. The sync would therefore publish the first stable `net11.0`-only version, while
  its pull request body lists only regenerated icons, a version, and a release-notes section.
- **Trigger (produced):** a new heroicons release while `<Version>` is a prerelease, as it is today.
- **Impact:** the reviewer approves what looks like an icon update and is not told that it also ends the
  beta and drops .NET 10 from the stable line. Low for this organization: `timewarp-state`, the consumer
  that was checked, already targets `net11.0`.
- **Fix:** either release `2.2.0.1` as stable first, which also makes the readme's install command right
  (RR-repo-config-docs-02), or add a line to the pull request body when the current version is a
  prerelease. The first needs no code.
- **Recurrence:** the pull request line, if the beta line is kept open.

## Ranked findings

Violations come first, then Opportunities by how much risk or code they remove. Details are in the file
that `findings.md` links for each ID.

| Rank | ID | Kind | Why it ranks here |
|------|----|------|-------------------|
| 1 | RR-icon-sync-01 | Violation | the sync cannot do its one job until the owner adds a token |
| 2 | RR-pipeline-02 | Violation | a readme-only merge blocks the next release |
| 3 | RR-pipeline-03 | Violation | commands claim a check or a publish that did not happen |
| 4 | RR-pipeline-01 | Violation | `dev build --clean` and bare `dotnet` commands always fail |
| 5 | RR-library-05 | Violation | the sample imports a missing stylesheet; no visible effect |
| 6 | RR-pipeline-04 | Opportunity | an untested package could be published, and that cannot be undone |
| 7 | RR-x-01 | Opportunity | the tool steers people to the less guarded release path |
| 8 | RR-library-02 | Opportunity | nothing checks what an icon renders |
| 9 | RR-generator-02 | Opportunity | an upstream layout change can ship wrong or broken icons |
| 10 | RR-library-01 | Opportunity | WebAssembly apps ship all 1288 icons |
| 11 | RR-icon-sync-06 | Opportunity | removed public types are not shown to the reviewer |
| 12 | RR-x-02 | Opportunity | an icon sync would also end the beta line unannounced |
| 13 | RR-icon-sync-05 | Opportunity | the file-edit and pull request steps have never been exercised |
| 14 | RR-generator-01 | Opportunity | removes a project, a package pin, and a template |
| 15 | RR-icon-sync-02 | Opportunity | removes the duplicate helpers and steps |
| 16 | RR-icon-sync-04 | Opportunity | affects only local or off-`master` runs, and none was found |
| 17 | RR-repo-config-docs-02 | Opportunity | wrong install step, broken images and links |
| 18 | RR-repo-config-docs-03 | Opportunity | duplicated policy text and stale release notes |
| 19 | RR-pipeline-06 | Opportunity | three steps that do no useful work |
| 20 | RR-icon-sync-03 | Opportunity | about 35 unused lines |
| 21 | RR-library-04 | Opportunity | an unused dependency and one meaningless public type |
| 22 | RR-library-03 | Opportunity | a base class that can be used wrongly; small allocation |
| 23 | RR-generator-03 | Opportunity | evidence gap: no rule about editing generated files |
| 24 | RR-pipeline-07 | Opportunity | a wider token than the job appears to need |
| 25 | RR-repo-config-docs-05 | Opportunity | settings for analyzers that are not used |
| 26 | RR-repo-config-docs-04 | Opportunity | four leftover files or sections |

## Root causes

- **The sync has never run for real.** Its pull request path has no recorded run, its token is missing,
  and the only check on regenerated icons is that they compile. RR-icon-sync-01, -05, -06,
  RR-generator-02, RR-library-02, and RR-x-02 all show up at the same moment: the next heroicons release.
- **The list of icon sets has no owner.** Version 2.2.0 added the 16 px `Micro` set. That commit
  (`d73fd5f`) updated the transform and the delete loop, but not the sample page or the readme, and both
  still omit `Micro`. The table proposed in RR-generator-02 covers the first two. The render test in
  RR-library-02 should read the same table.
- **The release path has two entrances.** `dev release` is guarded and a release made by hand is not.
  RR-pipeline-04 and RR-x-01 are the two halves. RR-pipeline-02 is the case where the guard refuses good
  code.
- **Finished work was left in place.** RR-pipeline-01, RR-pipeline-03, RR-pipeline-06, RR-icon-sync-03,
  RR-generator-01, RR-library-05, RR-repo-config-docs-04, and RR-repo-config-docs-05 are mostly deletions.

## Fixes that affect each other

These are for the challenge and recommendations phases.

1. **`releases.md`.** RR-icon-sync-05 proposes tests for the code that edits it, and
   RR-repo-config-docs-03 offers to delete the file. Decide the second first. If the file goes, that code,
   its proposed tests, and the related lines in `update-icons-pull-request.cs:32,56` go with it. Deletion
   is the smaller result and is the one recommended here.
2. **Where a render test lives.** `RunfileTests` runs only `tests/dev-cli/*.cs`, and every file there also
   compiles `heroicons-version.cs`. A test in another folder would never run, and nothing would say so. The
   fix for RR-library-02 has to extend that loop.
3. **Moving the transform.** RR-generator-01 changes the code that RR-generator-02 and part of
   RR-icon-sync-04 would edit, so it goes first or together with them.
4. **One step helper.** With the shared build and test helper from RR-icon-sync-02 in place, RR-pipeline-04
   and RR-pipeline-06 each become one edit instead of three.
5. **`+metadata` versions.** RR-icon-sync-03 removes the numeric pin, and the shared `TagAssertion` in
   RR-icon-sync-02 would stop accepting such tags. Both rest on the same decision, and `glossary.md:13`
   describes the rule being removed.
6. **Owner actions.** RR-icon-sync-01 needs a token, and making that token required reverses a choice in
   task 009. RR-x-02 needs a decision on a stable `2.2.0.1`. RR-repo-config-docs-04 asks before deleting
   `logo.svg`.

## Corrections to boundary files

- RR-repo-config-docs-03 says `releases.md` is four versions behind. Three released versions have no
  section: beta.2, beta.3, and beta.5. Version beta.4 was set in the source but never released.

Status: complete

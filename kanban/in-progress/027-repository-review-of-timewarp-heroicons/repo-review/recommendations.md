# Recommendations

- Written by: claude-opus-5-6 / e5386f8c-18fe-478b-8bfe-c9954814121e, 2026-12-26
- Input: the 22 Accept and 4 Revise findings in `disposition.md`, with its **Revised findings** text in place
  of the originals. Every one is covered by a task below. The two merged findings go with their survivors.
- Not double-checked: 0. Correction not confirmed: 0.
- Coverage is partial. No build, test, sync, publish, or audit was run, and `coverage.md` lists what stays
  unverified. Where a task rests on something nobody has run, its details say so under **Settle first**.

This is a proposal. No task has been filed.

There are 12 tasks: 11 for this repository and one for `timewarp-ganda`. **Do T1, T2, and T3 first.** They
fix four of the five Violations and wait on nothing. T7 fixes the fifth, a missing stylesheet in the sample.

## Candidate tasks

| # | Task | Repository | Depends on | Finding |
|---|------|------------|------------|---------|
| T1 | Add the `HEROICONS_SYNC_TOKEN` secret (owner action, no code) | here | - | RR-icon-sync-01 |
| T2 | Run CI on every push except kanban-only ones, and drop `actions: write` | here | - | RR-pipeline-02, RR-pipeline-07 |
| T3 | Make the pipeline commands honest: test before publishing, fail without a key, delete steps and files that do nothing | here | - | RR-pipeline-01, RR-pipeline-03, RR-pipeline-04, RR-pipeline-06, RR-icon-sync-02 |
| T4 | Delete `releases.md`, correct the readme, and remove 2022 leftovers | here | T2 | RR-repo-config-docs-02, RR-repo-config-docs-03, RR-repo-config-docs-04, RR-x-01 |
| T5 | Simplify `update-icons`: use the shared helpers, delete unused options, name `dev release` | here | T3, T4 | RR-icon-sync-02, RR-icon-sync-03, RR-x-01 |
| T6 | Move the icon transform into the dev CLI, with one table of icon sets and an error for anything else | here | T5 | RR-generator-01, RR-generator-02, RR-generator-03 |
| T7 | Test what an icon renders, and clean up the sample app | here | T6 | RR-library-02, RR-library-05 |
| T8 | Tighten the library: abstract base class, trimmable, smaller dependency | here | T7 | RR-library-01, RR-library-03, RR-library-04 |
| T9 | Build the sync pull request from the base branch, and say what it changes | here | T6 | RR-icon-sync-04, RR-icon-sync-06, RR-x-02 |
| T10 | Rehearse `update-icons --pr` once against a scratch repository | here | T9 | RR-icon-sync-05 |
| T11 | Only if the owner agrees: fail the sync at the start when its token is missing | here | T1, T9, owner's answer | RR-icon-sync-01 |
| T12 | Configure analyzer rules only where the analyzer is installed | timewarp-ganda | - | RR-repo-config-docs-05 |

T5, T6, and T9 edit the same `update-icons` files, so they run one after another.

Open task 020 cleans up comments and names under three analyzer rules. Do it after T6, T8, and T9, which
delete or rewrite much of the code it would touch.

## Questions for the owner

None of these blocks the review. Each task uses the default until there is an answer.

| Question | Tasks | Default until answered |
|----------|-------|------------------------|
| Should the monthly sync fail every month while `HEROICONS_SYNC_TOKEN` is missing, instead of only warning? This reverses a choice in task 009, and it would also make an expired or deleted token visible before a heroicons release needs it. | T11 | Keep the warning. T1 goes ahead either way, and T11 is not done. |
| Do you want to release `2.2.0.1` as stable before the next heroicons release, or keep the beta line open? Today the newest stable package is 2.2.0 for .NET 10, and the next sync would produce the first stable package that supports only `net11.0`. | T4, T8, T9 | Keep the beta. T4 adds `--prerelease` to the install command, and T9 adds a warning to the sync pull request. If you choose stable, do T8 first, because it changes the public API. |
| May `releases.md` be deleted, with GitHub releases as the only record? It stops at beta.1, and three later versions were published without a section. | T4, T5, T10 | Delete it. If it stays, every version bump has to write a section, and the code that edits it needs tests. |
| Is there a reason why `tools/transform` is a separate project? No record gives one. | T6 | No reason; move it into the dev CLI. If there is one, keep the project, write the reason in a Design region, and still remove Scriban, the template file, and the path search. |
| Are hand edits to the 1288 generated icon files ever allowed? Every sync deletes them without a message. | T6 | No. T6 writes that rule down. |
| Is `assets/logo.svg` the only editable original of the logo? No file outside `kanban/` uses it. | T4 | Keep the file. |

## Details

Paths under `endpoints/` and `services/` are in `tools/dev-cli/`.

### T1: sync token

- **Settle first:** the secret and the repository setting were last read on 2026-12-23. Check both again.
- Create the fine-grained token that `readme.md:94-101` describes, and store it as `HEROICONS_SYNC_TOKEN`.
- **Done when:** a manual run of `Sync icons` prints no missing-token warning. That shows the secret is set,
  not that it can open a pull request.

### T2: CI triggers and permission

- In `.github/workflows/workflow.yml:16-23`, replace the `paths` list with `paths-ignore: ['kanban/**']`.
  Leave `pull_request` without a filter.
- Delete `actions: write` and its comment (lines 51-52). Add no other write scope.
- **Settle first:** that `upload-artifact@v7` works without that permission was traced in its source and not
  run. The merge itself is the test. If the upload fails, the job goes red, and `dev release` has no package
  for that commit until it is fixed.
- **Done when:** the merge to `master` uploads `Packages-*`.

### T3: pipeline commands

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

### T4: `releases.md`, readme, leftovers

- Delete `releases.md`, `UpdateReleases` and its call, the mentions in
  `endpoints/update-icons-pull-request.cs:32,56`, and the mentions in the Design regions, `glossary.md`, and
  the readme. T2 has already removed the one in `workflow.yml`.
- Cut `readme.md:66-132` to what a person does: create the token, merge the sync pull request, run
  `dev release`, and re-enable the schedule if GitHub disables it. Keep the heading "Syncing icons and
  releasing", because both workflow files point to it. Drop the manual `gh release create` command.
- Correct the rest of the readme: `--prerelease` on the install command, `raw.githubusercontent.com` image
  links, both license badges, a `Micro` line, and the dead links on lines 63 and 142.
- Delete `.config/` and `readme.md:144-153`. Leave `assets/logo.svg`.
- **Done when:** no file outside `kanban/` names `releases.md`, and every link in the readme opens. The
  images on nuget.org can be checked only after the next release.

### T5: `update-icons` cleanup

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

### T6: icon transform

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

### T7: render test and sample

- Add a Jaribu runfile that renders one icon from each of the four namespaces with `HtmlRenderer`. Assert that
  `class` reaches the root `<svg>` and that a caller's `aria-hidden` replaces the default. Take the namespaces
  from the table in T6.
- Put it in its own folder, because every file in `tests/dev-cli/` also compiles the version code.
  `RunfileTests` runs only that folder today, so name the new one there, and make a missing folder an error.
- In the sample, change the repeated `Mini` line to `Micro`. Delete the stylesheet import, the unused rules in
  `MainLayout.razor.css`, and `icon-192.png`.
- **Done when:** the test fails if `@attributes` is removed from one icon.

### T8: library

- Make `HeroIconBase` and its `BuildRenderTree` abstract. Drop `partial`, and make `Attributes` nullable with no
  initial dictionary.
- Add Purpose and Design regions: why the class implements `IComponent` directly (commit `7fbaa3a`), and that the
  library references only ASP.NET Components. That answers evidence gap G1 in `architecture.md`.
- Set `IsTrimmable`.
- Reference `Microsoft.AspNetCore.Components` instead of `Components.Web`, and try deleting `_Imports.razor`.
  Change `readme.md:51` with it. The disposition replaces the pin in `Directory.Packages.props:7`; keep the
  `Components.Web` pin beside the new one if the test in T7 needs it for `HtmlRenderer`.
- **Settle first:** that the icons compile without `_Imports.razor`, and that the public
  `timewarp_heroicons._Imports` type then disappears. One build and a list of public types show both. If the
  icons do not compile, keep the file.
- **Done when:** the T7 test passes, and `## Results` gives the size of the library in a published sample before
  and after `IsTrimmable`. The saving is a hypothesis until then.
- This changes the public API, so it belongs in a beta.

### T9: sync pull request

- Do the `--pr` work in a temporary `git worktree` made from `origin/<base>`, and remove it at the end, also after
  a failure. This replaces `git checkout -B` in the caller's checkout.
- Put the numbers of added and removed components and the removed names in the pull request body
  (`git diff --cached --name-status --no-renames`). Fail when one of the four sets is empty.
- Pass the previous version to the code that writes the body. When it is a prerelease, add a line that the package
  becomes stable and needs `net11.0`.
- **Done when:** a failed local run leaves the caller's branch and files as they were. T10 checks the rest.

### T10: rehearsal

- Make a private scratch copy of this repository with `<Version>` set to an older heroicons release. Run
  `dev update-icons --pr` there, and run it a second time.
- Check the branch, the commit, the pull request body, and that the second run reports the open pull request.
- File what it finds as new tasks, and delete the scratch repository.
- If `releases.md` stays, also move its edit into a pure function and test it, including a second run.
- **Done when:** `## Results` records both runs.

### T11: required token

- Do this only if the owner agrees. At the start of a `--pr` run under GitHub Actions, exit non-zero when the token
  is missing. Making one call with the token also catches expiry.
- Delete what that replaces: the `GITHUB_TOKEN` fallback for `GH_TOKEN` in the sync job of `sync-icons.yml`, the
  warning, and the permission-error matching. Update the readme.
- **Done when:** a run without the token fails before it clones anything.

### T12: analyzer settings in the ganda template

- In `timewarp-ganda`, write the Roslynator and GlobalUsingsAnalyzer settings into `.editorconfig` only when the
  repository references those packages. Correct the `_Imports.cs` entry and the settings that appear twice.
- **Settle first:** that `TWA002` is not a rule in `TimeWarp.SourceGenerators`. Remove that line only if so.
- Consider an audit check that every configured rule prefix has a referenced analyzer.
- After a ganda release, take the new `.editorconfig` here with `ganda repo audit --fix` and refresh the suppression
  baseline.
- **Done when:** `.editorconfig` here has no `RCS` line. The `TWA` lines at 430-432 belong to task 020.

Status: complete

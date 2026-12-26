# Disposition

- Written by: claude-opus-5-6 / 3472dcb3-5a37-403d-9026-639e1379ef6b, 2026-12-26. This session wrote every
  row below.
- Independence: this session did not raise, revise, or challenge any finding, but it runs the same model
  that raised all of them. The independent evidence is the challenge: grok-4.7 in round 1 and gpt-6.3-astra
  in round 2.
- Basis: the host's `Verified` receipts in `state.md`. All 26 open findings have one, and `Verification
  gaps` is `none`, so no finding is marked `unverified`.
- Source read again here, at `262d323`: the `update-icons`, `workflow`, `build`, `test`, and
  `verify-samples` commands, `workflow.yml`, `dev.jsonc`, the library project and base class, the
  transform, the `.sln`, `readme.md`, and `releases.md`. Nothing outside `kanban/` has changed on `master`
  since then.
- No build, test, pack, publish, or audit was run.

## Result

| Verdict | Count | IDs |
|---------|-------|-----|
| Accept | 22 | every open finding not listed under Revise |
| Revise | 4 | RR-library-04, RR-pipeline-07, RR-repo-config-docs-03, RR-x-02 |
| Reject | 0 | none |
| Escalate | 0 | none |
| Merged, no verdict of its own | 2 | RR-pipeline-05, RR-repo-config-docs-01 |

- Not double-checked: 0.
- Correction not confirmed: 0. Round 2 confirmed two corrections as written (RR-repo-config-docs-03,
  RR-x-02) and replaced the other two (RR-library-04, RR-pipeline-07). Under the two-round cap, a round 2
  replacement comes here as written and is not challenged again.

A verdict covers what the code does. Steps that nobody has run are named in the rows and stay unproven.

## Verdicts

Unless a row says otherwise, "Upheld" means grok-4.7 in round 1
(`challenge/round-1/grok-4.7-r1-027.md`, under the finding's ID).

### Library

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-library-01 | Accept | Upheld. `timewarp-heroicons.csproj:3-9` sets neither `IsTrimmable` nor `IsAotCompatible`. The size saving is still a hypothesis: no trimmed publish was measured. |
| RR-library-02 | Accept | Upheld. The tests compile only `heroicons-version.cs`, and `Index.razor` never uses `Micro`. |
| RR-library-03 | Accept | Upheld. `HeroIconBase.cs:6,12,31` is concrete, allocates a dictionary per instance, and has an empty virtual `BuildRenderTree`. That the allocation matters in an app is a hypothesis. |
| RR-library-04 | Revise | Revised in both rounds. See **Revised findings**. |
| RR-library-05 | Accept | Upheld. `app.css:1` imports a stylesheet that is not in the repository. The icons are not affected. |

### Icon sync

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-icon-sync-01 | Accept | Upheld from the code. The missing secret and the repository setting were read on 2026-12-23 by the first reviewer only; check them again before acting. Adding the token fixes it. Making the token required reverses a task 009 choice and is the owner's decision. |
| RR-icon-sync-02 | Accept | Upheld, as restated in `synthesis.md`. Includes RR-pipeline-05. `workflow-command.cs:93` turns an unknown `--mode` into a pull request build. |
| RR-icon-sync-03 | Accept | Upheld. `BumpPackageVersion` discards its first argument (`update-icons-command.cs:191-195`), and no workflow passes `--auto-merge`. |
| RR-icon-sync-04 | Accept | Upheld. `git checkout -B` has no start point (`update-icons-command.cs:116`). It affects local runs and dispatches from another branch, not the scheduled run. |
| RR-icon-sync-05 | Accept | Upheld. The proposed `releases.md` tests are needed only if that file stays (RR-repo-config-docs-03). The rehearsal of the `--pr` path is needed either way. |
| RR-icon-sync-06 | Accept | Upheld. The pull request body (`update-icons-pull-request.cs:52-59`) lists no added or removed components. |

### Pipeline

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-pipeline-01 | Accept | Upheld, as restated in `synthesis.md`. Includes RR-repo-config-docs-01. `build-command.cs:65-68` names no solution, and the root holds two. |
| RR-pipeline-02 | Accept | Upheld. `workflow.yml:16-23` omits `readme.md` and `assets/logo.png`, which `source/Directory.Build.props:31-32` packs. The release guard refuses safely, and no such merge has happened yet. |
| RR-pipeline-03 | Accept | Upheld. `verify-samples-command.cs:25-26` prints success after a TODO. `workflow-command.cs:233-237` returns true without a key, and line 168 then reports a publish. The release case was read, not run. |
| RR-pipeline-04 | Accept | Upheld. `workflow-command.cs:157-169` has no test step. |
| RR-pipeline-06 | Accept | Upheld. The clean step names no configuration, the solution has no test project, and the Release build already packs. |
| RR-pipeline-07 | Revise | Revised in both rounds. See **Revised findings**. |

### Generator

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-generator-01 | Accept | Upheld. The template has two placeholders and no logic. No intent source says why the tool is a separate project, so the owner may still choose the smaller option of keeping the project and dropping Scriban. |
| RR-generator-02 | Accept | Upheld. `Program.cs:36,61,107-117` falls back to `Outline`, to 24, and to unchanged markup without an error. |
| RR-generator-03 | Accept | Upheld as an evidence gap. The next sync deletes hand edits, so "do not edit" is the rule the code implies. It is not written anywhere. |

### Repository config and docs

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-repo-config-docs-02 | Accept | Upheld, with the nuget.org pages and both dead links checked again in round 1. |
| RR-repo-config-docs-03 | Revise | Revised in round 1, and round 2 upheld the revision. See **Revised findings**. |
| RR-repo-config-docs-04 | Accept | Upheld. Nothing outside `kanban/` names `assets/logo.svg`, but ask the owner before deleting it. |
| RR-repo-config-docs-05 | Accept | Upheld for the Roslynator and GlobalUsingsAnalyzer settings. The claim that `TWA002` does not exist in the referenced package was not confirmed; check it before removing that line. The fix belongs in the `timewarp-ganda` template. |

### Across boundaries

| ID | Verdict | Rationale |
|----|---------|-----------|
| RR-x-01 | Accept | Upheld. `update-icons-pull-request.cs:58-59`, `update-icons-lookups.cs:113-114`, and `update-icons-command.cs:112` all say to create a GitHub release and never name `dev release`. |
| RR-x-02 | Revise | Revised in round 1, and round 2 upheld the revision. See **Revised findings**. |

### Merged

| ID | Survivor |
|----|----------|
| RR-pipeline-05 | RR-icon-sync-02 |
| RR-repo-config-docs-01 | RR-pipeline-01 |

## Revised findings

Recommendations use this text in place of the original.

### RR-library-04

**Opportunity.** The library depends on `Microsoft.AspNetCore.Components.Web` and uses nothing from it.

- **Location:** `source/timewarp-heroicons/timewarp-heroicons.csproj:7,16`; `source/timewarp-heroicons/_Imports.razor:1-2`; `Directory.Packages.props:7`
- **Fix:** replace `Components.Web` with `Microsoft.AspNetCore.Components` in the project and in
  `Directory.Packages.props:7`. In the same change, try deleting `_Imports.razor`. Then build the library
  and list its public types. `readme.md:51` names the old dependency and changes with it.
- **Unproven until that build:** that Razor compiles the icons without the imports file, and that the public
  `timewarp_heroicons._Imports` type disappears.
- **Separate cleanup:** `RootNamespace`. Changing it does not remove the generated type.
- **Dissent, overruled:** round 1 said "Deleting `_Imports.razor` is not safe", because "A child namespace
  does not import its parent". Round 2 answered that C# finds an unqualified name through its enclosing
  namespaces, and that is correct. `HeroIconBase` is declared in `TimeWarp.HeroIcons`, and all 1288 icons are
  in namespaces below it. The template does not need a qualified base class name.

### RR-pipeline-07

**Opportunity.** The CI job asks for `actions: write`, and no step was found that needs it.

- **Location:** `.github/workflows/workflow.yml:51-52`
- **Impact:** low. Pull requests from branches in this repository get a token that can manage workflow runs.
  Pull requests from forks normally do not, because GitHub reduces their token to read.
- **Fix:** delete the line and its comment, and add no other write scope.
- **Unproven until run:** the next push to `master` that passes CI must still upload `Packages-*`. If the
  upload fails, the job fails visibly, and `dev release` has no package for that commit until it is fixed.
- **Dissent, overruled:** round 1 said "Do not delete the line until one master push shows which scope this
  `v7` upload requires", and suggested `artifact-metadata: write` as a replacement. Round 2 traced the
  upload to the runner's own `ACTIONS_RUNTIME_TOKEN`, which this block does not control. The workflow also
  uploads today without setting `artifact-metadata`.

### RR-repo-config-docs-03

**Opportunity.** The release process and version policy are written out in several places, and the release
notes have stopped.

- **Location:** `readme.md:66-132`; `releases.md:1-30`; `glossary.md:11-15`; `tools/dev-cli/endpoints/update-icons-pull-request.cs:32,56`
- **Evidence:** `releases.md` ends at beta.1. Versions beta.2, beta.3, and beta.5 were published without a
  section; beta.4 was never published. Only a new upstream version writes to the file, so a TimeWarp-only
  revision never does.
- **Fix:** keep the reasoning in the Design regions. Cut the readme section to what a person does: create the
  token, merge the sync pull request, run `dev release`. Delete `releases.md` and let GitHub releases be the
  record.
- **Deletion also removes:** `UpdateReleases` and its call, the `releases.md` parts of
  `update-icons-pull-request.cs:32,56`, the entry in `workflow.yml:23`, and the remaining mentions in the
  documentation.
- **Open choice:** the owner may prefer to keep `releases.md`. Then the version bump has to write a section.

### RR-x-02

**Opportunity.** The next heroicons release would produce the first stable package that supports only
`net11.0`, and the sync pull request does not say so.

- **Location:** `tools/dev-cli/endpoints/update-icons-command.cs:86-101,191-195`; `tools/dev-cli/endpoints/update-icons-pull-request.cs:52-59`; `source/Directory.Build.props:18`
- **Evidence:** only a newer upstream release reaches the version rewrite, which writes a plain `X.Y.Z`. The
  current version is `2.2.0.1-beta.5`, the library targets only `net11.0`, and the newest stable package,
  2.2.0, targets .NET 10. Publishing is still a separate step.
- **Fix, one of:**
  - Pass the previous version to the code that writes the pull request body. When that version is a
    prerelease, add a line saying that the package becomes stable and needs `net11.0`.
  - Release `2.2.0.1` as stable before the next upstream release. This needs a `<Version>` change first,
    because release mode checks the tag against it (`workflow-command.cs:123-135`).
- **Correction to earlier text:** `synthesis.md` and round 1 say the second option "needs no code". It needs
  that one-line version change.

## Decisions left to the owner

No finding is escalated, so no debate or ballot is needed. These choices affect how a fix is done, not
whether the finding holds. Recommendations can go ahead with the default shown.

| Decision | Findings | Default used |
|----------|----------|--------------|
| Add the `HEROICONS_SYNC_TOKEN` secret, and make it required? | RR-icon-sync-01 | add it; making it required waits for an answer |
| Release `2.2.0.1` as stable now, or keep the beta line? | RR-x-02, RR-repo-config-docs-02 | keep the beta and add the warning line |
| Delete `releases.md`? | RR-repo-config-docs-03, RR-icon-sync-05 | delete it |
| Is there a reason for `transform` to be a separate project? | RR-generator-01 | no; move it into the dev CLI |
| Are hand edits to generated icons ever allowed? | RR-generator-03 | no |
| Is `assets/logo.svg` the only editable original? | RR-repo-config-docs-04 | keep the file until answered |

Status: complete

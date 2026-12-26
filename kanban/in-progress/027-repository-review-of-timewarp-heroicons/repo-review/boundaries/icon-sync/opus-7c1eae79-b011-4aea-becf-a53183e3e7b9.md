# Boundary review: `icon-sync`

- Reviewer: claude-opus-5-6 / 7c1eae79-b011-4aea-becf-a53183e3e7b9, 2026-12-23
- Independence: first reviewer on this boundary. The inventory and the `library` boundary were also
  reviewed by claude-opus-5-6, in other sessions.
- Read: source checkout `master`. Outside the excluded host folder it is identical to `262d323`.
- Also inspected, read-only: GitHub settings, secret names, and run 46787709878 through `gh`; the
  `TimeWarp.Nuru.DevCli` 4.0.0-beta.28 sources and `TimeWarp.Amuru` 3.0.0-beta.17 in the NuGet cache.
- Commands run to settle a suspicion: `bin/dev workflow-keepalive` with no arguments (it stops before
  any network call), and an `XDocument` load and save on a temporary copy of the props file. No build,
  test, sync, or audit was run.

## Findings, ranked

### RR-icon-sync-01

**Violation.** The monthly sync cannot open its pull request with the repository's current settings.

- **Location:** `.github/workflows/sync-icons.yml:76-77`; `tools/dev-cli/endpoints/update-icons-pull-request.cs:61-85`
- **Evidence (2026-12-23):** the repository has no Actions secrets, and no organization secret visible
  to it is named `HEROICONS_SYNC_TOKEN`, so the job falls back to `GITHUB_TOKEN`. The repository
  setting that lets that token open pull requests is off (`can_approve_pull_request_reviews: false`).
  The last run printed `HEROICONS_SYNC_TOKEN_SET: false`.
- **Trigger:** the next heroicons release. The settings are in place today; the release is not (the
  latest is v2.2.0, 2024-11-18). The job would regenerate, build, test, and push the branch, then fail
  at `gh pr create`, every month until someone acts.
- **Impact:** the command's one purpose, opening the sync PR, fails. It fails red with a clear message,
  so nothing is lost silently.
- **Known:** task 009 recorded this and left the secret to the owner. It is still not set. Until a
  release arrives the only signal is a warning on a green run (`update-icons-pull-request.cs:103-113`).
- **Fix:** the owner adds the secret. To stop the gap returning when the token expires, make the token
  required: check it at the start of a `--pr` run under Actions and exit non-zero without it. That
  removes the `GITHUB_TOKEN` fallback, the warning, and the permission-error matching
  (`update-icons-pull-request.cs:73-81,95-100`). It also reverses a choice in task 009 (warn, do not
  fail), so it needs the owner's agreement.
- **Recurrence:** that start-of-run check. A validity call with the token would also catch expiry.

### RR-icon-sync-04

**Opportunity.** `update-icons --pr` builds its branch from whatever is checked out, not from the base.

- **Location:** `tools/dev-cli/endpoints/update-icons-command.cs:103,116`; `update-icons-pull-request.cs:32-39`; `update-icons-regenerate.cs:48-63`
- **Evidence:**
  - `git checkout -B <branch>` has no start point. `--base` reaches only `gh pr create`.
  - No step checks for a clean tree. `git add source/ releases.md` stages any unrelated edit there, and
    the "no changes" check reads the status of the whole tree.
  - No path returns to the original branch. A failed clone, transform, build, test, or push leaves the
    caller on the sync branch. Once the transform step starts, the 16, 20, and 24 trees are deleted
    before the tool that rewrites them is even compiled.
- **Trigger:** a local `--pr` run, which the Design region supports
  (`update-icons-pull-request.cs:147`), or a manual dispatch from a branch other than `master`. No
  record of either was found. The scheduled run starts from a fresh checkout of `master` and is safe.
- **Impact:** a sync PR can carry unrelated commits or edits, and a failed local run leaves the
  checkout switched. Git can restore the icon files.
- **Fix:** run the sync in a temporary `git worktree` created from `origin/<base>`, and remove it at the
  end. That covers all three points. A smaller option is to refuse `--pr` outside GitHub Actions and
  pass `origin/<base>` as the start point.
- **Recurrence:** the worktree makes the wrong start point impossible.

### RR-icon-sync-02

**Opportunity.** The sync reimplements helpers that `TimeWarp.Nuru.DevCli` already compiles into this CLI.

- **Location:** `tools/dev-cli/endpoints/update-icons-command.cs:160-187`; `update-icons-lookups.cs:118-161`; `workflow-keepalive-command.cs:57-93`
- **Evidence:** the package's build file compiles its `services/*.cs` into the consuming CLI, in the
  same `DevCli` namespace. The overlap:

  | Here | Already compiled in |
  |------|---------------------|
  | `ReadVersion`; also `ReadPackageVersion` in `workflow-command.cs` | `PropsVersionReader.Read` |
  | `IsPublishedOnNuGetAsync`, `FailNuGet`, `NuGetVersionsUrl` | `NuGetVersionService.GetPackageVersionsAsync`, `IsVersionPublished` |
  | `CompareVersions`, with an ordinal fallback | `NuGetVersionService.CompareVersions` |

  `dev.cs:32` already registers `NuGetVersionService`. `NuGetIdentity` is also written twice in this
  repository (`update-icons-command.cs:176` and `workflow-command.cs`).
- **Drift already present:** the shared reader trims `<Version>` and its comment says an untrimmed read
  once caused a missed published version. Neither local reader trims.
- **HTTP:** the GitHub release lookup and the keepalive each hand-write an `HttpClient` request and
  error ladder. `--pr` already requires `gh`, so `gh api` through Amuru could serve both. Task 009
  allowed either. The keepalive stays a dev CLI command; that placement was decided there.
- **Trigger (produced):** every change to version or feed handling has to be made in each copy.
- **Impact:** maintenance only. No wrong result was found with today's version values.
- **Fix:** call the shared types and delete the local copies, keeping a short catch that turns a lookup
  failure into the current error line and exit code. Then move the two requests to `gh api`.
- **Recurrence:** none exists. A `ganda repo audit` check for a local `<Version>` reader beside DevCli
  is possible, but whether other repositories repeat this was not checked.

### RR-icon-sync-05

**Opportunity.** The steps that edit files and open the PR have no test, and the current `--pr` path has
no recorded run.

- **Location:** `tools/dev-cli/endpoints/update-icons-regenerate.cs:75-109`; `update-icons-pull-request.cs:96-100`; `tests/dev-cli/Directory.Build.props:11`
- **Evidence:** the tests compile one file, `heroicons-version.cs`. `UpdateReleases` has five outcomes
  (missing file, section present, normal heading, other heading, line endings), and constraint I7 in
  `architecture.md` rests on it. It is private inside a nested handler, so no test can call it. The only
  `sync-icons.yml` run so far found nothing to sync, and task 005 says `--pr` is first exercised by the
  next upstream release.
- **Trigger (produced):** the next heroicons release is the first real test, months or years after the
  code was written.
- **Impact:** a defect shows up only then. Reading the code found none in these steps.
- **Fix:** move the `releases.md` edit into a pure function in `services/` (text in, text out), as was
  done for `HeroiconsVersion`, and add a few Jaribu cases, including a second application. One rehearsal
  against a scratch repository, with the pin set to an older release, would cover the git and `gh` steps.
- **Recurrence:** those tests turn I7 into an existing check.

### RR-icon-sync-06

**Opportunity.** The sync PR does not say which components were added or removed.

- **Location:** `tools/dev-cli/endpoints/update-icons-pull-request.cs:52-59`; `update-icons-regenerate.cs:46-55`
- **Evidence:** each icon is a public type, and the old trees are deleted on purpose so that removed
  icons disappear. The PR body only says components were regenerated. The last regeneration (`d73fd5f`)
  changed 1292 files, too many to review by eye.
- **What the build catches:** `sample-app` uses `AcademicCapIcon` from `Mini.Solid`, `Solid`, and
  `Outline`, so losing one of those sets fails the build. It does not use `Micro.Solid`, so losing the
  whole 16 px set would pass (see also RR-library-02).
- **Trigger:** an upstream release that removes, renames, or moves icons. The last sync removed none
  from the 24 px sets.
- **Impact:** a breaking API change could merge without the reviewer noticing it.
- **Fix:** after `git add`, list added and deleted `.razor` files with
  `git diff --cached --name-status --no-renames`, and put the counts and removed names in the PR body.
  Fail when one of the four sets is empty.
- **Recurrence:** the empty-set check, plus the listed removals.

### RR-icon-sync-03

**Opportunity.** Three pieces of the sync have no use left and can be deleted.

- **Location:** `tools/dev-cli/endpoints/update-icons-command.cs:44-45,142-145,189-195`; `update-icons-pull-request.cs:115-131`; `tools/dev-cli/services/heroicons-version.cs:10,29-34`
- **`--auto-merge`:** nothing passes it, and the repository has auto-merge turned off, so it could only
  print its warning.
- **`BumpPackageVersion`:** it discards its first argument and returns the upstream version, so
  `newVersion` and `latestUpstream` are the same value for any `X.Y.Z` release and are passed around as
  two.
- **The numeric `+metadata` pin:** it exists for `2.0.19+2.0.18`, a historical version. The current
  policy says the first three parts are always the pin, and this branch is the one exception. Dropping
  `+` metadata is still right; reading a pin out of it is not needed.
- **Trigger:** none at run time. These are read and maintained for nothing.
- **Impact:** small: about 35 lines, one option, and one rule exception.
- **Fix:** delete all three, and the `NumericMetadataPin` test with the last.
- **Recurrence:** none proposed.

## Checked, no finding

- **Exit codes.** Handlers set `Environment.ExitCode` while `dev.cs` returns the value of `RunAsync`, so
  a lost failure code was suspected. The local `bin/dev` exits 1 on a keepalive error, and the workflow
  ends both steps with `exit $LASTEXITCODE`.
- **Build and test failure handling.** `BuildAsync` and `TestAsync` omit `WithNoValidation`. Amuru does
  not throw on a non-zero exit by default, so the error branches are reachable.
- **Props rewrite.** Loading and saving `source/Directory.Build.props` returns the same bytes, so a sync
  changes only the version.
- **Never pushes to base, never publishes (I1).** The only push names `refs/heads/sync/heroicons-v…`,
  and the job has no NuGet login.
- **Re-run after a failed PR step.** The branch is rebuilt and force-pushed, and the open-PR check
  prevents a duplicate.
- **Two open sync PRs.** A second upstream release opens a second PR and leaves the first open. Both
  edit the same `<Version>` line, so merging one makes the other conflict instead of regressing.
- **Keepalive.** It is a separate job with `actions: write` and `contents: read`. The workflow is
  active, and its scheduled run on 2026-12-02 succeeded.
- **Release pending exits non-zero.** Recorded design (task 005).

## Coverage

| Area | Status | Reason |
|------|--------|--------|
| `tools/dev-cli/endpoints/update-icons-*.cs`, `workflow-keepalive-command.cs`, `tools/dev-cli/services/heroicons-version.cs` | examined | read in full |
| `.github/workflows/sync-icons.yml`, `tests/dev-cli/**` | examined | read in full |
| `update-icons --pr` run end to end | unverified | needs a newer upstream release or a rehearsal; none was done |
| GitHub inactivity-timer reset by the enable call | unverified | taken from the Design region; not tested |

Status: complete

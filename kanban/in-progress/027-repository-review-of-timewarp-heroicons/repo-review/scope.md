# Repository review scope

- Trigger: ganda repo review (comprehensive), 2026-12-23
- Repository: TimeWarpEngineering/timewarp-heroicons
- Source checkout: /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-heroicons/master (branch master)
- Host task: 027 (kanban/to-do/027-repository-review-of-timewarp-heroicons)

## Snapshot identity

- Reviewed revision: 262d323dfc7aaeb68f11d75b6e7df5d5e47056e5
- Local change identity: e69de29bb2d1d6434b8b29ae775ad8c2e48c5391
- Excluded host folder: kanban/to-do/027-repository-review-of-timewarp-heroicons
- Host checkout (not the reviewed snapshot): /home/steve/worktrees/github.com/TimeWarpEngineering/timewarp-heroicons/task-027-repository-review-of-timewarp-heroicons at 3d1edb62fa37e0faed6ea4e3e63d53b080096324

Identity and changed paths are the Flow 253 identity and per-path commands, run in the source
checkout with `<sha>` = the reviewed revision and `<host>` = the excluded host folder.

## Changed paths

- none

## Boundaries

One boundary-review unit each, in risk order (public API and code that publishes or writes to the
remote first). Paths are repo-relative. Together the boundaries cover all 1359 tracked files outside
`kanban/`.

| Order | Slug | Paths | Files | Look at |
|-------|------|-------|-------|---------|
| 1 | `library` | `source/timewarp-heroicons/HeroIconBase.cs`, `source/timewarp-heroicons/_Imports.razor`, `source/timewarp-heroicons/timewarp-heroicons.csproj`, `source/Directory.Build.props`, `tests/sample-app/**` | 16 | public API, render path, pack metadata and contents, the one in-repo consumer |
| 2 | `icon-sync` | `tools/dev-cli/endpoints/update-icons-*.cs`, `tools/dev-cli/endpoints/workflow-keepalive-command.cs`, `tools/dev-cli/services/heroicons-version.cs`, `.github/workflows/sync-icons.yml`, `tests/dev-cli/**` | 9 | failure paths after a branch switch or tree delete, version policy, token use, what the tests cover |
| 3 | `pipeline` | `tools/dev-cli/dev.cs`, `tools/dev-cli/global-usings.cs`, `tools/dev-cli/Directory.Build.props`, `tools/dev-cli/endpoints/{build,test,verify-samples,workflow}-command.cs`, `tools/dev-cli/services/runfile-tests.cs`, `.github/workflows/workflow.yml`, `.tools/timewarp/dev-cli/dev.jsonc` | 10 | mode selection, publish path, duplicated build and test steps, trigger paths against pack inputs |
| 4 | `generator` | `tools/transform/**`, emitted `source/timewarp-heroicons/{16,20,24}/**` | 4 + 1288 emitted | transform correctness, template, emitted output; see the emitted-output rule below |
| 5 | `repo-config-docs` | `.config/`, `.editorconfig`, `.envrc`, `.githooks/`, `.gitignore`, `.tools/timewarp/ganda/`, `.vscode/`, `BannedSymbols.txt`, `Directory.Build.props`, `Directory.Packages.props`, `assets/`, `documentation/`, `global.json`, `glossary.md`, `license`, `msbuild/`, `readme.md`, `releases.md`, `skills/`, `timewarp-heroicons.sln`, `timewarp-heroicons.slnx` | 32 | obsolete config, duplicated facts, then documentation drift (docs read last) |

- A reviewer may read a neighbour's files to follow an edge; findings stay with the boundary that
  owns the cited file, or go to synthesis when they span two.
- **Emitted-output rule (`generator`).** Check all 1288 files by command (namespace, inherits line,
  root `<svg>` attributes, name set per folder) and read at least three per folder in full. The
  coverage row is `examined` for what the commands check and `sampled` for path data.
- **Out of scope:** `kanban/` (task history, no product code). It is read only as provenance through
  `ganda why`. Open task 020 (analyzer opt-out cleanup) is known, filed work; do not re-raise it.
- **Not in the snapshot:** `bin/`, `obj/`, `artifacts/` (gitignored build output).

## Budgets

Limits live in `state.md`; why they are set so:

- Boundary reviews: 5, one per boundary above. No second reviewer is planned.
- Files per boundary reviewer: 40. Only `generator` exceeds it, handled by the emitted-output rule
  (files checked by command do not count; files read in full do).
- Challenge rounds 2, debate iterations 3 each: the reference's cap and the launcher's default.
- Launcher units per run: 24. The planned path needs about 11: inventory, 5 boundaries,
  synthesis, up to 2 challenge rounds, disposition, recommendations.

Status: complete

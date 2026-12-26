# Inventory

Source checkout `master`, read 2026-12-23. Working tree clean (`git status --porcelain` empty). Its
`HEAD` is `3d1edb6`; the only path that differs from the reviewed revision `262d323` is the excluded
host folder, so every file below is as it was at `262d323`. Statements here are facts read from code
and manifests. They are not findings; judging them is the boundary units' work.

## Projects and packages

| Unit | Kind | Target | Packable | In `.slnx` | Manifest |
|------|------|--------|----------|------------|----------|
| `timewarp-heroicons` | Razor class library | net11.0 | yes, version `2.2.0.1-beta.5` | yes | `source/timewarp-heroicons/timewarp-heroicons.csproj:4`; `source/Directory.Build.props:5,18` |
| `sample-app` | Blazor WebAssembly app | net11.0 | no | yes | `tests/sample-app/sample-app.csproj:4,9` |
| `transform` | console app (SVG to Razor) | net11.0 | no | yes | `tools/transform/transform.csproj:5,8` |
| `dev` CLI | runfile, AOT to `bin/dev` | SDK default | n/a | no | `tools/dev-cli/dev.cs:1`; `tools/dev-cli/Directory.Build.props` |
| `heroicons-version.extract-upstream` | Jaribu test runfile | SDK default | no | no | `tests/dev-cli/heroicons-version.extract-upstream.cs:1`; `tests/dev-cli/Directory.Build.props:6` |

- Solutions: `timewarp-heroicons.slnx` and `timewarp-heroicons.sln` list the same three projects. The
  dev CLI, tests, and update flow name only the `.slnx`. The `.sln` names `Source\timewarp-heroicons\`,
  `LICENSE`, and `README.md` (lines 8, 14, 15); the tracked paths are `source/`, `license`, `readme.md`.
- Central package management: `Directory.Packages.props` (13 pins). All pins are referenced.
- SDK: `global.json` 11.0.100, `latestFeature`. .NET local tools: `run-script`, `dotnet-cleanup`
  (`.config/dotnet-tools.json`, added 2022-10-25).
- No non-.NET manifests. No `#:project` or `#:package` lines; runfile references come from the
  `Directory.Build.props` beside them. No `InternalsVisibleTo`.

## Ownership

| Owner | Responsibility | Source |
|-------|----------------|--------|
| `HeroIconBase` | render handle and attribute capture for every icon | code (no Purpose or Design region) |
| `source/Directory.Build.props` | package version, metadata, pack location, Release-only packing | code and its comments, tasks 012, 013, 018 |
| `tools/transform` | SVG to `.razor`: size and kind to namespace, file name to component name, attribute splat | code (no Purpose or Design region) |
| `HeroiconsVersion` | package version to upstream version | Purpose and Design, task 013 |
| `UpdateIconsCommand` (4 partial files) | upstream check, regenerate, version and `releases.md` edit, PR | Purpose and Design in each file, tasks 005, 009, 013 |
| `WorkflowKeepaliveCommand` | re-enable the scheduled workflow | Purpose and Design, task 009 |
| `WorkflowCommand` | CI pipeline: PR/merge build and test, release pack and push | Purpose and Design, tasks 014, 018 |
| `BuildCommand`, `TestCommand`, `RunfileTests` | local build and test, runfile test loop | Purpose and Design |
| `VerifySamplesCommand` | prints success; its Design region says "Stub command" | Design, `verify-samples-command.cs:5` |
| `.github/workflows/workflow.yml` | thin trigger, OIDC login, artifact upload | workflow |
| `.github/workflows/sync-icons.yml` | the only schedule (monthly): keepalive job and sync job | workflow |

## Public surface

- **NuGet `timewarp-heroicons`:** `TimeWarp.HeroIcons.HeroIconBase` (public, non-abstract, partial,
  implements `IComponent`; public `Attributes`, constructor, `SetParametersAsync`; protected virtual
  `BuildRenderTree`), plus 1288 public generated components:

  | Folder | Namespace | Components |
  |--------|-----------|------------|
  | `16/solid` | `TimeWarp.HeroIcons.Micro.Solid` | 316 |
  | `20/solid` | `TimeWarp.HeroIcons.Mini.Solid` | 324 |
  | `24/solid` | `TimeWarp.HeroIcons.Solid` | 324 |
  | `24/outline` | `TimeWarp.HeroIcons.Outline` | 324 |

  The 16 px set lacks eight names the other sets have: `ArrowLeftOnRectangle`,
  `ArrowRightOnRectangle`, `ArrowSmall{Down,Left,Right,Up}`, `MinusSmall`, `PlusSmall`. Whether
  upstream omits them too was not checked.
- **Packed files:** `assets/logo.png` and `$(RepositoryRoot)README.md`
  (`source/Directory.Build.props:28,31-32`). The tracked file is `readme.md`; no `README.md` is tracked.
- **Dev CLI routes defined here:** `build`, `test`, `update-icons`, `verify-samples`, `workflow`,
  `workflow-keepalive`. `bin/dev --help` (local AOT build, 2026-12-23, not in the snapshot) also lists
  `audit`, `check-version`, `clean`, `doctor`, `release`, `self-install`, `benchmark list`, and
  `benchmark run`. No file here defines those; `TimeWarp.Nuru.DevCli` is their presumed source
  (unverified).
- No HTTP endpoints and no consumer-instantiated templates.

## Templates and generated output

- Generator: `tools/transform/Program.cs` with `template.scriban`. `update-icons` deletes the `16`,
  `20`, and `24` trees, then runs it (`update-icons-regenerate.cs:48-63`).
- Emitted output is committed. By command over all 1288 files: each has one `@namespace` matching its
  folder, `@inherits HeroIconBase`, and `@attributes=Attributes` as the last root `<svg>` attribute.
  Each folder has exactly one root `<svg>` shape. Last regenerated in `d73fd5f` (heroicons 2.2.0).
- No analyzers or source generators are authored here. Consumed: BannedApiAnalyzers and
  `TimeWarp.SourceGenerators` (`Directory.Build.props:5,8`), and Nuru's generator in the dev CLI.

## Tests

| Production area | Test | Notes |
|-----------------|------|-------|
| `HeroiconsVersion.ExtractUpstream` | 6 Jaribu cases in `tests/dev-cli/` | compiles the service file directly |
| `HeroIconBase` and components | none automated | `sample-app` compiles against `AcademicCapIcon` in three of the four namespaces (not `Micro`) |
| `tools/transform` | none | its output compiles in the `.slnx` build |
| `update-icons`, `workflow`, `workflow-keepalive`, `build`, `test` | none | no test references them |

`dotnet test` runs on the `.slnx`, which holds no test project (`runfile-tests.cs:5-8` says so for the
dev CLI); the Jaribu runfile runs after it.

## Enforcement in place

- Commit and push: `.githooks/` dispatches to `ganda hook`; pre-commit and pre-push fail closed.
- CI: `workflow.yml` on push to `master` (path-filtered), every pull request, and release.
- `.editorconfig` turns off TWA0023, TWA0053, and TWA0054 until open task 020.
- `ganda repo audit --list-checks` (2026-12-23) lists no dependency-direction or cycle check.

Status: complete

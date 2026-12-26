# Architecture: observed and intended

Frozen with the inventory checkpoint. The proposed diagram belongs to `proposed-architecture.md`.

## Observed

Solid arrows are compile references. Dotted arrows are run-time or file edges, shown because the
sync flow depends on them; they are not part of the reference edge set.

```mermaid
flowchart LR
  subgraph repo[timewarp-heroicons]
    lib[timewarp-heroicons library]
    sample[sample-app]
    transform[transform]
    dev[dev CLI runfile]
    tests[tests/dev-cli runfile]
    ver[heroicons-version.cs]
  end
  subgraph org[TimeWarp packages]
    amuru[TimeWarp.Amuru]
    amurutools[TimeWarp.Amuru.Tools]
    nuru[TimeWarp.Nuru]
    devcli[TimeWarp.Nuru.DevCli]
    jaribu[TimeWarp.Jaribu]
    build[TimeWarp.Build.Tasks]
    gens[TimeWarp.SourceGenerators]
  end
  web[Microsoft.AspNetCore.Components.Web]

  sample -->|E1| lib
  lib -->|E2| web
  dev -->|E3| amuru
  dev -->|E4| amurutools
  dev -->|E5| nuru
  dev -->|E6| devcli
  tests -->|E7| jaribu
  tests -->|E8 compiles| ver
  dev -->|E9 compiles| ver
  repo -->|E10 private| build
  repo -->|E11 private| gens
  dev -.->|R1 dotnet run| transform
  transform -.->|R2 writes razor| lib
  dev -.->|R3 dotnet run| tests
```

| Edge | From | To | Evidence |
|------|------|----|----------|
| E1 | `sample-app` | `timewarp-heroicons` | `tests/sample-app/sample-app.csproj:18` |
| E2 | `timewarp-heroicons` | `Microsoft.AspNetCore.Components.Web` | `source/timewarp-heroicons/timewarp-heroicons.csproj:16` |
| E3 | dev CLI | `TimeWarp.Amuru` | `tools/dev-cli/Directory.Build.props:25` |
| E4 | dev CLI | `TimeWarp.Amuru.Tools` | `tools/dev-cli/Directory.Build.props:26` |
| E5 | dev CLI | `TimeWarp.Nuru` | `tools/dev-cli/Directory.Build.props:27` |
| E6 | dev CLI | `TimeWarp.Nuru.DevCli` | `tools/dev-cli/Directory.Build.props:28` |
| E7 | `tests/dev-cli` | `TimeWarp.Jaribu` | `tests/dev-cli/Directory.Build.props:15` |
| E8 | `tests/dev-cli` | `heroicons-version.cs` (linked source) | `tests/dev-cli/Directory.Build.props:11` |
| E9 | dev CLI | `heroicons-version.cs` (glob) | `tools/dev-cli/Directory.Build.props:20` |
| E10 | every project and runfile | `TimeWarp.Build.Tasks` (`PrivateAssets="all"`) | `Directory.Build.props:8`; imported at `source/Directory.Build.props:3`, `tools/dev-cli/Directory.Build.props:2`, `tests/dev-cli/Directory.Build.props:3` |
| E11 | every project and runfile | `TimeWarp.SourceGenerators` (`PrivateAssets="all"`) | same as E10 |
| R1 | dev CLI | `transform` | `tools/dev-cli/endpoints/update-icons-regenerate.cs:37,58-63` |
| R2 | `transform` | library `16`, `20`, `24` trees | `update-icons-regenerate.cs:36,60`; `tools/transform/Program.cs:42-43` |
| R3 | dev CLI | `tests/dev-cli` runfiles | `tools/dev-cli/services/runfile-tests.cs:20-30` |

Left off as third-party with no public signature here: Scriban (`transform.csproj:12`), Shouldly
(`tests/dev-cli/Directory.Build.props:16`), the WebAssembly host packages (`sample-app.csproj:13-14`),
BannedApiAnalyzers (`Directory.Build.props:5`).

`tools/dev-cli/global-usings.cs:20,22` imports `TimeWarp.Mediator` and `TimeWarp.Terminal`. Neither
has its own `PackageReference` or pin, so both arrive through another package. Which one was not
resolved here.

### Structure checks on this edge set

- **Cycles:** none among E1 to E11. R1, R2, and R3 are run-time edges and close no reference cycle.
- **Transitive leaks:** none found. `HeroIconBase` exposes `IComponent`, `ParameterView`, and
  `RenderTreeBuilder` (`HeroIconBase.cs:6,24,31`) from `Microsoft.AspNetCore.Components`, a dependency
  of E2. E2 sets no `PrivateAssets`, so it flows to consumers.

## Intended

From intent sources only (enforced checks, then Purpose and Design regions).

| # | Constraint | Intent source | Machine check today |
|---|------------|---------------|---------------------|
| I1 | `update-icons` never pushes to the base branch and never publishes to NuGet | Design, `update-icons-command.cs:30-31`; `update-icons-pull-request.cs:5` | none (proposed) |
| I2 | Publishing happens only from the `release` event | Design, `workflow-command.cs:10-11` | none for the rule; `workflow.yml:66,82-83` implements it |
| I3 | The release tag equals the props `<Version>` or its NuGet identity | Design, `workflow-command.cs:12-14` | existing, at run time: `VerifyReleaseTag`, `workflow-command.cs:111-140` |
| I4 | The first three version parts equal the upstream release; a TimeWarp revision is a fourth part | Design, `heroicons-version.cs:5-11`; `update-icons-command.cs:5-17` | partial: 6 tests cover the parse, nothing checks a hand-edited `<Version>` against the icons |
| I5 | `heroicons-version.cs` stays pure and dependency-free so the tests can compile it alone (constrains E8) | Design, `heroicons-version.cs:12` | existing: the `tests/dev-cli` compile breaks when it needs a dev CLI type |
| I6 | Every non-release pipeline run asks the shared `PullRequestBuildClassifier` first (uses E6) | Design, `workflow-command.cs:15-20` | existing: audit check `dev-workflow-classifier` |
| I7 | Version and `releases.md` edits are idempotent on a re-run | Design, `update-icons-regenerate.cs:5-6` | none (proposed) |
| I8 | Package versions are managed centrally | audit check `cpm-consistency` | existing |
| I9 | Every project references `TimeWarp.Build.Tasks`, `TimeWarp.SourceGenerators`, and BannedApiAnalyzers (E10, E11) | audit checks `assembly-metadata`, `global-usings-analyzer`, `banned-api-analyzers` | existing |

"Existing" means the check is listed by `ganda repo audit --list-checks` or is visible in the code.
No audit, build, or test was run for this review.

### Evidence gaps

| # | Question | Sources checked | Where the rule would live |
|---|----------|-----------------|---------------------------|
| G1 | May the library reference anything beyond ASP.NET Components, for example an org package? | audit check list, `HeroIconBase.cs`, the csproj, `ganda why` on both (no direction rule in what it printed) | a Design region on `HeroIconBase.cs`, or a package-edge test |
| G2 | Is `transform` meant to be a separate project run as a process (R1), or part of the dev CLI? | `Program.cs` has no region; `ganda why` names no task; the Design in `update-icons-regenerate.cs` does not say | a Design region in `tools/transform/Program.cs` |
| G3 | Is hand-editing an emitted `.razor` file allowed? | no generated-file marker in `template.scriban` or the emitted files; no region says | the template, or a regenerate-and-diff check |

The packing comments in `source/Directory.Build.props:6-13` explain why packing is Release-only. They
are plain MSBuild comments, not a Design region; the reasoning traces to task 018.

### Observed against intended

- Forbidden edges: none. No intent source forbids any observed edge.
- Cycles: none. Transitive leaks: none found.
- Documentation comparison: left to `repo-config-docs`, which reads the documents last.

Status: complete

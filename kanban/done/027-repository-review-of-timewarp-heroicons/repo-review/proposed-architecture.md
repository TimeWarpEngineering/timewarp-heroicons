# Proposed architecture

- Written by: claude-opus-5-6 / e5386f8c-18fe-478b-8bfe-c9954814121e, 2026-12-26
- Compare with **Observed** in `architecture.md`. It uses the same edge names, and new edges start at E12.
- This is a proposal, drawn with the default answers in `recommendations.md`. Only changes that a finding supports
  are shown.

Solid arrows are compile references. Dotted arrows are run-time or file edges.

```mermaid
flowchart LR
  subgraph repo[timewarp-heroicons]
    lib[timewarp-heroicons library]
    sample[sample-app]
    dev[dev CLI runfile]
    tests[tests/dev-cli runfiles]
    render[render test runfile, new]
    ver[heroicons-version.cs]
    icons[icon transform and icon-set table, new]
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
  comp[Microsoft.AspNetCore.Components]
  web[Microsoft.AspNetCore.Components.Web]

  sample -->|E1| lib
  lib -->|E2 changed| comp
  dev -->|E3| amuru
  dev -->|E4| amurutools
  dev -->|E5| nuru
  dev -->|E6| devcli
  tests -->|E7| jaribu
  tests -->|E8 compiles| ver
  dev -->|E9 compiles| ver
  repo -->|E10 private| build
  repo -->|E11 private| gens
  dev -->|E12 compiles| icons
  tests -->|E13 compiles| icons
  render -->|E14 compiles| icons
  render -->|E15| lib
  render -->|E16| jaribu
  render -->|E17 HtmlRenderer| web
  dev -.->|R2 changed, writes razor| lib
  dev -.->|R3 dotnet run| tests
  dev -.->|R4 dotnet run| render
```

## What changes

| Edge or part | Change | Task | Finding |
|--------------|--------|------|---------|
| E2 | the library references `Components`, not `Components.Web`; depends on the build check in T8 | T8 | RR-library-04 |
| `tools/transform`, R1, Scriban | removed | T6 | RR-generator-01 |
| E12, E13 | the transform and the icon-set table become one source file that the dev CLI and its tests compile | T6 | RR-generator-01, RR-generator-02 |
| R2 | the dev CLI writes the icons itself, after computing all of them | T6 | RR-generator-01 |
| E14 to E17, R4 | a render test for the four icon sets | T7 | RR-library-02 |
| `timewarp-heroicons.sln` | removed; one solution file is left | T3 | RR-pipeline-01 |

E6 stays one edge but carries more: the shared mode detection and version reading replace the local copies
(T3, T5, RR-icon-sync-02).

If the owner gives a reason for the separate transform project, `tools/transform` and R1 stay, and only Scriban
and the template go.

## Rules and checks

| Rule | Before | After | Task |
|------|--------|-------|------|
| I3: the release tag equals `<Version>` | local check at run time | shared `TagAssertion` at run time | T5 |
| I7: edits are idempotent on a re-run | no check | the `releases.md` half is gone; T10 runs the sync twice | T4, T10 |
| G1: what the library may reference | not written | Design region on `HeroIconBase.cs` | T8 |
| G2: why the transform is separate | not written | no longer applies | T6 |
| G3: hand edits to generated icons | not written | Design region on the transform: not allowed | T6 |
| Only the four known icon sets exist | not checked | an error in the transform, with tests | T6 |
| Attributes reach the root `<svg>` | not checked | render test | T7 |
| The library is safe to trim | not checked | trim analyzer, turned on by `IsTrimmable` | T8 |
| A published package has passed the tests | guarded in `dev release` only | release mode runs them too | T3 |

The other rules in `architecture.md` (I1, I2, I4 to I6, I8, I9) do not change.

## Structure

By reading, the proposed edges form no reference cycle and no transitive leak. `HeroIconBase` exposes only types from
`Microsoft.AspNetCore.Components`, which E2 then references directly. `Components.Web` is used only by a test.

Status: complete

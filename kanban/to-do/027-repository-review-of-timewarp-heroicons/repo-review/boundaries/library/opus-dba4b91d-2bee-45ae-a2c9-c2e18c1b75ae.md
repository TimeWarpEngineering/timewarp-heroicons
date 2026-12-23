# Boundary review: `library`

- Reviewer: claude-opus-5-6 / dba4b91d-2bee-45ae-a2c9-c2e18c1b75ae, 2026-12-23
- Independence: first reviewer on this boundary. The inventory was also written by claude-opus-5-6, in another session.
- Read: source checkout `master`. Outside the excluded host folder it is identical to `262d323`.
- Also inspected, read-only: the published `timewarp-heroicons` 2.2.0.1-beta.5 package from nuget.org
  (contents, nuspec, assembly metadata), the release run log 51206688430, and the installed .NET SDK
  11.0.101 props. No build, test, publish, or audit was run in this repository.

## Findings, ranked

### RR-library-05

**Violation.** The sample app imports a stylesheet that does not exist.

- **Location:** `tests/sample-app/wwwroot/css/app.css:1`
- **Trigger (produced):** open the sample app. `app.css` imports
  `open-iconic/font/css/open-iconic-bootstrap.min.css`; no `open-iconic` path is tracked, and
  `wwwroot/` holds only `css/app.css`, `favicon.ico`, `icon-192.png`, and `index.html`.
- **Impact:** small. The import cannot resolve on any load. No markup uses an open-iconic class, so
  the icons still show.
- **Same root cause, project-template leftovers:** `tests/sample-app/shared/MainLayout.razor.css`
  styles `.sidebar`, `.top-row`, and `article`, none of which `MainLayout.razor:4-8` renders, and
  nothing references `wwwroot/icon-192.png`.
- **Fix:** delete the import line, the unused rules, and `icon-192.png`.
- **Recurrence:** none worth building for one sample app.

### RR-library-01

**Opportunity.** The library is not marked trimmable, so a Blazor WebAssembly app that uses one icon
ships all 1288.

- **Location:** `source/timewarp-heroicons/timewarp-heroicons.csproj:3-9`
- **Trigger (produced):** publish a Blazor WebAssembly app that references the package. The Blazor
  WebAssembly SDK defaults `TrimMode` to `partial`
  (`Microsoft.NET.Sdk.BlazorWebAssembly.Current.props:23`, SDK 11.0.101), which trims only assemblies
  that opt in. This library does not opt in: no project or props file here sets `IsTrimmable` or
  `IsAotCompatible`, and the published assembly has no `IsTrimmable` metadata.
- **Consumer today:** `timewarp-state`
  `tests/test-app/test-app-client/components/NavMenu.razor:21` uses one icon, the only use in that
  repository. It pins 2.2.0 and no project or props file there sets `TrimMode`.
- **Impact (evidence):** the published `timewarp-heroicons.dll` is 1,341,952 bytes, 135,427 after
  brotli level 11. That is the cost carried whatever number of icons is used.
- **Impact (hypothesis):** trimming would remove nearly all of it when few icons are used.
  Measurement: publish `sample-app` before and after the change and compare the size of the
  `timewarp-heroicons` file under `_framework`.
- **Fix:** set `<IsTrimmable>true</IsTrimmable>` in the library project. `IsAotCompatible` also
  implies it (`Microsoft.NET.Publish.targets:24`). Either turns on the trim analyzer for the library,
  so the next build reports any unsafe code in `HeroIconBase`. An app that picks icons by reflection
  or by type name would then have to root them itself.
- **Recurrence:** the trim analyzer, plus a publish-size check on `sample-app`, which already sets
  `PublishTrimmed` (`tests/sample-app/sample-app.csproj:5`) but is never published by `dev build`,
  `dev test`, or CI.

### RR-library-02

**Opportunity.** Nothing tests what an icon renders.

- **Location:** `source/timewarp-heroicons/HeroIconBase.cs:24-29`; `tests/sample-app/pages/Index.razor:7-33`
- **Question it leaves open:** `HeroIconBase` implements `IComponent` by hand, and every icon relies on
  two behaviors: unmatched attributes reach the root `<svg>`, and a caller's attribute wins over the
  default because `@attributes` comes last. The only in-repo consumer is `sample-app`, which is
  compiled and never rendered by a check.
- **Trigger (produced):** `update-icons` rewrites all 1288 files on each upstream release. A template
  or base-class change that still compiles but drops or reorders the splat passes every gate.
- **Impact:** a rendering regression would reach the package unnoticed. None was found today.
- **Also:** `sample-app` shows three of the four namespaces. `Micro.Solid` is absent, and the
  `Mini.Solid` `w-10` line is repeated in each section (`Index.razor:7,11`, `17,21`, `27,31`).
- **Fix:** one Jaribu runfile that renders one icon per namespace with `HtmlRenderer` and asserts that
  `class` arrives and that a caller's `aria-hidden` replaces the default. In the sample, change the
  repeated `Mini` line to `Micro`.
- **Recurrence:** that test.

### RR-library-04

**Opportunity.** The `Microsoft.AspNetCore.Components.Web` dependency is unused, and `_Imports.razor`
looks deletable.

- **Location:** `source/timewarp-heroicons/timewarp-heroicons.csproj:16`; `source/timewarp-heroicons/_Imports.razor:1-2`
- **Evidence:** the published assembly references only `System.Runtime`, `System.Collections`, and
  `Microsoft.AspNetCore.Components`. No emitted icon uses an event handler or `@bind`. The nuspec
  still makes every consumer depend on `Microsoft.AspNetCore.Components.Web` 11.0.1 or later.
- **`_Imports.razor`:** its first line imports the unused namespace. Its second imports
  `TimeWarp.HeroIcons`, which every icon namespace already sits under, so C# finds `HeroIconBase`
  without it. The file also compiles to a public type, `timewarp_heroicons._Imports`, in the shipped
  API. That namespace comes from `RootNamespace` (`timewarp-heroicons.csproj:7`), and `_Imports` is
  the only type in it.
- **Impact:** a wider dependency than the code needs and one meaningless public type. Practical cost
  is low, because Blazor web apps reference `Components.Web` anyway.
- **Fix:** reference `Microsoft.AspNetCore.Components` instead, delete `_Imports.razor`, and set
  `RootNamespace` to `TimeWarp.HeroIcons`. Hypothesis until built: that the Razor compiler needs
  nothing else from either. One build of the library settles it.
- **Recurrence:** none proposed. The edge rule itself is evidence gap G1 in `architecture.md`.

### RR-library-03

**Opportunity.** `HeroIconBase` allows a use that does nothing and allocates a dictionary per icon.

- **Location:** `source/timewarp-heroicons/HeroIconBase.cs:6,12,14-20,31`
- **Evidence:**
  - The class is public and concrete with an empty virtual `BuildRenderTree`, so `<HeroIconBase />`
    compiles and renders nothing. Every use in this repository is as a base class.
  - `partial` has no second part.
  - Line 12 allocates a `Dictionary` for every icon instance. It is replaced as soon as a caller
    passes any attribute, which every sample use does.
  - The file has no Purpose or Design region. The release build reports TWA0004 for it, and why it
    implements `IComponent` instead of deriving from `ComponentBase` is recorded only in commit
    `7fbaa3a` (GitHub issue 2). This is also where evidence gap G1 would be answered.
- **Trigger (produced):** each icon instance for the allocation, each build for the warning. No
  consumer that renders `HeroIconBase` directly was found.
- **Impact:** small. The allocation is evidence; that it matters in an app is a hypothesis, settled by
  an allocation profile of a page with many icons.
- **Fix:** make the class `abstract`, make `BuildRenderTree` abstract, drop `partial`, make
  `Attributes` nullable with no initializer, and add the Purpose and Design regions.
- **Recurrence:** `abstract` makes the empty use a compile error. TWA0004 already covers the region.

## Checked, no finding

- **`README.md` casing.** `source/Directory.Build.props:28,32` name `README.md` and the tracked file is
  `readme.md`, so a failed pack on Linux was suspected. It does not fail: the Linux release run packed
  it, and the published package holds `README.md` at 8394 bytes, the size of `readme.md`.
- **Pack contents.** One `net11.0` library, logo, readme, MIT expression, and repository commit. The
  single `net11.0` target is a recorded decision (task 012).
- **Release-only packing.** `source/Directory.Build.props:14-16` matches its stated reason (task 018).
- **Attribute override.** The `@attributes` splat is last on the root `<svg>`, so a caller's value
  wins. Read in one file; the inventory checked the position by command across all 1288.
- **Version.** `2.2.0.1-beta.5` equals the latest release tag. No unreleased product change was seen.
- **Sample trim warnings.** The sample's IL2110/IL2111 warnings are in Razor-generated `App` code and
  are recorded as pre-existing in earlier tasks. They do not name the library.

## Coverage

| Area | Status | Reason |
|------|--------|--------|
| `HeroIconBase.cs`, `_Imports.razor`, `timewarp-heroicons.csproj`, `source/Directory.Build.props` | examined | read in full |
| `tests/sample-app/**` text files | examined | read in full |
| `tests/sample-app/wwwroot/favicon.ico`, `icon-192.png` | sampled | size and references only |
| Trimmed publish size, runtime rendering | unverified | needs a publish or a run, which this review does not do |

Status: complete

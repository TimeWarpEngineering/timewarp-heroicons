# Tighten the icon library

## Description

The library cannot be trimmed, depends on more than it uses, and creates a dictionary for every icon.

## Depends on

- 034

## Decisions

- The beta line stays open. No stable release now.

## Checklist

- [ ] **RR-library-01:** Library not trimmable; WebAssembly apps ship all 1288 icons.
- [ ] **RR-library-03:** HeroIconBase is concrete, allocates per icon, has no Purpose or Design region.
- [ ] **RR-library-04:** Unused Components.Web dependency; _Imports.razor deletable and public.

## What to do

- Make `HeroIconBase` and its `BuildRenderTree` abstract. Drop `partial`, and make `Attributes` nullable with no
  initial dictionary.
- Add Purpose and Design regions: why the class implements `IComponent` directly (commit `7fbaa3a`), and that the
  library references only ASP.NET Components. That answers evidence gap G1 in `architecture.md`.
- Set `IsTrimmable`.
- Reference `Microsoft.AspNetCore.Components` instead of `Components.Web`, and try deleting `_Imports.razor`.
  Change `readme.md:51` with it. The disposition replaces the pin in `Directory.Packages.props:7`; keep the
  `Components.Web` pin beside the new one if the test in task 034 needs it for `HtmlRenderer`.
- **Settle first:** that the icons compile without `_Imports.razor`, and that the public
  `timewarp_heroicons._Imports` type then disappears. One build and a list of public types show both. If the
  icons do not compile, keep the file.
- **Done when:** the task 034 test passes, and `## Results` gives the size of the library in a published sample before
  and after `IsTrimmable`. The saving is a hypothesis until then.
- This changes the public API, so it belongs in a beta.

## Findings

### RR-library-01

- **Where:** `source/timewarp-heroicons/timewarp-heroicons.csproj:3-9`
- **Fix:** set `<IsTrimmable>true</IsTrimmable>` in the library project. `IsAotCompatible` also
  implies it (`Microsoft.NET.Publish.targets:24`). Either turns on the trim analyzer for the library,
  so the next build reports any unsafe code in `HeroIconBase`. An app that picks icons by reflection
  or by type name would then have to root them itself.

### RR-library-03

- **Where:** `source/timewarp-heroicons/HeroIconBase.cs:6,12,14-20,31`
- **Fix:** make the class `abstract`, make `BuildRenderTree` abstract, drop `partial`, make
  `Attributes` nullable with no initializer, and add the Purpose and Design regions.

### RR-library-04

- **Where:** `source/timewarp-heroicons/timewarp-heroicons.csproj:7,16`; `source/timewarp-heroicons/_Imports.razor:1-2`; `Directory.Packages.props:7`
- **Fix:** replace `Components.Web` with `Microsoft.AspNetCore.Components` in the project and in
  `Directory.Packages.props:7`. In the same change, try deleting `_Imports.razor`. Then build the library
  and list its public types. `readme.md:51` names the old dependency and changes with it.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 262d323df.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file every recommendation of this review. The package is hardly used, so none of them is urgent. This card is recommendation T8 of the repository review in task 027. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

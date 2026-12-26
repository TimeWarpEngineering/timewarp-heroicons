# Test what an icon renders and clean up the sample app

## Description

No test checks what an icon renders, and the sample app imports a stylesheet that does not exist.

## Depends on

- 033

## Checklist

- [ ] **RR-library-02:** No test covers what an icon renders; sample omits Micro.
- [ ] **RR-library-05:** Sample app imports a missing stylesheet; template leftovers.

## What to do

- Add a Jaribu runfile that renders one icon from each of the four namespaces with `HtmlRenderer`. Assert that
  `class` reaches the root `<svg>` and that a caller's `aria-hidden` replaces the default. Take the namespaces
  from the table in task 033.
- Put it in its own folder, because every file in `tests/dev-cli/` also compiles the version code.
  `RunfileTests` runs only that folder today, so name the new one there, and make a missing folder an error.
- In the sample, change the repeated `Mini` line to `Micro`. Delete the stylesheet import, the unused rules in
  `MainLayout.razor.css`, and `icon-192.png`.
- **Done when:** the test fails if `@attributes` is removed from one icon.

## Findings

### RR-library-02

- **Where:** `source/timewarp-heroicons/HeroIconBase.cs:24-29`; `tests/sample-app/pages/Index.razor:7-33`
- **Fix:** one Jaribu runfile that renders one icon per namespace with `HtmlRenderer` and asserts that
  `class` arrives and that a caller's `aria-hidden` replaces the default. In the sample, change the
  repeated `Mini` line to `Micro`.

### RR-library-05

- **Where:** `tests/sample-app/wwwroot/css/app.css:1`
- **Fix:** delete the import line, the unused rules, and `icon-192.png`.

## Constraints

- Check that each place still looks as described before changing it. The review read snapshot 262d323df.
- Change only what this card names. Stop before a release.

## Session

- Created: 7ef948fc-fb79-4fad-a956-513f8ad91c1d (2026-12-26), from CodeAlta session 01a2a7af-473b-7716-8c09-1d6a65247058

## Notes

Steven asked on 2026-12-26 to file every recommendation of this review. The package is hardly used, so none of them is urgent. This card is recommendation T7 of the repository review in task 027. The evidence is in `repo-review/boundaries/` there, and the final wording in `repo-review/disposition.md`.

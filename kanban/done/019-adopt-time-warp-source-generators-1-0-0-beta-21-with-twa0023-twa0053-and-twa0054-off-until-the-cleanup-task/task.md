# Adopt TimeWarp.SourceGenerators 1.0.0-beta.21 with TWA0023, TWA0053 and TWA0054 off until the cleanup task

## Description

This repo pins `TimeWarp.SourceGenerators` 1.0.0-beta.17. 1.0.0-beta.21 is on nuget.org, so
`ganda repo audit` fails `package-pin-currency` on every branch and nothing here can merge
through a wave.

1.0.0-beta.21 turns three rules on by default that beta.17 left off:

| Rule | What it reports |
|------|-----------------|
| TWA0023 | identifiers that do not end with their type stem |
| TWA0053 | comments outside a Purpose, Design, or Open Questions region |
| TWA0054 | dated text in regions |

Where it bit: release-pending wave `20261206T211935Z-5dd746` parked timewarp-mediator 048 at
audit on 2026-12-06. The bump failed the build at about 140 places, and that park blocked
contracts, state, nuru and architecture.

Decision (Steven, 2026-12-07): "follow the nuru route with dedicated cleanup task for all repos
in the wave". The nuru route is in timewarp-nuru `.editorconfig`: take the bump, switch the
three rules off, name the task that removes the lines.

Do this:

1. Bump `TimeWarp.SourceGenerators` to 1.0.0-beta.21, or the latest on nuget.org if newer.
2. In `.editorconfig`, add this block. Task 020 is the cleanup task in this repo.

```
# TimeWarp.SourceGenerators 1.0.0-beta.21 turned TWA0023, TWA0053 and TWA0054 on by default
# (beta.17 left them off). Off here until task 020 fixes the repo and removes these three lines.
dotnet_diagnostic.TWA0023.severity = none # task 020 removes: type-stem identifiers
dotnet_diagnostic.TWA0053.severity = none # task 020 removes: comments outside context regions
dotnet_diagnostic.TWA0054.severity = none # task 020 removes: dated text in regions
```

3. If `.editorconfig` already sets one of these severities, keep one line per rule in the block
   above and delete the older line.
4. Do not fix the findings here. That is task 020.

The `.editorconfig` change is the approved exception for this task. It is not an audit
downgrade to argue about.

## Goal (implementer restatement)

Move the repo's `TimeWarp.SourceGenerators` pin from 1.0.0-beta.17 to the newest release on
nuget.org (1.0.0-beta.21) so `package-pin-currency` stops failing the audit. Because beta.21
turns TWA0023, TWA0053 and TWA0054 on, switch those three off in `.editorconfig` with the
exact block the task gives, each line naming task 020 as the cleanup. No source fixes for those
rules here. Other stale TimeWarp pins may ride along when they build clean.

Acceptance: the pin is beta.21 or later; `.editorconfig` carries the three `none` lines naming
task 020 (and no older duplicate line for those rules); `./bin/dev build` passes with no source
changes for the three rules; the covering tests pass; the host audit shows
`package-pin-currency` green.

## Checklist

- [x] `TimeWarp.SourceGenerators` is pinned at 1.0.0-beta.21 or later
- [x] `.editorconfig` has the three `none` lines, each naming task 020
- [x] `./bin/dev build` and the tests pass with no source changes for these three rules
- [ ] `ganda repo audit` passes, with `package-pin-currency` green

## Session

- Created: 0419ac41-8a5e-4219-b5dc-413ae12783ef (2026-12-07), filed from the jenzi session for Steven after the release-pending wave parked
- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session c627368c-ad74-41f3-9f7a-0e98ec627edb, max-turns 500, Done — 2026-12-07T06:14:30Z
- Review oracle: round 1 by general (grok, model grok-4.7), GANDA_SESSION 2753106, GROK_SESSION_ID 5eac1f78-1af8-450e-b977-14331940f227, effort 1, turn cap 80, 2026-12-07. Open finding M1 in review/round-1/merged.md. Disposition not written.
- Review oracle: review by reviewer-grok (grok, vendor xai, model grok-4.7, response model grok-4.7), session 5eac1f78-1af8-450e-b977-14331940f227, max-turns 80, artifacts general.md, merged.md — 2026-12-07T06:18:53Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 97f8c2b8-b49a-4b13-b26c-4e7beed30194, max-turns 500, Done — 2026-12-07T06:19:45Z
- Review oracle: round 2 by general (grok, model grok-4.7), GANDA_SESSION 2753106, GROK_SESSION_ID 2488dbbe-9ba3-4b78-bfe4-0b89b7866c23, effort 1, turn cap 80 (cursor uncapped), 2026-12-07. M1 fixed. Disposition clean.

## Review

- Round 1: Blocked — open M1
- Fix pass for round 1: M1 fixed — baseline entries added for TWA0023, TWA0053, TWA0054 under `.editorconfig`
- Round 2: Done
## Notes

Other stale pins the audit names can be bumped in the same change when they build clean.

Review round 2: `review/round-2/merged.md` (M1 fixed, 0 open). `review/disposition.md`. `review/review-framework.md`.

## Results

Bumps `TimeWarp.SourceGenerators` from 1.0.0-beta.17 to 1.0.0-beta.21 (latest on nuget.org) so
`package-pin-currency` passes. beta.21 turns TWA0023, TWA0053 and TWA0054 on by default, so
`.editorconfig` (`[*.cs]` section) now switches those three off with the agreed block; each line
names task 020, which fixes the findings and removes the lines. `.editorconfig` had no earlier
severity line for these rules. The other stale TimeWarp pins ride along because they build clean:
`TimeWarp.Amuru` and `TimeWarp.Amuru.Tools` 3.0.0-beta.11 → beta.12, `TimeWarp.Jaribu`
1.0.0-beta.18 → beta.20, `TimeWarp.Nuru` and `TimeWarp.Nuru.DevCli` 4.0.0-beta.18 → beta.20.
No source files changed. `.timewarp/suppression-baseline.json` records the three new
`.editorconfig` opt-outs (`TWA0023`, `TWA0053`, `TWA0054`, count 1 each) so the
`analyzer-suppressions` audit check accepts them; task 020 removes them with the lines.

Gates:

- `./bin/dev build` — passed, 0 errors; restored `TimeWarp.SourceGenerators/1.0.0-beta.21`; no TWA0023/TWA0053/TWA0054 diagnostics in the output.
- `dotnet run --file tests/dev-cli/heroicons-version.extract-upstream.cs` — passed, 6/6 (this repo's `dev test` takes no file arguments).
- `dotnet run --file tools/dev-cli/dev.cs -- --capabilities` — compiled and ran on Nuru 4.0.0-beta.20, exit 0.
- Fix pass (review round 1 M1): `./bin/dev build` — passed, 0 errors. Baseline JSON parses. No test file covers the baseline; the host audit runs `analyzer-suppressions`.
- `./bin/dev deps check` — not available in this repo's dev CLI.
- `ganda repo audit` — left to the host audit step.

### Review

Rounds: 2. Roster: general. Effort: 1. Round 1 raised one bug (M1, open). The fix pass closed it. Round 2 carried M1 as fixed and raised nothing new. Final counts: bug 0 open / 1 fixed / 0 wontfix; suggestion 0; nit 0. Disposition: clean. No wontfix and no escalation. Paths: `review/review-framework.md`, `review/round-2/merged.md`, `review/disposition.md`.

### How to validate

Smoke: `./bin/dev build`, then `dotnet run --file tests/dev-cli/heroicons-version.extract-upstream.cs`,
then `ganda repo audit`.
Expect: the build succeeds with no TWA0023/TWA0053/TWA0054 diagnostics, the test file reports
6 passed, and the audit's `package-pin-currency` check is green.

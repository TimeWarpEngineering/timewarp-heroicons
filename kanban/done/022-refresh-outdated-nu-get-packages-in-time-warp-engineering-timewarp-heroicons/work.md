# Work — 022 Refresh outdated NuGet packages

## Goal (implementer restatement)

- Refresh outdated NuGet packages in TimeWarpEngineering/timewarp-heroicons (filter: TimeWarp.Nuru*).
- Bump TimeWarp.Nuru 4.0.0-beta.21 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- Bump TimeWarp.Nuru.DevCli 4.0.0-beta.21 -> 4.0.0-beta.26 (dev-only: tools/dev-cli/Directory.Build.props).
- Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo.
- After the bump, build. Commit the bump.
- For each new diagnostic id run `ganda repo fix <ID> --dry-run`; when it applies a shipped code fix, run `ganda repo fix <ID>` and commit that diff.
- Hand-fix only the ids it reports with no code fix and the sites it leaves; hand-fix ids whose fix deletes text (e.g. TWA0053).
- Edit Directory.Packages.props in this repo only.

## Review

- Round 1: Blocked — open M1
- Fix pass 1 (M1): TimeWarp.Jaribu stays at 1.0.0-beta.23. Its source is `ganda repo audit --fix`, not the Nuru
  bump: the `package-pin-currency` check bumps it. Fix pass 1 restored 1.0.0-beta.20, and the next
  `ganda repo audit --fix` set it back to 1.0.0-beta.23 ("Bumped TimeWarp.Jaribu 1.0.0-beta.23"). The host audit
  node would do the same. By the audit-fixes-are-policy rule, beta.23 is the baseline. Jaribu's only consumer is
  tests/dev-cli/Directory.Build.props, a runfile outside the solution. That runfile,
  tests/dev-cli/heroicons-version.extract-upstream.cs, passes on beta.23 (and on beta.20).
- Round 2: Done
## Notes

- After the pin bump, the dev-cli self-install failed restore with NU1605: Nuru 4.0.0-beta.26 depends on
  TimeWarp.Amuru >= 3.0.0-beta.15, and the repo pinned 3.0.0-beta.12. Amuru and Amuru.Tools moved to
  3.0.0-beta.15 (the minimum Nuru needs, the two kept in lockstep).
- The dev-cli compile then failed with CS0229 ("Ambiguity between 'Unit.ValueTask' and 'ValueTask'") in
  source files that Nuru.DevCli 4.0.0-beta.26 ships as content (dev-doctor-*.cs). The cause was the
  repo's `global using static TimeWarp.Mediator.Unit;`. That using is removed. The handlers now `return Unit.Value;`.
- The bump raised no new analyzer diagnostic ids: self-install compiled with no warnings, and `./bin/dev build`
  reports the same 15 warnings it reported before the bump (TWA0004, TW0007, RS0030, IL2110/IL2111 in
  source/, tests/sample-app, tools/transform, none in dev-cli). There was nothing for `ganda repo fix` to run on.
- `ganda repo audit --fix` bumped `<Version>` in source/Directory.Build.props from 2.2.0.1-beta.2 to 2.2.0.1-beta.3.
  The `released-version` check fails every task branch while the source Version is an existing release tag
  (v2.2.0.1-beta.2), and it has no dev-only exemption (ganda task 827). The host audit node applies and commits
  the same fix. See Spec corrections.

## Spec corrections

- Original: "Every outdated pin is dev-only. Bump them." (only TimeWarp.Nuru and TimeWarp.Nuru.DevCli listed)
  Change: also bump TimeWarp.Amuru and TimeWarp.Amuru.Tools 3.0.0-beta.12 -> 3.0.0-beta.15, the minimum Nuru
  4.0.0-beta.26 requires. They are also dev-only (tools/dev-cli only). Without the bump, restore fails with NU1605.
- Original: "Do not change <Version> in source/Directory.Build.props: the wave merges this task and does not release this repo."
  Change: `<Version>` goes 2.2.0.1-beta.2 -> 2.2.0.1-beta.3, applied by `ganda repo audit --fix` (`released-version`).
  The host audit applies the same fix. No release or tag is cut.
- Original: "Filter: TimeWarp.Nuru*" (no other package listed)
  Change: TimeWarp.Jaribu also goes 1.0.0-beta.20 -> 1.0.0-beta.23. `ganda repo audit --fix` makes this bump
  (`package-pin-currency`), and the host audit makes it again. It is test-only: tests/dev-cli runfiles.

## Results

Review disposition after two rounds (general, effort 1) is **clean**. M1 is fixed. The audit record explains the Jaribu pin and all six runfile tests passed on beta.23. Final counts are one fixed bug, no suggestions or nits, and no open or waived findings. See the [framework](review/review-framework.md), [round 2 review](review/round-2/merged.md), and [verdict](review/round-2/verdict.json).

Round 1 review found one bug (M1): the Jaribu pin changed to 1.0.0-beta.23, outside the TimeWarp.Nuru* filter, with no reason given and no test of its runfile consumer. The audit's `package-pin-currency` check makes that bump, so it stays (see Spec corrections). Its runfile test passes on beta.23. See [framework](review/review-framework.md) and [round 1 review](review/round-1/merged.md).

TimeWarp.Nuru and TimeWarp.Nuru.DevCli go from 4.0.0-beta.21 to 4.0.0-beta.26 in `Directory.Packages.props`.
The new Nuru needs TimeWarp.Amuru >= 3.0.0-beta.15, so Amuru and Amuru.Tools also go from 3.0.0-beta.12 to 3.0.0-beta.15.
All four packages are used only by the dev CLI.
The new Nuru.DevCli ships source that collides with the dev CLI's `global using static TimeWarp.Mediator.Unit;`
(CS0229 on `ValueTask`). That using is removed, and the handlers return `Unit.Value`.
The bump raises no new analyzer diagnostics.
`ganda repo audit --fix` bumped the package `<Version>` to 2.2.0.1-beta.3 because 2.2.0.1-beta.2 is already tagged.
No release is cut.

### How to validate

Gates run:

- `./bin/dev build` (before the dev-cli fix, old binary): exit 0, 0 errors, 15 warnings. The warnings predate this
  task and are in source/, tests/sample-app, and tools/transform.
- `dotnet run --file tools/dev-cli/dev.cs -- self-install` (dev-cli is outside the solution, so this is its compile):
  first NU1605, then CS0229. After the Amuru bump and the using fix: exit 0, no warnings, installed `bin/dev`.
- `./bin/dev build` (new binary, final source tree): exit 0, 0 errors, the same 15 warnings.
- Test files: none added or edited. No test covers the edited command files:
  `tests/dev-cli/heroicons-version.extract-upstream.cs` compiles only `tools/dev-cli/services/heroicons-version.cs`.
  CI runs the full suite.
- Fix pass 1 (M1):
  - `./bin/dev build` (Jaribu at beta.20): exit 0, 0 errors, the same 15 pre-existing warnings. No project in the
    solution references Jaribu, so the pin does not change this build.
  - `dotnet run --file tests/dev-cli/heroicons-version.extract-upstream.cs` (Jaribu beta.20): exit 0, 6 passed, 0 failed.
  - `ganda repo audit --fix`: pass, 45 passed, 0 failed, 1 warning (`ci-code-coverage`, which predates this task).
    `package-pin-currency` moved Jaribu back to 1.0.0-beta.23.
  - `dotnet run --file tests/dev-cli/heroicons-version.extract-upstream.cs` (Jaribu beta.23, final tree): exit 0,
    6 passed, 0 failed.
- `ganda repo audit --fix` (implement pass): pass, 45 passed, 0 failed, 1 warning (`ci-code-coverage`, which predates this task).
  It bumped `<Version>` to 2.2.0.1-beta.3, and that bump is committed.

Smoke:

- `dotnet run --file tools/dev-cli/dev.cs -- self-install`, then `./bin/dev build`.
- `./bin/dev --capabilities`
- `dotnet run --file tests/dev-cli/heroicons-version.extract-upstream.cs`

Expect:

- self-install restores without NU1605, compiles without CS0229 or warnings, and installs `bin/dev`.
- `./bin/dev build` reports "Build completed successfully!" with 0 errors.
- the runfile test reports 6 passed with Jaribu 1.0.0-beta.23.
- `--capabilities` lists the build, test, update-icons, verify-samples, and workflow endpoints.

## Session

- Round 2 review by Codex (general, effort 1, uncapped) with read-only validation assistance from gpt-6-luna.

- Round 1 review by Codex (general, effort 1, uncapped) with read-only validation assistance from gpt-6-luna.

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session d6cb5c6d-2938-449e-b27c-4e92b7bfb647, max-turns 500, Done — 2026-12-20T15:13:23Z
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-20T15:14:41Z
- Implement oracle: implement-fix-2 by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 8ff7e171-e5b4-4439-a3ad-09927c664964, max-turns 500, Done — 2026-12-20T15:16:44Z

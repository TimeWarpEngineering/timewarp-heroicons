## Goal (implementer restatement)

Remove the TWA0023, TWA0053, TWA0054 opt-out and fix the repo under TimeWarp.SourceGenerators 1.0.0-beta.21
- The three `dotnet_diagnostic.TWA00xx.severity = none` lines that name this task are gone from `.editorconfig`
- The build is clean under TWA0023, TWA0053 and TWA0054 at their default severity
- The CS1591 choice for shipped projects is made and recorded in `## Results`
- No public API name changes in a shipped package, or each one is listed in `## Results`
- `ganda repo audit` passes

## Session

Implementer for task 020 in the claimed worktree.
- Implement oracle: implemented by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 500), Done — 2027-01-01T10:42:42Z
- Review oracle: review by reviewer-claude (claude, vendor anthropic, model claude-opus-5-6), session not reported, max-turns uncapped (no --max-turns flag; bound 120), artifacts verdict.json — 2027-01-01T10:44:10Z
- Implement oracle: implement-fix-2 by implementer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns 500, Done — 2027-01-01T10:48:16Z

## Spec corrections

The title names TimeWarp.SourceGenerators 1.0.0-beta.21. The repository already pins 1.0.0-beta.24, so validate the same three rules on that version.

## Results

Restored the default severities for TWA0023, TWA0053 and TWA0054 and removed their suppression baseline entries. Renamed builder and service provider identifiers and moved transformer comments into context regions. Fixed 62 naming and 43 comment warnings in the standalone dev CLI. The build now compiles that runfile after the solution so its diagnostics are visible. The shipped project already has XML documentation generation off, so CS1591 needs no suppression. No public member names changed. The protected HeroIconBase.BuildRenderTree parameter changed from `builder` to `renderTreeBuilder`. Derived callers using named arguments must update that argument.

### How to validate

- `dotnet run --file tools/dev-cli/dev.cs -- self-install` passed and refreshed the CLI.
- Smoke with `./bin/dev build`. Expect both timewarp-heroicons.slnx and tools/dev-cli/dev.cs to build. Both passed with zero TWA0023, TWA0053 and TWA0054 diagnostics.
- `dotnet build tools/dev-cli/dev.cs --no-incremental` passed. TWA0023, TWA0053 and TWA0054 counts fell from 62, 43 and 0 to 0, 0 and 0.
- `dotnet run --file tests/dev-cli/heroicons-version.extract-upstream.cs` passed all six tests with zero TWA0023, TWA0053 and TWA0054 diagnostics.
- `tests/sample-app/client/Program.cs` is the sample entry point and has no `#if !JARIBU_MULTI` guard. It compiled with the solution. CI runs the suite. No standalone runfile covers HeroIconBase or the transformer.
- Smoke with `dotnet tools/transform/bin/Release/net11.0/transform.dll <input> <output>` on a minimal SVG at `16/solid/check.svg`. Expect CheckIcon.razor in TimeWarp.HeroIcons.Micro.Solid with @attributes=Attributes on the SVG. Passed.
- `ganda repo audit --fix` passed with 47 checks passed, 0 failed and 6 warnings.

### Review disposition

- Outcome: clean after 2 rounds. Effort 2, roster `general`.
- Final counts: bug 0 open, 1 fixed (M1), 0 wontfix. No suggestions or nits.
- Round 1: Blocked — open M1
- Fix pass 2 addressed M1 in the CLI and build command. No suppressions or baseline entries added.
- Round 2: M1 fixed. The reviewer recompiled `tools/dev-cli/dev.cs` with `--no-incremental` and got zero TWA0023, TWA0053 and TWA0054 diagnostics.
- Records: `review/review-framework.md`, `review/round-1/merged.md`, `review/round-2/merged.md`

## Review

- Round 2: Done

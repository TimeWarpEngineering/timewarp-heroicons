# Work: task 023

## Goal (implementer restatement)

- Goal: move this repository's TimeWarp tool config and Ganda audit baselines from `.timewarp/` to `.tools/timewarp/`, following the TimeWarp tooling path migration specification, revision 2 (timewarp-flow blob `cfcfe8af0b830cce7e33a44af5bdc19ac3c87198`).
- Follow its Procedure in the claimed worktree: save the pinned procedure script (`tools-timewarp-path-migration.sh`) outside the checkout, run pre-checks P1 to P9, `ttp plan`, `ttp apply`, `ttp refs` and `ttp triggers` with only the edits its Allowed updates table permits, one commit, then post-checks Q1 to Q9 on it. Record Q10 (host) and Q11 (after merge) by kind.
- Move only the six mapped files, with unchanged bytes and mode. Change no key, value, or baseline entry.
- Leave Git hooks, `core.hooksPath`, every other `.timewarp/` file, the flat pilot paths, and every path ADR-0015 keeps where they are.
- On a `divergent`, `unreadable`, or `flat-pilot` row, a `paths-ignore` filter that `ttp triggers` stops on, a failed pre-check, or a stopping match under Allowed updates, change nothing and end Blocked, naming each path.
- When every row is `missing` or `migrated`, record `No product change: already current under repo change spec tools-timewarp-paths`.
- No package bump and no release.
- Under `## Results`, write a `### Migration evidence` section: the plan lines, then one line per check id with its kind (ran, source review, host, after merge) and its result.
- Done when, on the merged default branch, `.timewarp/dev.jsonc`, `.timewarp/ganda.jsonc`, `.timewarp/suppression-baseline.json`, `.timewarp/line-cap-baseline.json`, `.timewarp/source-comments-baseline.json` and `.timewarp/region-annotations-baseline.json` are all missing.
- Recheck first: test those conditions again in the claimed worktree before changing anything.

## Results

Moved this repository's TimeWarp tool config and Ganda audit baseline from `.timewarp/` to `.tools/timewarp/`, following the TimeWarp tooling path migration specification revision 2 (timewarp-flow blob `cfcfe8af0b830cce7e33a44af5bdc19ac3c87198`, procedure script blob `0e503cd45e4fc1e161820052f57c73676cb2a9af`). Three tracked files moved as 100% renames with unchanged bytes and mode: `.timewarp/dev.jsonc` → `.tools/timewarp/dev-cli/dev.jsonc`, `.timewarp/ganda.jsonc` → `.tools/timewarp/ganda/ganda.jsonc`, and `.timewarp/suppression-baseline.json` → `.tools/timewarp/ganda/audit/suppression-baseline.json`. The repo has no line-cap, source-comments or region-annotations baseline. The only other edit is a code comment in `tools/dev-cli/endpoints/workflow-command.cs` that named the moved `dev.jsonc` (allowed by "Allowed updates"). No key, value or baseline entry changed; no workflow filter needed widening; no package bump or release. Ganda and DevCli both read the canonical files from the root, a nested directory, a linked worktree and a fresh clone, and the suppression ratchet now names the canonical baseline.

### How to validate

Smoke:
- `ls .timewarp` → no such directory; `git ls-files .tools` → the three canonical files.
- `git diff -M --stat origin/master...HEAD` → three renames at 0 lines changed, plus one comment line in `tools/dev-cli/endpoints/workflow-command.cs` and kanban files.
- `ganda config repo check-version` → `Config file:` names `.tools/timewarp/ganda/ganda.jsonc`.
- `ganda repo audit` → passes; `analyzer-suppressions` reports 44 suppressions, none above the baseline.

Expect: the pull request CI runs its build jobs (a `.tools/timewarp/dev-cli/dev.jsonc` change is a build path), and attestation passes.

Gates (tree at the migration commit `6016f18`):
- `./bin/dev build` → exit 0, Build succeeded, 0 errors (15 warnings, pre-existing).
- Test files: none. The change edits one comment line in `tools/dev-cli/endpoints/workflow-command.cs` and no test references `WorkflowCommand` or `workflow-command` (grep of `tests/` and `tools/`), so no test file covers it.
- `ganda repo audit --fix` → exit 0, `pass: 45 passed, 0 failed, 1 warning` (ci-code-coverage advisory); it changed no tracked file.

### Migration evidence

```text
Spec: tools-timewarp-paths revision 2, sha256 1f9d7f453f3db99d3a0913feef6f1dd1ca35f7bbe73192802b8f5ae5082f5161
Plan:
plan .timewarp/dev.jsonc -> .tools/timewarp/dev-cli/dev.jsonc: legacy-only => move
plan .timewarp/ganda.jsonc -> .tools/timewarp/ganda/ganda.jsonc: legacy-only => move
plan .timewarp/suppression-baseline.json -> .tools/timewarp/ganda/audit/suppression-baseline.json: legacy-only => move
plan .timewarp/line-cap-baseline.json -> .tools/timewarp/ganda/audit/line-cap-baseline.json: missing => none
plan .timewarp/source-comments-baseline.json -> .tools/timewarp/ganda/audit/source-comments-baseline.json: missing => none
plan .timewarp/region-annotations-baseline.json -> .tools/timewarp/ganda/audit/region-annotations-baseline.json: missing => none
Apply: result: moved 3, removed 0 identical legacy copies
Checks:
- P1 ran: ganda 1.0.0-beta.40+22ec1a3cceac32d267826486346bf9ffc28bad68; merge-base --is-ancestor 23859d8d exit 0
- P2 ran: Directory.Packages.props:18 TimeWarp.Nuru.DevCli Version="4.0.0-beta.26" (tools/dev-cli uses the central pin)
- P3 ran: origin/HEAD e67a79d tracks .timewarp/dev.jsonc 100644 ddf7f37e, .timewarp/ganda.jsonc 100644 82167ad1, .timewarp/suppression-baseline.json 100644 08263593; nothing under .tools
- P4 ran: Config file .timewarp/ganda.jsonc from root and source/ (legacy-only, as the precedence selects); strategy not set (git-tag default), packages not set; no conflict warning
- P5 ran: probes from root and source/: readme.md (buildPaths) pull_request => build ("Build path changed: readme.md"); kanban-only pull_request => skip; kanban-only push => build; no conflict warning, no "could not be read"
- P6 ran: ganda repo audit --verbose passes (43 passed, 0 failed, 2 warnings); analyzer-suppressions 44, none above the baseline; source-file-line-cap PASS (no baseline); source-comments SKIP (off); region-annotations PASS
- P7 ran: ttp refs: tools/dev-cli/endpoints/workflow-command.cs:20 (code comment naming .timewarp/dev.jsonc); no .tools/ match
- P8 ran: ttp triggers exit 0; workflow.yml pull_request runs for every legacy path (no-filter); workflow.yml push skips every legacy path (paths filter); sync-icons.yml has no push or pull_request event
- P9 source review: workflow-command.cs:20 comment (replace with .tools/timewarp/dev-cli/dev.jsonc); no => needs .tools/** line; no stopping match; dev.jsonc entries name neither namespace; ganda.jsonc declares no worktree.onCreate
- Q1 ran: ttp check: three canonical files keep mode 100644 and blobs from origin/HEAD; check: pass
- Q2 ran: git diff -M --stat origin/HEAD...HEAD: three renames (0 lines), workflow-command.cs 1 line, kanban task.md/work.md only
- Q3 ran: Config file .tools/timewarp/ganda/ganda.jsonc from root and source/; same strategy and packages as P4; no conflict warning
- Q4 ran: same probes as P5 at the migration commit, root and source/: readme.md pull_request => build, kanban-only pull_request => skip, kanban-only push => build; no conflict warning
- Q5 ran: Q3 and Q4 in the claimed linked worktree (root and source/); Q3 in a scratch git clone --no-local of the branch (root and source/) names .tools/timewarp/ganda/ganda.jsonc; clone removed
- Q6 ran: ganda repo audit --verbose passes (44 passed: dev-audit now runs as a build path changed); analyzer-suppressions 44, none above baseline; line-cap, source-comments, region-annotations equal P6. Ratchet probe: #pragma warning disable CA1822 appended to source/timewarp-heroicons/HeroIconBase.cs fails analyzer-suppressions and names .tools/timewarp/ganda/audit/suppression-baseline.json; reverted, git status clean
- Q7 ran: base..apply-only commit pull_request => build ("Build path changed: .timewarp/dev.jsonc"); push => build; migration..probe changing only .tools/timewarp/ganda/ganda.jsonc pull_request => build ("Build path changed: .tools/timewarp/ganda/ganda.jsonc") from root and source/
- Q8 ran: ttp triggers exit 0; workflow.yml pull_request runs for every canonical path; push decisions equal P8 (skips both namespaces)
- Q9 n/a: ganda.jsonc declares no worktree.onCreate
- Q10 host: see the walk's audit and attest step and the pull request checks
- Q11 after merge: Flow 273
```

Note: workflow.yml's push filter skips both `.timewarp/` and `.tools/` paths before and after the move, so no filter was widened. The merge commit's push run starts anyway because it touches `tools/**` (the comment edit).

### Review

Round 1 (general, effort 1) was clean. There were no bugs, suggestions or nits and no open, fixed or wontfix findings. The goal matches task 023. The three renames preserve blobs and modes, and the only other product edit updates a comment. Q5 documents both tools in the linked worktree and Ganda in the fresh clone, as required by revision 2. Q10 and Q11 remain with the host and Flow 273.

The host records the review in `review/review-framework.md`, `review/round-1/merged.md` and `review/round-1/verdict.json`.

## Session

- Implement oracle: implemented by implementer-claude (claude, vendor anthropic, model claude-opus-5-5, response model claude-opus-5-5), session 5b518a8f-3816-4520-801a-812bbb198c55, max-turns 500, Done — 2026-12-21T08:57:52Z
- Codex general reviewer, round 1, effort 1, session 01a297d2-a9bd-7291-af87-b03c2dea27ae, uncapped. The references helper searched tracked paths.
- Review oracle: review by reviewer-codex (codex, vendor openai, model gpt-6.3-astra), session not reported, max-turns uncapped (no --max-turns flag; bound 80), artifacts verdict.json — 2026-12-21T08:59:12Z

## Review

- Round 1: Done

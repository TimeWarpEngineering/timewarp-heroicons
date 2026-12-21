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

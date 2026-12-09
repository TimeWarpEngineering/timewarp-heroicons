# Review framework — task 021

**Date:** 2026-12-09
**Host task:** kanban/in-progress/021-update-outdated-nu-get-packages/
**Diff scope:** branch `task/021-update-outdated-nu-get-packages` vs `master` (three-dot, merge-base `14234b8`). Product commit `54900d6`. Files: `Directory.Packages.props`, `source/Directory.Build.props`, `tools/dev-cli/global-usings.cs`, `tools/dev-cli/endpoints/update-icons-lookups.cs`, `tools/dev-cli/endpoints/workflow-keepalive-command.cs`, and this task's kanban card. The branch is 1 commit behind master (`b5c2819` land kanban 021, rename of this card from `to-do` to `in-progress`, no content change). No `evidence/` screenshots.
**Plan / brief:** Bump the seven pins named in the task, bump `<Version>` in `source/Directory.Build.props` from `2.2.0.1-beta.1` to `2.2.0.1-beta.2`, keep TWA0023, TWA0053, and TWA0054 off, and do not tag or release.
**Effort:** 1 (general only)
**Reviewer roster:** general
**Session IDs:** reviewer-grok (grok, vendor xai, model grok-4.7), print-mode review oracle, session id not exposed by this launch (2026-12-09)

## Budget (by-diff)

- Lines changed: 177
- Effort: 1
- TCB hits: none
- Roster axes: general
- Turn cap: 80 (--max-turns; cursor uncapped)

## Ground rules

- Reviewers are read-only on product code; they write only under `review/round-N/`
- Severity: bug | suggestion | nit — Status starts as open
- Do not invent issues to fill space; zero issues is a valid outcome
- Address the diff and surrounding call sites; re-verify falsifiable claims by reading the diff and the kitchen `## Results` and `### How to validate` record
- Do not re-run a full build, a full test run, an audit, or the hooks; those belong to the implementer's recorded results, the host audit node, and CI
- Exception: one targeted command may check one suspected bug; the finding names the command and the reason. A full build, full test run, or audit is never that command
- A missing or thin recorded result is a finding, not a reason to run the gates
- Prior rounds are immutable; new work goes in `round-(N+1)/`

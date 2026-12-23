# Coverage

One row per area. Each boundary unit adds its rows; until then the areas in `scope.md` **Boundaries**
are not reviewed. The inventory read files to describe them, which is not a review.

| Area | Boundary | Status | Reason |
|------|----------|--------|--------|
| `kanban/` | none | skipped | out of scope: task history, read only as provenance |
| `source/timewarp-heroicons/HeroIconBase.cs`, `_Imports.razor`, `timewarp-heroicons.csproj`, `source/Directory.Build.props` | library | examined | read in full |
| `tests/sample-app/**` text files | library | examined | read in full |
| `tests/sample-app/wwwroot/favicon.ico`, `icon-192.png` | library | sampled | size and references only |
| trimmed publish size, runtime rendering | library | unverified | needs a publish or a run; none was done |
| `tools/dev-cli/endpoints/update-icons-*.cs`, `workflow-keepalive-command.cs`, `tools/dev-cli/services/heroicons-version.cs` | icon-sync | examined | read in full |
| `.github/workflows/sync-icons.yml`, `tests/dev-cli/**` | icon-sync | examined | read in full |
| `update-icons --pr` end to end, inactivity-timer reset | icon-sync | unverified | needs a newer upstream release or a rehearsal; none was done |
| `tools/dev-cli/dev.cs`, `global-usings.cs`, `Directory.Build.props`, `endpoints/{build,test,verify-samples,workflow}-command.cs`, `services/runfile-tests.cs` | pipeline | examined | read in full |
| `.github/workflows/workflow.yml`, `.tools/timewarp/dev-cli/dev.jsonc` | pipeline | examined | read in full |
| release mode without an API key; artifact upload with `actions: read` here | pipeline | unverified | read in code or inferred from siblings; not run |

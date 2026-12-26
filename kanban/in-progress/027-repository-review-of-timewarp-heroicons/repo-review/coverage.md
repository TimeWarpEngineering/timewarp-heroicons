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
| `tools/transform/**` | generator | examined | read in full |
| `source/timewarp-heroicons/{16,20,24}/**` names, namespaces, root tags, bytes against upstream `v2.2.0` | generator | examined | all 1288 checked by command |
| `source/timewarp-heroicons/{16,20,24}/**` read by eye | generator | sampled | 3 components in each of the 4 folders |
| `transform` run, and its behavior on unexpected input | generator | unverified | read in code; not run |
| `.config/`, `.editorconfig`, `.envrc`, `.githooks/`, `.gitignore`, `.tools/timewarp/ganda/`, `.vscode/`, `BannedSymbols.txt`, `Directory.*.props`, `global.json`, `msbuild/`, both solution files, `documentation/`, `skills/` | repo-config-docs | examined | read in full; the two folders hold only `.gitkeep` |
| `readme.md`, `releases.md`, `glossary.md`, `license` | repo-config-docs | examined | read in full, compared with the code; challenge round 1 re-checked the gallery pages and the two links |
| `assets/*.png` | repo-config-docs | examined | viewed |
| `assets/*.svg` | repo-config-docs | sampled | size and references only |
| opening the `.sln` on Linux; who is emailed for a failed scheduled run | repo-config-docs | unverified | read in the files; not run |
| `TimeWarp.Nuru.DevCli` 4.0.0-beta.28 release guard, mode detector, version reader, build classifier (NuGet cache, not in the snapshot) | synthesis | sampled | synthesis read the parts RR-icon-sync-02 and RR-x-01 rest on; challenge round 1 re-read `props-version-reader.cs`, `ci-mode.cs`, the SelectReleaseTarget comments in `release-guard.cs`, and the `NuGetVersionService` method names |

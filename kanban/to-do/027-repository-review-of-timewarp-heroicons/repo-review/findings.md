# Findings index

One row per finding ID. Details live in the evidence file under a heading that is the ID.

| ID | Kind | Title | Locations | Evidence | Reviewer | Status | Challenge | Disposition | Task |
|----|------|-------|-----------|----------|----------|--------|-----------|-------------|------|
| RR-library-01 | Opportunity | Library not trimmable; WebAssembly apps ship all 1288 icons | source/timewarp-heroicons/timewarp-heroicons.csproj:3-9 | boundaries/library/opus-dba4b91d-2bee-45ae-a2c9-c2e18c1b75ae.md#RR-library-01 | claude-opus-5-6 / dba4b91d-2bee-45ae-a2c9-c2e18c1b75ae | open | - | - | - |
| RR-library-02 | Opportunity | No test covers what an icon renders; sample omits Micro | source/timewarp-heroicons/HeroIconBase.cs:24-29; tests/sample-app/pages/Index.razor:7-33 | boundaries/library/opus-dba4b91d-2bee-45ae-a2c9-c2e18c1b75ae.md#RR-library-02 | claude-opus-5-6 / dba4b91d-2bee-45ae-a2c9-c2e18c1b75ae | open | - | - | - |
| RR-library-03 | Opportunity | HeroIconBase is concrete, allocates per icon, has no Purpose or Design region | source/timewarp-heroicons/HeroIconBase.cs:6,12,14-20,31 | boundaries/library/opus-dba4b91d-2bee-45ae-a2c9-c2e18c1b75ae.md#RR-library-03 | claude-opus-5-6 / dba4b91d-2bee-45ae-a2c9-c2e18c1b75ae | open | - | - | - |
| RR-library-04 | Opportunity | Unused Components.Web dependency; _Imports.razor deletable and public | source/timewarp-heroicons/timewarp-heroicons.csproj:7,16; source/timewarp-heroicons/_Imports.razor:1-2 | boundaries/library/opus-dba4b91d-2bee-45ae-a2c9-c2e18c1b75ae.md#RR-library-04 | claude-opus-5-6 / dba4b91d-2bee-45ae-a2c9-c2e18c1b75ae | open | - | - | - |
| RR-library-05 | Violation | Sample app imports a missing stylesheet; template leftovers | tests/sample-app/wwwroot/css/app.css:1; tests/sample-app/shared/MainLayout.razor.css; tests/sample-app/wwwroot/icon-192.png | boundaries/library/opus-dba4b91d-2bee-45ae-a2c9-c2e18c1b75ae.md#RR-library-05 | claude-opus-5-6 / dba4b91d-2bee-45ae-a2c9-c2e18c1b75ae | open | - | - | - |

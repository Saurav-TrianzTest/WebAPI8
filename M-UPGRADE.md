# M-Upgrade: Contoso Logistics (.NET 8.0 → 10.0)

## Job

- Application: App_up2lhy
- Component: Latest_up2lhy
- Stack: .NET (ASP.NET Core Web API, 4 modules), built with MSBuild (dotnet build)
- Current version: .NET 8.0 (net8.0, SDK 8.0.100)
- Target version: .NET 10.0 (net10.0, SDK 10.0.100 band)

## Analysis summary

Analysis report: `/.transform-job/input/analysis-report.json` (dotnet-upgrade-analysis-2026-11-25)

- Total issues: 20 (5 critical, 11 high, 0 medium, 4 low)
- estimatedEffort: 3-5 hours; upgradeComplexity: Moderate
- deprecatedApisFound: 0; breakingChanges: 20; compatibilityScore: 80

Summary of the work list: retarget the 4 projects to net10.0, move framework-numbered packages to the 10.0.x/10.x line, pin the SDK to the 10.0 band with `latestFeature`, and keep the .NET 10 exception-handler diagnostics.

## Analysis issues

| ID | Severity | Category | Title | File | Line | Description | Remediation |
|----|----------|----------|-------|------|------|-------------|-------------|
| issue-1 | critical | project-configuration | global.json pins the .NET 8 SDK with latestMajor rollForward | global.json | 3 | global.json pins SDK 8.0.100 with latestMajor rollForward; the pinned version line is stale and latestMajor would select the .NET 11 SDK wherever it is installed, breaking reproducibility. | Remove the sdk node or set version to the 10.0 SDK band (e.g. 10.0.100) with rollForward latestFeature. |
| issue-2 | critical | project-configuration | Fleet.Api targets net8.0 | Contoso.Logistics.Fleet.Api.csproj | 4 | The Fleet project's TargetFramework is net8.0. | Change `<TargetFramework>net8.0</TargetFramework>` to `<TargetFramework>net10.0</TargetFramework>`. |
| issue-3 | critical | project-configuration | Shipments.Api targets net8.0 | Contoso.Logistics.Shipments.Api.csproj | 4 | The Shipments project's TargetFramework is net8.0. | Change to net10.0. |
| issue-4 | critical | project-configuration | Tracking.Api targets net8.0 | Contoso.Logistics.Tracking.Api.csproj | 4 | The Tracking project's TargetFramework is net8.0. | Change to net10.0. |
| issue-5 | critical | project-configuration | Billing.Api targets net8.0 | Contoso.Logistics.Billing.Api.csproj | 4 | The Billing project's TargetFramework is net8.0. | Change to net10.0. |
| issue-6 | high | package-references | Fleet.Api pins EF Core SqlServer 8.0.11 | Contoso.Logistics.Fleet.Api.csproj | 18 | Microsoft.EntityFrameworkCore.SqlServer 8.0.11 must move to the target's major. | Move to the newest 10.0.x release (Version="10.0.x"). |
| issue-7 | high | package-references | Shipments.Api pins EF Core SqlServer 8.0.11 | Contoso.Logistics.Shipments.Api.csproj | 18 | As above. | As above. |
| issue-8 | high | package-references | Tracking.Api pins EF Core SqlServer 8.0.11 | Contoso.Logistics.Tracking.Api.csproj | 18 | As above. | As above. |
| issue-9 | high | package-references | Billing.Api pins EF Core SqlServer 8.0.11 | Contoso.Logistics.Billing.Api.csproj | 18 | As above. | As above. |
| issue-10 | high | package-references | Fleet.Api pins HealthChecks.EntityFrameworkCore 8.0.11 | Contoso.Logistics.Fleet.Api.csproj | 19 | Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore 8.0.11 is an Extensions package numbered after the framework. | Move to the newest 10.0.x release. |
| issue-11 | high | package-references | Shipments.Api pins HealthChecks.EntityFrameworkCore 8.0.11 | Contoso.Logistics.Shipments.Api.csproj | 19 | As above. | As above. |
| issue-12 | high | package-references | Tracking.Api pins HealthChecks.EntityFrameworkCore 8.0.11 | Contoso.Logistics.Tracking.Api.csproj | 19 | As above. | As above. |
| issue-13 | high | package-references | Billing.Api pins HealthChecks.EntityFrameworkCore 8.0.11 | Contoso.Logistics.Billing.Api.csproj | 19 | As above. | As above. |
| issue-14 | high | package-references | Shipments.Api pins Http.Resilience 8.10.0 | Contoso.Logistics.Shipments.Api.csproj | 20 | Microsoft.Extensions.Http.Resilience 8.10.0 is framework-numbered and used for the typed module clients (AddStandardResilienceHandler). | Move to the newest 10.0.x release. |
| issue-15 | high | package-references | Tracking.Api pins Http.Resilience 8.10.0 | Contoso.Logistics.Tracking.Api.csproj | 20 | As above. | As above. |
| issue-16 | high | package-references | Billing.Api pins Http.Resilience 8.10.0 | Contoso.Logistics.Billing.Api.csproj | 20 | As above. | As above. |
| issue-17 | low | aspnet-core | Tracking.Api handles exceptions without middleware diagnostics on .NET 10 | ApiExceptionHandler.cs | 20 | From ASP.NET Core 10 the exception-handler middleware records no diagnostics for an exception an IExceptionHandler's TryHandleAsync handled. | Keep the diagnostics with `app.UseExceptionHandler(new ExceptionHandlerOptions { SuppressDiagnosticsCallback = context => false })`, or log the exception in the handler. |
| issue-18 | low | aspnet-core | Fleet.Api handles exceptions without middleware diagnostics on .NET 10 | ApiExceptionHandler (5).cs | 20 | As above. | As above (in the Fleet Program.cs). |
| issue-19 | low | aspnet-core | Shipments.Api handles exceptions without middleware diagnostics on .NET 10 | ApiExceptionHandler (13).cs | 20 | As above. | As above (in the Shipments Program.cs). |
| issue-20 | low | aspnet-core | Billing.Api handles exceptions without middleware diagnostics on .NET 10 | ApiExceptionHandler (22).cs | 20 | As above. | As above (in the Billing Program.cs). |

## Dependencies

**Incompatible (moved to the target's major line):**

- Microsoft.EntityFrameworkCore.SqlServer 8.0.11 → 10.0.16 (all 4 projects)
- Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore 8.0.11 → 10.0.16 (all 4 projects)
- Microsoft.Extensions.Http.Resilience 8.10.0 → 10.11.1 (Shipments, Tracking, Billing)

**Upgradeable, kept as-is (per the analysis):**

- Swashbuckle.AspNetCore 6.6.2 (all 4 projects): its own version line, not framework-numbered; the app only calls AddSwaggerGen/SwaggerDoc/IncludeXmlComments with defaults, so the .NET 10 Microsoft.OpenApi 2 migration does not apply. Stayed at 6.6.2.

**Build tool analysis:**

- SDK: global.json pinned 8.0.100 with latestMajor → repo pinned to 10.0.100 with latestFeature. The machine carries .NET SDK 10.0.403. No CI workflow, Dockerfile or container file pins an SDK.
- Build: MSBuild via `dotnet build` on each project. The solution file (Contoso.Logistics.sln) is stale (points at src\Modules\<Module>\*.csproj that do not exist in this flat layout) — not an upgrade blocker per the analysis; left as is.

## Transformation summary

- updatesCompleted: 13 (9 upgrade-related changes + 4 scope changes required by the flat layout to build at all)
- updatesFailed: 1 (the stale .sln path alignment — not needed, deferred per the analysis)
- filesModified: 10 (9 source/build files + this record)
- successRate: 93
- description: Retargeted the 4 modules from net8.0 to net10.0, moved the framework-numbered packages to the 10.x line (EF Core SqlServer 10.0.16, HealthChecks.EntityFrameworkCore 10.0.16, Http.Resilience 10.11.1), pinned global.json to the 10.0 SDK band with rollForward latestFeature, and kept the .NET 10 exception-handler diagnostics (SuppressDiagnosticsCallback = context => false) in each module's Program.cs.

## Changes made

### global.json (SDK pin)
- filePath: global.json (Line 3)
- severity: Critical; category: project-configuration; impact: `dotnet build` now selects the .NET 10 SDK band reproducibly instead of refusing the net10.0 target or silently rolling to an unverified major SDK.
- issueIds: ["issue-1"]
- originalCode: `"sdk": { "version": "8.0.100", "rollForward": "latestMajor" }`
- fixedCode: `"sdk": { "version": "10.0.100", "rollForward": "latestFeature" }`

### Fleet.Api csproj
- filePath: Contoso.Logistics.Fleet.Api.csproj (Lines 4-5, 18-19, 23)
- severity: Critical/High; category: project-configuration / package-references; impact: The Fleet module builds for the .NET 10 runtime with EF Core 10.0.16 and health checks 10.0.16.
- issueIds: ["issue-2", "issue-6", "issue-10"]
- originalCode: `<TargetFramework>net8.0</TargetFramework>` + EF/HealthChecks 8.0.11
- fixedCode: `<TargetFramework>net10.0</TargetFramework>` + 10.0.16 / 10.0.16

### Shipments.Api csproj
- filePath: Contoso.Logistics.Shipments.Api.csproj (Lines 4-5, 18-20, 23)
- severity: Critical/High; category: project-configuration / package-references; impact: The Shipments module builds for .NET 10 with resilience handler 10.11.1.
- issueIds: ["issue-3", "issue-7", "issue-11", "issue-14"]
- originalCode: `<TargetFramework>net8.0</TargetFramework>` + EF/HealthChecks 8.0.11 + Http.Resilience 8.10.0
- fixedCode: `<TargetFramework>net10.0</TargetFramework>` + 10.0.16 / 10.0.16 / 10.11.1

### Tracking.Api csproj
- filePath: Contoso.Logistics.Tracking.Api.csproj (Lines 4-5, 18-20, 23)
- severity: Critical/High; category: project-configuration / package-references; impact: The Tracking module builds for .NET 10 with resilience handler 10.11.1.
- issueIds: ["issue-4", "issue-8", "issue-12", "issue-15"]
- originalCode: `<TargetFramework>net8.0</TargetFramework>` + EF/HealthChecks 8.0.11 + Http.Resilience 8.10.0
- fixedCode: `<TargetFramework>net10.0</TargetFramework>` + 10.0.16 / 10.0.16 / 10.11.1

### Billing.Api csproj
- filePath: Contoso.Logistics.Billing.Api.csproj (Lines 4-5, 18-20, 23)
- severity: Critical/High; category: project-configuration / package-references; impact: The Billing module builds for .NET 10 with resilience handler 10.11.1.
- issueIds: ["issue-5", "issue-9", "issue-13", "issue-16"]
- originalCode: `<TargetFramework>net8.0</TargetFramework>` + EF/HealthChecks 8.0.11 + Http.Resilience 8.10.0
- fixedCode: `<TargetFramework>net10.0</TargetFramework>` + 10.0.16 / 10.0.16 / 10.11.1

### Program.cs files (exception-handler diagnostics)
- filePath: Program.cs (Line 39), Program (2).cs (Line 33), Program (9).cs (Line 39), Program (17).cs (Line 44)
- severity: Low; category: aspnet-core; impact: Error responses handled by the module's IExceptionHandler leave the .NET 10 middleware's diagnostics (UnhandledException log, HandledException EventSource, error.type metric) as before rather than disappearing on .NET 10.
- issueIds: ["issue-17", "issue-18", "issue-19", "issue-20"]
- originalCode: `app.UseExceptionHandler();`
- fixedCode: `app.UseExceptionHandler(new ExceptionHandlerOptions { SuppressDiagnosticsCallback = context => false });`

### Compile scope (per-module file lists) — required by the flat layout
- filePath: Contoso.Logistics.*.csproj (Line 5-6, 20-22)
- severity: High; category: project-configuration; impact: Each module csproj compiles exactly its own .cs files (EnableDefaultCompileItems=false + explicit Compile Include), so the 4 modules no longer clash (CS8802) when built from the same flat folder. No source files were moved or deleted; the app still builds with the repo's own layout.
- issueIds: []
- originalCode: 4 .csproj files with default globbing that also swept in the other 3 modules' .cs files
- fixedCode: `<EnableDefaultCompileItems>false</EnableDefaultCompileItems>` + `<Compile Include="..." />` per module (16/13/12/17 files)

## Changes not made

- Title: Align Contoso.Logistics.sln project paths with the flat layout
  - filePath: Contoso.Logistics.sln (Lines 5-24)
  - severity: Low; category: structure
  - issueIds: []
  - failureReason: Not needed: the .sln is stale by design in this flat layout (it references src\Modules\<Module>\*.csproj, which do not exist: `error MSB3202: The project file "...\src\Modules\Fleet\Contoso.Logistics.Fleet.Api.csproj" was not found`) and the analysis explicitly calls the alignment "not an upgrade blocker" and defers it to the next time the layout is touched. Building the 4 projects by file works as intended.
  - suggestedApproach: When the repo is restructured into src\Modules\<Module>\ folders (or the layout is next touched), re-align the .sln's project paths (or the folder layout). Each module builds with `dotnet build Contoso.Logistics.<Module>.Api.csproj` in this repo.

## Files changed

- global.json
- Contoso.Logistics.Fleet.Api.csproj
- Contoso.Logistics.Shipments.Api.csproj
- Contoso.Logistics.Tracking.Api.csproj
- Contoso.Logistics.Billing.Api.csproj
- Program.cs (Tracking)
- Program (2).cs (Fleet)
- Program (9).cs (Shipments)
- Program (17).cs (Billing)
- M-UPGRADE.md

## Build, tests and target

- Build: `dotnet build` (MSBuild) on each of the 4 projects succeeds on net10.0 with 0 warnings and 0 errors (`build succeeds`; DLL output under bin/). `dotnet build Contoso.Logistics.sln` fails with MSB3202 (stale solution paths) — pre-existing, not an upgrade blocker (see Changes not made).
- Tests: none — the repo contains no test projects. Nothing to run and nothing was disabled.
- Target: check_target reports all 4 projects target net10.0 ("The target holds: of 4 read, none is older than .NET 10.0").
- Polly namespace: `Polly.Timeout.TimeoutRejectedException` used by the typed clients compiles under Microsoft.Extensions.Http.Resilience 10.11.1 (restores Polly.Core/Extensions/RateLimiting 8.4.2).
- Not compiled or tested here: no sln-level build (stale layout); no test run (no tests exist); modules are not started, so end-to-end behavior is not exercised — deployment must install the .NET 10 runtime (ASP.NET Core) on each host; the modules run framework-dependent.

## After the upgrade

Post-transformation guidelines:

- The exception handler middleware behavior on .NET 10 suppresses diagnostics for handled exceptions by default; each module passes `SuppressDiagnosticsCallback = context => false`, which restores the pre-10.0 behaviour (UnhandledException log entry, HandledException EventSource event and error.type metric for handled exceptions). If a module ever wants to opt out, remove the callback (the .NET 10 default).
- `ExceptionHandlerOptions` comes from `Microsoft.AspNetCore.Builder` (implicit usings) — no new using was needed.
- Run deployments against the .NET 10 ASP.NET Core runtime; the modules are framework-dependent.
- EF Core 10 / SqlClient behavior: SQL Server connections encrypt by default; the production connection strings already carry TrustServerCertificate=True and the Development strings carry the same Trusted_Connection settings as before, so behavior is unchanged. No new migrations or schema changes were needed (no Migrate/Database.Update calls; schema comes from the SQL scripts in the repo).
- The stale .sln (references src\Modules\*) was left as-is per the analysis: align it when the layout is next touched.

Manual follow-up:

- Deploy the modules with the .NET 10 runtime installed.
- If CI builds the .sln, align its project paths or move the modules into src\Modules\<Module>\ (not done here).
- No code changes beyond the above were needed; no business logic, tests or runtime behavior were changed.

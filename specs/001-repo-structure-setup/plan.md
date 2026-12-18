# Implementation Plan: Repository Structure Setup

**Branch**: `001-repo-structure-setup` | **Date**: 2026-12-16, amended 2026-12-18 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-repo-structure-setup/spec.md`, planned
"met Minimal APIs en PostgreSQL" (with Minimal APIs and PostgreSQL).

## Summary

Restructure the repository into `src/` (domain, API and app) and `tests/`. The existing
`Doelloos/` web project moves to `src/Doelloos.Api` and stays a Minimal API. A new
dependency-free `Doelloos.Domain` library, a Blazor WebAssembly app `Doelloos.Web` and an
xUnit v3 test project join it in a root `Doelloos.slnx` with shared settings in
`Directory.Build.props`. The app is the empty Blazor WebAssembly template with a placeholder
page (amended 2026-12-18 from a React app in `web/`, constitution v1.1.0). PostgreSQL is
recorded as the database, but wiring it up
(EF Core, Npgsql, DbContext) is deferred to the first feature that stores data, because no
entities exist yet. Three ADRs record the structure, the Minimal APIs choice and the Blazor WebAssembly choice.

## Technical Context

**Language/Version**: C# on .NET 10 LTS (SDK 10.0.4xx, pinned in `global.json`) for every
project, the app included

**Primary Dependencies**: ASP.NET Core Minimal APIs (API); none (Domain); Blazor WebAssembly,
`blazorwasm --empty` template (Web)

**Storage**: PostgreSQL via EF Core + Npgsql. Chosen, but **not wired up in this feature**
(research R5)

**Testing**: xUnit v3 for the domain (`dotnet test`); no app tests yet (bUnit arrives
with the first component that has behaviour)

**Target Platform**: API on Linux/macOS/Windows servers over HTTPS; web app in modern mobile
and desktop browsers (PWA support comes in a later feature)

**Project Type**: Web application (Minimal API backend + Blazor WebAssembly SPA + domain
library)

**Performance Goals**: N/A for scaffolding; developer loop: clone to green build + tests
in < 10 min (SC-001)

**Constraints**: domain has zero outside dependencies; HTTPS only; no secrets in source; 0
build warnings (`TreatWarningsAsErrors`); no generated files tracked by git

**Scale/Scope**: 4 .NET projects (one of them the app), 3 ADRs, root readme

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle / Constraint | Gate | Status |
|------------------------|------|--------|
| I. Game logic isolated | `Doelloos.Domain` exists and has no ASP.NET Core / EF Core / frontend dependency; API references Domain; `Doelloos.Web` has no rules and does not reference Domain | ✅ Pass: dependency guard test enforces the Domain side (R8); `dotnet reference list` checks the Web side |
| II. Games extensible | Game contract (Strategy) | ✅ N/A: no games yet; the structure gives the contract a home in Domain |
| III. Rules tested (xUnit) | Test project exists and runs under xUnit | ✅ Pass: `tests/Doelloos.Domain.Tests` on xUnit v3 |
| IV. Accessible, bilingual, mobile-first | No hardcoded user-facing text, no assumed UI | ✅ Pass with note: the template placeholder text is temporary scaffolding (spec FR-008); i18n, PWA and a11y come with the first UI feature |
| V. Readable over clever | No abstraction without a second use case; English names; ADRs | ✅ Pass: `Directory.Build.props` serves 3 projects; DbContext, OpenAPI, Tailwind, i18n deferred; ADRs 0001 and 0002 |
| Tech: .NET LTS Web API | ASP.NET Core on current LTS | ✅ .NET 10 Minimal API |
| Tech: Blazor WebAssembly | Frontend stack (constitution v1.1.0) | ✅ standalone `blazorwasm` in `src/Doelloos.Web` |
| Tech: EF Core + PostgreSQL | Database choice | ✅ PostgreSQL confirmed; wiring deferred until data exists (not a deviation: nothing is persisted) |
| Security | No secrets, HTTPS only, validated input | ✅ No secrets or connection strings; API: HTTPS redirection + HSTS; Web: the documented launch profile listens on HTTPS only; no input-accepting endpoints yet |
| Language | Code and docs in English | ✅ |

**Post-design re-check (after Phase 1)**: unchanged, all gates pass. No complexity tracking
needed.

## Project Structure

### Documentation (this feature)

```text
specs/001-repo-structure-setup/
├── plan.md              # This file
├── research.md          # Phase 0: decisions R1–R12
├── data-model.md        # Phase 1: projects and allowed dependencies
├── quickstart.md        # Phase 1: end-to-end validation
├── contracts/
│   └── developer-commands.md   # Commands + the starter endpoint
└── tasks.md             # Phase 2 (/speckit-tasks, not created here)
```

### Source Code (repository root)

```text
doelloos/
├── Doelloos.slnx                 # solution folders: src, tests
├── Directory.Build.props         # net10.0, Nullable, ImplicitUsings, TreatWarningsAsErrors
├── global.json                   # SDK 10.0.400, rollForward latestFeature
├── .gitignore                    # dotnet + .DS_Store + .idea/
├── README.md                     # prerequisites + commands (contracts/developer-commands.md)
├── docs/
│   └── adr/
│       ├── 0001-repository-structure.md
│       ├── 0002-minimal-apis.md
│       └── 0003-blazor-webassembly.md
├── src/
│   ├── Doelloos.Domain/
│   │   ├── Doelloos.Domain.csproj
│   │   └── DomainAssembly.cs     # marker type for the dependency guard test
│   └── Doelloos.Api/             # moved from Doelloos/ with git mv
│       ├── Doelloos.Api.csproj   # references Doelloos.Domain
│       ├── Program.cs            # Minimal API: GET /, HTTPS redirection, HSTS
│       ├── Properties/launchSettings.json
│       ├── appsettings.json
│       └── appsettings.Development.json
│   └── Doelloos.Web/             # dotnet new blazorwasm --empty
│       ├── Doelloos.Web.csproj   # no project references
│       ├── Program.cs
│       ├── App.razor, _Imports.razor
│       ├── Layout/MainLayout.razor
│       ├── Pages/Home.razor      # placeholder page
│       ├── Properties/launchSettings.json
│       └── wwwroot/              # index.html, css/app.css
├── tests/
│   └── Doelloos.Domain.Tests/
│       ├── Doelloos.Domain.Tests.csproj   # xunit.v3, references Doelloos.Domain
│       └── DomainDependencyTests.cs
```

**Structure Decision**: the layout the user specified, applied as a web application with a
separate domain library. All four projects share settings through `Directory.Build.props`
and one `.slnx`; the app builds with the rest but references no other project, and talks to
the API only over HTTPS (from a later feature on). Removed: the top-level `Doelloos/` folder and its
nested `.gitignore`.

## Implementation Notes

- Order: (1) root `.gitignore`, `global.json`, `Directory.Build.props`; (2) `git mv` the API,
  rename the project file, strip settings now inherited; (3) add Domain + Tests and the
  solution; (4) green `dotnet build` + `dotnet test`; (5) scaffold `src/Doelloos.Web`; (6) README and
  ADRs; (7) run [quickstart.md](./quickstart.md).
- Delete the untracked `Doelloos/bin` and `Doelloos/obj` before moving so no build output
  ends up in the new location.
- `.specify/feature.json` currently points to `specs/002-darts-app-roadmap` (created in
  another session). Commands for this feature must target `specs/001-repo-structure-setup`
  explicitly.

## Complexity Tracking

No violations to justify.

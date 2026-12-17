# Implementation Plan: Repository Structure Setup

**Branch**: `001-repo-structure-setup` | **Date**: 2026-12-16 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/001-repo-structure-setup/spec.md`, planned
"met Minimal APIs en PostgreSQL" (with Minimal APIs and PostgreSQL).

## Summary

Restructure the repository into `src/` (domain + API), `tests/` and `web/`. The existing
`Doelloos/` web project moves to `src/Doelloos.Api` and stays a Minimal API. A new
dependency-free `Doelloos.Domain` library and an xUnit v3 test project join it in a root
`Doelloos.slnx` with shared settings in `Directory.Build.props`. `web/` gets a plain
Vite + React + TypeScript skeleton. PostgreSQL is recorded as the database, but wiring it up
(EF Core, Npgsql, DbContext) is deferred to the first feature that stores data, because no
entities exist yet. Two ADRs record the structure and the Minimal APIs choice.

## Technical Context

**Language/Version**: C# on .NET 10 LTS (SDK 10.0.4xx, pinned in `global.json`); TypeScript
on Node.js 24 LTS

**Primary Dependencies**: ASP.NET Core Minimal APIs (API); none (Domain); React + Vite
`react-ts` template (web)

**Storage**: PostgreSQL via EF Core + Npgsql. Chosen, but **not wired up in this feature**
(research R5)

**Testing**: xUnit v3 for the domain (`dotnet test`); no frontend tests yet (Vitest arrives
with the first frontend logic)

**Target Platform**: API on Linux/macOS/Windows servers over HTTPS; web app in modern mobile
and desktop browsers (PWA support comes in a later feature)

**Project Type**: Web application (Minimal API backend + React SPA frontend + domain
library)

**Performance Goals**: N/A for scaffolding; developer loop: clone to green build + tests
in < 10 min (SC-001)

**Constraints**: domain has zero outside dependencies; HTTPS only; no secrets in source; 0
build warnings (`TreatWarningsAsErrors`); no generated files tracked by git

**Scale/Scope**: 3 .NET projects, 1 frontend app, 2 ADRs, root readme

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle / Constraint | Gate | Status |
|------------------------|------|--------|
| I. Game logic isolated | `Doelloos.Domain` exists and has no ASP.NET Core / EF Core / frontend dependency; API references Domain; web has no rules | ✅ Pass: dependency guard test enforces it (R8) |
| II. Games extensible | Game contract (Strategy) | ✅ N/A: no games yet; the structure gives the contract a home in Domain |
| III. Rules tested (xUnit) | Test project exists and runs under xUnit | ✅ Pass: `tests/Doelloos.Domain.Tests` on xUnit v3 |
| IV. Accessible, bilingual, mobile-first | No hardcoded user-facing text, no assumed UI | ✅ Pass with note: the template placeholder text is temporary scaffolding (spec FR-008); i18n, PWA and a11y come with the first UI feature |
| V. Readable over clever | No abstraction without a second use case; English names; ADRs | ✅ Pass: `Directory.Build.props` serves 3 projects; DbContext, OpenAPI, Tailwind, i18n deferred; ADRs 0001 and 0002 |
| Tech: .NET LTS Web API | ASP.NET Core on current LTS | ✅ .NET 10 Minimal API |
| Tech: React + TypeScript | Frontend stack | ✅ Vite `react-ts` |
| Tech: EF Core + PostgreSQL | Database choice | ✅ PostgreSQL confirmed; wiring deferred until data exists (not a deviation: nothing is persisted) |
| Security | No secrets, HTTPS only, validated input | ✅ No secrets or connection strings; HTTPS redirection + HSTS; no input-accepting endpoints yet |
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
├── .gitignore                    # dotnet + Node/Vite + .DS_Store + .idea/
├── README.md                     # prerequisites + commands (contracts/developer-commands.md)
├── docs/
│   └── adr/
│       ├── 0001-repository-structure.md
│       └── 0002-minimal-apis.md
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
├── tests/
│   └── Doelloos.Domain.Tests/
│       ├── Doelloos.Domain.Tests.csproj   # xunit.v3, references Doelloos.Domain
│       └── DomainDependencyTests.cs
└── web/                          # npm create vite@latest web -- --template react-ts
    ├── package.json / package-lock.json
    ├── index.html
    ├── vite.config.ts
    ├── tsconfig*.json
    ├── eslint.config.js
    └── src/
```

**Structure Decision**: the layout the user specified, applied as a web application with a
separate domain library. Backend projects share settings through `Directory.Build.props`
and one `.slnx`; the frontend is independent of the .NET build and talks to the API only
over HTTPS (from a later feature on). Removed: the top-level `Doelloos/` folder and its
nested `.gitignore`.

## Implementation Notes

- Order: (1) root `.gitignore`, `global.json`, `Directory.Build.props`; (2) `git mv` the API,
  rename the project file, strip settings now inherited; (3) add Domain + Tests and the
  solution; (4) green `dotnet build` + `dotnet test`; (5) scaffold `web/`; (6) README and
  ADRs; (7) run [quickstart.md](./quickstart.md).
- Delete the untracked `Doelloos/bin` and `Doelloos/obj` before moving so no build output
  ends up in the new location.
- `.specify/feature.json` currently points to `specs/002-darts-app-roadmap` (created in
  another session). Commands for this feature must target `specs/001-repo-structure-setup`
  explicitly.

## Complexity Tracking

No violations to justify.

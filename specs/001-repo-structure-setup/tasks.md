---

description: "Task list for the repository structure setup"
---

# Tasks: Repository Structure Setup

**Input**: Design documents from `/specs/001-repo-structure-setup/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [research.md](./research.md),
[data-model.md](./data-model.md), [contracts/developer-commands.md](./contracts/developer-commands.md),
[quickstart.md](./quickstart.md)

**Tests**: the spec requires exactly one automated test (FR-005): the domain dependency
guard (research R8). It is written in US1 and proves US2. No other test tasks are
generated; the remaining stories are verified with the [quickstart.md](./quickstart.md) commands.

**Organization**: tasks are grouped by user story so each story can be implemented and
verified on its own.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: can run in parallel (different files, no dependencies on unfinished tasks)
- **[Story]**: the user story the task belongs to (US1–US4 from spec.md)
- Paths are relative to the repository root (layout in plan.md → Source Code)

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: repository-wide files every project relies on

- [X] T001 Delete the untracked build output folders `Doelloos/bin/` and `Doelloos/obj/` so they are not carried into the new location (research R11)
- [X] T002 [P] Create root `.gitignore` from `dotnet new gitignore` and append entries for `node_modules/`, `dist/`, `*.local`, `.DS_Store` and `.idea/` (FR-009, research R11)
- [X] T003 [P] Create root `global.json` pinning SDK `10.0.400` with `rollForward: latestFeature` (research R1)
- [X] T004 [P] Create root `Directory.Build.props` setting `TargetFramework` `net10.0`, `Nullable` `enable`, `ImplicitUsings` `enable`, `TreatWarningsAsErrors` `true` (FR-013, research R3)

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: move the existing API and create the domain project and solution; every story builds on these

**⚠️ CRITICAL**: no user story work can start until this phase is complete

- [X] T005 Move the existing project with `git mv Doelloos src/Doelloos.Api`, then `git mv src/Doelloos.Api/Doelloos.csproj src/Doelloos.Api/Doelloos.Api.csproj` (FR-003, FR-010, research R11)
- [X] T006 Delete the nested `src/Doelloos.Api/.gitignore` (superseded by the root `.gitignore` from T002) and remove `TargetFramework`, `Nullable` and `ImplicitUsings` from `src/Doelloos.Api/Doelloos.Api.csproj`, since `Directory.Build.props` now supplies them (FR-013)
- [X] T007 [P] Create the class library `src/Doelloos.Domain/Doelloos.Domain.csproj` with no package or project references and no settings duplicated from `Directory.Build.props` (FR-002, data-model.md → Allowed dependencies)
- [X] T008 [P] Add marker type `public static class DomainAssembly` in `src/Doelloos.Domain/DomainAssembly.cs` (namespace `Doelloos.Domain`), with an XML doc comment saying it exists so tests can locate the assembly (research R8)
- [X] T009 Create root solution `Doelloos.slnx` (`dotnet new sln --format slnx`) and add `src/Doelloos.Domain` and `src/Doelloos.Api` under solution folder `src` (FR-006, research R2)
- [X] T010 Add a project reference from `src/Doelloos.Api/Doelloos.Api.csproj` to `src/Doelloos.Domain/Doelloos.Domain.csproj` (FR-004, data-model.md → Allowed dependencies)

**Checkpoint**: `dotnet build` at the root builds Domain and Api with 0 warnings; the `Doelloos/` folder is gone

---

## Phase 3: User Story 1 - Build and test the whole solution from a fresh clone (Priority: P1) 🎯 MVP

**Goal**: one build command and one test command at the root succeed on a fresh clone

**Independent Test**: fresh clone → `dotnet build` and `dotnet test` at the root succeed, with ≥ 1 passing test (quickstart.md §1)

- [X] T011 [US1] Create xUnit v3 test project `tests/Doelloos.Domain.Tests/Doelloos.Domain.Tests.csproj` referencing `xunit.v3`, `xunit.runner.visualstudio` and `Microsoft.NET.Test.Sdk` (latest stable versions) and a project reference to `src/Doelloos.Domain` only; set `IsPackable` false and `OutputType` `Exe` as xUnit v3 requires; add `"test": { "runner": "Microsoft.Testing.Platform" }` to `global.json`, which `dotnet test` needs on the .NET 10 SDK (FR-005, research R7)
- [X] T012 [US1] Write test `DomainAssembly_ReferencesNoInfrastructureAssemblies` in `tests/Doelloos.Domain.Tests/DomainDependencyTests.cs`: load `typeof(DomainAssembly).Assembly`, assert none of `GetReferencedAssemblies()` has a name starting with `Microsoft.AspNetCore`, `Microsoft.EntityFrameworkCore` or `Npgsql` (FR-005, SC-003, research R8)
- [X] T013 [US1] Add `tests/Doelloos.Domain.Tests` to `Doelloos.slnx` under solution folder `tests` (FR-006)
- [X] T014 [US1] Run `dotnet build` and `dotnet test` at the root; fix until 3 projects build with 0 warnings and the test passes (contracts/developer-commands.md → Backend commands)
- [X] T015 [US1] Create root `README.md` with a short project description, prerequisites (.NET SDK 10.0.4xx, Node.js 24 LTS, `dotnet dev-certs https --trust`), the repository layout, and a "Build and test" section with `dotnet build` and `dotnet test` (FR-011)

**Checkpoint**: MVP: the backend build-and-test loop works from a fresh clone

---

## Phase 4: User Story 2 - Game rules stay isolated by construction (Priority: P1)

**Goal**: the dependency rules in data-model.md hold and violations are caught automatically

**Independent Test**: quickstart.md §2: `dotnet list … reference/package` output matches data-model.md, and the guard test fails when the rule is broken

- [X] T016 [US2] Verify the dependency table in data-model.md → Allowed dependencies with `dotnet reference list --project src/Doelloos.Domain`, `dotnet package list --project src/Doelloos.Domain`, `dotnet reference list --project src/Doelloos.Api` and `dotnet reference list --project tests/Doelloos.Domain.Tests` (the older `dotnet list …` form is not available in SDK 10.0.4xx); fix any reference that breaks it
- [X] T017 [US2] Prove the guard works: temporarily add `<FrameworkReference Include="Microsoft.AspNetCore.App" />` to `src/Doelloos.Domain/Doelloos.Domain.csproj` plus one use of an ASP.NET Core type in `src/Doelloos.Domain/DomainAssembly.cs`, confirm `dotnet test` fails on `DomainAssembly_ReferencesNoInfrastructureAssemblies`, then revert both files and confirm it passes again (no change is committed). The FrameworkReference alone does not fail the test: the compiler only records assemblies the code uses, so T016 covers the project file and the test covers the compiled assembly

**Checkpoint**: Principle I is enforced on every test run

---

## Phase 5: User Story 3 - Run the service locally (Priority: P2)

**Goal**: the moved Minimal API starts and answers over HTTPS with its settings intact

**Independent Test**: quickstart.md §3: `GET https://localhost:7252/` returns 200, http redirects to https, settings files present

- [X] T018 [US3] Update `src/Doelloos.Api/Program.cs`: add `app.UseHsts()` outside Development and `app.UseHttpsRedirection()`, and keep the single Minimal API endpoint `GET /` returning a short fixed `text/plain` message (contracts/developer-commands.md → Service endpoint, research R4, R6)
- [X] T019 [US3] Confirm `src/Doelloos.Api/Properties/launchSettings.json`, `src/Doelloos.Api/appsettings.json` and `src/Doelloos.Api/appsettings.Development.json` are unchanged from before the move (`git diff -M --stat`) (FR-003, SC-004)
- [X] T020 [US3] Run `dotnet run --project src/Doelloos.Api --launch-profile https` and check the responses of `curl -i https://localhost:7252/` (200) and `curl -i http://localhost:5043/` (redirect to https)
- [X] T021 [US3] Add a "Run the API" section to `README.md` with the `dotnet run` command and the local HTTPS address (FR-011)

**Checkpoint**: the API runs from its new location

---

## Phase 6: User Story 4 - Run the player-facing app locally (Priority: P2)

**Goal**: `src/Doelloos.Web` holds an empty Blazor WebAssembly app that builds with the solution, runs over HTTPS and publishes (amended 2026-12-18, constitution v1.1.0)

**Independent Test**: quickstart.md §4: `dotnet run --project src/Doelloos.Web --launch-profile https` shows the placeholder page, and `dotnet publish src/Doelloos.Web -c Release` succeeds

- [X] T022 [US4] Scaffold the app with `dotnet new blazorwasm --empty -o src/Doelloos.Web` from the repository root; remove `TargetFramework`, `Nullable` and `ImplicitUsings` from `src/Doelloos.Web/Doelloos.Web.csproj` (keep `OverrideHtmlAssetPlaceholders` and the package references); add it with `dotnet sln add src/Doelloos.Web` so it lands under solution folder `src` (FR-006, FR-007, FR-013, research R9)
- [X] T023 [US4] Make the `https` profile in `src/Doelloos.Web/Properties/launchSettings.json` HTTPS only: set its `applicationUrl` to `https://localhost:7110`, because the Blazor dev server does not redirect HTTP (constitution: HTTPS only, research R9)
- [X] T024 [US4] Replace the template text in `src/Doelloos.Web/Pages/Home.razor` with a minimal placeholder (app name and one sentence that it is under construction) and `<PageTitle>Doelloos</PageTitle>`; set `<title>` in `src/Doelloos.Web/wwwroot/index.html` to `Doelloos` (FR-007, FR-008)
- [ ] T025 [US4] Verify: `dotnet build` (4 projects, 0 warnings), `dotnet test`, `dotnet reference list --project src/Doelloos.Web` (no project references, FR-014), `dotnet run --project src/Doelloos.Web --launch-profile https` and open `https://localhost:7110` (placeholder page, clean browser console), `dotnet publish src/Doelloos.Web -c Release` (succeeds), `git status --short` (no generated files); then update `README.md`: drop the Node.js prerequisite, replace the `web/` row with `src/Doelloos.Web`, and add a "Run the web app" section with the run and publish commands (FR-011, contracts/developer-commands.md → App commands)

**Checkpoint**: all four user stories work on their own

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: decision records and end-to-end validation

- [ ] T026 [P] Write `docs/adr/0001-repository-structure.md` (Context / Decision / Consequences): the layout, the allowed dependency direction from data-model.md (including that `Doelloos.Web` never references `Doelloos.Domain`), PostgreSQL chosen but wiring deferred until the first persisted entity, app extras (PWA, translations, bUnit) deferred (FR-012, research R5, R9, R12)
- [ ] T027 [P] Write `docs/adr/0002-minimal-apis.md` (Context / Decision / Consequences): Minimal APIs over Controllers, `MapGroup` per feature once there is more than one endpoint, built-in validation enabled by the first endpoint that accepts input (research R4, R12)
- [ ] T028 Check for leftover old names with `git grep -i pijltjewerpen -- ':!specs'` and remove any match outside `specs/` (SC-004)
- [ ] T030 [P] Write `docs/adr/0003-blazor-webassembly.md` (Context / Decision / Consequences): Blazor WebAssembly standalone replaces React + TypeScript (constitution v1.1.0), the reasons (learning goal, one language, one build, no Node.js), the rejected alternatives (React, Blazor Web App with server rendering), and the consequences (larger first download, no direct use of `Doelloos.Domain`, types shared through a contracts project later) (FR-012, research R9, R10)
- [ ] T029 Run every step of `specs/001-repo-structure-setup/quickstart.md` on a fresh clone in a temporary folder, including `git status --short` showing no generated or OS/editor files (SC-001, SC-002, SC-005)

---

## Dependencies & Execution Order

### Phase dependencies

- **Setup (Phase 1)**: no dependencies; T001 must run before T005
- **Foundational (Phase 2)**: depends on Setup; blocks all user stories
- **US1 (Phase 3)**: depends on Foundational
- **US2 (Phase 4)**: depends on US1 (needs the guard test from T012)
- **US3 (Phase 5)**: depends on Foundational only
- **US4 (Phase 6)**: depends on Foundational (the solution from T009); independent of US1–US3
- **Polish (Phase 7)**: depends on all stories

### Story completion order

```text
Setup ─► Foundational ─► US1 ─► US2
               ├──────► US3
               └──────► US4
                         all ─► Polish
```

### Within phases

- T005 → T006 → T009 → T010 (same project files and solution)
- T011 → T012 → T013 → T014
- README tasks T015 → T021 → T025 touch the same file: run them in that order
- T022 → T023 → T024 → T025 (same project)
- T029 (quickstart on a fresh clone) runs last, after T030

## Parallel Opportunities

- **Setup**: T002, T003, T004 together (different files)
- **Foundational**: T007 and T008 alongside T005–T006 (different folders)
- **Across stories**: once Foundational is done, US3 (T018–T020) can run alongside US1; US4 (T022–T025) can run alongside US1–US3
- **Polish**: T026, T027 and T030 together (three ADR files)

### Parallel example

```text
# After Phase 1:
Developer A: T005 → T006 → T009 → T010 → T011 …   (backend)
Developer B: T022 → T023 → T024 → T025             (src/Doelloos.Web)
# In Phase 7:
T026 (ADR 0001), T027 (ADR 0002) and T030 (ADR 0003) at the same time
```

## Implementation Strategy

### MVP first

1. Phase 1 Setup → Phase 2 Foundational → Phase 3 US1
2. **Stop and validate**: quickstart.md §1 on a fresh clone
3. Commit: the backend structure is usable

### Incremental delivery

1. MVP (US1) → US2 (isolation proven) → US3 (API runs) → US4 (Blazor app skeleton) → Polish
2. Each story is a natural commit point; commit messages in English (constitution)
3. Run `dotnet test` before every commit; the feature is done only when all tests pass and quickstart.md passes end to end

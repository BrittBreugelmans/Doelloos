# Research: Repository Structure Setup

**Feature**: [spec.md](./spec.md) | **Plan**: [plan.md](./plan.md) | **Date**: 2026-12-16

User input for planning: "met Minimal APIs en PostgreSQL" (with Minimal APIs and PostgreSQL).

## R1 — Runtime and SDK version

- **Decision**: .NET 10 (current LTS) for all backend projects, `net10.0`. Pin the SDK with a
  root `global.json` (`10.0.400`, `rollForward: latestFeature`).
- **Rationale**: the constitution requires the current .NET LTS; the existing project already
  targets `net10.0` and SDK 10.0.405 is installed. Pinning the feature band gives every
  developer the same build behaviour while still accepting patch updates.
- **Alternatives considered**: no `global.json` (builds silently change with whatever SDK is
  installed); pinning an exact patch (forces needless SDK installs).

## R2 — Solution file format

- **Decision**: one root solution file `Doelloos.slnx` (the XML solution format that is the
  default for `dotnet new sln` in .NET 10), with solution folders `src` and `tests`.
- **Rationale**: FR-006 wants one build and one test command at the root. `.slnx` is readable
  and merge-friendly, and Rider, Visual Studio and the `dotnet` CLI all support it.
- **Alternatives considered**: classic `.sln` (GUID-heavy, merge conflicts); no solution with
  per-project commands (breaks FR-006 / SC-001).

## R3 — Shared build settings

- **Decision**: a root `Directory.Build.props` that sets `TargetFramework`, `Nullable`,
  `ImplicitUsings` and `TreatWarningsAsErrors` for every project,
  the Blazor app included. The project files
  only hold what is specific to them.
- **Rationale**: FR-013 requires consistent settings; three projects are a real second (and
  third) use case, so this is not premature abstraction (Principle V). Treating warnings as
  errors from day one is cheap; retrofitting it later is not.
- **Alternatives considered**: repeating the settings in each `.csproj` (drifts over time);
  central package management `Directory.Packages.props` (deferred: only a handful of
  packages today, so add it once versions need coordinating).

## R4 — API style: Minimal APIs

- **Decision**: ASP.NET Core **Minimal APIs**, as the user chose. Endpoints are grouped per
  feature with `MapGroup` in static extension classes once there is more than one endpoint;
  for now `Program.cs` maps the single root endpoint.
- **Rationale**: less ceremony than Controllers for a small API, the direction ASP.NET Core
  has invested in since .NET 6, and a learning goal of the project. Validation (constitution:
  all API input validated) is supported by the built-in Minimal API validation in .NET 10
  (`AddValidation()`), to be enabled by the first endpoint that accepts input.
- **Alternatives considered**: Controllers (familiar, but more boilerplate for little gain at
  this size). Recorded in ADR 0002.

## R5 — Database: PostgreSQL (decided, not wired up yet)

- **Decision**: PostgreSQL via EF Core + Npgsql is the database (the constitution already
  requires it). **This feature adds no EF Core packages, DbContext, connection string or
  local database container.** The first feature that persists data (players, according to
  the roadmap) adds them together with its first entity and migration.
- **Rationale**: there are no entities yet, so a DbContext would be an empty shell with
  nothing to test (Principle V, YAGNI), and the spec puts persistence out of scope. Keeping
  `Doelloos.Domain` free of EF Core (Principle I) does not depend on this choice: persistence
  will live in the API project (or a separate infrastructure project once justified).
- **Alternatives considered**: add Npgsql + empty DbContext + `docker-compose.yml` now (dead
  code and a Docker prerequisite before anything uses it); SQLite (conflicts with the
  constitution's Technical Constraints, rejected by the user).

## R6 — HTTPS

- **Decision**: keep the existing `https` launch profile as the documented one, add
  `UseHttpsRedirection()` and `UseHsts()` (outside Development). Developers trust the
  local development certificate once with `dotnet dev-certs https --trust`.
- **Rationale**: the constitution requires HTTPS only; the existing launch settings already
  define `https://localhost:7252`.
- **Alternatives considered**: removing the `http` profile (redirection already covers it and
  some tools probe on http).

## R7 — Test framework

- **Decision**: xUnit v3 (`xunit.v3`, with `xunit.runner.visualstudio` and
  `Microsoft.NET.Test.Sdk` so `dotnet test` and IDE test explorers both work).
- **Rationale**: the constitution names xUnit; v3 is the actively developed major version
  and supports .NET 10.
- **Note (found during implementation)**: `xunit.v3` 4.x runs on Microsoft.Testing.Platform.
  On the .NET 10 SDK, `dotnet test` only works with it after `global.json` opts in with
  `"test": { "runner": "Microsoft.Testing.Platform" }`.
- **Alternatives considered**: xUnit v2 (maintenance only); NUnit/MSTest (not the constitution
  choice).

## R8 — Placeholder test: a dependency guard

- **Decision**: the "placeholder" test is a real architecture test: it asserts that the
  `Doelloos.Domain` assembly references no `Microsoft.AspNetCore.*`,
  `Microsoft.EntityFrameworkCore*` or `Npgsql*` assembly. The domain project gets one
  minimal marker type so the test can load the assembly.
- **Rationale**: it proves the test loop works (FR-005) and enforces Principle I and SC-003
  automatically instead of by review. It needs no extra package.
- **Alternatives considered**: `Assert.True(true)` (proves nothing); NetArchTest or ArchUnitNET
  (an extra dependency for one check; reconsider when there are more rules).

## R9 — Frontend skeleton

- **Decision** (amended 2026-12-18, constitution v1.1.0): a standalone Blazor WebAssembly app
  in `src/Doelloos.Web`, created with `dotnet new blazorwasm --empty` and added to
  `Doelloos.slnx`. Its `https` launch profile listens on HTTPS only. **Only the template is
  added in this feature**; PWA support (`service-worker.js` + manifest), translations
  (`IStringLocalizer` with `.resx`) and bUnit tests arrive with the features that need them.
- **Rationale**: the owner wants to learn Blazor; one language and one build for the whole
  solution; no Node.js prerequisite. The Blazor dev server does not redirect HTTP to HTTPS,
  so dropping the HTTP address from the profile is the simplest way to stay HTTPS only.
- **Alternatives considered**: React + TypeScript with Vite in `web/` (the original plan,
  replaced by the constitution amendment); a Blazor Web App with server rendering (mixes the
  app into a server and blurs the API boundary); the full template with sample pages (demo
  code to delete); `--pwa` now (installability is a later feature).

## R10 — Frontend ↔ API connection and shared types

- **Decision** (amended 2026-12-18): deferred. When the app first calls the API, configure an
  `HttpClient` with the API's base address in `Doelloos.Web`, enable CORS for the app's origin
  in `Doelloos.Api`, and share request/response types through a small contracts project that
  references nothing (never `Doelloos.Domain`).
- **Rationale**: nothing calls the API yet; a contracts project without contracts is an
  empty shell (Principle V).
- **Alternatives considered**: referencing `Doelloos.Domain` from the app for its types
  (forbidden by Principle I); generating clients from OpenAPI now (nothing to generate).

## R11 — Moving the existing project

- **Decision**: `git mv Doelloos src/Doelloos.Api`, then rename `Doelloos.csproj` to
  `Doelloos.Api.csproj`. The namespace follows from the project name. Delete the
  untracked `bin/` and `obj/` folders before moving. The nested `Doelloos/.gitignore` is
  replaced by one root `.gitignore` (from `dotnet new gitignore`, extended with `.DS_Store`
  and `.idea/` entries).
- **Rationale**: `git mv` keeps file history (spec assumption); the staged rename
  `PijltjeWerpen.csproj → Doelloos.csproj` is absorbed into the same move, leaving no old
  names (SC-004).
- **Alternatives considered**: recreate the API with `dotnet new web` (loses history and
  settings).

## R12 — Architecture Decision Records

- **Decision**: `docs/adr/` with a short Markdown format (Context / Decision /
  Consequences). This feature adds `0001-repository-structure.md` (layout, dependency
  direction, deferral of persistence wiring), `0002-minimal-apis.md` and
  `0003-blazor-webassembly.md`.
- **Rationale**: constitution Principle V, FR-012.
- **Alternatives considered**: one combined ADR (two independent decisions are easier to
  supersede separately).

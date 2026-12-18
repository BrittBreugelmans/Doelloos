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
  `ImplicitUsings` and `TreatWarningsAsErrors` for every backend project. The project files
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

- **Decision**: Vite with the official `react-ts` template in `web/` (React + TypeScript), npm
  as package manager with `package-lock.json` committed, Node.js 24 LTS. **Only the template
  is added in this feature**; Tailwind + shadcn/ui, react-i18next, PWA support and Vitest
  arrive with the features that need them.
- **Rationale**: Vite is the current standard (Create React App is deprecated); the
  constitution requires React + TypeScript. Adding the rest now would be setup without a use
  (Principle V), and the spec says UI design and translations are separate features.
- **Alternatives considered**: Next.js (server rendering is not needed for an installable
  client app backed by an API); pnpm (one more tool to install for no gain at this size).

## R10 — Frontend ↔ API connection and shared types

- **Decision**: deferred. When the first API endpoint is consumed, add a Vite dev-server
  proxy to the API and generate TypeScript types from the API's OpenAPI document
  (`Microsoft.AspNetCore.OpenApi` + a generator such as `openapi-typescript`).
- **Rationale**: nothing calls the API yet; an empty OpenAPI document generates no types.
- **Alternatives considered**: wiring OpenAPI now (builds and docs with nothing in them).

## R11 — Moving the existing project

- **Decision**: `git mv Doelloos src/Doelloos.Api`, then rename `Doelloos.csproj` to
  `Doelloos.Api.csproj`. The namespace follows from the project name. Delete the
  untracked `bin/` and `obj/` folders before moving. The nested `Doelloos/.gitignore` is
  replaced by one root `.gitignore` (from `dotnet new gitignore`, extended with Node/Vite,
  `.DS_Store` and `.idea/` entries).
- **Rationale**: `git mv` keeps file history (spec assumption); the staged rename
  `PijltjeWerpen.csproj → Doelloos.csproj` is absorbed into the same move, leaving no old
  names (SC-004).
- **Alternatives considered**: recreate the API with `dotnet new web` (loses history and
  settings).

## R12 — Architecture Decision Records

- **Decision**: `docs/adr/` with a short Markdown format (Context / Decision /
  Consequences). This feature adds `0001-repository-structure.md` (layout, dependency
  direction, deferral of persistence wiring) and `0002-minimal-apis.md`.
- **Rationale**: constitution Principle V, FR-012.
- **Alternatives considered**: one combined ADR (two independent decisions are easier to
  supersede separately).

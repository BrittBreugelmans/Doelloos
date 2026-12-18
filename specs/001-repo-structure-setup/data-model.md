# Data Model: Repository Structure Setup

**Feature**: [spec.md](./spec.md) | **Date**: 2026-12-16

This feature stores no data: there are no domain entities, tables or migrations
(see [research.md](./research.md) R5). The "model" this feature defines is the set of projects
and the allowed dependencies between them, which later features MUST respect.

## Projects

| Project | Location | Kind | Purpose |
|---------|----------|------|---------|
| `Doelloos.Domain` | `src/Doelloos.Domain/` | Class library | All game rules (Principle I) |
| `Doelloos.Api` | `src/Doelloos.Api/` | ASP.NET Core Minimal API | Exposes the game rules over HTTPS |
| `Doelloos.Domain.Tests` | `tests/Doelloos.Domain.Tests/` | xUnit v3 test project | Proves the game rules |
| `Doelloos.Web` | `src/Doelloos.Web/` | Blazor WebAssembly app | Player-facing app |

## Allowed dependencies

```text
Doelloos.Api ──────────► Doelloos.Domain ◄────────── Doelloos.Domain.Tests
     ▲
     │ HTTPS (later feature)
     │
Doelloos.Web
```

| From | May depend on | MUST NOT depend on |
|------|---------------|--------------------|
| `Doelloos.Domain` | .NET base class library only | any repository project, ASP.NET Core, EF Core, Npgsql |
| `Doelloos.Api` | `Doelloos.Domain`, ASP.NET Core, (later) EF Core + Npgsql | `Doelloos.Domain.Tests`, `Doelloos.Web` |
| `Doelloos.Domain.Tests` | `Doelloos.Domain`, xUnit | `Doelloos.Api` |
| `Doelloos.Web` | Blazor WebAssembly packages; the API over HTTPS only | any repository project, `Doelloos.Domain` in particular; it never computes scores (Principle I) |

## Validation rules

- The domain dependency rule is checked automatically by the dependency-guard test
  (research R8) on every test run. The app rule is checked with
  `dotnet reference list --project src/Doelloos.Web` (expect no project references).
- Shared build settings (target framework, nullable, implicit usings, warnings as errors)
  come from the root `Directory.Build.props`; project files MUST NOT override them without a
  recorded reason.

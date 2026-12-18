# Contract: Developer Commands and Service Surface

**Feature**: [../spec.md](../spec.md) | **Date**: 2026-12-16

This feature's external interfaces are the commands developers rely on and the service's
single starter endpoint. Later features may extend them but MUST NOT break these commands
without updating the readme.

## Backend commands (run at the repository root)

| Command | Expected result | Covers |
|---------|-----------------|--------|
| `dotnet build` | Builds `Doelloos.Domain`, `Doelloos.Api`, `Doelloos.Web` and `Doelloos.Domain.Tests` from `Doelloos.slnx`; 0 errors, 0 warnings | FR-006, SC-001 |
| `dotnet test` | Discovers and passes ≥ 1 test (the domain dependency guard) | FR-005, SC-001 |
| `dotnet run --project src/Doelloos.Api --launch-profile https` | Service listens on `https://localhost:7252` | FR-003, US3 |

## App commands (run at the repository root)

| Command | Expected result | Covers |
|---------|-----------------|--------|
| `dotnet run --project src/Doelloos.Web --launch-profile https` | Serves the placeholder page on `https://localhost:7110` (HTTPS only) | FR-007, US4 |
| `dotnet publish src/Doelloos.Web -c Release` | Produces a production build with static files in `bin/Release/net10.0/publish/wwwroot/` | FR-007, US4 |

The app has no separate install step: `dotnet build` at the root restores and builds it with
the other projects.

## Service endpoint

| Method | Path | Response | Notes |
|--------|------|----------|-------|
| `GET` | `/` | `200 OK`, `text/plain`, a short fixed text proving the service runs | Starter only; replaced or removed by the first real API feature |

- Plain HTTP requests are redirected to HTTPS (constitution: HTTPS only).
- No other endpoints exist in this feature; there is no OpenAPI document yet (research R10).

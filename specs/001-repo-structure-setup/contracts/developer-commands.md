# Contract: Developer Commands and Service Surface

**Feature**: [../spec.md](../spec.md) | **Date**: 2026-12-16

This feature's external interfaces are the commands developers rely on and the service's
single starter endpoint. Later features may extend them but MUST NOT break these commands
without updating the readme.

## Backend commands (run at the repository root)

| Command | Expected result | Covers |
|---------|-----------------|--------|
| `dotnet build` | Builds `Doelloos.Domain`, `Doelloos.Api` and `Doelloos.Domain.Tests` from `Doelloos.slnx`; 0 errors, 0 warnings | FR-006, SC-001 |
| `dotnet test` | Discovers and passes ≥ 1 test (the domain dependency guard) | FR-005, SC-001 |
| `dotnet run --project src/Doelloos.Api --launch-profile https` | Service listens on `https://localhost:7252` | FR-003, US3 |

## Frontend commands (run in `web/`)

| Command | Expected result | Covers |
|---------|-----------------|--------|
| `npm ci` | Installs exactly the locked dependencies | FR-007 |
| `npm run dev` | Serves the placeholder page on the Vite dev server (default `http://localhost:5173`) | FR-007, US4 |
| `npm run build` | Type-checks and produces a production build in `web/dist/` | FR-007, US4 |
| `npm run lint` | Lints the app with the template's ESLint configuration; 0 errors | FR-007 |

## Service endpoint

| Method | Path | Response | Notes |
|--------|------|----------|-------|
| `GET` | `/` | `200 OK`, `text/plain`, a short fixed text proving the service runs | Starter only; replaced or removed by the first real API feature |

- Plain HTTP requests are redirected to HTTPS (constitution: HTTPS only).
- No other endpoints exist in this feature; there is no OpenAPI document yet (research R10).

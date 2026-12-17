# Quickstart: Validate the Repository Structure

**Feature**: [spec.md](./spec.md) | **Date**: 2026-12-16

Runs every acceptance scenario of the spec end to end. Commands and expected results are
defined in [contracts/developer-commands.md](./contracts/developer-commands.md); the allowed
project dependencies are in [data-model.md](./data-model.md).

## Prerequisites

- .NET SDK 10.0.4xx (matches `global.json`)
- Node.js 24 LTS with npm
- Local HTTPS certificate trusted once: `dotnet dev-certs https --trust`

## 1. Fresh clone builds and tests (US1, SC-001)

```bash
git clone <repo> doelloos-check && cd doelloos-check
dotnet build    # expect: 3 projects, 0 errors, 0 warnings
dotnet test     # expect: ≥ 1 passed, 0 failed
ls              # expect: src/ tests/ web/ docs/ Doelloos.slnx … and no Doelloos/ folder
```

## 2. Domain isolation (US2, SC-003)

```bash
dotnet list src/Doelloos.Domain reference         # expect: no project references
dotnet list src/Doelloos.Domain package           # expect: no packages
dotnet list src/Doelloos.Api reference            # expect: Doelloos.Domain
dotnet list tests/Doelloos.Domain.Tests reference # expect: Doelloos.Domain only
```

The dependency-guard test from step 1 enforces the same rule on every test run.

## 3. Service runs over HTTPS (US3)

```bash
dotnet run --project src/Doelloos.Api --launch-profile https
# in another terminal:
curl -i https://localhost:7252/          # expect: 200 OK with the starter text
curl -i http://localhost:5043/           # expect: redirect to https
ls src/Doelloos.Api/appsettings*.json src/Doelloos.Api/Properties/launchSettings.json
```

## 4. App skeleton runs and builds (US4, SC-002)

```bash
cd web
npm ci
npm run dev     # open the printed local address: placeholder page, no console errors
npm run build   # expect: success, output in web/dist/
npm run lint    # expect: 0 errors
```

## 5. Clean working tree and no old names (SC-004, SC-005)

```bash
git status --short                 # expect: no untracked bin/, obj/, node_modules/, dist/, .DS_Store, .idea/
git grep -i pijltjewerpen          # expect: no matches outside specs/ history notes
ls docs/adr/                       # expect: 0001-repository-structure.md, 0002-minimal-apis.md
```

# Quickstart: Validate the Repository Structure

**Feature**: [spec.md](./spec.md) | **Date**: 2026-12-16

Runs every acceptance scenario of the spec end to end. Commands and expected results are
defined in [contracts/developer-commands.md](./contracts/developer-commands.md); the allowed
project dependencies are in [data-model.md](./data-model.md).

## Prerequisites

- .NET SDK 10.0.4xx (matches `global.json`)
- Local HTTPS certificate trusted once: `dotnet dev-certs https --trust`

## 1. Fresh clone builds and tests (US1, SC-001)

```bash
git clone <repo> doelloos-check && cd doelloos-check
dotnet build    # expect: 4 projects, 0 errors, 0 warnings
dotnet test     # expect: ≥ 1 passed, 0 failed
ls              # expect: src/ tests/ docs/ Doelloos.slnx … and no Doelloos/ or web/ folder
```

## 2. Domain isolation (US2, SC-003)

```bash
dotnet reference list --project src/Doelloos.Domain         # expect: no project references
dotnet package list --project src/Doelloos.Domain           # expect: no packages
dotnet reference list --project src/Doelloos.Api            # expect: Doelloos.Domain
dotnet reference list --project tests/Doelloos.Domain.Tests # expect: Doelloos.Domain only
dotnet reference list --project src/Doelloos.Web            # expect: no project references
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
dotnet run --project src/Doelloos.Web --launch-profile https
# open https://localhost:7110: placeholder page, no errors in the browser console
dotnet publish src/Doelloos.Web -c Release   # expect: success, 0 warnings
```

## 5. Clean working tree and no old names (SC-004, SC-005)

```bash
git status --short                 # expect: no untracked bin/, obj/, .DS_Store, .idea/
git grep -i pijltjewerpen          # expect: no matches outside specs/ history notes
ls docs/adr/                       # expect: 0001-repository-structure.md, 0002-minimal-apis.md,
                                   #         0003-blazor-webassembly.md
```

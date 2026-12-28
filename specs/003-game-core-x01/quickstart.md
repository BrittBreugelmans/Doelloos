# Quickstart: Validate the Game Core

**Feature**: [spec.md](./spec.md) | **Date**: 2026-12-19

Phase 1 has no screen: the rules are validated entirely by the automated tests in
`tests/Doelloos.Domain.Tests`. Types and members are in
[contracts/domain-api.md](./contracts/domain-api.md).

## Prerequisites

- .NET SDK 10.0.4xx (as in spec 001)

## 1. Everything builds and passes (SC-001)

```bash
dotnet build    # expect: 4 projects, 0 warnings, 0 errors
dotnet test     # expect: all tests pass, including the dependency guard from spec 001, in < 10 s
```

## 2. Per user story

Each command runs the tests of one story (the folder names come from research R7):

```bash
dotnet test --filter-namespace "Doelloos.Domain.Tests.Darts"       # SC-002: 63 darts, impossible darts refused
dotnet test --filter-namespace "Doelloos.Domain.Tests.Games.X01"   # US1: 501/301 scenarios 1–12
dotnet test --filter-class "*UndoTests" --filter-class "*CorrectionTests"   # US2 scenarios 1–11, SC-003
dotnet test --filter-class "*GameSetupTests"                      # US3 scenarios 1–7
dotnet test --filter-namespace "Doelloos.Domain.Tests.Games.TestGames"   # US4, SC-005
```

Expected: every scenario of the spec has exactly one passing test with a name that matches it.

## 3. Isolation still holds (constitution Principle I)

```bash
dotnet reference list --project src/Doelloos.Domain   # expect: no project references
dotnet package list --project src/Doelloos.Domain     # expect: no packages
```

## 4. Extensibility (SC-005)

```bash
git diff --stat main -- src/Doelloos.Domain/Games/X01 tests/Doelloos.Domain.Tests/Games/X01
```

Run after adding the test-only game (User Story 4): the test game must not require changes in
these folders beyond the commits that created them.

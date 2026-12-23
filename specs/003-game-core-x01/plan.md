# Implementation Plan: Game Core and 501/301 Rules

**Branch**: `003-game-core-x01` | **Date**: 2026-12-19 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/003-game-core-x01/spec.md`

## Summary

Build the rules of Doelloos in `Doelloos.Domain`, without any screen or storage: a `Dart`
value type that can only hold the 63 real darts, a generic game contract
`IGameRules<TState>` (Strategy), and one shared `Game<TState>` that handles setup checks,
turn order, turn confirmation, correction, undo, closing and abandoning. 501/301 is the first
rules class (`X01Rules`). The game stores only its turns (lists of darts) and recomputes
everything else by replaying them, so undo and correction share one code path. Every
acceptance scenario becomes an xUnit test; a test-only game proves that new games need no
change to 501/301.

## Technical Context

**Language/Version**: C# on .NET 10 LTS (as in spec 001)

**Primary Dependencies**: none; base class library only (`System.Collections.Immutable` is part
of it)

**Storage**: N/A (phase 3)

**Testing**: xUnit v3 in `tests/Doelloos.Domain.Tests` (`dotnet test`, Microsoft.Testing.Platform)

**Target Platform**: any .NET 10 runtime; the library is later used by `Doelloos.Api`

**Project Type**: domain library inside the existing web application

**Performance Goals**: replaying a full game (a few hundred darts) is instant; the whole test
suite runs in < 10 s (SC-001)

**Constraints**: no dependency on ASP.NET Core, EF Core or the frontend (Principle I, guarded by
the existing test); immutable game state; 0 build warnings

**Scale/Scope**: about 10 domain types, 1 test-only game, about 60 tests

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle / Constraint | Gate | Status |
|------------------------|------|--------|
| I. Game logic isolated | All rules in `Doelloos.Domain`; no outside dependency; one place per rule | ✅ Pass: only the base class library; the keypad's valid darts come from `Dart.TryCreate`, not from a copy in the app (docs/design/dart-input.md) |
| II. Games extensible | Same contract for every game (Strategy); settings per game; no change to existing games | ✅ Pass: `IGameRules<TState>` + `X01Settings`; User Story 4 proves it with a test-only game |
| III. Rules tested (xUnit) | Every rule covered; bug fixes start with a failing test | ✅ Pass: one test per acceptance scenario, plus SC-002 and SC-003 |
| IV. Accessible, bilingual, mobile-first | No user-facing text or UI assumptions | ✅ N/A: no screen; `SetupError` is an enum, so the screen translates it later |
| V. Readable over clever | No abstraction without a second use case; English names; ADRs | ✅ Pass: the generic contract has a second use (the test game, then phases 4 and 5); ADR 0004 records the contract and replay |
| Tech: .NET LTS, xUnit | Stack | ✅ .NET 10, xUnit v3 |
| Security | No secrets, validated input | ✅ No secrets; all input is validated (`Dart`, `GameSetup`) |
| Language | Code in English | ✅ (ADRs follow the owner's choice to write them in Dutch) |

**Post-design re-check (after Phase 1)**: unchanged, all gates pass. No complexity tracking
needed.

## Project Structure

### Documentation (this feature)

```text
specs/003-game-core-x01/
├── plan.md              # This file
├── research.md          # Phase 0: decisions R1–R9
├── data-model.md        # Phase 1: types, rules and state transitions
├── quickstart.md        # Phase 1: how to validate
├── contracts/
│   └── domain-api.md    # Public API of the game core
└── tasks.md             # Phase 2 (/speckit-tasks, not created here)
```

### Source Code (repository root)

```text
src/Doelloos.Domain/
├── DomainAssembly.cs              # existing marker type
├── Darts/
│   ├── Multiplier.cs
│   └── Dart.cs
└── Games/
    ├── IGameRules.cs
    ├── DartResult.cs              # DartResult<TState>, DartOutcome
    ├── Game.cs                    # Game<TState>
    ├── GameStatus.cs
    ├── Turn.cs                    # Turn, TurnStatus
    ├── GameSetup.cs               # GameSetup, SetupError
    └── X01/
        ├── X01Settings.cs
        ├── X01State.cs
        └── X01Rules.cs

tests/Doelloos.Domain.Tests/
├── DomainDependencyTests.cs       # existing guard
├── Darts/
│   └── DartTests.cs               # SC-002
└── Games/
    ├── GameSetupTests.cs          # US3
    ├── UndoTests.cs               # US2 scenarios 1–7, 11; SC-003
    ├── CorrectionTests.cs         # US2 scenarios 8–10
    ├── X01/
    │   ├── X01ScoringTests.cs     # US1
    │   └── X01GameHelper.cs       # start a game and throw a list of darts
    └── TestGames/
        ├── FirstToHundredRules.cs # test-only game
        └── ExtensibilityTests.cs  # US4, SC-005

docs/adr/
└── 0004-game-contract-and-replay.md
```

**Structure Decision**: the existing projects from spec 001; no new project. Domain code is
grouped by concept (`Darts`, `Games`, one folder per game type), and the test project mirrors
that layout so each story's tests are easy to find and filter.

## Implementation Notes

- Order: (1) `Dart` and its tests; (2) `IGameRules`, `DartResult`, `X01Rules` with tests that
  call `ApplyDart` directly; (3) `GameSetup`; (4) `Game<TState>` with play, confirmation and
  the US1 tests; (5) undo and correction with the US2 tests and SC-003; (6) the test-only game;
  (7) ADR 0004.
- `Dart` and `X01Rules` were written test-first; from `Game<TState>` on, code comes first and its tests
  directly after, in the same story (owner's choice, 2026-12-23). A bug fix still starts with a failing test.
- `Game<TState>.Start` trims names; duplicates are checked on trimmed names, ignoring case.
- A prototype of this design built with 0 warnings and passed its tests (research R3), so the
  contract in [contracts/domain-api.md](./contracts/domain-api.md) is known to compile.

## Complexity Tracking

No violations to justify.

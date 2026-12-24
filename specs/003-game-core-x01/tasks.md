---

description: "Task list for spec 003: game core and 501/301 rules"
---

# Tasks: Game Core and 501/301 Rules

**Input**: Design documents from `/specs/003-game-core-x01/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/domain-api.md, quickstart.md

**Tests**: Requested. FR-018 and constitution Principle III require every acceptance scenario to be one
automated check. Phases 1 and 2 and T009 were done test-first. From T010 on (decision 2026-12-23) the code
comes first and its tests directly after, in the same story and before its checkpoint; the task IDs stay
the same, so each story lists its order. A bug fix still starts with a failing test (Principle III).

**Organization**: Tasks are grouped by user story so each story can be built and tested on its own.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on unfinished tasks)
- **[Story]**: Which user story this task belongs to (US1–US4)
- Paths are relative to the repository root

## Path Conventions

- Domain code: `src/Doelloos.Domain/` (folders `Darts/`, `Games/`, `Games/X01/`)
- Tests: `tests/Doelloos.Domain.Tests/` mirroring the same folders (research R7)
- Public signatures: [contracts/domain-api.md](./contracts/domain-api.md); refusals are in its "Refusals" table

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: Make sure the starting point is green. No new project or package is needed (plan: Structure Decision).

- [x] T001 Run `dotnet build` and `dotnet test` from the repository root on branch `003-game-core-x01` and confirm 0 warnings and the existing guard test in tests/Doelloos.Domain.Tests/DomainDependencyTests.cs passes

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: The dart model and the shared game contract types that every user story uses.

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

- [x] T002 Write tests in tests/Doelloos.Domain.Tests/Darts/DartTests.cs (namespace `Doelloos.Domain.Tests.Darts`), covering `data-model.md` `Dart.Segment`, `Dart.Multiplier`, `Dart.Value` and `Dart.IsDouble`: a `[Theory]` with `[MemberData]` over all 63 valid darts checking `Value` (SC-002); `IsDouble` true only for doubles 1–20 and `Dart.InnerBull` (FR-002); `Single/Double/Triple` with 0, 21 and 25 throw `ArgumentOutOfRangeException`; `TryCreate` returns `false` for triple bull, double and triple miss, and segments outside 0–20 and 25 (edge case "a dart that does not exist")
- [x] T003 [P] Create the `Multiplier` enum (Single = 1, Double = 2, Triple = 3) in src/Doelloos.Domain/Darts/Multiplier.cs
- [x] T004 Create the `Dart` readonly record struct with `BullSegment`, `Miss`, `OuterBull`, `InnerBull`, the `Single/Double/Triple` factories and `TryCreate` in src/Doelloos.Domain/Darts/Dart.cs, enforcing `data-model.md` `Dart.Segment` and `Dart.Multiplier` (the valid-combinations table) and computing `Dart.Value` and `Dart.IsDouble`; run `dotnet test --filter-namespace "Doelloos.Domain.Tests.Darts"` until green (depends on T003)
- [x] T005 [P] Create the `IGameRules<TState>` interface (`MinPlayers`, `Start`, `ApplyDart`) in src/Doelloos.Domain/Games/IGameRules.cs
- [x] T006 [P] Create `DartOutcome` and `DartResult<TState>` with the `Continue`, `Bust` and `Win` factories in src/Doelloos.Domain/Games/DartResult.cs
- [x] T007 [P] Create the `GameStatus` enum (InProgress, Finished, Closed, Abandoned) in src/Doelloos.Domain/Games/GameStatus.cs
- [x] T008 [P] Create `TurnStatus` (Open, Complete) and the `Turn` record (`data-model.md` `Turn.Player`, `Turn.Darts`, `Turn.Status`, `Turn.IsBust`) in src/Doelloos.Domain/Games/Turn.cs

**Checkpoint**: `dotnet build` has 0 warnings and the dart tests pass; the contract types exist.

---

## Phase 3: User Story 1 - Score a 501 or 301 game correctly (Priority: P1) 🎯 MVP

**Goal**: Darts are entered one by one into a game; 501/301 counts down, detects busts, needs a confirmed turn before the next player, and declares the winner.

**Independent Test**: `dotnet test --filter-namespace "Doelloos.Domain.Tests.Games.X01"`: scenarios 1–12 of User Story 1 each pass as one test.

### Tests for User Story 1 ⚠️

> **Order**: T009 (done test-first), T012–T014 (done), T010, T015, T016, then T011

- [x] T009 [P] [US1] Write tests that call `X01Rules.ApplyDart` directly in tests/Doelloos.Domain.Tests/Games/X01/X01RulesTests.cs (namespace `Doelloos.Domain.Tests.Games.X01`; a small addition to the plan's test tree, so the rules are proven before `Game` exists): one test per row of the `X01Rules.ApplyDart` table in data-model.md, `Start` gives every player the start score, a player on 1 with double out busts on every scoring dart and stays on 1 with a miss, and `X01Settings` with a start score other than 501 or 301 throws `ArgumentOutOfRangeException`
- [x] T010 [US1] Create the test helper in tests/Doelloos.Domain.Tests/Games/X01/X01GameHelper.cs: start an `X01Rules` game from settings and names, throw a list of darts and confirm each turn as soon as it is complete, a test that needs an unconfirmed last turn throws its last darts with `game.Throw` directly (used again by US2 and SC-003)
- [x] T011 [US1] Write acceptance tests through `Game<X01State>` in tests/Doelloos.Domain.Tests/Games/X01/X01ScoringTests.cs: one test per User Story 1 scenario 1–12, named after the scenario (research R7), plus the edge cases "bust on the first dart passes the turn after confirmation", "solo game: the turn comes back to the same player", "a dart after the game ended is refused", "an abandoned game has no winner and refuses darts", and "confirming an open turn is refused" (depends on T010)

### Implementation for User Story 1

- [x] T012 [P] [US1] Create the `X01Settings` record in src/Doelloos.Domain/Games/X01/X01Settings.cs, enforcing `data-model.md` `X01Settings.StartScore` (narrowed by the contract's Refusals table: anything other than 501 or 301 throws `ArgumentOutOfRangeException`) and `X01Settings.DoubleOut`
- [x] T013 [P] [US1] Create the `X01State` record with `data-model.md` `X01State.RemainingScores` (`ImmutableArray<int>`, one per player) in src/Doelloos.Domain/Games/X01/X01State.cs
- [x] T014 [US1] Implement `X01Rules` (`MinPlayers` = 1, `Start`, `ApplyDart` per the data-model.md table) in src/Doelloos.Domain/Games/X01/X01Rules.cs; T009 goes green (depends on T012, T013)
- [x] T015 [US1] Implement `Game<TState>` in src/Doelloos.Domain/Games/Game.cs: `Start` storing `data-model.md` `Game.Rules` and `Game.Players` (setup validation follows in US3), the stored list of turns and one `Recalculate` replay that computes `Game.State`, `Game.CurrentPlayer`, `Game.CurrentTurn`, `Game.Status` and `Game.Winners` (research R3: on a bust the state goes back to the start of the turn; on a win the game is finished), plus `Throw` and `ConfirmTurn` with the refusals from the contract (FR-003, FR-004, FR-011)
- [x] T016 [US1] Add `Close` (only when `Finished`) and `Abandon` (only when `InProgress`) to src/Doelloos.Domain/Games/Game.cs so that no action changes a `Closed` or `Abandoned` game (FR-012, FR-013, data-model.md "Game" state transitions); T011 goes green

**Checkpoint**: A full 501 or 301 game can be played dart by dart through `Game<X01State>`; US1 tests pass.

---

## Phase 4: User Story 2 - Correct a mistaken entry (Priority: P1)

**Goal**: Undo takes back the last dart (also across busts, confirmed turns and a win), and any dart of the open turn can be corrected with a recalculation.

**Independent Test**: `dotnet test --filter-class "*UndoTests" --filter-class "*CorrectionTests"`: scenarios 1–11 of User Story 2 and SC-003 pass.

### Tests for User Story 2 ⚠️

> **Order**: T019, T020, then T017, T018 and T021

- [x] T017 [P] [US2] Write tests in tests/Doelloos.Domain.Tests/Games/UndoTests.cs (namespace `Doelloos.Domain.Tests.Games`): one test per User Story 2 scenario 1–7 and 11, the edge case "undo back to before the very first dart gives the starting game", and SC-003 as a `[Theory]` over at least 3 complete games (one with a bust, one ending in a win) that for every *k* compares "all darts, then *k* undos" with "only the first darts" via X01GameHelper.cs. Compare `State.RemainingScores`, `CurrentPlayer`, `CurrentTurn` (player, darts, status, bust), `Status` and `Winners` value by value: records that hold an `ImmutableArray` or a list compare by reference, so `Assert.Equal` on the whole record is not enough
- [x] T018 [P] [US2] Write tests in tests/Doelloos.Domain.Tests/Games/CorrectionTests.cs: one test per User Story 2 scenario 8–10, plus the edge cases "correcting a winning dart into a non-winning one puts the game back in progress", "a dart of the game-ending turn can be corrected until the game is closed", "correcting after Close or Abandon is refused" and "an index outside the current turn is refused" (FR-019, contract Refusals)

### Implementation for User Story 2

- [x] T019 [US2] Implement `Undo` in src/Doelloos.Domain/Games/Game.cs: remove an empty last turn (which also removes the confirmation of the turn before it), then remove the last dart and recalculate; no-op with no darts or in a `Closed` or `Abandoned` game (FR-014, FR-015); T017 goes green
- [x] T020 [US2] Implement `CorrectDart(index, dart)` in src/Doelloos.Domain/Games/Game.cs: replace the dart in the current, unconfirmed turn and recalculate, letting the replay drop the darts after a bust or a win (FR-019); T018 goes green
- [x] T021 [US2] Add the SC-004 test to tests/Doelloos.Domain.Tests/Games/X01/X01ScoringTests.cs: a complete 2-player 501 game with double out, at least one bust and one undo, whose final scores and winner match a hand calculation written in the test as a comment

**Checkpoint**: US1 and US2 both pass; mistakes can be undone or corrected at every point of a game.

---

## Phase 5: User Story 3 - Set up a game with valid choices only (Priority: P2)

**Goal**: Only valid setups start a game; settings and order stay fixed once it runs.

**Independent Test**: `dotnet test --filter-class "*GameSetupTests"`: scenarios 1–7 of User Story 3 pass.

### Tests for User Story 3 ⚠️

> **Order**: T023, T024, then T022

- [x] T022 [US3] Write tests in tests/Doelloos.Domain.Tests/Games/GameSetupTests.cs: one test per User Story 3 scenario 1–7 (`GameSetup.Validate` returns the right `SetupError`s and `Game.Start` throws `ArgumentException`; scenario 6 shows that `Game.Rules` and its `X01Settings` have no way to change after the start and that a changed copy of the settings does not affect the running game), plus "names are trimmed" and "Jan" vs " jan " counting as a duplicate

### Implementation for User Story 3

- [x] T023 [US3] Create `SetupError` and `GameSetup` (`MaxPlayers` = 5, `Validate(playerNames, minPlayers)`) in src/Doelloos.Domain/Games/GameSetup.cs, enforcing `data-model.md` `Game.Players` (1–5, at least `MinPlayers`, non-empty, unique ignoring case on trimmed names)
- [x] T024 [US3] Make `Game<TState>.Start` in src/Doelloos.Domain/Games/Game.cs trim the names, call `GameSetup.Validate` with `Rules.MinPlayers` and throw `ArgumentException` listing the errors (FR-005 – FR-008); T022 goes green and the US1/US2 tests stay green

**Checkpoint**: Every game starts from a valid setup; US1–US3 pass.

---

## Phase 6: User Story 4 - New games use the same foundation (Priority: P3)

**Goal**: Prove that a new game needs only its own rules class, with no change to 501/301.

**Independent Test**: `dotnet test --filter-namespace "Doelloos.Domain.Tests.Games.TestGames"` passes, and the X01 folders are unchanged by this phase.

- [ ] T025 [P] [US4] Create the test-only game `FirstToHundredRules : IGameRules<...>` in tests/Doelloos.Domain.Tests/Games/TestGames/FirstToHundredRules.cs: every dart adds its value to the player's total, no busts, the first player to reach 100 or more wins
- [ ] T026 [US4] Write tests in tests/Doelloos.Domain.Tests/Games/TestGames/ExtensibilityTests.cs: User Story 4 scenario 1 (darts, a confirmed turn change, an undo and a win behave as in 501/301) and scenario 2 (the X01 tests run unchanged); no file in src/Doelloos.Domain/Games/X01 or tests/Doelloos.Domain.Tests/Games/X01 is touched (depends on T025)
- [ ] T027 [US4] Run quickstart.md step 4 (`git diff --stat` on the X01 folders since the US1/US2 commits) and confirm SC-005: 0 changes caused by the test-only game

**Checkpoint**: All four user stories pass independently.

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Record the design decisions and validate the whole feature.

- [ ] T028 [P] Write docs/adr/0004-game-contract-and-replay.md from docs/adr/template_ADR.md, in Dutch bullet points like ADRs 0001–0003: the generic `IGameRules<TState>` contract (research R2) and replay-based undo and correction (research R3, R9)
- [ ] T029 Check SC-001: every acceptance scenario of spec.md (US1 1–12, US2 1–11, US3 1–7, US4 1–2) maps to exactly one test whose name matches it; add or rename tests where needed in tests/Doelloos.Domain.Tests/
- [ ] T030 Run quickstart.md steps 1–3 from the repository root: `dotnet build` with 0 warnings, `dotnet test` all green in under 10 seconds, each per-story filter command, and `dotnet reference list` / `dotnet package list` for src/Doelloos.Domain showing nothing (Principle I)

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: no dependencies
- **Foundational (Phase 2)**: after Setup; blocks every user story
- **US1 (Phase 3)**: after Foundational; builds `Game<TState>` and `X01Rules`
- **US2 (Phase 4)**: after US1, because undo and correction extend `Game.cs` and reuse X01GameHelper.cs
- **US3 (Phase 5)**: after Foundational in principle, but it changes `Game.Start`, so it is easiest after US1; it does not need US2
- **US4 (Phase 6)**: after US1 and US2 (scenario 1 uses undo)
- **Polish (Phase 7)**: after all stories; T028 can start any time after US2

### Within Each User Story

- Code first, then its tests in the same story (from T010 on); a bug fix starts with a failing test
- Value types (`X01Settings`, `X01State`) before `X01Rules`; `X01Rules` before `Game`
- Commit after each green checkpoint

### Parallel Opportunities

- T003, T005, T006, T007, T008: separate files, no dependencies on each other
- T009 can be written while T012 and T013 are created
- T017 and T018: separate test files
- T025 alongside T028

---

## Parallel Example: User Story 2

```text
Write together (separate files):
  T017 tests/Doelloos.Domain.Tests/Games/UndoTests.cs
  T018 tests/Doelloos.Domain.Tests/Games/CorrectionTests.cs
Then one at a time (same file, Game.cs):
  T019 Undo
  T020 CorrectDart
```

---

## Implementation Strategy

### MVP First (User Story 1 only)

1. Phase 1 and Phase 2: darts and contract types
2. Phase 3: a 501/301 game can be played and scored
3. **Stop and validate**: `dotnet test --filter-namespace "Doelloos.Domain.Tests.Games.X01"`

### Incremental Delivery

1. US1: scoring (MVP)
2. US2: undo and correction, which complete the P1 promise
3. US3: setup checks
4. US4: proof of extensibility, then ADR 0004 and the final validation

### Guided learning

Britt writes the code and tests; Claude gives one phase at a time with the why behind each task, then reviews and ticks
the tasks here.

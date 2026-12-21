# Research: Game Core and 501/301 Rules

**Feature**: [spec.md](./spec.md) | **Date**: 2026-12-19

All decisions stay inside `Doelloos.Domain` and use only the .NET base class library, so the
dependency guard from spec 001 keeps passing.

## R1 — Dart model

- **Decision**: `Dart` is a `readonly record struct` with a `Segment` (1–20, or 25 for the
  bull, 0 for a miss) and a `Multiplier` enum (`Single = 1`, `Double = 2`, `Triple = 3`). The
  constructor is private; darts are made with factory methods (`Dart.Single(20)`,
  `Dart.Double(16)`, `Dart.Triple(5)`, `Dart.OuterBull`, `Dart.InnerBull`, `Dart.Miss`) and
  `Dart.TryCreate(segment, multiplier, out dart)` for input that may be invalid. `Value` is
  `Segment × Multiplier`; `IsDouble` is true for a double and for the inner bull.
- **Rationale**: the inner bull as "bull, double" matches the keypad (`2x` `B`,
  docs/design/dart-input.md) and makes `IsDouble` fall out naturally for double out (spec
  FR-002). A value type with value equality makes darts easy to compare in tests. A private
  constructor means an impossible dart (triple bull, segment 21) cannot exist (FR-001,
  SC-002).
- **Alternatives considered**: one enum with 63 members (unreadable); a `Ring` enum with
  `OuterBull`/`InnerBull` members next to `Single`/`Double`/`Triple` (two ways to say
  "double", so `IsDouble` needs special cases); a class (reference equality by default).

## R2 — The game contract (Strategy)

- **Decision**: a generic interface `IGameRules<TState>` per game type, with
  `MinPlayers`, `Start(playerCount)` and `ApplyDart(state, player, dart)`. `ApplyDart` returns
  a `DartResult<TState>`: continue with a new state, bust, or win with the winners. A shared
  class `Game<TState>` does everything else: setup checks, turn order, turns of 3 darts,
  confirmation, correction, undo, closing and abandoning. 501/301 is `X01Rules` with
  `X01Settings` and `X01State`.
- **Rationale**: Principle II (Strategy, Open/Closed) and spec FR-016/FR-017: a new game is one
  new rules class and its state, with no change to `Game<TState>` or to 501/301. `TState` is
  generic because every game keeps different state (remaining scores, targets, hits and
  penalties for all players); a Cut-throat dart changes other players' scores, so rules see
  the whole game state, not one player. The rules never need to know about turns or undo:
  a bust is reported, and `Game` restores the start-of-turn state.
- **Alternatives considered**: an abstract base class `Game` with a subclass per game type
  (mixes the shared turn logic with each game's rules; easy to break the base by overriding);
  a non-generic interface with `object` state (casts everywhere, no compiler help); turn
  handling inside each rules class (duplicated in every game).

## R3 — Undo and correction: recompute from the list of actions

- **Decision**: a game stores only its setup and a list of turns, each a list of up to 3
  darts; every turn except the last one is confirmed. Everything else (scores, whose turn,
  turn status, winner) is computed by replaying those darts through the rules, from the start
  state. Confirming adds an empty turn; undo removes the last dart (first dropping an empty
  last turn, which un-confirms the turn before it); correction replaces one dart of the last
  turn; after every change, the state is computed again. While replaying, a dart after a bust or a
  win in the same turn is dropped (spec FR-019).
- **Rationale**: one code path computes the state, so undo, correction and normal play can
  never disagree (FR-014, FR-019, SC-003). The rules stay simple: they only move forward. A
  501 game has at most a few hundred darts, so replaying is instant. The action list is also
  exactly what phase 3 needs to store "every dart" (spec 002 FR-015).
- **Checked**: a prototype of this design (contract, replay, undo, correction, 63 darts) built
  with 0 warnings and passed its tests on 2026-12-19.
- **Alternatives considered**: a flat list of "dart thrown" and "turn confirmed" actions (the
  same idea with more bookkeeping); a snapshot of the state before every dart (memento: more memory
  and a second place where state lives); an "undo" method per rule that reverses a dart
  (every game must implement and test the reverse of every rule, and Cut-throat penalties are
  easy to get wrong).

## R4 — State objects and equality

- **Decision**: every `TState` is an immutable `record`; lists in it use
  `ImmutableArray<T>` (`System.Collections.Immutable`, part of the base class library).
  `X01State` holds `ImmutableArray<int> RemainingScores`. Tests compare states by their
  contents (`Assert.Equal` on the arrays), not with `==` on the record, because record
  equality compares `ImmutableArray` by reference.
- **Rationale**: replay (R3) only works if applying a dart never changes an earlier state;
  immutability makes that impossible to break by accident.
- **Alternatives considered**: mutable state with copies (easy to forget a copy); a custom
  `Equals` on every state record (extra code per game for a test convenience).

## R5 — Refusals: validation results and exceptions

- **Decision**: setup input comes from people, so `GameSetup.Validate(playerNames, rules)`
  returns the list of problems (`SetupError`: `NoPlayers`, `TooManyPlayers`,
  `TooFewPlayers`, `EmptyName`, `DuplicateName`) and `Game<TState>.Start` throws an
  `ArgumentException` when the setup is invalid. Actions that the screen should never offer
  (a fourth dart, a dart after the game ended, correcting a confirmed turn) throw an
  `InvalidOperationException` and leave the game unchanged. Undo when there is nothing to undo
  or the game is closed is a no-op, as the spec says (FR-015).
- **Rationale**: the play screen shows setup problems to the player, so they must be data.
  Everything else is prevented by the screen (disabled keys, docs/design/dart-input.md), so
  reaching it is a programming error that should fail loudly in tests.
- **Alternatives considered**: a `Result<T>` type for every action (more code for errors the UI
  prevents); exceptions for setup too (the screen would need try/catch to show a message).

## R6 — Players in this phase

- **Decision**: a game gets an ordered list of player names; the index in that list is the
  player's seat and throwing order. Names are trimmed and compared with
  `StringComparer.OrdinalIgnoreCase` for duplicates. `MaxPlayers` is 5 for every game;
  `MinPlayers` comes from the rules (1 for 501/301, 2 for Cut-throat later).
- **Rationale**: saved players arrive in phase 3 (spec 002); until then a name per seat is all
  the rules need, and an index keeps the rules free of names.
- **Alternatives considered**: a `Player` record with an id now (no use for an id before
  storage exists; Principle V).

## R7 — Tests

- **Decision**: xUnit v3 in `tests/Doelloos.Domain.Tests`, folders mirroring the domain
  (`Darts/`, `Games/`, `Games/X01/`). One test per acceptance scenario, named after the
  scenario (`DoubleOut_OnFortyWithDoubleTwenty_Wins`). `[Theory]` with `[MemberData]` for the
  63 valid darts and the impossible ones (SC-002). A test-only `FirstToHundredRules` in
  `Games/TestGames/` proves the contract (User Story 4). A small helper starts a game and
  throws a sequence of darts, so each test reads like its scenario.
- **Rationale**: constitution Principle III; scenario names make a failing test point at the
  rule it breaks.
- **Alternatives considered**: FluentAssertions or Shouldly (a package for nicer messages; not
  needed yet, Principle V); property-based testing for SC-003 (an extra package; three
  complete scripted games cover it).

## R8 — Statuses

- **Decision**: `GameStatus` is `InProgress`, `Finished`, `Closed` or `Abandoned`.
  `TurnStatus` is `Open` (darts can be added) or `Complete` (3 darts, a bust or a win; waiting
  for confirmation). A confirmed turn is history and has no status of its own.
- **Rationale**: these are exactly the states the spec names (FR-003, FR-004, FR-009, FR-012,
  FR-013); the transitions are in data-model.md.

## R9 — Decision record

- **Decision**: add `docs/adr/0004-game-contract-and-replay.md` with the game contract (R2) and
  replay-based undo (R3).
- **Rationale**: these two choices shape every later game; constitution Principle V asks for an
  ADR for significant decisions.

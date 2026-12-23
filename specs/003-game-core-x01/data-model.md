# Data Model: Game Core and 501/301 Rules

**Feature**: [spec.md](./spec.md) | **Date**: 2026-12-19

Nothing is stored in this phase. These are the in-memory types in `Doelloos.Domain`; the
public members are listed in [contracts/domain-api.md](./contracts/domain-api.md).

## Dart (`Doelloos.Domain.Darts`)

| Field | Type | Rules |
|-------|------|-------|
| `Segment` | `int` | 1–20, 25 (bull) or 0 (miss) |
| `Multiplier` | `Multiplier` | `Single`, `Double` or `Triple` |
| `Value` | `int` (computed) | `Segment × (int)Multiplier` |
| `IsDouble` | `bool` (computed) | `Multiplier == Double` (double 1–20 or inner bull) |

Valid combinations (63, SC-002):

| Segment | Single | Double | Triple |
|---------|--------|--------|--------|
| 1–20 | ✅ | ✅ | ✅ |
| 25 (bull) | ✅ outer bull | ✅ inner bull | ❌ |
| 0 (miss) | ✅ | ❌ | ❌ |

## Game rules (Strategy, `Doelloos.Domain.Games`)

| Type | Purpose |
|------|---------|
| `IGameRules<TState>` | Contract every game type implements: `MinPlayers`, `Start`, `ApplyDart` |
| `DartResult<TState>` | What one dart did: `Continue` (new state), `Bust`, or `Win` (new state and winners) |
| `X01Settings` | `StartScore` (501 or 301), `DoubleOut` (bool) |
| `X01State` | `RemainingScores`: one score per player |
| `X01Rules` | `IGameRules<X01State>` for 501/301 (spec 002 FR-020 – FR-026) |

`X01Rules.ApplyDart` for the player's remaining score `r` and dart value `v` (spec 002 FR-024):

| Condition | Result |
|-----------|--------|
| `r − v < 0` | Bust |
| double out, `v > 0` and `r − v == 1` | Bust (a miss on 1 keeps the player on 1) |
| `r − v == 0` and (no double out or `dart.IsDouble`) | Win, winner = this player |
| `r − v == 0` otherwise | Bust |
| otherwise | Continue with `r − v` |

## Game (`Doelloos.Domain.Games.Game<TState>`)

| Field | Type | Rules |
|-------|------|-------|
| `Rules` | `IGameRules<TState>` | Fixed at start (FR-008) |
| `Players` | `IReadOnlyList<string>` | 1–5 (≥ `MinPlayers`), non-empty, unique ignoring case; order = throwing order |
| turns | list of turns, each a list of 0–3 `Dart`s | The only stored data; every turn but the last is confirmed; everything below is computed from it (research R3) |
| `Status` | `GameStatus` | See state transitions |
| `State` | `TState` | Result of replaying the actions |
| `CurrentPlayer` | `int` | Index into `Players` |
| `CurrentTurn` | `Turn` | Darts of the current turn and its `TurnStatus` |
| `Winners` | `IReadOnlyList<int>` | Empty until the game is finished |

### Turn

| Field | Type | Rules |
|-------|------|-------|
| `Player` | `int` | Whose turn |
| `Darts` | `IReadOnlyList<Dart>` | 0–3 darts |
| `Status` | `TurnStatus` | `Open` or `Complete` |
| `IsBust` | `bool` | The last dart was a bust |

## State transitions

### Turn

```text
Open ──dart (1st/2nd, no bust/win)──► Open
Open ──3rd dart, bust or win──► Complete
Complete ──ConfirmTurn──► (history; next player's turn is Open)
Open/Complete ──CorrectDart──► recalculated: Open or Complete
Complete ──Undo──► Open (last dart removed)
confirmed ──Undo──► Complete … Open (confirmation and last dart removed)
```

### Game

```text
            Throw (winning dart)
InProgress ─────────────────────► Finished ──Close──► Closed (final)
    ▲  │                              │
    │  └──Abandon──► Abandoned        │
    └──────Undo / CorrectDart─────────┘  (only while not Closed)
```

- No action changes a `Closed` or `Abandoned` game; `Undo` on them is a no-op.
- A finished game needs no turn confirmation (spec FR-004).

## Validation rules

| Rule | Where | Spec |
|------|-------|------|
| Only the 63 valid darts exist | `Dart` factories / `TryCreate` | FR-001, SC-002 |
| 1–5 players, at least `MinPlayers`, non-empty and unique names | `GameSetup.Validate` | FR-005 – FR-007 |
| No dart when the turn is `Complete` or the game is not `InProgress` | `Game.Throw` | FR-003, FR-011 |
| Correction only in the current, unconfirmed turn, while not `Closed` | `Game.CorrectDart` | FR-019 |
| Confirmation only when the turn is `Complete` and the game is `InProgress` | `Game.ConfirmTurn` | FR-004 |

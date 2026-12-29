# Data Model: Play 501/301 on One Device

**Feature**: [spec.md](./spec.md) | **Date**: 2026-12-29

Three layers, each with its own types. Only the domain knows rules; the other two only carry
data.

## 1. Domain additions (`Doelloos.Domain`)

| Member | Kind | Description |
|--------|------|-------------|
| `Game<TState>.Turns` | `IReadOnlyList<Turn>` | Every turn so far, in order; the last one is `CurrentTurn` (research R2). |
| `Game<TState>.Restore(rules, playerNames, turns, closed, abandoned)` | static factory | Rebuilds a game from stored darts (`IReadOnlyList<IReadOnlyList<Dart>>`); same setup checks as `Start`; `closed` requires a winner, `abandoned` requires no winner. |
| `SetupProblem(SetupError Error, int? PlayerIndex)` | record | One problem; `PlayerIndex` is set for `EmptyName` and `DuplicateName` (every name involved). |
| `SetupError.NameTooLong` | enum value | New: a trimmed name longer than `GameSetup.MaxNameLength` (50). |
| `GameSetup.Check(playerNames, minPlayers)` | static method | Returns `IReadOnlyList<SetupProblem>`; `Validate` returns its distinct `Error` values (research R7). |

Nothing else in the domain changes; `X01Rules`, `X01Settings` and `X01State` stay as they are.

## 2. Stored data (`Doelloos.Api`, PostgreSQL)

### `games`

| Column | Type | Rules |
|--------|------|-------|
| `id` | uuid | primary key, Guid v7, created by the Api |
| `game_type` | text | `"x01"` in this phase |
| `start_score` | integer | 501 or 301 |
| `double_out` | boolean | |
| `closed` | boolean | true only for a game with a winner |
| `abandoned` | boolean | never true together with `closed` |
| `turn_count` | integer | number of turns, including an empty last turn (≥ 1) |
| `created_at` | timestamptz | set by the Api |

### `game_players`

| Column | Type | Rules |
|--------|------|-------|
| `game_id` | uuid | foreign key to `games`, part of the primary key |
| `position` | integer | 0–4, part of the primary key; turn order |
| `name` | text | trimmed, 1–50 characters |

### `game_darts`

| Column | Type | Rules |
|--------|------|-------|
| `game_id` | uuid | foreign key to `games`, part of the primary key |
| `turn_index` | integer | 0-based, part of the primary key |
| `dart_index` | integer | 0–2, part of the primary key |
| `segment` | integer | 0, 1–20 or 25 |
| `multiplier` | integer | 1, 2 or 3 |

An empty last turn (the turn just confirmed) has no rows in `game_darts`; `turn_count` keeps
it, so the Api rebuilds exactly `turn_count` lists of darts and passes them to `Restore`. The Api
never decides itself whether a turn is complete.

Not stored: scores, current player, busts, winner, status "finished". They follow from the
darts (ADR 0004).

**Name length** *(confirmed by the owner)*: 50 characters is a new limit, chosen to keep the screen
readable and the database column bounded; the spec sets none. Because it is a setup rule, it
lives in the domain (`GameSetup`), not in the Api.

## 3. Contract types (`Doelloos.Contracts`)

Records exchanged over HTTP; JSON with camelCase names. See
[contracts/http-api.md](./contracts/http-api.md) for which request uses which type.

### Requests

| Type | Fields |
|------|--------|
| `StartGameRequest` | `StartScore` (int, 501 or 301), `DoubleOut` (bool), `PlayerNames` (list of string, 1–5) |
| `SetupCheckRequest` | `PlayerNames` (list of string) |
| `DartDto` | `Segment` (int), `Multiplier` (`MultiplierDto`) |
| `CorrectDartRequest` | `Position` (int, 0–2), `Dart` (`DartDto`) |

### Responses

| Type | Fields |
|------|--------|
| `GameStanding` | `GameId` (Guid), `StartScore`, `DoubleOut`, `Status` (`GameStatusDto`), `Players` (list of `PlayerStanding`), `CurrentPlayer` (int, position), `CurrentTurn` (`TurnDto`), `PreviousTurn` (`TurnDto?`), `Winners` (list of string, empty until someone wins; research R15) |
| `PlayerStanding` | `Name`, `RemainingScore` |
| `TurnDto` | `Player` (int, position), `Darts` (list of `DartDto`), `Total` (int), `IsBust` (bool) |
| `SetupProblemDto` | `Error` (`SetupErrorDto`), `PlayerIndex` (int?) |

### Enums

| Type | Values |
|------|--------|
| `MultiplierDto` | `Single = 1`, `Double = 2`, `Triple = 3` |
| `GameStatusDto` | `InProgress`, `Finished`, `Closed`, `Abandoned` |
| `SetupErrorDto` | `NoPlayers`, `TooFewPlayers`, `TooManyPlayers`, `EmptyName`, `DuplicateName`, `NameTooLong` |

`Total` is computed by the Api from the domain's dart values, never by Web.

## State transitions (from spec 003, unchanged)

```text
InProgress ──win──▶ Finished ──close──▶ Closed
    │  ▲               │
    │  └────undo───────┘
    └──abandon──▶ Abandoned
```

Web forgets the stored game id on `Closed` and `Abandoned` (research R9).

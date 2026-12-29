# Research: Play 501/301 on One Device

**Feature**: [spec.md](./spec.md) | **Date**: 2026-12-29

The owner's input for this plan (Web → Api → Domain, the requests, the standing, the storage)
is the starting point. Decisions R6, R7, R15, R16 and the name limit went beyond or differed from
that input; the owner confirmed them on 2026-12-29.

## R1 — Shared contract types: a `Doelloos.Contracts` project

- **Decision**: a new class library `src/Doelloos.Contracts` holds the request and response
  types (records) and enums exchanged over HTTP. It references nothing. `Doelloos.Api` and
  `Doelloos.Web` both reference it; `Doelloos.Web` still never references `Doelloos.Domain`.
  This changes ADR 0001 ("Web depends on no project"), so it is recorded in ADR 0005.
- **Rationale**: ADR 0003 already said "types are shared later through a separate contracts
  project". One definition of each message means Web and Api cannot drift apart, without Web
  seeing any rule (Principle I). Contracts hold data only, no logic.
- **Alternatives considered**: copy the types into both projects (they drift; a renamed field
  breaks at run time instead of at build time); let Web reference Domain (forbidden by
  Principle I).

## R2 — What the game core must add: `Turns` and `Restore`

- **Decision**: two additions to `Game<TState>` in `Doelloos.Domain`, nothing else changes:
  1. `Turns`: a read-only list of every `Turn` (player, darts, status, bust). `Recalculate()`
     already builds a `Turn` for every turn; it now keeps them in a list, and `CurrentTurn`
     becomes the last one.
  2. `Game<TState>.Restore(rules, playerNames, turns, closed, abandoned)`: rebuilds a game from
     stored darts, then calls `Recalculate()`. It runs the same setup checks as `Start`.
- **Rationale**: the Api must save every dart and rebuild the game on the next request
  (spec FR-017), but `_turns` is private and the only way in is `Start`. Without `Turns` the
  Api would have to keep its own copy of the darts and repeat what `Recalculate()` does (for
  example dropping darts after a bust when a dart is corrected): the same rule in two places
  (Principle I). `Turns` also gives the previous turn's bust after the turn has passed (R3).
  `X01Rules` does not change, so spec 003 SC-005 still holds.
- **Tests**: `Restore` with the `Turns` of any game gives a game equal to it (same idea as the
  SC-003 test of spec 003); restoring an abandoned or closed game keeps its status.
- **Alternatives considered**: rebuild by replaying `Throw`/`ConfirmTurn` calls from the Api
  (works for rebuilding, but saving still needs `Turns`, and the Api must know when to
  confirm); snapshot the whole state as JSON (stores derived data, against ADR 0004).

## R3 — Turns are confirmed by the Api; the standing shows the previous turn

- **Decision**: after every `Throw`, the Api calls `ConfirmTurn()` when the current turn is
  complete and the game is still in progress (third dart or bust). A win needs no
  confirmation: the game is finished. The standing has a `PreviousTurn` (player, darts, total,
  bust) next to the `CurrentTurn`.
- **Rationale**: owner's choice ("automatically on ✓", docs/design/dart-input.md). Because the
  turn passes at once, the bust is in the turn that just ended; without `PreviousTurn` the
  screen could not show it (spec FR-008). Undo from the next player's empty turn already
  un-confirms the turn (spec 003 R3), so nothing else changes.
- **Alternatives considered**: a separate "confirm turn" request (the owner chose not to);
  waiting with confirming until the next dart (the bust would show, but the screen would say
  the wrong player is up).

## R4 — Storage: PostgreSQL with EF Core, darts in their own table

- **Decision**: EF Core with the Npgsql provider (constitution). Three tables:
  `games` (id, game type, start score, double out, closed, abandoned, turn count, created at),
  `game_players` (game id, position, name) and `game_darts` (game id, turn index, dart index,
  segment, multiplier). The id is a `Guid` (version 7). Each request loads the game with its
  players and darts, rebuilds it with `Restore`, applies the action and replaces the stored
  darts of that game in one transaction. Scores, current player, busts and the winner are not
  stored (ADR 0004).
- **Rationale**: owner's input. A table of darts is what phase 3 needs for history and phase 6
  for statistics (spec 002 FR-015). A game has at most a few hundred darts, so replacing them
  is cheap and much simpler than working out which darts changed. A random `Guid` cannot be
  guessed, which matters because knowing the id is enough to play (spec Assumptions).
- **Alternatives considered**: darts as one JSON column (simpler now, harder to query in
  phase 6); keep games in memory in the Api (lost on every restart: fails spec FR-017).

## R5 — Endpoints: Minimal API, one group per feature

- **Decision**: per ADR 0002, a static class `GameEndpoints` maps the group `/api/games`
  (see [contracts/http-api.md](./contracts/http-api.md)). Input is checked with the built-in
  validation (`AddValidation()`); errors use Problem Details: 400 for invalid input, 404 for an
  unknown game, 409 for an action the game refuses (for example a dart after the game ended).
  The domain's `InvalidOperationException` and `ArgumentException` become 409 and 400.
- **Rationale**: ADR 0002, constitution "all API input MUST be validated". The 7 requests are
  the owner's.

## R6 — The list of valid darts: once, not in every standing *(confirmed)*

- **Decision**: a separate request `GET /api/darts` returns the 63 valid darts, built from
  `Dart.TryCreate` in the domain. Web asks once when the app starts and keeps the list.
- **Rationale**: which darts exist never changes during a game, or between games (spec 003
  FR-001): sending the same 63 darts with every standing adds nothing.
- **Differs from**: the owner's input, which put the list in the standing. Both work; this is
  smaller and simpler.

## R7 — Live name check on the players step *(confirmed)*

- **Decision**: a request `POST /api/games/setup-check` with the names returns the problems,
  each with the position of the name it concerns. The domain gets `GameSetup.Check`, which
  returns those problems with positions; the existing `GameSetup.Validate` keeps working on top
  of it, so its tests do not change. Web calls it shortly after the user stops typing.
- **Rationale**: spec FR-004 asks for the reason at the name, while typing, but the rule
  (unique ignoring case and spaces, not empty, 1–5) lives in the domain (Principle I). Web may
  not check it itself.
- **Alternatives considered**: check only when "Start game" is pressed (the spec asks for
  "Start game" to be disabled while invalid); repeat the checks in Web (the same rule in two
  places, against Principle I).

## R8 — Keypad: Web builds a candidate, the valid list decides

- **Decision**: a plain C# class `DartInput` in Web keeps the keys pressed so far and turns them
  into a candidate (segment, multiplier). A key is enabled when at least one valid dart from
  the list of R6 can still be reached by pressing it. `✓` is enabled when the keys form a
  valid dart. Web never computes a score.
- **Rationale**: docs/design/dart-input.md ("the keypad only builds a candidate dart; whether
  that dart exists is decided by the game rules"). The enabled-key tables of that document
  follow from the list, so no rule is copied.
- **Tests**: every example and every enabled-keys table in dart-input.md becomes a test.

## R9 — What the browser remembers: local storage

- **Decision**: two keys in `localStorage`, through `IJSRuntime` (no extra package):
  `doelloos.gameId` and `doelloos.culture`. The game id is removed after close or abandon, and
  when the Api answers 404 or reports the game as closed or abandoned.
- **Rationale**: owner's input; `localStorage` survives closing the app, `sessionStorage` does
  not (spec FR-017, FR-026). Neither value is sensitive.

## R10 — Two languages: resource files, chosen at start

- **Decision**: `Microsoft.Extensions.Localization` with `.resx` files (English default, Dutch).
  At start, Web reads `doelloos.culture`; if it is empty it uses `nl` when the browser language
  starts with `nl`, otherwise `en`. Switching stores the choice and reloads the app.
  `BlazorWebAssemblyLoadAllGlobalizationData` is on.
- **Rationale**: spec FR-021, FR-026; constitution "no hardcoded user-facing text". Reloading is
  the standard way to switch culture in Blazor WebAssembly. Error codes from the Api (for
  example `DuplicateName`) are translated in Web, never sent as text.

## R11 — Installable: manifest and service worker

- **Decision**: a `manifest.webmanifest` and the service worker of the Blazor PWA template; the
  app shell is cached so it opens fast, but there is no offline play.
- **Rationale**: spec FR-023, constitution Principle IV; offline play is out of scope (spec 002
  Assumptions), and FR-027 covers a dropped connection.

## R12 — Running locally: Docker, User Secrets, CORS

- **Decision**: a `compose.yaml` starts PostgreSQL in Docker (Docker is installed). The
  connection string is a User Secret of `Doelloos.Api`. The Api allows the Web origin through
  CORS, read from configuration; Web reads the Api address from `wwwroot/appsettings.json`.
  EF Core migrations create the tables.
- **Rationale**: constitution "no secrets in source code" and "HTTPS only"; Web and Api run on
  different addresses, so the browser needs CORS.

## R13 — Tests

- **Decision**:
  - `tests/Doelloos.Domain.Tests`: `Turns`, `Restore` and `GameSetup.Check`.
  - New `tests/Doelloos.Api.Tests`: every endpoint through `WebApplicationFactory` against a real
    PostgreSQL in Testcontainers; one test plays the "done when" game (2 players, 501, a bust,
    an undo, a win) through HTTP.
  - New `tests/Doelloos.Web.Tests`: `DartInput` with xUnit, and the steps with bUnit (ADR 0001
    already planned bUnit), with a fake Api client.
  - A dependency test: `Doelloos.Web` and `Doelloos.Contracts` do not reference
    `Doelloos.Domain`.
  - Code first, tests directly after (owner's choice); a bug fix starts with a failing test.
- **Rationale**: Principle III, and the real database catches mapping mistakes an in-memory
  fake would hide.
- **Alternatives considered**: the EF Core in-memory provider (behaves differently from
  PostgreSQL); SQLite (another database than production).

## R14 — Accessibility

- **Decision**: semantic HTML (buttons, headings, `<dialog>` for the abandon confirmation),
  visible focus, touch targets of at least 44×44 CSS px, contrast checked against the design
  colours, and `aria-live` regions so a screen reader announces the score after each dart, a
  bust, the next player and the toasts. Checked with an automated audit (Lighthouse or axe) on
  every step, plus a keyboard-only and screen-reader pass of the "done when" game.
- **Rationale**: spec FR-022, SC-006.

## R15 — Winners as a list *(confirmed)*

- **Decision**: the standing has `Winners`, a list of names that is empty until someone wins.
  In 501/301 it holds at most one name.
- **Rationale**: the domain already has `Winners` as a list, because Cut-throat (phase 5) can
  end in a shared win (spec 002 FR-048). A list now means the contract does not change then.
- **Differs from**: the owner's first input (`Winner`, a nullable name); changed by the owner.
- **Alternatives considered**: a nullable name (simpler for phase 2, but the contract would
  change in phase 5).

## R16 — A new game while a finished game is not closed *(confirmed)*

- **Decision**: the confirmation of spec FR-024 is asked in both cases. For a game in progress
  Web asks to **abandon** it; for a game that has a winner but is not closed it asks to
  **close** it, so the result is kept.
- **Rationale**: the domain only abandons a game in progress (`Abandon` refuses a finished
  game), and a game with a winner has a result worth keeping.
- **Spec**: FR-024 now says this for the finished case (owner, 2026-12-29).

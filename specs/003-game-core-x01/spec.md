# Feature Specification: Game Core and 501/301 Rules

**Feature Branch**: `003-game-core-x01`

**Created**: 2026-12-19

**Status**: Draft

**Input**: User description: "Phase 1 of the roadmap in specs/002-darts-app-roadmap/spec.md:
game core and 501/301 rules (short name: game-core-x01). Deliver the shared game contract
(every game implements the same contract, Strategy pattern, constitution Principle II), the
dart model (segment 1–20 single/double/triple, outer bull 25, inner bull 50, miss), turns of
up to 3 darts, per-game settings chosen at the start, turn order, undo of the last dart
(repeatable, restores busts, turn changes and a win), game end and winner, and the 501/301
rules FR-020–FR-026. Implements spec 002 FR-002–FR-008, FR-011, FR-020–FR-026 and the 501/301
and undo acceptance scenarios (User Stories 1 and 2, except the Cut-throat undo scenario).
Not included: screens, API endpoints, saving, saved players (only a name per seat), other
games. Done when every 501/301 and undo acceptance scenario passes as an automated test in
Doelloos.Domain.Tests."

## Overview

This is phase 1 of the roadmap in [spec 002](../002-darts-app-roadmap/spec.md). It builds the
game rules of Doelloos without any screen: what a dart is, how a turn works, how a game is set
up, played, corrected and won, and the rules of 501 and 301. Later phases put a screen on top
(phase 2) and add more games (phases 4 and 5) on the same foundation.

The rules in spec 002 stay the single source of truth. This spec refers to them as
"spec 002 FR-0xx" and only adds what phase 1 needs on top of them.

The "users" of this phase are the developers of the next phases, and through them the players:
every rule here is what the play screen of phase 2 will rely on.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Score a 501 or 301 game correctly (Priority: P1)

The players' darts are entered one by one, and the game counts every score down from 501 or
301, detects busts, passes the turn and declares the winner.

**Why this priority**: this is the core promise of the app ("no more calculating") and the
hardest rule in the first game: a bust reverts the whole turn.

**Independent Test**: play out complete 301 and 501 games dart by dart, with and without
double out, including busts; every score and the winner match a hand calculation.

**Acceptance Scenarios** (spec 002, User Story 1):

1. **Given** 501 without double out and a player on 60, **When** they throw triple 20,
   **Then** they reach 0 and win.
2. **Given** double out and a player on 40, **When** they throw double 20, **Then** they win.
3. **Given** double out and a player on 40, **When** they throw single 20 and then single 20,
   **Then** the second dart is a bust: the score returns to 40, the remaining dart is not
   thrown, and once the turn is confirmed the next player is up.
4. **Given** double out and a player on 32, **When** they throw single 20 and then single 11,
   **Then** reaching 1 is a bust and the score returns to 32.
5. **Given** any setting and a player on 10, **When** they throw single 20, **Then** it is a
   bust and the score returns to 10.
6. **Given** double out and a player on 50, **When** they throw the inner bull, **Then** they
   win.
7. **Given** no double out and a player on 3, **When** they throw single 1 and then single 2,
   **Then** they win.
8. **Given** 301, **When** the game starts, **Then** every player starts on 301.
9. **Given** a player has thrown 3 darts without a bust or a win, **When** the turn is
   confirmed, **Then** the next player in the order is up; after the last player, the first
   player is up again.
10. **Given** a player wins with their first or second dart, **When** that dart is entered,
    **Then** the game ends immediately and no further dart can be entered.
11. **Given** a player throws a miss, **When** it is entered, **Then** it counts as one of
    their 3 darts and their score does not change.
12. **Given** a player has entered 3 darts, **When** they try to enter a fourth before
    confirming, **Then** it is refused; the turn must be confirmed first.

---

### User Story 2 - Correct a mistaken entry (Priority: P1)

Whoever enters the darts takes back the last dart, as often as needed, and the game is exactly
as it was before that dart.

**Why this priority**: entry mistakes happen constantly on a shared device; without undo a
single tap error ruins the game. Undo also has to work across busts, turn changes and a win,
which shapes how a game keeps track of what happened.

**Independent Test**: in any game, enter a series of darts, undo some of them, and confirm the
game is identical to a game in which only the remaining darts were entered.

**Acceptance Scenarios** (spec 002, User Story 2, scenarios 1–4, 6 and 7):

1. **Given** a player entered single 20 by mistake, **When** undo is used, **Then** the dart is
   removed and every score is as before it.
2. **Given** a dart caused a bust, **When** undo is used, **Then** the bust is cancelled and the
   same player is again on that dart of their turn.
3. **Given** the turn just passed to the next player, **When** undo is used, **Then** the
   previous player's last dart is removed and it is their turn again.
4. **Given** a dart won the game, **When** undo is used before the game is closed, **Then** the
   game is open again and the winner is cleared.
5. **Given** no dart has been entered yet, **When** undo is used, **Then** nothing changes.
6. **Given** several darts were entered, **When** undo is used repeatedly, **Then** darts are
   removed one at a time, newest first.
7. **Given** a finished game was closed, **When** undo is used, **Then** nothing changes and
   the result stays final.
8. **Given** a player on 100 entered single 5, single 20 and single 1 and has not confirmed the
   turn, **When** the first dart is corrected to triple 5, **Then** the turn is recalculated
   from its start: the score becomes 64 and the other two darts stay.
9. **Given** double out, a player on 40 entered single 5, single 10 and single 1 and has not
   confirmed, **When** the first dart is corrected to triple 20, **Then** that dart
   is a bust, the turn ends there and the two later darts are removed.
10. **Given** a turn was confirmed, **When** someone tries to correct one of its darts, **Then**
    it is refused; only undo can take darts of a confirmed turn back.
11. **Given** the turn passed to the next player after confirmation, **When** undo is used,
    **Then** the previous player's last dart is removed and their turn is open again,
    unconfirmed.

---

### User Story 3 - Set up a game with valid choices only (Priority: P2)

Before the first dart, the game type, its settings, the players' names and the throwing order
are chosen. Invalid choices are refused, and the choices cannot change once the game runs.

**Why this priority**: every game starts here, but the rules in stories 1 and 2 can be proven
with a fixed, valid setup first.

**Independent Test**: try valid and invalid setups and confirm that only valid ones start a
game, with exactly the chosen settings and order.

**Acceptance Scenarios**:

1. **Given** 501 with double out and players "Anna", "Ben", "Cas" in that order, **When** the
   game starts, **Then** all three start on 501 with double out and Anna throws first.
2. **Given** no players, **When** the game is started, **Then** it is refused.
3. **Given** 6 players, **When** the game is started, **Then** it is refused.
4. **Given** players "Jan" and "jan", **When** the game is started, **Then** it is refused,
   because the same player may take part only once.
5. **Given** a player with an empty name, **When** the game is started, **Then** it is refused.
6. **Given** a game is in progress, **When** someone tries to change double out or the start
   score, **Then** it is refused and the settings stay as chosen.
7. **Given** 1 player, **When** a 501 game is started, **Then** it starts as a solo game.

---

### User Story 4 - New games use the same foundation (Priority: P3)

A future game (Around the World, Cut-throat) plugs into the same foundation as 501/301: the
same darts, turns, setup, undo and game end, with only its own rules added.

**Why this priority**: it does not change what players see in phase 1, but it decides whether
phases 4 and 5 can add games without touching 501/301 (spec 002 FR-011, SC-007).

**Independent Test**: define a small extra game for testing only (for example "first to score
100 points wins"), using nothing but the shared foundation, and play it with darts, a turn
change, an undo and a win; no 501/301 rule or test changes.

**Acceptance Scenarios**:

1. **Given** a test-only game built on the shared foundation, **When** darts are entered,
   **Then** turns, turn order, undo and the game end behave exactly as in 501/301.
2. **Given** that test-only game was added, **When** all 501/301 checks run, **Then** they pass
   without any change to the 501/301 rules or their checks.

### Edge Cases

- A dart that does not exist on a board is refused: segment 0 or above 20, a double or
  triple bull, or a double or triple miss. The game does not change.
- A dart entered after the game ended (before or after closing) is refused.
- A bust on the first dart of a turn: the score stays the same and the turn passes at once.
- A player on exactly 1 with double out cannot finish; every scoring dart is a bust and a miss
  keeps them on 1 (spec 002 FR-024).
- Undo right after a bust, a turn change or a winning dart (User Story 2).
- Undo back to before the very first dart: the game is as it was at the start.
- A correction turns an earlier dart of the open turn into a bust: the darts after it are
  removed, because a bust ends the turn (User Story 2, scenario 9).
- A correction turns a winning dart into a non-winning one before the game is closed: the game
  is in progress again.
- A solo game: the turn always passes back to the same player.
- A game is abandoned: it ends without a winner and no dart can be entered afterwards.

## Requirements *(mandatory)*

### Functional Requirements

This phase implements spec 002 FR-002 – FR-008, FR-010, FR-011 and FR-020 – FR-026 for the
games 501 and 301. The requirements below make them precise for phase 1.

#### Darts and turns

- **FR-001**: A dart MUST be exactly one of: segment 1–20 as single, double or triple (value 1×,
  2× or 3× the segment); outer bull (25); inner bull (50); or a miss (0). Any other entry MUST
  be refused without changing the game (spec 002 FR-004).
- **FR-002**: The inner bull MUST count as a double for finishing with double out; the outer
  bull and every single and triple MUST NOT (spec 002 FR-023).
- **FR-003**: A turn MUST consist of up to 3 darts by one player and MUST be complete after the
  third dart, a bust, or the end of the game (spec 002 FR-003). A complete turn accepts no
  further darts.
- **FR-004**: A complete turn MUST be confirmed before the next player in the chosen order is
  up; after the last player, the first player again. A turn that ends the game needs no
  confirmation.
- **FR-019**: Until a turn is confirmed, any of its darts MUST be correctable; the turn is then
  recalculated from its start. If a corrected dart is a bust or a win, the darts after it are
  removed. Darts of a confirmed turn cannot be corrected, only undone (FR-014). In the turn
  that ended the game, darts can be corrected until the game is closed.

#### Setting up a game

- **FR-005**: A game MUST be set up with a game type (501 or 301 in this phase), its settings
  (double out on or off), and 1 to 5 players in a chosen order (spec 002 FR-002).
- **FR-006**: Each player MUST have a non-empty name; names MUST be unique within one game,
  ignoring upper and lower case. Saved players do not exist yet (spec 002 phase 3).
- **FR-007**: An invalid setup MUST be refused with the reason (no players, more than 5,
  duplicate name, empty name), and no game is started.
- **FR-008**: Settings and the player order MUST NOT change after the game has started (spec
  002 FR-005).

#### Playing and finishing

- **FR-009**: The game MUST keep, at every moment: each player's score, whose turn it is,
  the darts of the current turn and whether it is open, complete or confirmed, whether the game is in progress, finished or abandoned, and
  the winner once there is one (spec 002 FR-006).
- **FR-010**: The 501/301 rules of spec 002 FR-020 – FR-026 MUST apply: start score, subtract
  each dart, double out, bust, return to the start-of-turn score on a bust, first to exactly 0
  wins.
- **FR-011**: When a player wins, the game MUST end immediately; remaining darts of that turn
  are not thrown and no further dart can be entered.
- **FR-012**: A finished game MUST be closable; after closing, its result is final and undo has
  no effect (spec 002 FR-008).
- **FR-013**: A game in progress MAY be abandoned; an abandoned game has no winner and accepts
  no further darts (spec 002 FR-010).

#### Undo

- **FR-014**: Undo MUST remove the last entered dart and restore the full game state to exactly
  what it was before that dart, including busts, turn changes and a win (spec 002 FR-007).
  Undoing the last dart of a confirmed turn makes that turn open and unconfirmed again.
- **FR-015**: Undo MUST be repeatable, newest dart first, until no darts remain; with no darts
  entered, or after the game is closed, undo MUST change nothing.

#### One foundation for every game

- **FR-016**: Darts, turns, turn order, setup checks, undo and the game end MUST be shared by
  every game type; a game type MUST only add its own settings and rules (spec 002 FR-011,
  constitution Principle II).
- **FR-017**: Adding a new game type MUST NOT require changing the rules or checks of an
  existing game type.
- **FR-018**: All rules of this phase MUST be covered by automated checks: every acceptance
  scenario in this spec is one check (constitution Principle III).

### Key Entities

- **Dart**: one throw; a segment with single, double or triple, the outer or inner bull, or a
  miss; has a value and whether it counts as a double for finishing.
- **Turn**: up to 3 darts by one player; open while darts can be added, complete after the
  third dart, a bust or a win, and confirmed when the players move on. Its darts can be
  corrected until it is confirmed.
- **Player (seat)**: a name and a place in the throwing order, for one game only.
- **Game type**: the kind of game (501 or 301 in this phase) with the settings it offers and its
  own rules on top of the shared foundation.
- **Game settings**: the choices made at the start; for 501/301 only double out.
- **Game**: one played instance of a game type; has its settings, players in order, every
  entered dart, its state (in progress, finished, closed, abandoned) and the winner.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: 100% of the acceptance scenarios in this spec pass as automated checks, and all
  of them run together in under 10 seconds, so they can run before every change.
- **SC-002**: All 63 possible dart entries (60 segment entries, 2 bull entries and a miss) have
  the correct value, and every impossible entry is refused.
- **SC-003**: For any sequence of darts, entering it and then undoing the last *k* darts gives
  exactly the same game as entering only the first darts of that sequence; checked for every
  *k* from 1 to the full length on at least 3 complete games.
- **SC-004**: A complete 2-player 501 game with double out, including at least one bust and one
  undo, ends with scores and a winner that match a hand calculation, with 0 corrections.
- **SC-005**: Adding the test-only game of User Story 4 requires 0 changes to the 501/301 rules
  or their checks.

## Assumptions

- **Phase 1 has no screen, no saving and no network**: the rules are exercised only through
  automated checks. The play screen (phase 2) and saving (phase 3) build on them later.
- **501 and 301 are one game type with a start-score choice**: they differ only in the start
  score, so they share one set of rules (spec 002 FR-020).
- **Closing and abandoning are part of the rules now** (spec 002 FR-008 and FR-010), because
  undo and the game end depend on them; showing and storing them comes in later phases.
- **Spec 002 User Story 2, scenario 5** (undo of Cut-throat penalty points) belongs to phase 5;
  the undo foundation built here must make it possible without changes (FR-016).
- **A player with the same name in two different games is unrelated**: there is no player
  identity across games until phase 3.
- **Statistics, access and login** (spec 002 FR-060, FR-070) do not affect this phase.
- **Turn confirmation and correction** come from the dart input design
  ([docs/design/dart-input.md](../../docs/design/dart-input.md)): the play screen shows the
  darts of the current turn, any of them can be corrected, and confirming the last dart
  confirms the turn. They are rules, not screen details, because whose turn it is depends on
  them.
- **Darts after a corrected bust are removed** rather than kept: a bust ends the turn, so those
  darts do not count (FR-019).
- **Technology** is fixed by the constitution and chosen in the plan.

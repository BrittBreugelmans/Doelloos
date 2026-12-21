# Feature Specification: Darts Score App — Product Scope & Roadmap

**Feature Branch**: `002-darts-app-roadmap`

**Created**: 2026-12-16

**Status**: Draft

**Input**: User description: "Darts Score App — an app to keep darts scores for several game
variants (Around the World, Cut-throat, 501/301), so players don't have to calculate and can
choose which game to play; shared with friends and also a learning project. One device passed
between at most 5 players, 3 darts per turn, input per dart. Players saved between sessions,
statistics stored centrally, undo of the last dart, per-game settings chosen at start, new
variants addable without changing existing games. Out of scope: online multiplayer on several
devices, UI design. Open questions: which statistics, who sees which data / login, does the
Cut-throat double/triple toggle apply to penalties. 'Ik wil in deze spec graag een stappenplan
bespreken en vastleggen om een roadmap te maken.'"

## Overview

This is an **umbrella specification** for the whole product. It has two jobs:

1. **Fix the product scope and the game rules** in one authoritative, testable place. Later
   feature specs refer to the requirement IDs here (e.g. "implements FR-020 – FR-026") instead
   of restating rules.
2. **Record the roadmap**: the order in which the product is built, split into phases. Each
   phase becomes its own feature spec and goes through specify → plan → tasks → implement
   (constitution, Development Workflow).

This spec is not implemented directly. It is "done" when the roadmap and rules are agreed and
the first phase spec can be written from it.

## Clarifications

### Session 2026-12-19

- Q: Who may see which players, games and statistics, and is a login needed? → A: Everyone
  logs in; all users with an account share one space and see all players, games and
  statistics.
- Q: Which statistics should be shown per player? → A: Games played, games won and win
  percentage, per game type; more statistics can be added later.
- Q: What must be done before friends may use the app (milestone M2)? → A: All three games:
  phases 0–5, then phase 7 (login); statistics (phase 6) follow after M2.

## Roadmap

### Ordering principles

- **Rules before screens.** A game's rules are built and proven by tests in isolation before
  anyone can play them (constitution Principles I and III).
- **One game end to end before breadth.** 501/301 goes through the whole chain first: it is the
  best-known game and has the hardest turn-level rule (bust reverts the whole turn), so it
  proves the game contract and undo early.
- **The second game proves extensibility.** Adding Around the World must not change 501/301;
  that phase is the real test of Principle II.
- **Store before you analyse.** Finished games are saved before statistics are built on them.
- **Every phase ends in something usable or demonstrably working**, never in half a feature.

### Phases

| Phase | Expected spec | Goal | Depends on |
|-------|---------------|------|------------|
| 0 | `001-repo-structure-setup` | Foundation: layout, build and test loop | — |
| 1 | `003-game-core-x01` | Game contract, dart and turn model, per-game settings, undo, 501/301 rules — proven by tests, no screens | 0 |
| 2 | `004-play-x01` | Play 501/301 on one device end to end | 1 |
| 3 | `005-players-and-history` | Saved players and stored finished games | 2 |
| 4 | `006-around-the-world` | Second game, proves extensibility | 1, 2 |
| 5 | `007-cut-throat` | Third game, most complex rules | 1, 2 |
| 6 | `008-statistics` | Statistics on stored games | 3 |
| 7 | `009-share-with-friends` | Friends get an account and use the app | 3 |

Phases 4 and 5 depend only on phases 1 and 2, so they can be done before, after or alongside
phase 3. Spec numbers are indicative; the real number is assigned when the spec is created.

**Build order**: 0 → 1 → 2 → 3 → 4 → 5 → 7 → 6. Phase 7 (share with friends) comes before
phase 6 (statistics), because milestone M2 needs all three games and a login, but no
statistics.

#### Phase 1 — Game core and 501/301 rules

- **Delivers**: the shared game contract; the dart model (segment 1–20 with single/double/
  triple, outer bull, inner bull, miss); turns of 3 darts; game settings per game; turn order;
  undo of the last dart; game end and winner; the 501/301 rules (FR-020 – FR-026).
- **Not included**: screens, saving, players beyond a name per game seat.
- **Done when**: every 501/301 and undo acceptance scenario in this spec passes as an automated
  test.

#### Phase 2 — First playable game (milestone M1: "I can play it myself")

- **Delivers**: on one device, choose 501 or 301, choose settings, enter 1–5 player names for
  this game, enter darts, undo, see the running scores and the winner. Bilingual (Dutch and
  English), accessible (WCAG 2.2 AA) and installable on phone and tablet (Principle IV). A game
  in progress survives closing and reopening the app.
- **Not included**: saved players, history, other games.
- **Dart input**: follows [docs/design/dart-input.md](../../docs/design/dart-input.md) (keypad
  with digits, `2x`, `3x`, `B`, erase and confirm).
- **Done when**: a full 501 game with 2 players can be played to a win on a phone, including a
  bust and an undo, without anyone calculating by hand.

#### Phase 3 — Players and game history

- **Delivers**: players created once and reused across sessions; finished games stored
  centrally with every dart, so statistics can later be derived; games are started by picking
  saved players.
- **Access**: all players and games are shared by every user with an account (FR-070). The
  login itself is built in phase 7; until then only the owner uses the app.
- **Done when**: a player created on one device can be chosen on another device, and a finished
  game is still available after the app is reinstalled.

#### Phase 4 — Around the World

- **Delivers**: the Around the World rules (FR-030 – FR-035), playable like 501/301.
- **Done when**: its acceptance scenarios pass **and** no rule or test of 501/301 had to change.

#### Phase 5 — Cut-throat

- **Delivers**: the Cut-throat rules (FR-040 – FR-049), playable like the other games.
- **Done when**: its acceptance scenarios pass and no rule or test of the other games had to
  change.

#### Phase 6 — Statistics

- **Delivers**: per player and per game type the games played, games won and win percentage
  (FR-060), computed from stored games.
- **Done when**: every chosen statistic is shown per player and matches a manual count over a
  known set of test games.

#### Phase 7 — Share with friends

- **Delivers**: the app available online for friends, with a login (FR-070).
- **Done when**: a friend who has never used the app can, from a link, get an account, log in,
  install the app, play a game and see the shared players and statistics; someone without an
  account sees no data.

### Milestones

- **M1 — Playable by me**: after phase 2.
- **M2 — First version for friends**: after phases 0–5 and 7: all three games, saved players
  and history, and a login. Statistics are not part of M2.
- **M3 — Full scope of this spec**: after phases 0–7.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Play 501 or 301 without calculating (Priority: P1) — phases 1–2

Up to 5 players pass one device around, each enters their 3 darts per turn, and the app counts
down, detects busts and declares the winner.

**Why this priority**: the core promise of the app ("no more calculating") with the best-known
game; it proves the whole chain once.

**Independent Test**: play a 2-player 301 game with double out to a win, including a bust;
the final scores match a hand calculation.

**Acceptance Scenarios**:

1. **Given** 501 without double out and a player on 60, **When** they throw triple 20,
   **Then** they reach 0 and win.
2. **Given** double out and a player on 40, **When** they throw double 20, **Then** they win.
3. **Given** double out and a player on 40, **When** they throw single 20 and then single 20,
   **Then** the second dart is a bust: the score returns to 40, the remaining dart is not
   thrown and the next player is up.
4. **Given** double out and a player on 32, **When** they throw single 20 and then single 11,
   **Then** reaching 1 is a bust and the score returns to 32.
5. **Given** any setting and a player on 10, **When** they throw single 20, **Then** it is a
   bust and the score returns to 10.
6. **Given** double out and a player on 50, **When** they throw the inner bull, **Then** they win.
7. **Given** no double out and a player on 3, **When** they throw single 1 and then single 2,
   **Then** they win.
8. **Given** 301, **When** the game starts, **Then** every player starts on 301.

---

### User Story 2 - Correct a mistaken entry (Priority: P1) — phases 1–2

A player who entered the wrong dart takes it back and enters the right one.

**Why this priority**: entry mistakes happen constantly on a shared device; without undo a
single tap error ruins the game.

**Independent Test**: during any game, enter a wrong dart, undo it, and confirm the game state
is exactly as before that dart.

**Acceptance Scenarios**:

1. **Given** a player entered single 20 by mistake, **When** undo is used, **Then** the dart is
   removed and every score is as before it.
2. **Given** a dart caused a bust, **When** undo is used, **Then** the bust is cancelled and the
   same player is again on that dart of their turn.
3. **Given** the turn just passed to the next player, **When** undo is used, **Then** the
   previous player's last dart is removed and it is their turn again.
4. **Given** a dart won the game, **When** undo is used before the game is closed, **Then** the
   game is open again and the winner is cleared.
5. **Given** a Cut-throat dart gave penalty points to others, **When** undo is used, **Then**
   those penalty points are removed.
6. **Given** no dart has been entered yet, **When** undo is used, **Then** nothing changes.
7. **Given** several darts were entered, **When** undo is used repeatedly, **Then** darts are
   removed one at a time, newest first.

---

### User Story 3 - Keep players between sessions (Priority: P2) — phase 3

Players are created once with a name and picked from a list for every new game.

**Why this priority**: removes retyping names every evening and is the basis for statistics.

**Independent Test**: create a player, close the app, open it on another device, start a game
and pick that player.

**Acceptance Scenarios**:

1. **Given** a player "Jan" was created, **When** the app is opened later or on another device,
   **Then** "Jan" can be picked for a new game.
2. **Given** a player "Jan" exists, **When** someone creates "jan", **Then** it is refused as a
   duplicate.
3. **Given** 5 players are picked for a game, **When** a sixth is added, **Then** it is refused.
4. **Given** a player is picked for a game, **When** the same player is picked again, **Then**
   it is refused.
5. **Given** players are picked, **When** the game starts, **Then** the players throw in the
   chosen order.

---

### User Story 4 - Play Around the World (Priority: P2) — phase 4

Players hit 1 to 20 in order and finish on the bull.

**Why this priority**: second game; adds variety and proves new games can be added safely.

**Independent Test**: play a 2-player game with the multiplier setting on and off; progress
matches the rules below.

**Acceptance Scenarios**:

1. **Given** a player's target is 1, **When** they hit single 1, **Then** their target becomes 2.
2. **Given** the multiplier setting is on and the target is 5, **When** they hit double 5,
   **Then** the target becomes 7; with triple 5 it becomes 8.
3. **Given** the multiplier setting is off and the target is 5, **When** they hit triple 5,
   **Then** the target becomes 6.
4. **Given** the target is 5, **When** they hit any other segment, **Then** nothing changes.
5. **Given** the multiplier setting is on and the target is 19, **When** they hit triple 19,
   **Then** the target becomes the bull (the bull cannot be skipped).
6. **Given** the target is the bull, **When** they hit the outer or the inner bull, **Then**
   they win and the game ends immediately.

---

### User Story 5 - Play Cut-throat (Priority: P2) — phase 5

Players close 1–20 and the bull. Hitting a number you already closed gives points to everyone
who has not closed it; the lowest score wins.

**Why this priority**: the game with the most bookkeeping, so the app saves the most effort here.

**Independent Test**: play a 3-player game with both end conditions and the multiplier setting
on and off; scores match a hand calculation.

**Acceptance Scenarios**:

1. **Given** the multiplier setting is off, **When** a player hits triple 20, **Then** it counts
   as 1 hit on 20.
2. **Given** the multiplier setting is on, **When** a player with 0 hits on 20 hits triple 20,
   **Then** 20 is closed for them.
3. **Given** the multiplier setting is on, **When** a player hits the outer bull, **Then** it
   counts as 1 hit; the inner bull counts as 2 hits.
4. **Given** the multiplier setting is on, A has 20 closed, B has not, C has, **When** A hits
   triple 20, **Then** B gets 60 points and A and C get none.
5. **Given** the same situation with the multiplier setting off, **When** A hits triple 20,
   **Then** B gets 20 points.
6. **Given** the multiplier setting is on and A has 2 hits on 20, **When** A hits triple 20,
   **Then** 20 is closed for A and the 2 extra hits give 40 points to every player who has not
   closed 20.
7. **Given** every player has closed 20, **When** anyone hits 20, **Then** nobody gets points.
8. **Given** end condition "first player closes everything", **When** any player closes their
   last number, **Then** the game ends and the player with the fewest points wins (this need
   not be the player who closed everything).
9. **Given** end condition "all numbers closed", **When** the last player closes their last
   number, **Then** the game ends and the player with the fewest points wins.

---

### User Story 6 - See statistics (Priority: P3) — phase 6

Players look up their statistics across games.

**Why this priority**: valuable but only meaningful once games are stored.

**Independent Test**: after a known set of games, each shown statistic matches a manual count.

**Acceptance Scenarios**:

1. **Given** a player finished 4 games of 501 and won 1, **When** their statistics are opened,
   **Then** 501 shows 4 played, 1 won and 25%.
2. **Given** a Cut-throat game ended in a shared win, **When** statistics are computed, **Then**
   it counts as a win for every player who shared it.
3. **Given** a player has not finished any game of a game type, **When** their statistics are
   opened, **Then** that game type shows 0 played and no win percentage.
4. **Given** a game was abandoned, **When** statistics are computed, **Then** it is not counted.

---

### User Story 7 - Friends use the app (Priority: P3) — phase 7

Friends install the app and use it for their own games.

**Why this priority**: the sharing goal; it needs stored players and games first.

**Independent Test**: a new user gets an account, logs in and plays a game; they see the same
players and statistics as everyone else. Without logging in, no data is shown.

**Acceptance Scenarios**:

1. **Given** a link to the app and an account, **When** a friend opens it on their phone and
   logs in, **Then** they can install it and start a game.
2. **Given** players and games were stored by someone else, **When** a friend logs in,
   **Then** they see those players and statistics.
3. **Given** someone is not logged in, **When** they open the app, **Then** they see no players,
   games or statistics and cannot change any.

### Edge Cases

- A player wins with the first or second dart of a turn: the game ends immediately and the
  remaining darts are not entered.
- A dart misses the board: it is entered as a miss, counts as a thrown dart and scores nothing.
- The app is closed or the device locks mid-turn: the game resumes at exactly the same dart.
- Undo is pressed right after a bust, a turn change or a winning dart (see User Story 2).
- Cut-throat with the "first player closes everything" end: two players are tied on fewest
  points when the game ends.
- Cut-throat: a single dart both closes a number and has hits left over (scenario 6).
- Around the World: a double or triple near the end would jump past the bull (scenario 5).
- A game is abandoned before it ends.
- Network connection drops during a game (see Assumptions).
- Two people create a player with the same name at the same time on different devices: only
  one is stored, the other is refused as a duplicate (FR-013).
- 6 or more players, or the same player twice, are offered for one game.

## Requirements *(mandatory)*

### Functional Requirements

#### General

- **FR-001**: The app MUST offer the games 501, 301, Around the World and Cut-throat, and the
  players MUST choose one before a game starts.
- **FR-002**: A game MUST have 1 to 5 players (Cut-throat: 2 to 5), each at most once, in an
  order chosen at the start.
- **FR-003**: A turn MUST consist of up to 3 darts; it ends after the third dart, a bust, or the
  end of the game.
- **FR-004**: Each dart MUST be entered as one of: a segment 1–20 with single, double or triple;
  outer bull (25); inner bull (50); or a miss (0).
- **FR-005**: Every game setting MUST be chosen when the game starts and MUST NOT change during
  the game.
- **FR-006**: The app MUST calculate all scores, progress, penalties, busts and the winner;
  players MUST never have to calculate.
- **FR-007**: Undo MUST remove the last entered dart and restore the full game state to just
  before it, including busts, turn changes, penalties and a win; it MUST be repeatable until no
  darts remain.
- **FR-008**: A finished game MUST be closed by the players; after closing, undo is no longer
  possible and the result is final.
- **FR-009**: A game in progress MUST survive closing and reopening the app on the same device.
- **FR-010**: A game in progress MAY be abandoned; an abandoned game MUST NOT count towards
  results or statistics.
- **FR-011**: A new game variant MUST be addable without changing the rules of existing games.
- **FR-012**: The app MUST be available in Dutch and English, meet WCAG 2.2 AA, and be
  installable on phones and tablets (constitution Principle IV).

#### Players and storage

- **FR-013**: Users MUST be able to create a player with a name; names MUST be unique
  (case-insensitive) across all players.
- **FR-014**: Players MUST be stored centrally, not only on the device, and be available in
  later sessions and on other devices.
- **FR-015**: Every finished game MUST be stored centrally with its game, settings, players,
  order, every dart and the result.

#### 501 / 301

- **FR-020**: Every player MUST start on 501 or 301, as chosen at the start.
- **FR-021**: Each dart's value MUST be subtracted from the player's score.
- **FR-022**: Setting "double out" (on/off) MUST be chosen at the start; there is no double in.
- **FR-023**: With double out on, a player MUST reach exactly 0 with a double or the inner bull
  to win.
- **FR-024**: A dart MUST be a bust when it takes the score below 0; with double out on, also
  when it leaves exactly 1 or reaches 0 with a dart that is not a double or the inner bull.
- **FR-025**: On a bust, the turn MUST end immediately and the player's score MUST return to
  what it was at the start of that turn.
- **FR-026**: The first player to reach exactly 0 without a bust MUST win, and the game ends.

#### Around the World

- **FR-030**: Each player's target MUST start at 1 and go through 20 in order, then the bull.
- **FR-031**: Only a dart that hits the player's current target MUST advance their progress.
- **FR-032**: Setting "multipliers advance" (on/off) MUST be chosen at the start: when on, a
  double advances 2 targets and a triple 3; when off, every hit advances 1.
- **FR-033**: Progress MUST never skip the bull: a hit that would pass beyond 20 sets the
  target to the bull.
- **FR-034**: When the target is the bull, both the outer and inner bull MUST count as a hit.
- **FR-035**: The first player to hit the bull as their target MUST win, and the game ends
  immediately.

#### Cut-throat

- **FR-040**: The targets MUST be 1–20 and the bull, in any order; other darts count as misses.
- **FR-041**: A player MUST close a target after 3 hits on it.
- **FR-042**: Setting "multipliers count" (on/off) MUST be chosen at the start: when on, a
  double is 2 hits, a triple 3 hits, the outer bull 1 and the inner bull 2; when off, every dart
  on a target is 1 hit.
- **FR-043**: Hits on a target the player has already closed, including hits left over from the
  dart that closed it, MUST give penalty points to every player who has not closed that target.
- **FR-044**: The penalty per hit MUST equal the target's value (1–20, bull 25); so a triple 20
  gives 60 when multipliers count and 20 when they do not.
- **FR-045**: A target closed by all players MUST give no penalty points.
- **FR-046**: Setting "end condition" MUST be chosen at the start: (a) when one player has
  closed every target, or (b) when every player has closed every target.
- **FR-047**: The game MUST end immediately when the chosen end condition is met.
- **FR-048**: The player with the fewest points MUST win; players tied on fewest points MUST
  share the win.
- **FR-049**: The app MUST show, for every player, the hits per target and their points.

#### Statistics and access

- **FR-060**: The app MUST show per player and per game type (501, 301, Around the World,
  Cut-throat): the number of finished games played, the number won, and the win percentage
  (won ÷ played, rounded to a whole percent). A shared win counts as a win. Solo games do not
  count. Statistics are computed from stored finished games; more can be added later because
  every dart is stored (FR-015).
- **FR-070**: Users MUST log in to see or change any data. All logged-in users share one space:
  they see and can change the same players, games and statistics. Without logging in, no data
  is accessible.

### Key Entities

- **User**: someone who can log in; all users share the same data (FR-070).
- **Player**: a person who plays; has a name; can take part in many games.
- **Game type**: one of the available games (501, 301, Around the World, Cut-throat), with the
  settings it offers.
- **Game**: one played instance of a game type; has its chosen settings, ordered players, state
  (in progress, finished, abandoned), and result.
- **Game settings**: the choices made at the start (double out, multipliers, end condition).
- **Turn**: up to 3 darts by one player within a game; may end in a bust.
- **Dart**: one throw: segment and ring, bull ring, or miss.
- **Result**: the winner(s) and final scores of a finished game.
- **Statistic**: a figure per player and game type derived from finished games: played, won,
  win percentage.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: In a full game of any supported type, 0 scores, penalties, busts or winners have
  to be calculated or corrected by hand; all acceptance scenarios of this spec pass.
- **SC-002**: A player who has played one game before enters a dart in under 3 seconds on
  average.
- **SC-003**: A mistaken dart is corrected (undo plus re-entry) in under 5 seconds.
- **SC-004**: Setting up a new game with up to 5 saved players takes under 1 minute.
- **SC-005**: After closing and reopening the app mid-game, 100% of entered darts are still
  there and play continues at the same dart.
- **SC-006**: A player or finished game saved on one device is available on another device
  within 1 minute.
- **SC-007**: Adding Around the World (phase 4) and Cut-throat (phase 5) requires 0 changes to
  the rules or rule tests of the games that existed before.
- **SC-008**: Each roadmap phase ends in a version that can be demonstrated on its own, with all
  of its acceptance scenarios passing.

## Assumptions

- **Cut-throat penalties follow the multiplier setting** (resolves open question 3): the example
  "triple 20 = +60 when the setting is on" implies that when the setting is off, triple 20
  gives 20. The same setting therefore governs both hits and penalties.
- **Leftover hits score**: when one dart closes a target and has hits left over, those extra
  hits give penalty points (standard Cut-throat). To be confirmed in the phase 5 spec.
- **The bull follows the multiplier setting in Cut-throat**: the inner bull is 2 hits only when
  multipliers count; otherwise every dart is 1 hit, as stated.
- **Cut-throat "all numbers closed"** means every player has closed every target.
- **Wins end the game immediately**: in Around the World and 501/301 the first player to finish
  wins; the round is not completed for the remaining players.
- **Solo games** (1 player) are allowed for 501/301 and Around the World as practice; Cut-throat
  needs at least 2 players. Solo games are always "won", so they are left out of the
  statistics (FR-060).
- **Ties** in Cut-throat are shared wins; no tie-breaker.
- **Connection**: an internet connection is assumed during play; full offline play is not in
  this scope and is a candidate for a later roadmap phase. A game in progress MUST nevertheless
  not be lost when the app closes (FR-009).
- **One game at a time per device**; several games on different devices at the same time are
  fine, but one game is never shared live between devices.
- **UI and interaction design** are decided separately; this spec fixes behaviour only.
- **One shared space is a deliberate trade-off** (FR-070): every user with an account can see
  and change all data, so accounts are only given to trusted friends. Separate groups can be
  added in a later roadmap phase if needed.
- **A user account is not a player**: an account is who logs in; a player is who throws. One
  user can enter games for several players on one device.
- **Technology** is fixed by the constitution and chosen per phase in its plan.

## Out of Scope

- Online multiplayer with one game on several devices at the same time.
- UI and interaction design (decided separately).
- Other games and variants (e.g. double in, cricket with scoring, sets and legs); the game
  contract makes them possible later.
- Automatic dart recognition (camera, electronic board).

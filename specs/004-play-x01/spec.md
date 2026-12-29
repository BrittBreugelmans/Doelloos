# Feature Specification: Play 501/301 on One Device

**Feature Branch**: `004-play-x01`

**Created**: 2026-12-29

**Status**: Draft

**Input**: User description: "Phase 2 of the roadmap in specs/002-darts-app-roadmap/spec.md:
first playable game (short name: play-x01, milestone M1). Deliver a 501/301 game that can be
played end to end on one device (phone or tablet). One device is passed between players; nobody
ever calculates a score. Screens, in order (designs in docs/design/; play screen = variant B,
docs/design/doelloos_play_variant_b_all_players_row): 1. Home: start a new 501 or 301 game.
Cut-throat and Around the World are shown as "coming soon"; tapping them shows a toast "This is
coming soon". When a game is still in progress, a "Resume" block shows "501 · 2 players" and
continues that game. 2. Game settings: start score 501 or 301, double out on/off. 3. Players:
enter 1 to 5 player names (add/remove), unique, not empty; "Start game" is disabled while the
input is invalid. 4. Play: the current player's name and remaining score, the darts of the
current turn and the turn total, and a row with every other player's remaining score. Darts are
entered one at a time with the keypad in docs/design/dart-input.md (digits, 2x, 3x, B, erase,
confirm); keys that would make an invalid dart are disabled. A dart of the current, unconfirmed
turn can be tapped to correct it. Undo takes back darts, also of earlier turns. A bust is shown
to the player (visual design in progress, will be added under docs/design/). 5. Winner:
"Congrats" with the winner's name and the final scores; "Back to home" closes the game and
returns home; "Statistics" shows the "coming soon" toast. A bottom navigation bar with Home,
Play and Stats (Stats shows the "coming soon" toast). Also: a game in progress survives closing
and reopening the app on the same device. Bilingual Dutch/English. Accessible to WCAG 2.2 AA.
Installable on a phone or tablet. Decisions: knowing a game's identifier is enough to view and
play it; that is acceptable until login arrives in phase 3, because a game holds no sensitive
data (only names and darts). Not included: saved players, game history, other games
(Cut-throat, Around the World), statistics, checkout suggestions, finish details on the winner
screen (number of darts, finishing double), legs/sets, playing one game on several devices at
once. Done when: a full 2-player 501 game with a bust and an undo can be played to a win on a
phone."

## Overview

This is phase 2 of the roadmap in [spec 002](../002-darts-app-roadmap/spec.md), milestone M1:
"I can play it myself". Phase 1 ([spec 003](../003-game-core-x01/spec.md)) built the rules of
501 and 301 without any screen. This phase lets people actually play them: one phone or tablet
is passed from player to player, every dart is entered on it, and the app does all the
counting.

The rules stay where they are: spec 002 and spec 003 are the single source of truth for how
darts, turns, busts, undo and winning work. This spec refers to them as "spec 002 FR-0xx" and
"spec 003 FR-0xx" and only adds what playing on a device needs.

### Terms

- **Dart**: one throw (spec 003 FR-001).
- **Turn**: up to 3 darts by one player (spec 003 FR-003). This spec does not use "round".
- **Game in progress**: a game that has started and is not yet closed or abandoned. A game
  with a winner that has not been closed yet still counts as in progress for resuming.

### Design references

The constitution (Principle IV) keeps UI design out of specs. Layout, components and visual
style come from these design documents, not from this spec:

| Step | Design |
|------|--------|
| Home | `docs/design/doelloos_home/` |
| Game settings | `docs/design/doelloos_game_settings/` |
| Players | `docs/design/doelloos_players/` |
| Play | `docs/design/doelloos_play_variant_b_all_players_row/` (variant B) |
| Winner | `docs/design/doelloos_winner/` |
| Entering a dart | `docs/design/dart-input.md` |
| Showing a bust | in progress, to be added under `docs/design/` |

Where a design shows something this spec leaves out (for example "Leg 1 of 3", a 3-dart
average or a checkout suggestion), this spec wins: see Out of Scope.

## Clarifications

### Session 2026-12-29

- Q: What happens when someone starts a new game while another game is in progress? → A: Starting
  is allowed, but the app first asks to confirm that the game in progress will be abandoned.
- Q: Can the winning dart still be undone from the winner step? → A: Yes; undo on the winner step
  takes back the winning dart and returns to play. Only "Back to home" closes the game.
- Q: Which language does the app start in, and is a language choice remembered? → A: The device
  language (Dutch if the device is Dutch, otherwise English); a language chosen in the app is
  remembered on the device.
- Q: What do the players see when the connection drops while confirming a dart? → A: The dart is
  not counted; a clear message says there is no connection; the entered keys stay so the player
  can confirm again; the standing shown stays the last known one.
- Q: What does Play in the navigation do when no game is in progress? → A: It opens a
  "no game in progress" step with a button that leads home to start a new game.
- Q (during planning): What happens to a game that has a winner but is not closed when a new game
  is started? → A: After the same confirmation it is closed, not abandoned, so its result is kept.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Play a 501/301 game to a win (Priority: P1)

A group of 1 to 5 people picks 501 or 301, chooses double out on or off, types their names and
starts. They pass the device around; each player enters their darts one at a time. The app
always shows whose turn it is, that player's remaining score, the darts of the current turn and
the remaining score of every other player. A bust is shown. When someone finishes, the app
shows the winner and the final scores; going back home closes the game.

**Why this priority**: this is milestone M1. Without it there is nothing to play; every other
story builds on it.

**Independent Test**: on a phone, set up a 2-player 501 game with double out, play it to a win
including at least one bust, and check every score against a hand calculation.

**Acceptance Scenarios**:

1. **Given** the home step, **When** the player chooses 501, **Then** the game settings step
   opens with 501 chosen, and the player can switch to 301 and turn double out on or off.
2. **Given** the game settings are chosen, **When** the player continues, **Then** the players
   step opens, where 1 to 5 names can be entered, added and removed.
3. **Given** the players step with "Anna" and "anna", **When** the player looks at the start
   action, **Then** it is unavailable and the duplicate name is pointed out (names are compared
   without case and without surrounding spaces, spec 003 FR-006).
4. **Given** the players step with an empty name or no players, **When** the player looks at the
   start action, **Then** it is unavailable.
5. **Given** the players step with 5 names, **When** the player tries to add a sixth, **Then**
   that is not possible.
6. **Given** valid settings and names Anna and Ben, **When** the game starts, **Then** the play
   step shows Anna as the current player with 501, Ben with 501, and an empty current turn.
7. **Given** Anna is on 501, **When** she enters triple 20, **Then** her remaining score shows
   441, the turn shows that dart, and the turn total shows 60.
8. **Given** Anna has entered her third dart, **When** she confirms it, **Then** the turn is
   confirmed, Ben becomes the current player, and Anna's new score is shown in the row of other
   players.
9. **Given** Ben is on 40 with double out on, **When** he enters single 20 and then single 19,
   **Then** the second dart is a bust: the app shows that it is a bust, Ben's score returns to
   40, the turn ends, and the next player is up (spec 002 FR-024, FR-025).
10. **Given** Anna is on 32 with double out on, **When** she enters double 16, **Then** she wins:
    the winner step shows "Anna" and the final score of every player.
11. **Given** the winner step after Anna won with double 16, **When** undo is used, **Then** the
    double 16 is taken back, the play step opens with Anna as the current player on 32, and the
    game is in progress again (spec 003 FR-014).
12. **Given** the winner step, **When** the player chooses to go back home, **Then** the game is
    closed (spec 002 FR-008) and home shows no game in progress.
13. **Given** a solo game of 301 with one player, **When** that player reaches exactly 0,
    **Then** they are shown as the winner.

---

### User Story 2 - Correct mistakes (Priority: P2)

A player who taps the wrong key, enters the wrong dart, or notices a mistake after the turn
has passed can fix it without starting over.

**Why this priority**: mistakes happen with every game in a pub; without correction one wrong
tap spoils the game. The roadmap's "done when" includes an undo.

**Independent Test**: during a game, erase a key, correct a dart of the current turn, and undo
darts of an earlier turn; after each step the scores match a hand calculation.

**Acceptance Scenarios**:

1. **Given** the player has pressed `3x` and `2` for a dart, **When** they press erase,
   **Then** only the `2` is removed and they can continue entering the dart
   (docs/design/dart-input.md).
2. **Given** Anna's current turn holds triple 20 and single 5 and is not confirmed, **When** she
   selects the single 5 and enters single 20 instead, **Then** the turn shows triple 20 and
   single 20 and her score is recalculated from the start of the turn (spec 003 FR-019).
3. **Given** Anna's turn was confirmed and Ben is now up with no darts entered, **When** undo is
   used, **Then** Anna's last dart is taken back, Anna is the current player again, and her
   score is what it was before that dart (spec 002 FR-007).
4. **Given** a bust was confirmed, **When** undo takes back the busting dart, **Then** the bust
   is gone and the score is what it was before that dart.
5. **Given** a game in which darts were entered, **When** undo is used repeatedly, **Then** darts
   are taken back newest first until none remain; undo with no darts changes nothing.

---

### User Story 3 - Continue after closing the app (Priority: P3)

The app is closed in the middle of a game (on purpose, by a call, or because the phone locks).
When it is opened again, the game can be continued exactly where it was.

**Why this priority**: required by spec 002 FR-009 and part of phase 2's goal, but a game can be
played without ever closing the app, so it comes after playing and correcting.

**Independent Test**: enter some darts, close the app completely, reopen it, resume, and check
that every confirmed dart, every score and the current player are unchanged.

**Acceptance Scenarios**:

1. **Given** a 501 game with 2 players in progress, **When** the app is opened, **Then** home
   shows the game in progress with its game type and number of players (for example
   "501 · 2 players") and a way to resume it.
2. **Given** home shows a game in progress, **When** the player resumes it, **Then** the play
   step shows the same current player, the same scores and the same darts in the current turn
   as before the app was closed (spec 002 SC-005).
3. **Given** a game was closed via the winner step, **When** the app is opened, **Then** home
   shows no game in progress.
4. **Given** a game in progress, **When** the player starts a new game from home, **Then** the
   app asks to confirm that the game in progress will be abandoned; on confirming, the old game
   is abandoned (spec 002 FR-010) and the new game's settings step opens; on cancelling,
   nothing changes.

---

### User Story 4 - Find your way around (Priority: P4)

From any step, the player can go home, go back to the game, or see that statistics and the
other games are coming.

**Why this priority**: makes the app feel complete and shows what is coming, but a game can be
played without it.

**Independent Test**: tap each game on home and each navigation destination, and check where
each one leads or which message it shows.

**Acceptance Scenarios**:

1. **Given** home, **When** the player taps Cut-throat or Around the World, **Then** a short
   message says that this is coming soon, and nothing else happens.
2. **Given** any step, **When** the player chooses Stats in the navigation, **Then** a short
   message says that this is coming soon.
3. **Given** the winner step, **When** the player chooses Statistics, **Then** a short message
   says that this is coming soon.
4. **Given** any step, **When** the player chooses Home in the navigation, **Then** home opens.
5. **Given** a game in progress, **When** the player chooses Play in the navigation, **Then**
   the play step of that game opens.
6. **Given** no game in progress, **When** the player chooses Play in the navigation, **Then**
   a step says that no game is in progress and offers a button that leads home.

---

### Edge Cases

- A name with spaces around it ("  Anna ") is shown and used without those spaces (spec 003
  FR-006).
- All players are removed in the players step: the start action is unavailable.
- The first dart of a turn is already a bust (for example 25 on a score of 20): the turn ends at
  once and the bust is shown.
- A winning dart is the first or second dart of a turn: the game ends at once; the remaining
  darts of that turn are not entered (spec 003 FR-011).
- The app is closed while a dart is half entered (keys pressed, not confirmed): only confirmed
  darts are kept; the half-entered dart is gone after reopening.
- With double out on, a player on 1 or on an odd score below 40: the app does not suggest or
  block anything; a dart that busts is shown as a bust.
- The device language is neither Dutch nor English (for example French): the app starts in
  English (FR-026).
- The connection drops while a dart is confirmed: the dart is not counted, a message says there
  is no connection, and the entered keys stay so it can be confirmed again (FR-027).
- A new game is started while a game with a winner is not yet closed: it counts as in progress,
  so the same confirmation is asked; on confirming, that game is closed, not abandoned (FR-024).
- Someone else learns the game's identifier: they can view and play that game (accepted, see
  Assumptions).

## Requirements *(mandatory)*

This phase implements spec 002 FR-001 (for 501 and 301), FR-006, FR-007, FR-008, FR-009 and
FR-012 on top of the rules of spec 003.

### Functional Requirements

#### Starting a game

- **FR-001**: Home MUST offer 501 and 301 as games to start; Cut-throat and Around the World
  MUST be visible as coming soon and only show a "coming soon" message when chosen.
- **FR-002**: Before the game starts, the player MUST choose the start score (501 or 301) and
  double out (on or off) (spec 002 FR-020, FR-022). These settings are chosen before the player
  names.
- **FR-003**: The player MUST enter 1 to 5 player names, and be able to add and remove a name;
  the order of the names is the turn order.
- **FR-004**: The game MUST only start when the names are valid (spec 003 FR-005 – FR-007); while
  they are not, starting MUST be unavailable and the reason (empty name, duplicate name) MUST
  be shown at the name concerned.

#### Playing

- **FR-005**: During play the app MUST show at all times: the current player's name and
  remaining score, the darts of the current turn, the total of the current turn, and the
  remaining score of every other player.
- **FR-006**: Darts MUST be entered one at a time as described in `docs/design/dart-input.md`;
  a dart is only added when it is confirmed. Entries that cannot form a valid dart MUST NOT be
  possible (spec 003 FR-001).
- **FR-007**: Which entries are valid MUST be decided by the game rules, not by the screen
  (constitution Principle I).
- **FR-008**: A bust MUST be shown to the players when it happens, and the score MUST show the
  value it returns to (spec 002 FR-025).
- **FR-009**: The turn MUST pass to the next player only after the turn is confirmed, as
  described in `docs/design/dart-input.md` (spec 003 FR-004).
- **FR-027**: When an action (confirming a dart, a correction or an undo) cannot be processed
  because there is no connection, the app MUST show a clear message that there is no
  connection, MUST NOT show the action as done, MUST keep the keys entered for the dart, and MUST
  keep showing the last known standing. The player can try again; nothing is retried or stored
  for later (spec 002 Assumptions: no offline play).
- **FR-010**: The app MUST NOT calculate scores itself on the screen; every score, bust, turn
  change and winner shown comes from the game rules (spec 002 FR-006, constitution
  Principle I).

#### Correcting

- **FR-011**: A key pressed while entering a dart MUST be erasable, one key at a time.
- **FR-012**: A dart of the current, unconfirmed turn MUST be correctable by choosing it and
  entering a new dart (spec 003 FR-019).
- **FR-013**: Undo MUST be available during play and take back the last entered dart, also from
  an earlier, confirmed turn, restoring the full game state (spec 002 FR-007, spec 003
  FR-014, FR-015).

#### Ending a game

- **FR-014**: When a player wins, the app MUST show the winner's name and the final remaining
  score of every player (spec 002 FR-026).
- **FR-015**: Going back home from the winner step MUST close the game (spec 002 FR-008); a
  closed game no longer appears as in progress.
- **FR-025**: The winner step MUST offer undo; it takes back the winning dart and returns to the
  play step with the game in progress again (spec 003 FR-014). After the game is closed, undo is
  no longer possible (spec 002 FR-008).
- **FR-016**: Statistics MUST be offered from the winner step as "coming soon" only.

#### Resuming

- **FR-017**: A game in progress MUST survive closing and reopening the app on the same device,
  with every confirmed dart (spec 002 FR-009).
- **FR-018**: Home MUST show a game in progress with its game type and number of players, and
  let the player resume it.
- **FR-024**: Starting a new game while a game is in progress MUST first ask the player to
  confirm that the game in progress will be abandoned. Only after confirming is the old game
  abandoned (spec 002 FR-010, spec 003 FR-013); cancelling changes nothing. A game that has a
  winner but is not closed yet is closed instead, so its result is kept (spec 002 FR-008). There
  is at most one game in progress per device.
- **FR-019**: A game MUST be reachable by its identifier alone; no login is needed in this phase.

#### Navigation

- **FR-020**: The app MUST offer navigation to Home, Play and Stats from every step; Stats MUST
  only show a "coming soon" message.
- **FR-028**: When no game is in progress, Play MUST open a step that says no game is in
  progress and offers a button that leads home.

#### Across the app

- **FR-021**: All user-facing text MUST be available in Dutch and English (spec 002 FR-012,
  constitution Principle IV).
- **FR-026**: On first use the app MUST start in the device language when that is Dutch, and in
  English otherwise. The player MUST be able to switch between Dutch and English at any step;
  the chosen language MUST be remembered on the device and used the next time the app opens.
- **FR-022**: The app MUST meet WCAG 2.2 AA, with touch targets of at least 44×44 CSS px
  (constitution Principle IV).
- **FR-023**: The app MUST be installable on phones and tablets (spec 002 FR-012).

### Key Entities

- **Game**: one 501 or 301 game; has its settings, its players in turn order, every confirmed
  dart per turn, and whether it is in progress, closed or abandoned. Everything else (scores,
  current player, busts, winner) follows from these through the rules of spec 003.
- **Game settings**: start score (501 or 301) and double out (on or off).
- **Player seat**: a name in one game; not saved for other games (saved players are phase 3).
- **Game identifier**: what the device remembers to find its game in progress again.
- **Game standing**: what the players see after every action: the current player, every
  player's remaining score, the darts of the current turn and its total, whether the last dart
  was a bust, whether the game is in progress or finished, and the winner if there is one.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A full 2-player 501 game with at least one bust and one undo can be played to a
  win on a phone, with 0 scores calculated or corrected by hand (roadmap phase 2 "done when").
- **SC-002**: A player who has played one game before enters a dart in under 3 seconds on
  average (spec 002 SC-002).
- **SC-003**: A mistaken dart is corrected (undo or correction plus re-entry) in under 5 seconds
  (spec 002 SC-003).
- **SC-004**: After closing and reopening the app mid-game, 100% of confirmed darts are still
  there and play continues with the same player (spec 002 SC-005).
- **SC-005**: Setting up a 2-player game (choose game, settings, type two names, start) takes
  under 1 minute.
- **SC-006**: Every step passes a WCAG 2.2 AA check, and the app can be used fully in Dutch and
  fully in English.
- **SC-007**: Every acceptance scenario in this spec passes.

## Assumptions

Taken from earlier decisions; none of them were guessed for this spec:

- **One device, passed around**: one game is never played on several devices at once (spec 002
  Assumptions).
- **Solo games are allowed**: 1 player is a valid game for 501/301 (spec 002 FR-002 and
  Assumptions).
- **Internet is needed during play** (spec 002 Assumptions): full offline play is not in scope.
- **Knowing the identifier is enough**: anyone who knows a game's identifier can view and play
  it. This is accepted until the login (phase 7, built after phase 3) because a game only holds
  names and darts, no sensitive data. *(Owner decision, 2026-12-28.)*
- **Showing a bust**: this spec requires that a bust is shown; how it looks is decided in a
  design that is still being made.
- **Turn confirmation follows `docs/design/dart-input.md`**: confirming the third dart (or a
  busting or winning dart) confirms the turn.

## Out of Scope

- Saved players and game history (phase 3).
- Other games: Cut-throat and Around the World (phases 4 and 5), apart from "coming soon".
- Statistics (phase 6), including averages such as a 3-dart average.
- Checkout suggestions (for example "T20 · T19 · D12").
- Finish details on the winner step (number of darts, finishing double).
- Legs and sets.
- One game on several devices at the same time.
- Abandoning a game in any other way than by starting a new one (FR-024).

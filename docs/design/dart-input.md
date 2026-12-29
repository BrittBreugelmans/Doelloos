# Design: Entering a dart

- **Status**: Draft
- **Date**: 2026-12-19
- **Used by**: phase 2 of the roadmap (`004-play-x01`, spec 002), and every later game

The constitution keeps UI design out of the specs (Principle IV). This document records how a
player enters one dart, so the play screen of phase 2 and later games follow the same input.
Darts are always entered **one at a time**; a whole turn is never entered as one total
(spec 002 FR-004).

## Keypad

| Key | Meaning |
|-----|---------|
| `0`–`9` | Digits of the segment number; `0` alone is a miss |
| `2x` | Double |
| `3x` | Triple |
| `B` | Bull (25) |
| `⌫` | Erase the last key pressed (a digit, a modifier or `B`) |
| `✓` | Confirm the dart |

A dart is only added to the game when `✓` is pressed. Nothing is confirmed automatically, even
when no other key could follow.

## What can be entered

| Entry | Dart | Value |
|-------|------|-------|
| `1`–`20` | single 1–20 | 1–20 |
| `2x` + `1`–`20` | double 1–20 | 2–40 |
| `3x` + `1`–`20` | triple 1–20 | 3–60 |
| `B` or `25` | outer bull | 25 |
| `2x` + `B` or `2x` + `25` | inner bull | 50 |
| `0` | miss | 0 |

- The modifier may come **before or after** the number: `3x` `5` and `5` `3x` are both
  triple 5.
- `25` and `B` are the same dart: the outer bull.
- At most one modifier per dart.

## Which keys are enabled

Invalid darts cannot be built, because keys that would lead to one are disabled. There is no
error message.

| After … | Disabled |
|---------|----------|
| nothing yet | `✓` |
| `2x` | `3x`, `0`, `✓` (until a number or `B` follows) |
| `3x` | `2x`, `0`, `B`, `✓` (until a number follows); no triple bull |
| `0` (miss) | every digit, `2x`, `3x`, `B` |
| `B` or `25` | every digit, `3x` |
| a modifier and a number or `B` | every other modifier |

Digits (follow from "only segments 1–20 and 25 exist"; confirmed 2026-12-19):

| After the digit … | Still enabled digits |
|-------------------|----------------------|
| `1` | `0`–`9` (10–19) |
| `2` | `0` and `5` (20 and 25) |
| `3`–`9`, or any two digits | none |
| `0` as first digit | none (it is a miss) |

`✓` is enabled as soon as the keys form a complete dart.

## Examples

| Dart | Keys | Taps |
|------|------|------|
| single 20 | `2` `0` `✓` | 3 |
| triple 5 | `3x` `5` `✓` or `5` `3x` `✓` | 3 |
| triple 20 | `3x` `2` `0` `✓` | 4 |
| outer bull | `B` `✓` | 2 |
| inner bull | `2x` `B` `✓` | 3 |
| miss | `0` `✓` | 2 |

## The current turn

A small sidebar shows the score of every dart of the current turn. Pressing `✓` on the
third dart (or on a dart that busts) confirms the whole turn; only then is the next player up.

After a bust, the bust panel covers the keypad until a player taps **Next** or **Undo**
([bust animation](../animations/bust/bust-animation.html)). The turn is already confirmed at that
moment: the panel only gives the players time to see the bust.

- **Next** closes the panel. The keypad is there again for the next player.
- **Undo** takes back the busting dart. The bust is cancelled and the same player continues.

## Correcting

- **Before `✓`**: `⌫` erases the last key, one key at a time.
- **Before the turn is confirmed**: tap a dart in the sidebar to erase it and enter it again.
  The turn is recalculated from its start (spec 003 FR-019).
- **After the turn is confirmed**: darts are taken back with undo (spec 002 FR-007).

**Undo** is a separate key on the keypad, next to `0`
([undo animation](../animations/undo/undo-animation.html)). It takes back the last confirmed dart,
also from an earlier turn, and can be used repeatedly. It is disabled while keys are pressed for
the current dart (`⌫` erases those) and when there is no dart to take back.

## Where the rules live

The keypad only builds a *candidate* dart (segment or bull, and a multiplier). Whether that
dart exists is decided by the game rules in `Doelloos.Domain` (spec 003 FR-001), so the rule is
in one place (constitution Principle I). The app never references `Doelloos.Domain`, so to
disable keys it needs the list of valid darts from the API; the plan of phase 2 decides how.
The keypad never calculates scores.

## Open questions

None. The undo key was decided on 2026-12-29: a separate key (see "Correcting").

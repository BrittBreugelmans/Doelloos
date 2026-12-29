# Contract: HTTP API for playing 501/301

**Feature**: [spec.md](../spec.md) | **Types**: [data-model.md §3](../data-model.md)

All requests go over HTTPS to `Doelloos.Api`. Bodies are JSON with camelCase names. Errors are
Problem Details (`application/problem+json`). No login in this phase: knowing the game id is
enough (spec Assumptions).

| # | Request | Body | Success | Errors |
|---|---------|------|---------|--------|
| 1 | `POST /api/games` | `StartGameRequest` | `201 Created`, `GameStanding`, `Location: /api/games/{id}` | 400 with `SetupProblemDto[]` in `errors` |
| 2 | `GET /api/games/{id}` | — | `200`, `GameStanding` | 404 |
| 3 | `POST /api/games/{id}/darts` | `DartDto` | `200`, `GameStanding` | 400 invalid dart, 404, 409 game not in progress |
| 4 | `PUT /api/games/{id}/current-turn/darts/{position}` | `DartDto` | `200`, `GameStanding` | 400, 404, 409 no such dart in the current turn |
| 5 | `POST /api/games/{id}/undo` | — | `200`, `GameStanding` | 404 |
| 6 | `POST /api/games/{id}/close` | — | `204 No Content` | 404, 409 not finished |
| 7 | `POST /api/games/{id}/abandon` | — | `204 No Content` | 404, 409 not in progress |
| 8 | `GET /api/darts` | — | `200`, `DartDto[]` (63 darts) | — | 
| 9 | `POST /api/games/setup-check` | `SetupCheckRequest` | `200`, `SetupProblemDto[]` (empty when valid) | 400 |

Requests 1–7 are the owner's; 8 and 9 come from research R6 and R7.

## Behaviour

- **Every changing request (1, 3, 4, 5) answers with the whole standing**, never only what
  changed. The standing is computed by the domain after the change and saved first.
- **Request 3** throws the dart; if the turn is then complete and the game still in progress,
  the Api confirms the turn in the same request (research R3). The standing then shows the
  next player in `CurrentTurn` and the turn that just ended in `PreviousTurn`.
- **Request 5** with no darts entered returns the unchanged standing (spec 003 FR-015).
  On a closed or abandoned game it also changes nothing.
- **Request 5 on a finished game** takes back the winning dart; the status is `InProgress`
  again (spec FR-025).
- **404** for an unknown id: Web then forgets the stored id (research R9).
- **No retries, no queue**: when a request fails because there is no connection, Web shows the
  message of spec FR-027 and keeps the keys entered.

## Example: a dart that busts

`POST /api/games/0194…/darts` with `{ "segment": 19, "multiplier": 1 }`, Ben on 20, double out:

```json
{
  "gameId": "0194…",
  "startScore": 501,
  "doubleOut": true,
  "status": "InProgress",
  "players": [
    { "name": "Anna", "remainingScore": 32 },
    { "name": "Ben", "remainingScore": 40 }
  ],
  "currentPlayer": 0,
  "currentTurn": { "player": 0, "darts": [], "total": 0, "isBust": false },
  "previousTurn": {
    "player": 1,
    "darts": [ { "segment": 20, "multiplier": 1 }, { "segment": 19, "multiplier": 1 } ],
    "total": 39,
    "isBust": true
  },
  "winners": []
}
```

Ben was on 40 at the start of the turn; 20 then 19 leaves 1, a bust with double out, so his
score goes back to 40 (spec US1 scenario 9). `total` shows what the darts were worth; the
score shows what counts.

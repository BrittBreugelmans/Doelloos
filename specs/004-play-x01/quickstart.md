# Quickstart: validate Play 501/301 on One Device

**Feature**: [spec.md](./spec.md)

## Prerequisites

- .NET SDK from `global.json`, Docker Desktop running.
- The connection string set once as a User Secret of `Doelloos.Api` (research R12); never in a
  file in the repository.

## Automated checks

```bash
dotnet build                     # 0 warnings, 0 errors
dotnet test                      # Domain, Api (needs Docker) and Web tests
dotnet reference list --project src/Doelloos.Web      # Contracts only, never Domain
dotnet reference list --project src/Doelloos.Contracts # nothing
```

Expected: every test passes; the dependency test of research R13 passes.

## Run the app

```bash
docker compose up -d                         # PostgreSQL
dotnet ef database update --project src/Doelloos.Api
dotnet run --project src/Doelloos.Api
dotnet run --project src/Doelloos.Web
```

Open the Web address on a phone on the same network (or with the browser's device mode).

## Manual scenarios

| # | Check | Spec |
|---|-------|------|
| 1 | **Done when**: play 501, 2 players, double out on, to a win on a phone, with at least one bust and one undo. Compare every score with a hand calculation. | SC-001 |
| 2 | Close the app mid-game (swipe it away), reopen: home shows "501 · 2 players"; resume continues with the same player and darts. | US3, SC-004 |
| 3 | Start a new game while one is in progress: the confirmation appears; cancel keeps the old game. | FR-024 |
| 4 | Win, then undo on the winner step: back to play, same player, score before the winning dart. | FR-025 |
| 5 | Stop the Api mid-game and confirm a dart: the "no connection" message shows and the keys stay. Start the Api, confirm again: the dart counts once. | FR-027 |
| 6 | Tap Cut-throat, Around the World, Stats (nav) and Statistics (winner): "coming soon" each time. Tap Play with no game: the "no game in progress" step. | US4, FR-028 |
| 7 | Set the phone to Dutch: the app opens in Dutch; switch to English, reopen: still English. Set the phone to French: English. | FR-026 |
| 8 | Install the app to the home screen; it opens without the browser bar. | FR-023 |
| 9 | Run an accessibility audit on every step; play one turn with keyboard only and one with a screen reader. | FR-022, SC-006 |

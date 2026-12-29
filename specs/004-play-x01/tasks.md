---

description: "Task list for spec 004: play 501/301 on one device"
---

# Tasks: Play 501/301 on One Device

**Input**: Design documents from `/specs/004-play-x01/`

**Prerequisites**: plan.md, spec.md, research.md, data-model.md, contracts/http-api.md, quickstart.md

**Tests**: Requested. Constitution Principle III and spec SC-007 require every acceptance scenario to be checked. Code
comes first and its tests directly after, in the same phase and before its checkpoint (owner's choice, 2026-12-23). A bug
fix still starts with a failing test.

**Organization**: Tasks are grouped by user story so each story can be built and tested on its own. The Api is finished in
Phase 2, before any screen, so every story only adds screens (plan: Implementation Notes).

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel (different files, no dependencies on unfinished tasks)
- **[Story]**: Which user story this task belongs to (US1–US4)
- Paths are relative to the repository root

## Path Conventions

- Domain: `src/Doelloos.Domain/`, tests in `tests/Doelloos.Domain.Tests/`
- Contracts: `src/Doelloos.Contracts/` (data only, references nothing)
- Api: `src/Doelloos.Api/`, tests in `tests/Doelloos.Api.Tests/`
- Web: `src/Doelloos.Web/`, tests in `tests/Doelloos.Web.Tests/`
- Requests: [contracts/http-api.md](./contracts/http-api.md); types and tables: [data-model.md](./data-model.md)
- Every user-facing text goes into the resource files of T030, in English and Dutch, from the first screen on
  (constitution Principle IV)

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: The new projects and the local database, so everything after builds.

- [ ] T001 Run `dotnet build` and `dotnet test` from the repository root on branch `004-play-x01` and confirm 0 warnings and 90 passing tests
- [ ] T002 Create the class library src/Doelloos.Contracts/Doelloos.Contracts.csproj (no references, no packages), add it to Doelloos.slnx, and reference it from src/Doelloos.Api/Doelloos.Api.csproj and src/Doelloos.Web/Doelloos.Web.csproj (research R1)
- [ ] T003 [P] Create the xUnit v3 project tests/Doelloos.Api.Tests/Doelloos.Api.Tests.csproj with `Microsoft.AspNetCore.Mvc.Testing` and `Testcontainers.PostgreSql`, referencing Api and Contracts; add it to Doelloos.slnx (research R13)
- [ ] T004 [P] Create the xUnit v3 project tests/Doelloos.Web.Tests/Doelloos.Web.Tests.csproj with `bunit`, referencing Web and Contracts; add it to Doelloos.slnx (research R13)
- [ ] T005 [P] Create compose.yaml at the repository root with a PostgreSQL service and a named volume; the password comes from an environment variable, not from the file (research R12)
- [ ] T006 [P] Write ADR docs/adr/0005-contracts-project.md (Dutch bullets, template_ADR.md): Web → Contracts, Contracts and Domain → nothing; it changes the dependency rule of ADR 0001 (research R1)

**Checkpoint**: `dotnet build` has 0 warnings with 6 projects; `docker compose up -d` starts PostgreSQL.

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: The domain additions, the contract types, the whole Api with its tests, and the Web basics (Api client,
storage, languages, dart input). After this phase a full game can be played over HTTP.

**⚠️ CRITICAL**: No user story work can begin until this phase is complete

### Domain additions (research R2, R7; data-model §1)

- [ ] T007 Add `Turns` to `Game<TState>` in src/Doelloos.Domain/Games/Game.cs: `Recalculate()` keeps every `Turn` it builds in a list and `CurrentTurn` is its last item (`data-model.md` `Game<TState>.Turns`)
- [ ] T008 Add the static factory `Game<TState>.Restore(rules, playerNames, turns, closed, abandoned)` in src/Doelloos.Domain/Games/Game.cs: same setup checks as `Start`, copy the turns, `Recalculate()`, then refuse `closed` without a winner and `abandoned` with one (`data-model.md` `Game<TState>.Restore`) (depends on T007)
- [ ] T009 Write tests/Doelloos.Domain.Tests/Games/RestoreTests.cs: `Turns` has one entry per turn and ends with `CurrentTurn`; for the three games of the SC-003 test of spec 003, `Restore` with the darts of `Turns` gives the same game (players, scores, current turn, status, winners); a restored closed or abandoned game keeps its status; invalid `closed`/`abandoned` combinations throw (depends on T008)
- [ ] T010 Add `SetupError.NameTooLong`, `GameSetup.MaxNameLength = 50`, the `SetupProblem(SetupError Error, int? PlayerIndex)` record and `GameSetup.Check(playerNames, minPlayers)` in src/Doelloos.Domain/Games/GameSetup.cs; `Validate` returns the distinct errors of `Check`, so its callers do not change (`data-model.md` `SetupProblem`, `GameSetup.Check`, `SetupError.NameTooLong`)
- [ ] T011 Extend tests/Doelloos.Domain.Tests/Games/GameSetupTests.cs: `Check` gives the position of an empty name and of every name in a duplicate pair ("Anna", " anna "); a name of 51 characters gives `NameTooLong` and one of 50 does not; all existing tests stay green (depends on T010)

### Contract types (data-model §3)

- [ ] T012 [P] Create `MultiplierDto` and `DartDto` in src/Doelloos.Contracts/Darts/DartDto.cs (`data-model.md` `DartDto.Segment`, `DartDto.Multiplier`)
- [ ] T013 [P] Create the request types `StartGameRequest`, `SetupCheckRequest` and `CorrectDartRequest` in src/Doelloos.Contracts/Games/Requests.cs (`data-model.md` `StartGameRequest.StartScore`, `StartGameRequest.DoubleOut`, `StartGameRequest.PlayerNames`, `CorrectDartRequest.Position`)
- [ ] T014 [P] Create `GameStanding`, `PlayerStanding`, `TurnDto`, `SetupProblemDto`, `GameStatusDto` and `SetupErrorDto` in src/Doelloos.Contracts/Games/Responses.cs (`data-model.md` `GameStanding.Winners`, `GameStanding.PreviousTurn`, `TurnDto.Total`, `SetupProblemDto.PlayerIndex`)

### Api (research R3–R7, R12; contracts/http-api.md)

- [ ] T015 Add `Npgsql.EntityFrameworkCore.PostgreSQL` and create `DoelloosDbContext` with `GameRecord`, `GamePlayerRecord` and `GameDartRecord` in src/Doelloos.Api/Data/ (tables, keys and columns of `data-model.md` `games`, `game_players`, `game_darts`, including `games.turn_count`); register it in src/Doelloos.Api/Program.cs with the connection string `ConnectionStrings:Doelloos` from User Secrets (depends on T002)
- [ ] T016 Create the initial EF Core migration in src/Doelloos.Api/Data/Migrations/ and apply it to the local database (depends on T015)
- [ ] T017 Configure src/Doelloos.Api/Program.cs: `AddValidation()`, `AddProblemDetails()`, an exception handler that turns `ArgumentException` into 400 and `InvalidOperationException` into 409, and CORS for the Web origin from `Cors:WebOrigin` in configuration (research R5, R12)
- [ ] T018 Create src/Doelloos.Api/Games/StandingMapper.cs: `Game<X01State>` + game id + settings → `GameStanding`, with `PreviousTurn` from `Turns`, `Total` from the domain's dart values and `Winners` as names (research R3, R15)
- [ ] T019 Create src/Doelloos.Api/Games/GameService.cs: start, get, throw (then `ConfirmTurn()` when the current turn is complete and the game is in progress, research R3), correct, undo, close and abandon; each one loads the records, rebuilds the game with `Restore`, applies the action and saves the darts and `turn_count` in one transaction (research R4) (depends on T008, T015, T018)
- [ ] T020 [P] Create src/Doelloos.Api/Darts/DartEndpoints.cs with `GET /api/darts`: the 63 darts for which `Dart.TryCreate` succeeds, as `DartDto[]` (research R6)
- [ ] T021 Create src/Doelloos.Api/Games/GameEndpoints.cs with the `/api/games` group for requests 1–7 and 9 of contracts/http-api.md, and map both endpoint classes in Program.cs (ADR 0002) (depends on T010, T017, T019)
- [ ] T022 Create the test factory tests/Doelloos.Api.Tests/DoelloosApiFactory.cs: a `WebApplicationFactory<Program>` that starts a PostgreSQL Testcontainer and applies the migrations (depends on T003, T016)
- [ ] T023 Write tests/Doelloos.Api.Tests/GameEndpointsTests.cs: every row of the table in contracts/http-api.md, success and each error code; a busting dart returns the standing of the example (next player up, `PreviousTurn.IsBust` true); undo on a finished game returns `InProgress` (spec FR-025); a game read again after a new factory instance is unchanged (spec FR-017) (depends on T021, T022)
- [ ] T024 Write tests/Doelloos.Api.Tests/DoneWhenGameTests.cs: a full 2-player 501 game with double out, a bust and an undo, played to a win only through HTTP, with every standing checked against a hand calculation in a comment (spec SC-001) (depends on T021, T022)
- [ ] T025 [P] Write tests/Doelloos.Api.Tests/DependencyTests.cs: the assemblies of Doelloos.Web and Doelloos.Contracts do not reference Doelloos.Domain, and Doelloos.Contracts references no project (research R13)

### Web basics (research R8–R10)

- [ ] T026 Create `IGameApiClient` and `GameApiClient` in src/Doelloos.Web/Api/ for the 9 requests; register an `HttpClient` with the Api address from src/Doelloos.Web/wwwroot/appsettings.json in src/Doelloos.Web/Program.cs; a missing connection surfaces as one exception type the screens can catch (spec FR-027) (depends on T014)
- [ ] T027 [P] Create src/Doelloos.Web/Storage/BrowserStorage.cs: get, set and remove the keys `doelloos.gameId` and `doelloos.culture` in `localStorage` through `IJSRuntime` (research R9)
- [ ] T028 Create src/Doelloos.Web/Input/DartInput.cs: the keys pressed so far, `Press(key)`, `Erase()`, `IsEnabled(key)`, `Candidate` and `CanConfirm`, deciding only from the list of valid darts it is given (research R8, docs/design/dart-input.md)
- [ ] T029 Write tests/Doelloos.Web.Tests/Input/DartInputTests.cs: every row of the tables "What can be entered", "Which keys are enabled", the digits table and "Examples" in docs/design/dart-input.md, using the 63 darts as the valid list (depends on T004, T028)
- [ ] T030 Set up localization in src/Doelloos.Web: `Microsoft.Extensions.Localization`, src/Doelloos.Web/Resources/SharedResource.resx (English) and SharedResource.nl.resx (Dutch), `BlazorWebAssemblyLoadAllGlobalizationData`, and the culture at start in Program.cs: `doelloos.culture`, else `nl` when the browser language starts with `nl`, else `en` (spec FR-026, research R10) (depends on T027)
- [ ] T031 [P] Create the scoped `NewGameDraft` in src/Doelloos.Web/Games/NewGameDraft.cs, which keeps the chosen start score, double out and names between the settings and players steps

**Checkpoint**: `dotnet test` is green for Domain, Api and Web; the "done when" game passes over HTTP; the Api runs
locally against Docker.

---

## Phase 3: User Story 1 - Play a 501/301 game to a win (Priority: P1) 🎯 MVP

**Goal**: choose a game and settings, enter names, play with the keypad, see every score and a bust, and see the winner.

**Independent Test**: on a phone, play a 2-player 501 game with double out to a win including a bust, and check every
score against a hand calculation.

- [ ] T032 [US1] Create src/Doelloos.Web/Pages/Home.razor (replacing the template page) with 501 and 301, each opening the settings step with that start score; Cut-throat and Around the World are shown as coming soon (their message is T050) (spec FR-001, design docs/design/doelloos_home/)
- [ ] T033 [US1] Create src/Doelloos.Web/Pages/GameSettings.razor: start score 501/301 and double out on/off, stored in `NewGameDraft`; "Next" opens the players step (spec FR-002, US1 scenario 1, design doelloos_game_settings/) (depends on T031)
- [ ] T034 [US1] Create src/Doelloos.Web/Pages/Players.razor: 1–5 name fields with add and remove, the live check through `POST /api/games/setup-check` shortly after typing stops, each problem shown translated at its name, "Start game" disabled while there are problems; starting calls `POST /api/games`, stores the game id and opens the play step (spec FR-003, FR-004, US1 scenarios 2–5, research R7, design doelloos_players/) (depends on T026, T027)
- [ ] T035 [US1] Create src/Doelloos.Web/Components/Keypad.razor on top of `DartInput`: digits, `2x`, `3x`, `B`, erase and ✓, disabled keys clearly disabled, touch targets of at least 44×44 CSS px; it loads the valid darts once through `GET /api/darts` (spec FR-006, FR-007, FR-011, docs/design/dart-input.md) (depends on T028)
- [ ] T036 [US1] Create src/Doelloos.Web/Pages/Play.razor: the current player's name and score, the darts and total of the current turn, a row with every other player's score, and the keypad; ✓ sends `POST /api/games/{id}/darts` and shows the returned standing; a bust is shown from `PreviousTurn.IsBust` (a simple text until the bust design exists); an `aria-live` region announces the score, a bust and the next player; a `Finished` status opens the winner step (spec FR-005, FR-008, FR-009, FR-010, US1 scenarios 6–10, design doelloos_play_variant_b_all_players_row/) (depends on T035)
- [ ] T037 [US1] Create src/Doelloos.Web/Pages/Winner.razor: "Congrats", the winners' names and every final score; undo calls `POST /api/games/{id}/undo` and returns to the play step; "Back to home" calls close, forgets the game id and opens home (spec FR-014, FR-015, FR-025, US1 scenarios 10–12, design doelloos_winner/)
- [ ] T038 [US1] Write bUnit tests in tests/Doelloos.Web.Tests/Pages/ with a fake `IGameApiClient`: PlayersTests (scenarios 2–5 and the edge cases "names with spaces" and "all players removed"), PlayTests (scenarios 6–10, a bust on the first dart), WinnerTests (scenarios 10–13) (depends on T034, T036, T037)

**Checkpoint**: User Story 1 works on its own: quickstart scenario 1 without the undo.

---

## Phase 4: User Story 2 - Correct mistakes (Priority: P2)

**Goal**: erase a key, correct a dart of the current turn, and undo darts of earlier turns.

**Independent Test**: during a game, erase a key, correct a dart, undo darts of an earlier turn; after each step the
scores match a hand calculation.

- [ ] T039 [US2] In src/Doelloos.Web/Pages/Play.razor, make each dart of the current, unconfirmed turn selectable: the next confirmed dart replaces it through `PUT /api/games/{id}/current-turn/darts/{position}` (spec FR-012, US2 scenario 2)
- [ ] T040 [US2] In src/Doelloos.Web/Pages/Play.razor, add the undo action: `POST /api/games/{id}/undo`, then show the returned standing, also when it is another player's turn again (spec FR-013, US2 scenarios 3–5)
- [ ] T041 [US2] Write tests/Doelloos.Web.Tests/Pages/CorrectionTests.cs with a fake `IGameApiClient`: US2 scenarios 1–5 (scenario 1 through the keypad's erase key) (depends on T039, T040)

**Checkpoint**: User Stories 1 and 2 work: quickstart scenario 1 complete, including the undo.

---

## Phase 5: User Story 3 - Continue after closing the app (Priority: P3)

**Goal**: after reopening the app, home offers the game in progress and play continues where it was.

**Independent Test**: enter some darts, close the app completely, reopen, resume, and check every dart, score and the
current player.

- [ ] T042 [US3] In src/Doelloos.Web/Pages/Home.razor, read `doelloos.gameId` on load, get the standing, and show the "game in progress" block ("501 · 2 players") with a resume action that opens the play step; forget the id on 404 or a closed or abandoned game (spec FR-018, US3 scenarios 1–3, research R9)
- [ ] T043 [US3] Make src/Doelloos.Web/Pages/Play.razor load the standing of the stored game id when it opens without a standing, for example after resume or a reload (spec FR-017, US3 scenario 2)
- [ ] T044 [US3] Create src/Doelloos.Web/Components/ConfirmDialog.razor (a `<dialog>` with confirm and cancel, focus moved into it) and use it on home: starting a new game while a game is in progress asks first; confirming abandons a game in progress or closes a game with a winner, forgets the id and opens the settings step; cancel changes nothing (spec FR-024, US3 scenario 4, research R16)
- [ ] T045 [US3] Write tests/Doelloos.Web.Tests/Pages/ResumeTests.cs with a fake `IGameApiClient` and a fake storage: US3 scenarios 1–4, the "finished but not closed" edge case, and an unknown stored id (depends on T042, T043, T044)

**Checkpoint**: quickstart scenarios 2 and 3 pass.

---

## Phase 6: User Story 4 - Find your way around (Priority: P4)

**Goal**: navigation to Home, Play and Stats from every step, and "coming soon" where something is not built yet.

**Independent Test**: tap each game on home and each navigation destination, and check where it leads or which message
it shows.

- [ ] T046 [P] [US4] Create src/Doelloos.Web/Components/Toast.razor and a scoped `ToastService` in src/Doelloos.Web/Components/ToastService.cs: a short message in an `aria-live="polite"` region that disappears by itself
- [ ] T047 [US4] Add the bottom navigation with Home, Play and Stats to src/Doelloos.Web/Layout/MainLayout.razor; Stats shows the "coming soon" toast (spec FR-020, US4 scenarios 2 and 4) (depends on T046)
- [ ] T048 [P] [US4] Create src/Doelloos.Web/Pages/NoGame.razor: "no game in progress" with a button that leads home (spec FR-028)
- [ ] T049 [US4] Make Play in the navigation open the play step when a game id is stored and the "no game in progress" step otherwise (spec US4 scenarios 5 and 6) (depends on T047, T048)
- [ ] T050 [US4] Show the "coming soon" toast for Cut-throat and Around the World on src/Doelloos.Web/Pages/Home.razor and for Statistics on src/Doelloos.Web/Pages/Winner.razor (spec FR-001, FR-016, US4 scenarios 1 and 3) (depends on T046)
- [ ] T051 [US4] Write tests/Doelloos.Web.Tests/Pages/NavigationTests.cs: US4 scenarios 1–6 (depends on T049, T050)

**Checkpoint**: quickstart scenario 6 passes; all four stories work.

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: language switch, connection errors, installable app, accessibility, and the final validation.

- [ ] T052 Create src/Doelloos.Web/Components/LanguageSwitch.razor (EN / NL, as in the designs) on every step: store the choice in `doelloos.culture` and reload (spec FR-026); test that the choice is stored in tests/Doelloos.Web.Tests/Components/LanguageSwitchTests.cs
- [ ] T053 Handle a missing connection on every action of src/Doelloos.Web/Pages/Play.razor and src/Doelloos.Web/Pages/Winner.razor: a clear message, the action not shown as done, the keypad keys kept, the last standing still shown (spec FR-027); add the case to tests/Doelloos.Web.Tests/Pages/PlayTests.cs
- [ ] T054 [P] Make the app installable: src/Doelloos.Web/wwwroot/manifest.webmanifest (name, icons, `display: standalone`, theme colours of the design), the service worker of the Blazor PWA template, and the links in src/Doelloos.Web/wwwroot/index.html (spec FR-023, research R11)
- [ ] T055 [P] Check that every text in src/Doelloos.Web has an entry in both resource files and that no page contains hardcoded user-facing text (constitution Principle IV, spec FR-021)
- [ ] T056 Accessibility pass on every step: an automated audit (Lighthouse or axe), keyboard only, a screen reader on one turn, contrast of the design colours, touch targets of at least 44×44 CSS px; fix what is found (spec FR-022, SC-006, research R14)
- [ ] T057 [P] Update README.md: the new projects, `docker compose up -d`, the User Secret for the connection string, the migration and how to run Api and Web (quickstart.md)
- [ ] T058 Run every step of specs/004-play-x01/quickstart.md, including the "done when" game on a real phone (spec SC-001 – SC-007)

---

## Dependencies & Execution Order

### Phase Dependencies

- **Setup (Phase 1)**: no dependencies
- **Foundational (Phase 2)**: depends on Setup; blocks every user story
- **User Story 1 (Phase 3)**: depends on Foundational
- **User Stories 2, 3 and 4 (Phases 4–6)**: depend on US1, because they extend its pages (Play, Home, Winner); they do not
  depend on each other
- **Polish (Phase 7)**: depends on the stories it touches; T052, T054, T055 and T057 can start after Phase 2

### Within Each Phase

- Code first, then its tests, then the checkpoint (owner's choice, 2026-12-23)
- Domain before Api, Api before Web: a mistake on a screen is then never a rule mistake

### Parallel Opportunities

- T003, T004, T005, T006: separate projects and files
- T012, T013, T014: separate contract files
- T020 and T025 alongside the other Api tasks
- T027 and T031 alongside T026
- T046 and T048: separate components
- T054, T055, T057: independent of each other

---

## Parallel Example: Phase 2, contract types

```text
Together (separate files):
  T012 src/Doelloos.Contracts/Darts/DartDto.cs
  T013 src/Doelloos.Contracts/Games/Requests.cs
  T014 src/Doelloos.Contracts/Games/Responses.cs
```

## Parallel Example: User Story 4

```text
Together (separate files):
  T046 Toast + ToastService
  T048 NoGame page
Then: T047 navigation, T049 Play routing, T050 coming-soon toasts, T051 tests
```

---

## Implementation Strategy

### MVP First (User Story 1 only)

1. Phases 1 and 2: projects, domain additions, the whole Api with its tests, Web basics
2. Phase 3: a game can be played to a win on a phone
3. **Stop and validate**: quickstart scenario 1 (without the undo)

### Incremental Delivery

1. US1: play to a win (MVP)
2. US2: corrections, which complete the "done when" with its undo
3. US3: resume after closing the app
4. US4: navigation and "coming soon"
5. Polish: language switch, connection errors, PWA, accessibility, final validation

### Think first

Per task, Britt first proposes how to approach it (types, steps, what can go wrong); Claude gives feedback with questions
and gives code only when Britt is stuck or asks for it, then reviews and ticks the task here.

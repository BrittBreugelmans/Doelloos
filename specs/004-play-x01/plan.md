# Implementation Plan: Play 501/301 on One Device

**Branch**: `004-play-x01` | **Date**: 2026-12-29 | **Spec**: [spec.md](./spec.md)

**Input**: Feature specification from `/specs/004-play-x01/spec.md`, plus the owner's design
input: Web → Api → Domain; 7 requests; the whole standing in every answer; storage in
PostgreSQL; the browser remembers the game id and the language.

## Summary

Put the game core of spec 003 behind an HTTP API and a Blazor WebAssembly app. Web only shows
what the Api sends and builds a candidate dart from the keys; the Api loads a game from
PostgreSQL, rebuilds it with the domain, applies one action and answers with the whole
standing; the domain decides everything. Request and response types live in a new
`Doelloos.Contracts` project shared by Api and Web, so Web never sees `Doelloos.Domain`. The
domain gets two small additions so a game can be saved and rebuilt (`Turns`, `Restore`) and
one for the live name check (`GameSetup.Check`). Web remembers the game id and the language in
local storage, is bilingual through resource files, and is installable as a PWA.

## Technical Context

**Language/Version**: C# on .NET 10 LTS (`global.json`)

**Primary Dependencies**:
- Api: ASP.NET Core Minimal APIs, built-in validation, EF Core with
  `Npgsql.EntityFrameworkCore.PostgreSQL`
- Web: Blazor WebAssembly, `Microsoft.Extensions.Localization`
- Contracts: none

**Storage**: PostgreSQL (Docker locally), 3 tables (research R4, data-model §2); browser
`localStorage` for the game id and the language (R9)

**Testing**: xUnit v3 on Microsoft.Testing.Platform; `WebApplicationFactory` with Testcontainers
PostgreSQL for the Api; bUnit for Web components

**Target Platform**: Api on a Linux/macOS server; Web in current mobile browsers (Safari on iOS,
Chrome on Android), installable as a PWA

**Project Type**: web application: domain library + HTTP API + browser client

**Performance Goals**: an answer to a dart in under 300 ms on a local network, so a dart takes
under 3 s to enter (spec SC-002)

**Constraints**:
- Web never references Domain (Principle I).
- No score is computed in Web.
- No secrets in the repository; HTTPS only.
- No offline play.
- 0 build warnings (`TreatWarningsAsErrors`).

**Scale/Scope**: one player group at a time; 6 steps on the screen; 9 requests; 3 tables

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| Principle / Constraint | Gate | Status |
|------------------------|------|--------|
| I. Game logic isolated | Rules only in Domain; Web reaches them only through the Api; one place per rule | ✅ Pass: valid darts come from `Dart.TryCreate` (R6), the name check from `GameSetup.Check` (R7), and turn confirmation from `CurrentTurn.Status` (R3); Web builds only a candidate (R8); a dependency test guards Web and Contracts (R13) |
| II. Games extensible | Same contract; settings per game; no change to existing games | ✅ Pass: `X01Rules` is unchanged; the additions are in the shared `Game<TState>` and `GameSetup` |
| III. Rules tested | Every rule covered; bug fixes start with a failing test | ✅ Pass: new domain members get tests; the Api is tested end to end on a real database (R13) |
| IV. Accessible, bilingual, mobile-first | WCAG 2.2 AA, PWA, 44×44 px, Dutch and English, no hardcoded text, no UI in the spec | ✅ Pass: R10, R11, R14; the layout comes from `docs/design/` |
| V. Readable over clever | No abstraction without a second use; English names; ADRs | ✅ Pass: no repository layer or interfaces in front of EF Core; Contracts has a second user from day one (Api and Web); ADR 0005 records the new project |
| Tech: ASP.NET Core, Blazor WASM over HTTPS, EF Core + PostgreSQL | Stack | ✅ As required |
| Security: no secrets, HTTPS, validated input | | ✅ User Secrets for the connection string; HTTPS redirection and HSTS; every request validated (R5) |
| Language | English code and docs | ✅ (ADRs in Dutch, by the owner's choice) |

**Post-design re-check (after Phase 1)**: unchanged; all gates pass. No complexity tracking
needed.

## Project Structure

### Documentation (this feature)

```text
specs/004-play-x01/
├── plan.md              # This file
├── research.md          # Phase 0: decisions R1–R16
├── data-model.md        # Phase 1: domain additions, tables, contract types
├── quickstart.md        # Phase 1: how to validate
├── contracts/
│   └── http-api.md      # The 9 requests
└── tasks.md             # Phase 2 (/speckit-tasks, not created here)
```

### Source Code (repository root)

```text
compose.yaml                         # PostgreSQL for local development

src/Doelloos.Domain/Games/
├── Game.cs                          # + Turns, + Restore
└── GameSetup.cs                     # + SetupProblem, + Check, + NameTooLong

src/Doelloos.Contracts/              # NEW, references nothing
├── Darts/DartDto.cs                 # DartDto, MultiplierDto
└── Games/                           # StartGameRequest, CorrectDartRequest, SetupCheckRequest,
                                     # GameStanding, PlayerStanding, TurnDto, GameStatusDto,
                                     # SetupProblemDto, SetupErrorDto

src/Doelloos.Api/
├── Program.cs                       # services, CORS, validation, Problem Details, endpoints
├── Darts/DartEndpoints.cs           # GET /api/darts
├── Games/
│   ├── GameEndpoints.cs             # /api/games group (ADR 0002)
│   ├── GameService.cs               # load → Restore → action → save → standing
│   └── StandingMapper.cs            # Game<X01State> → GameStanding
└── Data/
    ├── DoelloosDbContext.cs
    ├── GameRecord.cs                # games, game_players, game_darts
    └── Migrations/

src/Doelloos.Web/
├── Program.cs                       # HttpClient to the Api, localization, culture at start
├── Api/GameApiClient.cs             # the 9 requests
├── Storage/BrowserStorage.cs        # localStorage via IJSRuntime
├── Input/DartInput.cs               # keys → candidate dart (R8)
├── Layout/MainLayout.razor          # + bottom navigation
├── Components/                      # Keypad, Toast, ConfirmDialog, LanguageSwitch
├── Pages/                           # Home, GameSettings, Players, Play, Winner, NoGame
├── Resources/                       # .resx: English and Dutch
└── wwwroot/                         # manifest.webmanifest, service-worker.js, appsettings.json

tests/Doelloos.Domain.Tests/Games/
├── RestoreTests.cs                  # Turns, Restore
└── GameSetupTests.cs                # + Check, + NameTooLong

tests/Doelloos.Api.Tests/            # NEW: WebApplicationFactory + Testcontainers
├── GameEndpointsTests.cs            # every request, every error
├── DoneWhenGameTests.cs             # 2 players, 501, bust, undo, win over HTTP
└── DependencyTests.cs               # Web and Contracts never reference Domain

tests/Doelloos.Web.Tests/            # NEW: xUnit + bUnit
├── DartInputTests.cs                # every table in docs/design/dart-input.md
└── Pages/                           # Home, Players, Play, Winner with a fake GameApiClient

docs/adr/
└── 0005-contracts-project.md        # Web → Contracts, changes ADR 0001
```

**Structure Decision**: the 3 existing projects plus `Doelloos.Contracts`, and 2 new test
projects. Dependencies: Api → Domain and Contracts; Web → Contracts; Contracts and Domain →
nothing. Code is grouped by feature (`Darts`, `Games`) in every project, as in spec 003.

## Implementation Notes

- **Order**:
  1. Domain additions and their tests (`Turns`, `Restore`, `GameSetup.Check`).
  2. Contracts and ADR 0005.
  3. Api: database, endpoints, Api tests, and the "done when" game over HTTP.
  4. Web: `DartInput` and its tests.
  5. Web steps in user story order: US1, then US2, US3, US4.
  6. Languages, PWA and the accessibility pass.
- **The Api is done before any screen exists**: the whole game can be played with the Api tests,
  so a mistake in a screen is never a rule mistake.
- **Code first, tests directly after**, in the same story (owner's choice, 2026-12-23); a bug
  fix still starts with a failing test.
- **Bust design**: the screen gets the bust from `PreviousTurn.IsBust`; how it looks waits for
  the design under `docs/design/` (spec Assumptions).
- **Confirmed by the owner** (2026-12-29): R6 valid darts once, R7 live name check, R15
  `Winners` as a list, R16 closing a finished game, and the 50-character name limit
  (data-model §2).

## Complexity Tracking

No violations to justify.

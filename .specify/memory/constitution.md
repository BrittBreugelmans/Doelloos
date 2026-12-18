<!--
Sync Impact Report
- Version change: 1.0.0 → 1.1.0 (MINOR: a technical constraint is replaced and Principle I is
  expanded with one rule; no principle is removed or redefined)
- Modified principles:
  - I. Game Logic Is Isolated: added the rule that the frontend project MUST NOT reference
    `Doelloos.Domain`
- Modified sections:
  - Technical Constraints → Frontend: "React with TypeScript" → "Blazor WebAssembly (standalone,
    C#) in `src/Doelloos.Web`"
- Added sections: none
- Removed sections: none
- Reason: the owner wants to learn Blazor; one language (C#) and one build for the whole solution.
- Impact on existing work:
  - ⚠ specs/001-repo-structure-setup/spec.md: input description, FR-007, User Story 4 (web/ React app)
  - ⚠ specs/001-repo-structure-setup/plan.md, research.md (R9), data-model.md: frontend project and
    allowed dependencies
  - ⚠ specs/001-repo-structure-setup/tasks.md: T022–T025
  - ⚠ specs/001-repo-structure-setup/contracts/developer-commands.md, quickstart.md: npm commands
  - ⚠ README.md: Node.js prerequisite and `web/` row in the layout
  - ✅ specs/002-darts-app-roadmap/spec.md: no frontend technology named
  - ✅ .specify/templates/*: no frontend technology named
- Deferred TODOs: none
-->
# Doelloos Constitution

## Core Principles

### I. Game Logic Is Isolated (NON-NEGOTIABLE)

- All game rules MUST live in a dedicated C# domain project, `Doelloos.Domain`.
- `Doelloos.Domain` MUST NOT depend on ASP.NET Core, EF Core or the frontend.
- The API exposes the game logic. The frontend MUST NOT calculate scores or apply game rules
  itself.
- The frontend project MUST NOT reference `Doelloos.Domain`, even though both are C#; it
  reaches game logic only through the API.
- Each game rule MUST exist in exactly one place (single source of truth).

**Rationale**: isolated rules can be tested without infrastructure, cannot drift between
client and server, and stay correct when the API, persistence or UI changes.

### II. Games Are Extensible

- Every game MUST implement the same game contract (Strategy pattern).
- Game settings (toggles such as double out) MUST be part of that game's own options.
- Adding a new game MUST NOT require changing existing games (Open/Closed principle).

**Rationale**: new games and variants are expected; a shared contract keeps each addition
local and prevents regressions in games that already work.

### III. Rules Are Tested

- Every game rule MUST be covered by unit tests (xUnit).
- A bug fix MUST start with a failing test that reproduces the bug, before the fix is written.

**Rationale**: scoring errors directly break the game for players; tests are the proof that
a rule behaves as specified and stays that way.

### IV. Accessible, Bilingual, Mobile-First

- WCAG 2.2 AA is the minimum accessibility standard.
- The app MUST be installable on phones and tablets as a Progressive Web App (PWA).
- Touch targets MUST be at least 44×44 CSS px.
- The app MUST be available in Dutch and English. No user-facing text may be hardcoded; all
  such text comes from translation resources.
- UI design is decided separately. Specs MUST NOT assume a specific UI (layout, components
  or visual style).

**Rationale**: the app is used on touch devices, often mid-game, by people with varying
abilities and in two languages; these requirements are cheap to meet from the start and
expensive to retrofit.

### V. Readable Over Clever

- Prefer the simplest solution that works. An abstraction MUST NOT be introduced without a
  real second use case (YAGNI).
- Names MUST be clear, descriptive and in English.
- Significant technical decisions MUST be recorded as short Architecture Decision Records
  (ADRs) in `docs/adr/`.

**Rationale**: the codebase must stay understandable for whoever maintains it next; ADRs keep
the reasons behind decisions available after the conversation that produced them is gone.

## Technical Constraints

- **Backend**: ASP.NET Core Web API on the current .NET LTS version.
- **Frontend**: Blazor WebAssembly (standalone, C#) in `src/Doelloos.Web`, part of the root
  solution. It talks to the API only over HTTPS.
- **Data**: EF Core with PostgreSQL (Npgsql provider). Raw SQL built from string concatenation
  is forbidden; any raw SQL MUST be parameterized.
- **Security**:
  - No secrets in source code: User Secrets locally, environment variables in production.
  - HTTPS only.
  - All API input MUST be validated.
- **Language**: code, comments, commit messages and documentation are written in English.
  (User-facing text is bilingual per Principle IV.)

## Development Workflow

- Every feature follows the Spec Kit flow: specify → plan → tasks → implement.
- A feature is done only when all tests pass.
- Each plan MUST pass the Constitution Check before implementation starts; any deviation MUST
  be justified in the plan's complexity tracking.

## Governance

- This constitution overrides all other practices and guidelines in the project.
- **Amendment procedure**: an amendment is proposed as a change to this file, states the reason
  for the change and its impact on existing specs, plans and code, and is recorded in the
  version history (Git) together with an updated version line.
- **Versioning policy** (semantic versioning):
  - MAJOR: a principle or governance rule is removed or redefined in a backward-incompatible way.
  - MINOR: a principle or section is added, or guidance is materially expanded.
  - PATCH: clarifications, wording and typo fixes without semantic change.
- **Compliance review**: every plan is checked against these principles (Constitution Check),
  and every code review verifies compliance. Violations are fixed or explicitly justified and
  recorded; unjustified complexity is rejected.

**Version**: 1.1.0 | **Ratified**: 2026-12-15 | **Last Amended**: 2026-12-18

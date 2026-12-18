# Feature Specification: Repository Structure Setup

**Feature Branch**: `001-repo-structure-setup`

**Created**: 2026-12-16

**Status**: Draft

**Input**: User description: "Laten we de repo structuur opzetten. doelloos/ ├── src/ │ ├── Doelloos.Domain/ │ └── Doelloos.Api/ ├── tests/ │ └── Doelloos.Domain.Tests/ └── web/ ← React-app"

**Amended**: 2026-12-18. The player-facing app moved from a React app in `web/` to a Blazor
WebAssembly app in `src/Doelloos.Web/`, following constitution v1.1.0.

## Overview

Doelloos needs a fixed, predictable repository layout before any game feature is built. The
layout separates the game rules, the service that exposes them, the tests that prove them and
the player-facing app, so every later feature has an obvious home and the constitution's
isolation rule (Principle I) is enforced by the structure itself.

Target layout (repository root):

```text
doelloos/
├── src/
│   ├── Doelloos.Domain/        game rules, no outside dependencies
│   ├── Doelloos.Api/           service that exposes the game rules
│   └── Doelloos.Web/           player-facing app
└── tests/
    └── Doelloos.Domain.Tests/  automated tests for the game rules
```

The primary "users" of this feature are the people who develop and maintain Doelloos.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Build and test the whole solution from a fresh clone (Priority: P1)

A developer clones the repository, runs one build command and one test command from the
repository root, and both succeed without manual setup steps beyond installing the documented
prerequisites.

**Why this priority**: every later feature depends on a working build and test loop; without
it no rule can be added or verified.

**Independent Test**: on a clean machine with only the documented prerequisites, clone the
repository, run the documented build and test commands from the root, and confirm both
complete successfully with at least one passing test.

**Acceptance Scenarios**:

1. **Given** a fresh clone, **When** the developer runs the documented build command at the
   repository root, **Then** the domain project, the service project, the app project and the
   test project all build without errors or warnings treated as errors.
2. **Given** a fresh clone, **When** the developer runs the documented test command at the
   repository root, **Then** the test run discovers and passes at least one placeholder test
   in the domain test project.
3. **Given** the restructured repository, **When** the developer lists the root, **Then** the
   folders `src/` and `tests/` exist and the old top-level `Doelloos/` project folder
   no longer exists.

---

### User Story 2 - Game rules stay isolated by construction (Priority: P1)

A developer adding a game rule puts it in the domain project, and the structure prevents the
domain project from depending on the service, persistence or the player-facing app.

**Why this priority**: Principle I of the constitution is non-negotiable; enforcing it from
the first commit is far cheaper than untangling dependencies later.

**Independent Test**: inspect the domain project's declared dependencies and confirm it
references no web, persistence or frontend packages or projects; confirm the service and the
test project each reference the domain project.

**Acceptance Scenarios**:

1. **Given** the domain project, **When** its dependencies are inspected, **Then** it depends
   on no other project in the repository and on no web-hosting or database packages.
2. **Given** the service project, **When** its dependencies are inspected, **Then** it
   references the domain project.
3. **Given** the domain test project, **When** its dependencies are inspected, **Then** it
   references the domain project and not the service project.
4. **Given** the app project, **When** its dependencies are inspected, **Then** it references
   no other project in the repository, in particular not the domain project.

---

### User Story 3 - Run the service locally (Priority: P2)

A developer starts the service from its new location and reaches it locally, confirming the
existing service was moved without losing its configuration.

**Why this priority**: the service already exists as a starter; moving it must not break it,
but nothing depends on its behaviour yet.

**Independent Test**: start the service with the documented command and request its root
address; it responds successfully over HTTPS.

**Acceptance Scenarios**:

1. **Given** the moved service project, **When** the developer starts it with the documented
   command, **Then** it starts and answers a request on its local HTTPS address.
2. **Given** the move, **When** the developer compares settings, **Then** the existing launch
   and application settings files are preserved in the service project.

---

### User Story 4 - Run the player-facing app locally (Priority: P2)

A developer starts the app from the repository root with one documented command and sees a
placeholder start page over HTTPS.

**Why this priority**: the frontend is needed for every user-visible feature, but a working
skeleton is enough for now; UI design is decided separately.

**Independent Test**: run the documented start command and open the local HTTPS address; a
placeholder page loads without errors. Run the documented production build command; it
succeeds.

**Acceptance Scenarios**:

1. **Given** a fresh clone, **When** the developer runs the documented start command, **Then**
   a placeholder page is served locally over HTTPS without console errors.
2. **Given** the app skeleton, **When** the developer runs the documented production build
   command, **Then** the build succeeds.

### Edge Cases

- The existing `Doelloos/` project folder contains build output (`bin/`, `obj/`): this output
  MUST NOT be committed, and the move MUST NOT leave stale build output in the new location's
  version history.
- The project file was renamed from `PijltjeWerpen` to `Doelloos` before this feature: the
  service project's name and default namespace MUST consistently use `Doelloos.Api`, with no
  leftover references to the old names.
- Editor and OS clutter (`.DS_Store`, `.idea/`) currently appears as untracked files: it MUST
  be ignored by version control rather than committed.
- The app's build and publish output MUST be ignored by version control.
- A developer opens the repository in an IDE: the solution file at the root MUST show all
  four projects grouped under `src` and `tests`.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The repository MUST contain the top-level folders `src/` and `tests/`,
  plus project-wide files (solution file, ignore rules, readme, docs) at the root.
- **FR-002**: `src/Doelloos.Domain/` MUST contain a domain library project that depends on no
  other project in the repository and on no web-hosting, persistence or frontend packages.
- **FR-003**: `src/Doelloos.Api/` MUST contain the service project, created by moving and
  renaming the existing `Doelloos/` project; its existing settings files MUST be preserved.
- **FR-004**: The service project MUST reference the domain project.
- **FR-005**: `tests/Doelloos.Domain.Tests/` MUST contain a unit test project that references
  the domain project and contains at least one passing placeholder test.
- **FR-006**: A single solution file at the repository root MUST include the domain, service,
  app and test projects, so one build command and one test command at the root cover all of
  them.
- **FR-007**: `src/Doelloos.Web/` MUST contain a player-facing app skeleton that can be started
  locally over HTTPS and built for production with documented commands, and shows a
  placeholder page.
- **FR-008**: The app skeleton MUST NOT contain game logic or score calculation, and MUST NOT
  hardcode user-facing text beyond the placeholder needed to prove it runs (full translation
  setup is a later feature).
- **FR-009**: Version-control ignore rules at the root MUST exclude build and publish output, local secrets files, and editor/OS clutter.
- **FR-010**: The old top-level `Doelloos/` folder MUST no longer exist after the move.
- **FR-011**: A root readme MUST document prerequisites and the commands to build, test and run
  the service and the app.
- **FR-012**: The structural choice MUST be recorded as an Architecture Decision Record in
  `docs/adr/` (constitution Principle V).
- **FR-013**: All projects in the solution MUST target the same runtime version and use
  consistent shared build settings (nullable checking and implicit usings, as the existing
  project does).
- **FR-014**: The app project MUST NOT reference the domain project; it reaches game logic
  only through the service (constitution Principle I).

### Key Entities

- **Domain project**: holds all game rules; depends on nothing else in the repository.
- **Service project**: exposes game rules to the app; depends on the domain project.
- **Domain test project**: proves the game rules; depends on the domain project.
- **App skeleton**: the player-facing app; talks only to the service, never to the domain
  directly.
- **Solution file**: groups all four projects for building and testing together.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A developer with only the documented prerequisites goes from fresh clone to a
  successful backend build and passing test run in under 10 minutes, using at most 2 commands
  at the repository root.
- **SC-002**: A developer goes from fresh clone to the app placeholder page in a browser in
  under 10 minutes, using only the commands documented in the readme.
- **SC-003**: The domain project has 0 dependencies on other repository projects or on
  web-hosting, persistence or frontend packages.
- **SC-004**: 100% of the existing service settings files are present in the new service
  location, and 0 references to the old project names remain in the repository's code.
- **SC-005**: After build, test, run and app publish runs, the version-control status shows 0
  new untracked generated files.

## Assumptions

- Concrete tooling choices (app build tool, component library, API style, frontend test
  runner, code generation of shared types) are decided in the plan, within the constitution's
  Technical Constraints; this spec only fixes the layout and what must work.
- The existing `Doelloos/` web project is the starting point for `Doelloos.Api`; it is moved,
  not recreated, so its history and settings are kept.
- The runtime version already chosen in the existing project (the current LTS) is kept for all
  backend projects.
- The app skeleton is a minimal starter only. Installability as a PWA, the bilingual
  translation setup, accessibility checks and any UI design are out of scope and handled in
  later features; nothing in the skeleton may block them.
- Persistence (database, migrations), authentication, CI pipelines, containerisation and
  deployment are out of scope for this feature.
- No game rules are implemented; the domain project and its tests contain placeholders only.
- No test project for the service or the app is created yet; one is added when the first
  behaviour there needs testing (Principle V, YAGNI).
- Developers use macOS, Windows or Linux with the .NET SDK installed; no JavaScript runtime is
  needed. The readme names the exact prerequisite version.
- The app is a Blazor WebAssembly app (constitution v1.1.0, amended 2026-12-18). It replaces
  the React app in `web/` from the original request.

## Context
De API heeft maar een paar endpoints en het is een leerproject.

## Decision
- Minimal APIs in plaats van controllers
- MapGroup per feature, zodra er meer dan 1 endpoint is
- De ingebouwde validatie (AddValidation()) bij het eerste endpoint dat input krijgt

## Consequences
- Minder boilerplate
- Zonder vaste afspraken kan Program.cs uitgroeien tot 1 groot bestand. Daarom komt MapGroup er per feature.
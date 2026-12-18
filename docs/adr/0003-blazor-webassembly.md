# 0003. Blazor WebAssembly

- **Status**: Accepted
- **Date**: 2026-12-18

## Context
- Het plan was React met Typescript 
- Ik wil Blazor leren
- De constitutie is hiervoor aangepast naar v1.1.0

## Decision
Blazor WebAssembly standalone in src/Doelloos.Web, alleen bereikbaar via HTTPS

## Alternatieven die ik overwoog en waarom niet:
- React: twee talen en Node.js als extra vereiste
- Een Blazor Web App met server-rendering: frontend en API raken vermengd

## Consequences
- Plus: 1 taal, 1 build en geen Node.js meer
- Min: de eerste keer laden is trager en er zijn minder kant-en-klare onderdelen
- Regel: Web refereert nooit naar Domain. Types worden later gedeeld via een apart contracts-project
# 0001. Repository structure

- **Status**: Accepted
- **Date**: 2026-12-18

## Context
- Er was 1 project, Doelloos/
- De constitutie eist dat de spelregels geïsoleerd zijn (principe I)

## Decision
- De indeling: src/ met Domain, Api en Web en tests/
- 1 Doelloos.slnx en 1 Directory.Build.props
- De afhankelijkheden: Api en tests -> Domain. Domain hangt van niets af en Web hangt van geen enkel project af.

## Consequences
- De regel wordt automatisch bewaakt door een test, plus de controle met reference list
- PostgreSQL is gekozen, maar wordt pas aangesloten bij de eerste data
- PWA, vertalingen en bUnit komen later

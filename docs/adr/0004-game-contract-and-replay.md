# 0004. Spelcontract en replay

- **Status**: Accepted
- **Date**: 2026-12-28

## Context
- De app moet meerdere spellen ondersteunen: nu 501/301, later Around the World en Cut-throat
- Elk spel heeft andere regels en houdt een andere stand bij (resterende score, doelen, strafpunten)
- Beurten van 3 pijlen, bevestigen, beurtvolgorde, undo, correctie en het einde van een spel zijn voor elk spel hetzelfde
- Undo en correctie moeten werken over een bust, een beurtwissel en een winst heen
- De constitutie vraagt het Strategy-patroon (Principe II): een nieuw spel mag 501/301 niet aanraken

## Decision
- Elk spel implementeert het generieke contract `IGameRules<TState>`: `MinPlayers`, `Start` en `ApplyDart`
- `ApplyDart` kijkt naar één pijl en zegt: verder, bust of winst
- Eén gedeelde klasse `Game<TState>` doet de rest: spelers controleren, beurten, bevestigen, undo, correctie, afsluiten en stopzetten
- Het spel bewaart alleen de gegooide pijlen, per beurt (`_turns`)
- Na elke wijziging rekent `Recalculate` alles opnieuw uit vanaf de start ("replay"): stand, beurt, status en winnaar
- Undo haalt de laatste pijl weg en rekent opnieuw. Correctie vervangt een pijl en rekent opnieuw

## Alternatieven die ik overwoog en waarom niet:
- Een abstracte basisklasse `Game` met een subklasse per spel: de beurtlogica en de regels raken vermengd, en een subklasse kan de basis per ongeluk breken
- Een contract zonder generics, met `object` als stand: overal casten en geen hulp van de compiler
- Een kopie van de stand bewaren vóór elke pijl (memento): meer geheugen, en de stand staat op twee plaatsen
- Een "terugdraai"-methode per regel: elk spel moet dan ook de omgekeerde regels schrijven en testen, en dat gaat makkelijk fout (zeker bij Cut-throat)

## Consequences
- Plus: een nieuw spel is één regelsklasse en een stand. Bewezen met het testspel "first to 100", zonder één wijziging in `Game` of in 501/301
- Plus: undo, correctie en gewoon spelen gebruiken dezelfde code, dus ze kunnen elkaar nooit tegenspreken. De SC-003-test bewijst dit
- Plus: de lijst pijlen is precies wat er later bewaard moet worden ("elke pijl", spec 002)
- Min: bij elke pijl wordt het hele spel opnieuw uitgerekend. Een spel heeft hooguit een paar honderd pijlen, dus dat merk je niet
- Min: de regels zien alleen de stand, geen beurten. Een spel dat iets per beurt moet onthouden, moet dat in zijn eigen stand bijhouden
- Regel: een regelsklasse gaat alleen vooruit. Terugzetten bij een bust en undo doet altijd `Game`

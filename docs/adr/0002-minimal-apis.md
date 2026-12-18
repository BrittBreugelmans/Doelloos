# 0002. Minimal APIs

- **Status**: Accepted
- **Date**: 2026-12-18

## Context
De API heeft maar een paar endpoints en het is een leerproject.

## Decision
- Minimal APIs in plaats van controllers
- MapGroup per feature, zodra er meer dan 1 endpoint is
- De ingebouwde validatie (AddValidation()) bij het eerste endpoint dat input krijgt

## Consequences
- Minder boilerplate
- Zonder vaste afspraken kan Program.cs uitgroeien tot 1 groot bestand. Daarom komt MapGroup er per feature.



# 0002. Minimal APIs

- **Status**: Accepted
- **Date**: 2026-12-18

## Context

ASP.NET Core offers two ways to build an API: Controllers and Minimal APIs. Doelloos  
will                                                                                  
have a small number of endpoints, and it is also a learning project.   

## Decision

- We use Minimal APIs instead of Controllers.
- Once there is more than one endpoint, endpoints are grouped per feature with        
  `MapGroup`                                                                            
  in their own static class.
- The first endpoint that accepts input enables the built-in validation               
  (`AddValidation()`).

## Consequences

- Less boilerplate: an endpoint is one method, without a controller class.
- Without agreements, `Program.cs` can grow into one large file. Grouping per feature
  with                                                                                  
  `MapGroup` prevents that.
- Controllers remain possible later, but mixing both styles is avoided.                                                                                                
                                                                              
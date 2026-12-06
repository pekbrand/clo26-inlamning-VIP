# Peer review

**Reviewed by:** Martin
**Approved by:** VIP (2026-12-06)
**Granskad grupp:** VIP

## Styrkor (tre, med exempel från koden)

1. Alla matchregler finns i `MatchValidator` och körs via `MatchService` innan något sparas.
2. Observer-mönstret i `SquadLimitService` är motiverat: en ny reaktion på truppvarningen blir en ny klass.
3. `PageBase.TryRun` visar fel som meddelanden på svenska, så sidorna kraschar inte.

## Förbättringsförslag (tre, med konkret förslag)

1. Byt plats på rad 32 och 33 i `MatchList.razor`, så att datum och resultat hamnar i rätt kolumn (P5).
2. Visa meddelandet i `Standings.razor` när inget lag har spelat, med `rows.All(r => r.Played == 0)` (P6).
3. Jämför positionsnamn med `StringComparison.OrdinalIgnoreCase` i `PositionService.Add`, som i `TeamService` (P7).

## Beslut

- [ ] Godkänd
- [x] Ändring begärd (punktlista ovan)
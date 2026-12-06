# Peer review-logg

> Den här filen ligger i **gruppens** repo och uppdateras under hela testningen och granskningen.
> Allt som krånglar ska in här, även det som verkar litet: glitchar, quirks, buggar, verktygsproblem och allt som tog tid att lösa.
> Den som hittar något skriver in det. Den som fixar det skriver in hur det lösts. Ingen fix är klar förrän den står här.

---

## Granskning

| Fält | Värde |
|------|-------|
| Granskad grupp (ni) | VIP |
| Granskare (grupp, personer) | Hells Kitchen, Raman Tajerian, Martin Bäcklund |
| Datum för granskningen |2026-12-06 |
| Granskaren har bjudits in som medarbetare (ja/nej) |ja|
| Granskningen klar och godkänd av den granskade gruppen (ja/nej, datum) | |

**Regel:** en annan grupp måste granska det slutliga resultatet. Två grupper får inte granska varandra.

---

## Ärenden

Ett ärende per problem. Ett nytt ärende för varje nytt problem. Numrera i ordning: `P1`, `P2`, `P3` och så vidare.

| ID | Datum | Typ | Vem hittade | Vad hände (steg för steg) | Förväntat | Status | Hur löstes det                                                                                                                                                                                                                                       |
|----|-------|-----|-------------|---------------------------|-----------|--------|------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| P1 | 2026-12-03 | bugg | David | Story 3: Truppgränser → sätt en egen gräns för ett lag och en säsong → sidan visar "Inte implementerat ännu" | Gränsen sparas och används för varningen | löst   | `SetLimit` i `SquadLimitService` sparar nu gränsen i databasen (collection `squadLimits`), med kontroll av lag, säsong och antal. Fixat av Anton i 4b02856 (PR #25).                                                                                 |
| P2 | 2026-12-03 | bugg | David | Story 6b: Registrera match → välj Ummis IF som både hemmalag och bortalag → Spara → matchen sparas | Felmeddelande, ingen match sparas | löst   | Regeln finns i `MatchValidator` och körs via `MatchService.Register` från registreringssidan. Fixat av Philip i 2175331 (PR #23).                                                                                                                    |
| P3 | 2026-12-03 | quirk | David | Lag → lägg till spelare utan att fylla i födelsedatum → födelsedatum sparas som 0001-01-01 | Tomt datum sparas som "inget datum", eller ger ett meddelande | löst   | Orsak: `BirthDate` var `DateOnly` utan null, så ett tomt fält blev standardvärdet 0001-01-01. Ändrat till `DateOnly?` i `Models/Player.cs` (commit 4a99f94). Verifierat av David: ny spelare utan födelsedatum sparas med `BirthDate: null` i Atlas. |
| P4 | 2026-12-03 | krångel | David | Efter PR #13 startade appen inte: "DB_CONNECTION saknas" | Appen startar | löst   | Connectionstringen flyttades från `atlas-credentials.env` till user-secrets: `dotnet user-secrets set "DB_CONNECTION" "..." --project Sportstatistik-Blazor`.                                                                                        |
| P5 | 2026-12-06 | bugg | Martin | Matcher → kolumnerna "Datum" och "Resultat" visar varandras innehåll | Datum under Datum, resultat under Resultat | löst   | Rubrikerna "Datum" och "Resultat" i `MatchList.razor` bytte plats så att de matchar kolumnerna. Fixat av Philip i 55e65ea.                                                                                                                           |
| P6 | 2026-12-06 | bugg | Martin | Tabell → välj en säsong utan matcher, t.ex. 2010 → tabellen visar alla lag med nollor | Texten "Inga matcher är spelade den här säsongen" | löst   | Vilkoret ändrades då den aldrig var sann innan. Nu visar appen inte längre 0 på alla lag utan visar att "inga matcher är spelade för denna säsong"                                                                                                    |
| P7 | 2026-12-06 | quirk | Martin | Positioner → lägg till "back" när "Back" redan finns → den sparas | Felmeddelande att positionen redan finns, som för lagnamn | löst   | jämför nu positionsnamn utan att skilja på stora och små bokstäver, på samma sätt som TeamService.                                                                                                                                                   |


Testade utan anmärkning (2026-12-03, David): Story 1 (registrera match, tabellen visar rätt poäng och målskillnad), Story 2 (match 31/12 räknas i 2026, inte 2027), Story 3 (varningen vid 80 % visas med demogränsen 20, och samma varning visas inte igen; att sätta en egen gräns fungerar inte, se P1), Story 4 (två spelare flyttas till Övrigt när Libero tas bort), Story 5 (svar Nej lämnar matchen kvar), Story 6a ("abc" som mål ger felmeddelande, ingen match sparas).

**Typer:**
- **Glitch:** något som bara händer ibland.
- **Quirk:** något som fungerar men oväntat, eller som inte borde vara så.
- **Bugg:** något som är fel enligt kraven.
- **Krångel:** verktyg, installation, inloggning, Git, databas, miljö. Även sådant som inte är kodens fel men tog tid.

---

## Detaljer per ärende

Kopiera blocket nedan för varje ärende. Fyll i så mycket som ni kan. Ett kort svar är bättre än ingen logg.

### P1: rubrik

- **Typ:**
- **Hittad av:**
- **Datum:**
- **Steg för att återskapa:**
- **Förväntat:**
- **Faktiskt:**
- **Fel-meddelande (om något):**
- **Orsak (om ni vet den):**
- **Åtgärd:** vad ni ändrade, och i vilken commit (hash eller länk).
- **Verifierad av:** vem som kontrollerade att det fungerar, och hur.
- **Status:** öppen / löst / accepterat (och varför, om accepterat).

---

## Sammanfattning

- Antal ärenden totalt:
- Antal lösta:
- Antal accepterade (kvar, med motivering):
- Vad tog längst tid, och vad skulle ni göra annorlunda nästa gång:

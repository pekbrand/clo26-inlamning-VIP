# Gruppen

> Fyll i det här innan ni börjar koda. Läraren använder filen för att veta vem som gjort vad.

## Grupp

- **Gruppnamn:** VIP
- **Projekt:** Sportstatistik BLAZOR
- **Databas:** MongoDB, kul att testa något nytt, också bra att servern ligger online.
- **Databastyp i Inlämning 1 (fil eller server, för varje person):** (måste skilja sig från er databastyp nu)
Philip - Sqlite fildatabas
David - Sqlite fildatabas
Anton - Sqlite fildatabas
Max - Sqlite fildatabas
- **Gränssnitt:** Blazor

## Medlemmar

| Namn | Roll i gruppen | Ansvar i koden (vilka klasser/delar) |
| ---- | -------------- | ------------------------------------ |
| David   |kodare          | klasser                           |
| Max     |kodare          | Respetory                         |
| Philip  |Projektledare   | databas                           |
| Anton   |kodare          | services                          |
## Vem gjorde vad

Skriv in varje persons git-namn exakt som det står i `git config user.name`. Skriv ingen e-postadress här. Läraren använder tabellen mot git-historiken. Beskriv ansvaret konkret: vilka klasser, menyer, tester eller dokument.

| Namn | Git-namn (`user.name`) | Ansvar i koden | Ansvar i dokument (README, GRANSKNINGSNOTIS, log) |
|------|------------------------|----------------|-------------------------------------------|
|Philip|Pekbrand          |databas      | Ai-Deklaration (gruppm.md och README.md) |
|David |david, David Billfeldt    | Skrev modellklasserna `Team`, `Player`, `Match`, `Position`, `SquadLimit` och `StandingRow` och bytte alla id till `ObjectId`. Lade till datum och anteckning i `Match` och i `MatchCreate.razor`. Byggde `PositionService` med positioner i databasen (`GetAll`, `Add`, `Delete` och `IsProtected` för Övrigt) och positionsmetoderna i repository-klasserna. Samlade kontrollen av lagnamn i `TeamService.cs` och tog bort den dubblerade kontrollen i repository-klasserna. Tog bort `BirthDate`, `WeightKg` och `HeightCm` ur `Player` och `TeamDetails.razor`, och död kod i `InputParser`. | Testade och dokumenterade ärenden i `peer_review_log.md`. Skrev `GRANSKNINGSNOTIS.md` om dubblettkontrollen, samt upplägg, gränssnittsplan, startinstruktioner och fältmotiveringar i `README.md`. |
|Anton |Abjorq, Anton Björquist            |services     | Ansvar Dokumentindelning / Ansvarsområde (README.md och GRUPP.md) |
| Max | Max Svensson; Max | Skrev om kärnlogiken i `StandingsService` för att hämta lag och matcher, skapa tabellrader, räkna matchstatistik och poäng samt sortera tabellen. Ändrade `Standings.razor` så att sidan visar ett meddelande när säsongen saknar spelade matcher. Skapade `PlayerCountService` och `IPlayerCountService`, registrerade tjänsten i `Program.cs` och kopplade in den i `TeamList.razor` och `SquadLimits.razor` i stället för att räkna spelare direkt där. I `SquadLimitService` implementerade jag först `CheckSquadLimit` för varningar vid 80 % och 100 % av truppgränsen. Sedan ändrade jag kontrollen till att jämföra spelarantalet före och efter. Jag uppdaterade `ISquadLimitService` och `TeamDetails.razor` så att antalen skickas till kontrollen. Ändrade dubblettkontrollen i `PositionService` så att den inte skiljer på stora och små bokstäver. Uppdaterade `ResultFormatter` för resultat och målskillnad samt lade till matchdatum i seed-datan i `InMemoryLeagueRepository`. | Dokumenterade designmönster och refactoring i `README.md`. Uppdaterade `peer_review_log.md` med lösningarna för tabellen utan matcher och dubblettkontrollen av positioner. Kryssade i refactoring-loggen i `GATES.md`. |

## Kanban

- **Verktyg:** (Trello eller GitHub Projects) Trello
- **Länk:**  https://trello.com/b/mFygbedl/sportstatistik-blazor-grupparbete
- **Inbjudan till `marcusjobb` bekräftad:** [x] ja

## Gruppregler

Skriv minst fem regler som ni faktiskt kommer att följa.

1. Hur ofta ni syncar (datum/tid): 
vid varje klar upp uppgift så psuhar vi mot våran egna branch
2. Hur ni gör branch och merge (till exempel en branch per uppgift, och ingen push direkt på `main` utan att den andra läst):

Vi kommer försöka göra branches för varje uppgift men vi har sagt att det är okej att göra flera uppgifter i en branch, Viktigt att se till med bra namn givning så att det är lätt för dem andra i projektat att se förändringarna som gjorts.

3. Hur ni fördelar uppgifter (kanban, och en uppgift per person i taget):
ett kort i taget på trello, samt kort avstämmning varje lektionsfridag kl 12

4. Hur ni hanterar oenighet i kod (vem avgör, och vad gäller om ni inte blir överens):

Om vi inte kommer överns så lyfter vi det på avstämmnignsmöterna!

5. Hur ni använder AI tillsammans (vad som får genereras, och hur ni granskar det):

Man  får ta det ansvaret själv, men varje gruppmedlem får ta ansvar för att kunna förklara koden för gruppen och i inlämmningen.

## Kanban-status vid inlämning

- Antal kort i Done: 26
- Antal kort kvar i Backlog: 0 

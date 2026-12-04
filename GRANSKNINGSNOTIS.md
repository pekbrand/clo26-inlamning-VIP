# Granskningsnotis (F4)

**Grupp:** VIP
**Datum:** 2026-12-04

---

Välj ett område i er egen kod som ni tycker är svagt. Skriv om det här, och länka från README.

## Vilket område?

*Vilken fil, klass eller metod? Visa med en kort kodrad eller sökväg.*

> Kontrollen att två lag inte får heta samma sak, i `AddTeam` finns i både `Services/MongoLeagueRepository.cs` och `Services/InMemoryLeagueRepository.cs`:
>
> ```csharp
> throw new ArgumentException($"Det finns redan ett lag som heter {team.Name}.");
> ```

## Vad är svagt?

*Vilken princip från kursen bryts? (SRP, DRY, KISS, namngivning, koppling, felhantering, eller något annat.)*

> **DRY:** samma regel och samma felmeddelande finns på två ställen. Ändrar vi regeln, till exempel så att "ummis if" och "Ummis IF" räknas som samma lag, måste vi komma ihåg att ändra i båda filerna.
>
> **SRP:** regeln är en affärsregel, men den ligger i repositoryt, som egentligen bara ska spara och hämta data. För positioner ligger samma sorts regel i `PositionService`, så koden är inte konsekvent.

## Vad skulle behöva ändras?

*Konkret. Vad skulle ni göra, och i vilken ordning?*

> 1. Skapa en `TeamService` med en metod `Add(string name)` som kontrollerar tomt namn och dubbletter, på samma sätt som `PositionService.Add`.
> 2. Ta bort kontrollen ur båda repository-klasserna, så att `AddTeam` bara sparar.
> 3. Låt sidan `TeamList.razor` anropa `TeamService` i stället för repositoryt direkt.

## Varför har ni inte ändrat det än?

*Tidsbrist, risk för att bryta något, eller något annat? Eller: varför ändrade ni det ändå? Om ni redan har ändrat, beskriv hur.*

> Vi valde att ändra det innan inlämningen, eftersom uppgiften kräver att samma regel bara finns på ett ställe (DRY). Vi skapade `ITeamService` och `TeamService`, där kontrollerna för tomt namn och dubbletter nu finns. Kontrollen togs bort ur både `MongoLeagueRepository` och `InMemoryLeagueRepository`, så att de bara sparar, och sidan `TeamList.razor` anropar `TeamService.Add` i stället för repositoryt. Vi passade också på att jämföra namnen utan hänsyn till stora och små bokstäver. Ändringen gjordes i PR #29.

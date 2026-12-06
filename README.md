# Inlämning 2: Grupparbete

> Projektnamn: Sportstatistik Blazor

---

## Börja här

Det här repot innehåller tolv projektmallar: fyra projekt (Hushållsbudget, Träningsbok, Sportstatistik, Recept) i tre gränssnitt (konsol, MVC, Blazor). Ni använder **en**.

1. **Forka repot.** Klicka på **Fork** uppe till höger på repots GitHub-sida, och välj ert eget konto. **Reponamnet måste innehålla gruppens namn** (samma som i `GRUPP.md`), till exempel `grupp-kodkrigarna-clo26-inlamning-2-start`. Ändra namnet i fork-dialogen eller under **Settings** innan ni klonar.
2. **Klona er fork** (inte originalrepot): `git clone https://github.com/<ert-användarnamn>/<repo-namn>.git`. Välj sedan ett projekt och ett gränssnitt, och radera de elva andra mapparna och deras rader i `Projekt.slnx`. Kör `dotnet build Projekt.slnx`. Finns det kvar rader för borttagna mappar går bygget sönder. Committa och pusha ändringarna till **er fork**.
3. **Bjud in dina gruppkollegor och `marcusjobb`** som medarbetare: **Settings → Collaborators → Add people**.
4. **Sätt upp en kanban** i Trello eller GitHub Projects. Bjud in `marcusjobb` så att läraren ser den.
5. **Fyll i `GRUPP.md`**: gruppnamn, medlemmar, valt projekt, valt databas, kanban-länk och era gruppregler.
6. **Bygg och kör:** `dotnet build`, sedan `dotnet run --project <ert projekt>`.
7. **Kontrollera innan inlämning:** gå igenom [GATES.md](GATES.md) och kör [KODKONTROLL_PROMPT.md](KODKONTROLL_PROMPT.md) mot er kod.
8. **Lämna in:** ladda ner zippen från er fork (**Code → Download ZIP**, på branchen `main`), och lämna in den på Classroom. En zip per grupp, och filen heter som er fork, till exempel `grupp-kodkrigarna-clo26-inlamning-2-start.zip`.

**Reflektionen** skriver ni var för sig, i en egen fil som heter `<förnamn>-reflektion.md` (till exempel `marcus-reflektion.md`), och lämnar in den privat på Classroom. Namn, grupp och projekt står överst i filen. Den ligger inte i repot.

**AI-stöd.** Kodkontrollen är en prompt som ni kör mot er egen kod: [KODKONTROLL_PROMPT.md](KODKONTROLL_PROMPT.md). Att köra den räknas som AI-stöd, och ska deklareras i README:n.

**Testning och granskning** loggas i `peer_review_log.md`. Allt som krånglar, glitchar eller buggar loggas där, med hur det lösts.

**README:n skriver ni själva.** Mallen är ett skelett. AI får användas, men det ska deklareras. Att köra kodkontrollen räknas också som AI-stöd.

**Anpassa README:n till er presentation av projektet.** Skriv om den så att den beskriver ert projekt och era val, och inte står samma sak som mallen. Ta bort alla hakparenteser, instruktionstexter och kommentarer som bara hör till mallen.

**Git:** gör varje commit med er egen identitet (`git config user.name` och `user.email`). Använd gärna GitHubs noreply-adress som e-post, så att er privata adress inte syns. Skriv inte om historiken (inga force-push eller squash på `main`). Läraren läser bidrag ur git-historiken.

**Er fork kan vara publik.** Lägg aldrig hemligheter eller personuppgifter i repot.

Koden ska följa Clean Code, DRY, SRP och SoC. Namn på klasser, metoder, variabler och tabeller är på engelska, men utskrifter och kommentarer är på svenska. Ingen connectionstring i koden. Minst tre commits.

---

## Så kör du projektet

Programmet är en Blazor-webbapp som sparar allt i **MongoDB**. Du behöver ingen tillgång till vår databas: programmet fungerar mot vilken MongoDB som helst, och bygger och fyller databasen själv första gången det startar.

### Det här behöver du

- **.NET 10 SDK** (`dotnet --version` ska visa 10.x)
- **Mongodb Atlas** se till att lägga till din IP:adress

## Så kör du

1. Gör en `dotnet user-secrets init` och sätt `DB_CONNECTION` (se nedan).
2. Kör: `dotnet run --project Sportstatistik-Blazor`

Vid första start skapar programmet databasen och seedar den, om den är tom.

## Connectionstring (user-secrets)

Connectionstringen sparas i en secrets-fil på er dator. Den ligger aldrig i koden eller i repot.

```bash
dotnet user-secrets init --project Sportstatistik-Blazor
dotnet user-secrets set "DB_CONNECTION" "<er connectionstring>" --project Sportstatistik-Blazor
```

Kontrollera med `dotnet user-secrets list --project Sportstatistik-Blazor`. Kommandot visar värdet, så dela inte skärmbilden.

---

```bash
dotnet run --project Sportstatistik-Blazor
```

Öppna sedan adressen som skrivs ut i terminalen, till exempel `http://localhost:5201`.

### Vad händer vid första start?

- Programmet skapar databasen `sportstatistik` och dess collections.
- Om databasen är tom läggs exempeldata in: fyra lag, deras spelare och sex matcher.
- Standardpositionerna (Målvakt, Back, Mittfält, Forward, Övrigt) läggs in första gången sidan **Positioner** öppnas.
- **Truppgränser** läggs inte in automatiskt. Sätt en gräns på sidan **Truppgränser** för att se varningen vid 80 % och 100 %.
- **Notera att man måste sätta gränsen en högre än vad laget redan har spelare för att regen skall fungera korrekt! **

### Om något går fel

- **"DB_CONNECTION saknas"**: steg 2 är inte gjort, eller kördes från fel mapp.
- **Programmet hänger eller får timeout vid start**: Säkerställ att din ip:adress har tillgång till mongodb atlas annars timar appen ut.

---

## Upplägg

- **Gränssnitt:** Blazor, en webbapp som körs i webbläsaren.
- **Databas:** MongoDB, i en gemensam molndatabas på MongoDB Atlas. Connectionstringen läses från user-secrets (DB_CONNECTION).
- **App:** Sportstatistik för S/K Ummis AB:s korpserie i fotboll. Man registrerar lag, spelare och matcher, ser seriens tabell per säsong och får en varning när ett lag närmar sig truppgränsen.

### Gränssnittsplan

```mermaid
flowchart TD
Hem["Hem /"]

    Hem --> Lag["Lag /teams<br/>se alla lag, lägg till lag"]
    Lag --> EttLag["Ett lag /teams/id<br/>se spelare, lägg till spelare"]

    Hem --> Matcher["Matcher /matches<br/>se matcher, ta bort match (j/n)"]
    Matcher --> Registrera["Registrera match /matches/create<br/>lag, mål, datum, anteckning"]

    Hem --> Tabell["Tabell /standings<br/>välj säsong"]
    Hem --> Positioner["Positioner /positions<br/>lägg till egen, ta bort (inte Övrigt)"]
    Hem --> Trupp["Truppgränser /squadlimits<br/>max antal spelare per lag och säsong"]

    Registrera -. "uppdaterar" .-> Tabell
    EttLag -. "varning vid 80 % och 100 %" .-> Trupp
    Positioner -. "spelare flyttas till Övrigt" .-> EttLag
```

## UML-klassdiagram

```mermaid
classDiagram
    direction TB

    class Team {
        +ObjectId Id
        +string Name
    }

    class Player {
        +ObjectId Id
        +ObjectId TeamId
        +string Position
        +string FirstName
        +string LastName
        +DateOnly? BirthDate
        +int WeightKg
        +int HeightCm
    }

    class Position {
        +ObjectId Id
        +string Name
        +bool IsProtected
    }

    class Match {
        +ObjectId Id
        +ObjectId HomeTeamId
        +ObjectId AwayTeamId
        +int HomeGoals
        +int AwayGoals
        +DateTime Date
        +string Note
    }

    class SquadLimit {
        +ObjectId Id
        +ObjectId TeamId
        +int Season
        +int MaxPlayers
    }

    class StandingRow {
        +ObjectId TeamId
        +string TeamName
        +int Played
        +int Won
        +int Drawn
        +int Lost
        +int GoalsFor
        +int GoalsAgainst
        +int GoalDifference
        +int Points
    }

    Team "1" -- "0..*" Player : har spelare
    Team "1" -- "0..*" Match : hemmalag
    Team "1" -- "0..*" Match : bortalag
    Team "1" -- "0..*" SquadLimit : truppgränser
    Team "1" -- "0..*" StandingRow : tabellrader över säsonger
    Player ..> Position : positionens namn
    StandingRow ..> Match : beräknas från
```

Varje ruta visar en klass och dess egenskaper. Linjerna visar hur modellerna hör ihop. `1` betyder exakt ett och `0..*` betyder noll eller flera. En match har ett hemmalag och ett bortalag, så `Match` har två relationer till `Team`.

Spelare, matcher och truppgränser refererar till lag via lagets ID. Spelarens position lagras som namn, och matchens anteckning är valfri. `SquadLimit` beskriver gränsen för ett lag under en säsong. `StandingRow` räknas fram från matcherna för den valda säsongen och sparas inte i databasen.

## Refactoring-logg


### 1. Förenklad tabellsortering

**Problem.** `StandingsService` jämförde tabellrader i två nästlade loopar och upprepade samma platsbyte i flera grenar.

**Före.** Det här platsbytet återkom i flera grenar:

```csharp
StandingRow temp = standings[currentIndex];
standings[currentIndex] = standings[comparisonIndex];
standings[comparisonIndex] = temp;
```

**Efter.** En LINQ-kedja uttrycker hela sorteringsordningen:

```csharp
return standings
    .OrderByDescending(row => row.Points)
    .ThenByDescending(row => row.GoalDifference)
    .ThenByDescending(row => row.GoalsFor)
    .ThenBy(row => row.TeamName, StringComparer.CurrentCultureIgnoreCase)
    .ToList();
```

**Varför blev det bättre?** Varje sorteringsnyckel anges en gång och LINQ hanterar platsbytena. Ordningen är densamma som tidigare och går att läsa direkt i kedjan.

### 2. Samlad validering vid matchregistrering

**Problem.** Både `MatchCreate.razor` och `MatchValidator.cs` kontrollerade att lagen fanns och att målantalet låg mellan 0 och 99. Om en regel ändrades behövde båda ställena uppdateras.

**Före.** Formuläret tolkade texten och kontrollerade samtidigt det tillåtna intervallet:

```csharp
if (InputParser.TryParseInt(homeGoalsText, 0, 99, out int homeGoals))
{
    match.HomeGoals = homeGoals;
}
```

**Efter.** Formuläret kontrollerar att texten kan läsas som ett heltal:

```csharp
if (!int.TryParse(homeGoalsText, out var homeGoals))
    validationErrors.Add("Skriv ett heltal för hemmalagets mål.");
```

När formuläret har tolkats skickar sidan matchen till tjänsten:

```csharp
if (TryRun(() => MatchService.Register(match)))
{
    Navigation.NavigateTo("matches");
}
```

**Varför blev det bättre?** Formuläret hanterar inmatning som `abc`, medan `MatchValidator` hanterar matchregler, till exempel att `100` mål är för mycket och att ett lag inte får möta sig självt. `MatchService` kör reglerna före sparning.

### 3. Samlad spelaravräkning

**Problem.** `TeamList.razor` och `SquadLimits.razor` hämtade båda spelarna för varje lag och räknade dem var för sig. Om sättet att räkna ändras behöver båda sidorna uppdateras.

**Före.** Båda sidorna räknade själva:

```csharp
TryGet(() => Repository.GetPlayers(t.Id).Count, 0)
```

**Efter.** Båda sidorna använder nu samma tjänst:

```csharp
TryGet(() => PlayerCountService.GetPlayerCount(t.Id), 0)
```

Tjänsten räknar spelarna på ett gemensamt ställe:

```csharp
return repository.GetPlayers(teamId).Count;
```

**Varför blev det bättre?** Samma spelaravräkning finns inte längre duplicerad på två sidor. Om logiken för spelarantal behöver ändras kan den ändras i `PlayerCountService`. Projektet bygger utan fel.

Minst tre förbättringar i er egen kod, före och efter:




 


## Fält och data

Gå igenom varje fält i datamodellen. Behåll de fält programmet behöver och ta bort resten, både ur koden och ur databasen. Motivera varje fält, oavsett om ni behåller eller tar bort det.

| Entitet | Fält | Behålls / tas bort | Motivering |
|---------|------|--------------------|------------|
| Match| Id| Behålls| Unik nyckel i MongoDB (_id). Behövs för att kunna ta bort en specifik match.|
| Match  | HomeTeamId  | Behålls| Kopplar matchen till hemmalaget.|
| Match | AwayTeamId | Behålls| Kopplar matchen till bortalaget. Gör det möjligt att kontrollera att ett lag inte möter sig självt.|
| Match | HomeGoals  | Behålls| Krävs för resultat och tabell. |
| Match  | AwayGoals  | Behålls| Krävs för resultat och tabell.                              |
| Match| Date      | Behålls| Krav i beställningen. Avgör vilken säsong matchen hör till (önskemål 2). |
| Match    | Note| Behålls| Valfri anteckning, krav i beställningen|
| Player| Id    | Behålls| Unik nyckel i MongoDB (_id).                                       |
| Player| TeamId    | Behålls| Kopplar spelaren till sitt lag. Behövs för att räkna spelare mot truppgränsen.|
| Player| Position | Behålls| Krav i beställningen ( en spelare har en position). Sparas som positionens namn, flyttas till "Övrigt" om positionen tas bort (önskemål 3).|
| Player| FirstName  | Behålls| Krav i beställningen (en spelare har ett namn, räcker med förnamn).|
| Player| LastName| Behålls| Inget krav men skiljer åt spelare med samma förnamn i listor.                                 |
| Player| BirthDate| Behålls| Inget krav men vanlig spelarinformation i en serie. Inte känslig persondata|
| Player| WeightKg| Behålls| Inget krav. Ganska vanlig information att ha om spelare.|
| Player| HeightCm   | Behålls| Inget krav men vanlig spelarinformation. Fylls i när en spelare läggs till.                                     |
| Player| HairColor  | Tas bort| Används inte av någon funktion i beställningen. Data som inte behövs ska inte sparas (dataminimering, GDPR).                              |
| Player| Religion    | Tas bort| Används inte av någon funktion. Dessutom känslig persondata enligt GDPR, som inte får sparas utan tungt vägande skäl.   |
| Position | Id | Behålls | Unik nyckel i MongoDB (_id). |
| Position | Name | Behålls | Positionens namn, t.ex. "Målvakt". Användaren kan lägga till egna (funktion 3). |
| Position | IsProtected | Behålls | Markerar att "Övrigt" aldrig får tas bort (önskemål 3). Regeln kontrolleras i PositionService. |
| SquadLimit | Id | Behålls | Unik nyckel i MongoDB (_id). Utan den kan drivern inte läsa tillbaka dokumentet. |
| SquadLimit | TeamId | Behålls | Vilket lag gränsen gäller (truppgräns per lag, funktion 5). |
| SquadLimit | Season | Behålls | Vilken säsong gränsen gäller (truppgräns per lag och säsong, funktion 5). |
| SquadLimit | MaxPlayers | Behålls | Största antal spelare. Används för varningen vid 80 % och 100 % (funktion 6). |
| StandingRow | TeamId | Behålls | Kopplar tabellraden till laget. StandingRow räknas fram från matcherna och sparas inte i databasen. |
| StandingRow | TeamName | Behålls | Visas i tabellen och är sista sorteringsnyckeln (funktion 7). |
| StandingRow | Played | Behålls | Krav i funktion 4 (spelade matcher). |
| StandingRow | Won | Behålls | Krav i funktion 4 (vinster, ger 3 poäng). |
| StandingRow | Drawn | Behålls | Krav i funktion 4 (oavgjorda, ger 1 poäng). |
| StandingRow | Lost | Behålls | Krav i funktion 4 (förluster, ger 0 poäng). |
| StandingRow | GoalsFor | Behålls | Krav i funktion 4 (gjorda mål). Tredje sorteringsnyckeln (funktion 7). |
| StandingRow | GoalsAgainst | Behålls | Krav i funktion 4 (insläppta mål). |
| StandingRow | GoalDifference | Behålls | Krav i funktion 4. Andra sorteringsnyckeln (funktion 7), visas med tecken (önskemål 1). |
| StandingRow | Points | Behålls | Krav i funktion 4. Första sorteringsnyckeln (funktion 7). |
| Team | Id | Behålls | Unik nyckel i MongoDB (_id). Spelare, matcher och truppgränser pekar på laget via detta id. |
| Team | Name | Behålls | Krav i beställningen (ett lag har ett namn). Visas i listor, matcher och tabellen. |


## Designmönster

| Mönster | Var i koden | Varför |
|---------|-------------|--------|
| Repository | `Sportstatistik-Blazor/Services/ILeagueRepository.cs` och `Sportstatistik-Blazor/Services/MongoLeagueRepository.cs` | Sidorna och tjänsterna använder `ILeagueRepository` för att hämta och spara data i stället för att prata direkt med MongoDB. Själva databasåtkomsten finns i `MongoLeagueRepository`. Det gör det enklare att byta databaslösning utan att behöva ändra sidorna. |
| Observer | `Sportstatistik-Blazor/Services/SquadLimitService.cs`, `Sportstatistik-Blazor/Services/ISquadWarningObserver.cs` och `Sportstatistik-Blazor/Services/SquadWarningLogger.cs` | När ett lag når 80 % eller 100 % av sin truppgräns skapar `SquadLimitService` en varning och meddelar observatörerna. `SquadWarningLogger` skriver varningen i loggen. Fler reaktioner kan läggas till utan att ändra själva tjänsten. |

Mönster vi valde bort: Vi använde inte Factory eller Builder. Observer passade bättre för vårt behov av att meddela om truppvarningar, så vi valde det i stället för att lägga till fler mönster som appen inte behövde.

## Granskning

- Granskningsnotis: [GRANSKNINGSNOTIS.md](GRANSKNINGSNOTIS.md)

## AI-deklaration

AI-stöd ska deklareras. Fyll i tabellen, och skriv vad ni själva granskat och ändrat.

| Verktyg | Vad användes det till | Vilka filer / delar | Vad ändrades efter granskning |
|---------|-----------------------|---------------------|-------------------------------|
| ChatGPT (Codex) | Kodgranskning mot uppgiften och beställningen samt råd om DRY och felhantering. | `MatchCreate.razor`, `MatchValidator.cs` och `MatchService.cs` | Gruppen samlade matchreglerna i `MatchValidator`. Formuläret tolkar inmatningen och `MatchService` kör valideringen före sparning. i samma veva som vi saknade en regel för att man inte skulle kunna möta sig själv hittade vi även ytterligaren en DRY, där vi kollade värden innan vi skickade dem till  `MatchValidator`, vi ändrade då till att bara kolla typen av värde i frontend och sen själva värder i  `MatchValidator` |
| ChatGPT (Codex) | Granskning av Observer och stöd vid manuell testning av truppvarningarna. | `SquadLimitService.cs`, `SquadWarningLogger.cs` och sidorna **Truppgränser** och **Lag** | Vi bekräftade att varningen visas när spelarantalet passerar gränsen. Vi såg också att ingen ny varning visas om laget redan ligger över gränsen. Beteendet lämnades som det var. |
| ChatGPT (Codex) | Byggkontroll och genomgång av dokumentationen inför inlämningen. | `Projekt.slnx`, `README.md`, `GRANSKNINGSNOTIS.md`,  `GRUPP.md` och `GATES.md` | Bygget gick igenom med 0 fel. |


**vi har använta oss av AI till utvecklingen och inte bara til code review etc detta kommer beskrivas mer i reflektion.md som
lämmnas in separat vi google classroom**



## Tekniker
- C# / .NET 10
- Blazor Web App (gränssnittet)
- MongoDB.Driver 3.14.1 (NuGet-paket för att prata med MongoDB)
- MongoDB Atlas (gemensam molndatabas)
- .NET User Secrets (connectionstringen, nyckeln DB_CONNECTION)
- Bootstrap (layout och formulär)
- Mermaid (diagram i README)
- Git, GitHub och Trello (brancher, pull requests och kanban)
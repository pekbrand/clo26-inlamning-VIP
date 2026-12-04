# Inlämning 2: Grupparbete

> Projektnamn: [ändra till ert projektnamn]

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

### Databas

Ni väljer databas själva: SQLite, MySQL, SQL Server, PostgreSQL, MongoDB eller en minnesdatabas. Motivera valet i reflektionen. Läraren kör er kod mot en egen, tom databas, så er kod måste bygga och seeda allt själv.

**A. SQLite (en fil, ingen server).** Enklast att komma igång med:
```bash
dotnet add package Microsoft.EntityFrameworkCore.Sqlite
```
Connectionstringen blir till exempel `Data Source=projekt.db`. Använd en **relativ** sökväg, inte `C:\...`.

**B. MongoDB lokalt med Docker** (kräver Docker Desktop eller Docker Engine):
```bash
docker run -d -p 27017:27017 --name mongo mongo:latest
dotnet add package MongoDB.Driver
```
Connectionstringen blir `mongodb://localhost:27017`.

**C. MongoDB Atlas i molnet** (gratis konto, ingen installation):
1. Skapa ett konto på [mongodb.com/atlas](https://www.mongodb.com/cloud/atlas/register).
2. Skapa ett gratiskluster (M0). Välj närmaste region.
3. Under **Database Access**: skapa en databasanvändare med ett eget lösenord. Spara lösenordet.
4. Under **Network Access**: lägg till er egen IP-adress (**Add Current IP Address**).
5. Under **Database → Connect → Drivers**: kopiera connectionstringen. Den börjar med `mongodb+srv://`. Byt ut `<password>` mot ert lösenord.
6. Installera drivrutinen: `dotnet add package MongoDB.Driver`.

Atlas gränssnitt ändras ibland, så gå efter de rubriker som finns där.

**D. MySQL med Docker:**
```bash
docker run -d --name mysql -e MYSQL_ROOT_PASSWORD=<ert lösenord> -p 3306:3306 mysql:8
dotnet add package Pomelo.EntityFrameworkCore.MySql
```
Connectionstringen blir till exempel `server=localhost;port=3306;user=root;password=<ert lösenord>;database=projekt`.

**E. PostgreSQL med Docker:**
```bash
docker run -d --name postgres -e POSTGRES_PASSWORD=<ert lösenord> -p 5432:5432 postgres:16
dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL
```
Connectionstringen blir till exempel `Host=localhost;Port=5432;Username=postgres;Password=<ert lösenord>;Database=projekt`.

**F. SQL Server med Docker:**
```bash
docker run -d --name sqlserver -e ACCEPT_EULA=Y -e MSSQL_SA_PASSWORD=<ett starkt lösenord> -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
```
Connectionstringen blir till exempel `Server=localhost,1433;User Id=sa;Password=<ett starkt lösenord>;TrustServerCertificate=True;Database=projekt`.

**G. Minnesdatabas (EF Core InMemory).** Data försvinner när programmet stängs, så programmet bygger och seedar vid varje start:
```bash
dotnet add package Microsoft.EntityFrameworkCore.InMemory
```

Lösenorden ovan är platshållare. Lägg dem aldrig i koden eller i repot, bara i user-secrets.

### Connectionstring (user-secrets)

Connectionstringen ligger aldrig i koden, aldrig i repot och aldrig i zippen. Den sparas i en secrets-fil på er dator:

```bash
dotnet user-secrets init --project <ert projekt>
dotnet user-secrets set "DB_CONNECTION" "<er connectionstring>" --project <ert projekt>
```

Läraren kör er kod mot sin egen Docker-server och sätter connectionstringen själv. Ni lämnar ingen connectionstring. Er kod måste därför bygga och seeda hela databasen själv vid första start.

### Starta programmet

```bash
dotnet run --project <ert projekt, till exempel Hushallsbudget>
```

Vid första start skapar programmet databasen och lägger in exempeldata, om databasen är tom.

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
        +DateOnly BirthDate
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

Refaktorering av tabellsorteringen
- Före: Två nästlade loopar jämförde tabellrader och upprepade samma platsbyte i flera grenar.:

```csharp
    for (int currentIndex = 0; currentIndex < standings.Count - 1; currentIndex++)
        {
            for (int comparisonIndex = currentIndex + 1; comparisonIndex < standings.Count; comparisonIndex++)
            {
                StandingRow firstRow = standings[currentIndex];
                StandingRow secondRow = standings[comparisonIndex];

                // Sorteringsordning: poäng, målskillnad, gjorda mål och lagnamn.
                if (secondRow.Points > firstRow.Points)
                {
                    // Mer kompakt version. Behåller detta som exempel och låter resterande vara.
                    (standings[currentIndex], standings[comparisonIndex]) = (standings[comparisonIndex], standings[currentIndex]);
                }
                else if (secondRow.GoalDifference > firstRow.GoalDifference && secondRow.Points == firstRow.Points)
                {
                    StandingRow temp = standings[currentIndex];
                    standings[currentIndex] = standings[comparisonIndex];
                    standings[comparisonIndex] = temp;
                }
                else if (secondRow.Points == firstRow.Points && secondRow.GoalDifference == firstRow.GoalDifference && secondRow.GoalsFor > firstRow.GoalsFor)
                {
                    StandingRow temp = standings[currentIndex];
                    standings[currentIndex] = standings[comparisonIndex];
                    standings[comparisonIndex] = temp;
                }
                else if (secondRow.Points == firstRow.Points && secondRow.GoalDifference == firstRow.GoalDifference && secondRow.GoalsFor == firstRow.GoalsFor && String.Compare(secondRow.TeamName, firstRow.TeamName, StringComparison.CurrentCultureIgnoreCase) < 0)
                {
                    StandingRow temp = standings[currentIndex];
                    standings[currentIndex] = standings[comparisonIndex];
                    standings[comparisonIndex] = temp;
                }
            }
        }
```
- Efter: En LINQ-kedja sorterar på poäng, målskillnad, gjorda mål och lagnamn i samma ordning som tidigare.
```csharp
return standings
        .OrderByDescending(row => row.Points)
        .ThenByDescending(row => row.GoalDifference)
        .ThenByDescending(row => row.GoalsFor)
        .ThenBy(row => row.TeamName, StringComparer.CurrentCultureIgnoreCase)
        .ToList();
```
- Varför:
    eftersom koden uppreade sig mer eller mindre blev detta ett tydligare sätt att göra koden på, samt så behövde vi inte skriv ut detta flera gånger:
```csharp    
        {
        StandingRow temp = standings[currentIndex];
        standings[currentIndex] = standings[comparisonIndex];
        standings[comparisonIndex] = temp;
        }
```
Minst tre förbättringar i er egen kod, före och efter:

### 1. [Vad ändrade ni?]

- **Problem:**
- **Före:**
- **Efter:**
- **Varför blev det bättre?**

### 2. [...]

### 3. [...]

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
| Player| HeightCm   | Behålls| Inget krav men vanlig spelarinformation. Visas på lagsidan.                                     |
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
| | | |

Mönster ni valt bort: [ange vilka och varför]

## Granskning

- Granskningsnotis: [GRANSKNINGSNOTIS.md](GRANSKNINGSNOTIS.md)

## AI-deklaration

AI-stöd ska deklareras. Fyll i tabellen, och skriv vad ni själva granskat och ändrat.

| Verktyg | Vad användes det till | Vilka filer / delar | Vad ändrades efter granskning |
|---------|-----------------------|---------------------|-------------------------------|
| | | | |

Om ni inte använt AI: skriv "Ingen AI användes".

## Tekniker

- C# / .NET 10
- [Lägg till de paket ni använt]

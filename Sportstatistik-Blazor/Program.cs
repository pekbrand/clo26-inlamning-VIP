// Startpunkt för Sportstatistik (Blazor). Här registreras alla delar, och sedan startar webbservern.
using System.Globalization;
using Sportstatistik.Components;
using Sportstatistik.Services;
using Sportstatistik.Data;
using MongoDB.Bson;
using MongoDB.Driver;
using Sportstatistik.Models;

// Svenskt format på tal och datum.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("sv-SE");
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("sv-SE");

var builder = WebApplication.CreateBuilder(args);

// Connectionstring läses från user-secrets (nyckeln DB_CONNECTION), aldrig från koden.
// I Development läser WebApplication user-secrets automatiskt.


builder.Services.AddSingleton<SportDatabase>(services =>
{
    var configuration = services.GetRequiredService<IConfiguration>();
    var connectionString = configuration["DB_CONNECTION"]
    ?? throw new InvalidOperationException("DB_CONNECTION saknas. Se README om User Secrets.");
    return new SportDatabase(connectionString);
});

// Byt den här raden när ni har en riktig databas, till exempel:
//   builder.Services.AddSingleton<ILeagueRepository>(new MongoLeagueRepository(connectionString));
// Er databasklass ska skapa databasen och seeda exempeldata vid första start, om den är tom.
// Här passar till exempel mönstret Factory: en klass som väljer och skapar rätt repository
// utifrån konfigurationen, så att Program.cs inte behöver känna till varje databasklass.
// Låtsasdatabasen är Singleton så att listorna lever kvar mellan sidvisningarna.
builder.Services.AddSingleton<ILeagueRepository, MongoLeagueRepository>();

// De här ska ni bygga. Tills dess visar sidorna demodata eller "Inte implementerat ännu".
builder.Services.AddSingleton<IStandingsService, StandingsService>();
builder.Services.AddSingleton<IPositionService, PositionService>();
builder.Services.AddSingleton<ITeamService, TeamService>();
builder.Services.AddSingleton<ISquadWarningObserver, SquadWarningLogger>();
builder.Services.AddSingleton<ISquadLimitService, SquadLimitService>();
builder.Services.AddSingleton<IResultFormatter, ResultFormatter>();
builder.Services.AddSingleton<IPlayerCountService, PlayerCountService>();
builder.Services.AddScoped<IMatchValidator, MatchValidator>();
builder.Services.AddScoped<IMatchService, MatchService>();

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();


var app = builder.Build();
var destination = app.Services.GetRequiredService<ILeagueRepository>();


if (destination.GetAllTeams().Count == 0)
{
    var demo = new InMemoryLeagueRepository();

    foreach (var team in demo.GetAllTeams())
    {
        destination.AddTeam(team);

        foreach (var player in demo.GetPlayers(team.Id))
            destination.AddPlayer(player);
    }

    foreach (var match in demo.GetAllMatches())
        destination.AddMatch(match);
}



if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();



using Sportstatistik.Models;

namespace Sportstatistik.Services;

/// <summary>
/// Regeln att två lag inte får heta samma sak finns bara här (DRY).
/// Repositoryt sparar bara, och sidan visar bara felmeddelandet (SRP).
/// </summary>
public class TeamService(ILeagueRepository repository) : ITeamService
{
    public void Add(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Laget måste ha ett namn.");
        }

        name = name.Trim();
        
        // Stora och små bokstäver spelar ingen roll "ummis if" och "Ummis IF" är samma lag.
        if (repository.GetAllTeams().Any(team => team.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
        {
            throw new ArgumentException($"Det finns redan ett lag som heter {name}.");
        }
        
        repository.AddTeam(new Team {Name = name});
    }
}
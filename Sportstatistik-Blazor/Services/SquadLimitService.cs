using System.Reflection.Metadata.Ecma335;
using MongoDB.Bson;
using Sportstatistik.Models;

namespace Sportstatistik.Services;

public class SquadLimitService(ILeagueRepository repository) : ISquadLimitService
{
    // Demogränser tills de hämtas från databasen.
    private static readonly Dictionary<string, int> DemoLimits = new()
    {
        ["Ummis IF"] = 20,
        ["Bryggeriet BK"] = 18,
        ["Kontoret FF"] = 18,
        ["Lagret United"] = 5
    };

    public List<SquadLimit> GetLimits(int season)
    {
        var limits = new List<SquadLimit>();

        foreach (var team in repository.GetAllTeams())
        {
            if (DemoLimits.TryGetValue(team.Name, out var maxPlayers))
            {
                limits.Add(new SquadLimit
                {
                    TeamId = team.Id,
                    Season = season,
                    MaxPlayers = maxPlayers
                });
            }
        }

        return limits;
    }

    public void SetLimit(ObjectId teamId, int season, int maxPlayers) =>
        throw new NotImplementedException();

    // hämtar GetLimits som är en lista med lag, säsong och maxantal spelare
    // ber den gå igenom den valda säsongen ( GetLimits(season) ) och letar efter TeamId
    public List<string> CheckSquadLimit(ObjectId teamId, int season, int playerCountBefore, int playerCountAfter)
    {
        var warnings = new List<string>();
        
        var limit = GetLimits(season).FirstOrDefault(squadLimit => squadLimit.TeamId == teamId);

        // saknas ett lag (null) så finns det inget att jämföra
        // skapar inga varningar för kontrollen
        // retunerar en tom lista för metoden kontrakt kräver det.
        if (limit is null)
        {
            return new List<string>();
        }

        if (playerCountBefore < limit.MaxPlayers && playerCountAfter >= limit.MaxPlayers)
        {
            var team = repository.GetTeam(teamId);
            
            if (team is null)
            {
                return warnings;
            }
            
            warnings.Add($"{team.Name} har nått 100 % av truppgränsen.");
        }
        
        else if (playerCountBefore < limit.MaxPlayers * 0.8 &&  playerCountAfter >= limit.MaxPlayers * 0.8)
        {
            var team = repository.GetTeam(teamId);
            
            if (team is null)
            {
                return warnings;
            }
            
            warnings.Add($"{team.Name} har nått 80 % av truppgränsen.");
        }
        return warnings;
    }
}
using MongoDB.Bson;
using Sportstatistik.Models;

namespace Sportstatistik.Services;

/// <summary>
/// Truppgräns per lag och säsong (funktion 5), och varningar vid 80 % och 100 % (funktion 6).
/// Klassen är subjektet i Observer-mönstret: när ett lag når en gräns meddelas alla
/// ISquadWarningObserver som är registrerade i Program.cs.
/// </summary>
public class SquadLimitService(
    ILeagueRepository repository,
    IEnumerable<ISquadWarningObserver> observers) : ISquadLimitService
{
    public const int MinPlayers = 1;
    public const int MaxPlayers = 100;

    public List<SquadLimit> GetLimits(int season) => repository.GetSquadLimits(season);

    public void SetLimit(ObjectId teamId, int season, int maxPlayers)
    {
        if (repository.GetTeam(teamId) is null)
        {
            throw new ArgumentException("Laget finns inte.");
        }

        if (!Season.IsValid(season))
        {
            throw new ArgumentException($"Säsongen måste vara ett år mellan {Season.First} och {Season.Last}.");
        }

        if (maxPlayers < MinPlayers || maxPlayers > MaxPlayers)
        {
            throw new ArgumentException($"Truppgränsen måste vara ett heltal mellan {MinPlayers} och {MaxPlayers}.");
        }

        var limit = repository.GetSquadLimit(teamId, season)
            ?? new SquadLimit { TeamId = teamId, Season = season };

        limit.MaxPlayers = maxPlayers;
        repository.SaveSquadLimit(limit);
    }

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
            
            warnings.Add(Warn(team, season, SquadWarningLevel.Full, playerCountAfter, limit.MaxPlayers));
        }
        
        else if (playerCountBefore < limit.MaxPlayers * 0.8 &&  playerCountAfter >= limit.MaxPlayers * 0.8)
        {
            var team = repository.GetTeam(teamId);
            
            if (team is null)
            {
                return warnings;
            }
            
            warnings.Add(Warn(team, season, SquadWarningLevel.EightyPercent, playerCountAfter, limit.MaxPlayers));
        }
        return warnings;
    }

    // Observer: skapar varningen, meddelar alla observatörer och returnerar texten som sidan visar.
    private string Warn(Team team, int season, SquadWarningLevel level, int playerCount, int maxPlayers)
    {
        var warning = new SquadWarning(team.Id, team.Name, season, level, playerCount, maxPlayers);

        foreach (var observer in observers)
        {
            observer.OnSquadWarning(warning);
        }

        return warning.Message;
    }
}
using MongoDB.Bson;
using Sportstatistik.Models;

namespace Sportstatistik.Services;

/// <summary>
/// truppgräns per lag och säsong (funktion 5), och varningar vid 80 % och 100 % (funktion 6).
/// kklassen är subjektet i Observer-mönstret: när ett lag når en gräns meddelas alla
/// ISquadWarningObserver som är registrerade i Program.cs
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

        // En ny gräns ger nya procentnivåer, så varningarna ska kunna visas igen
        limit.WarnedAtEightyPercent = false;
        limit.WarnedAtFull = false;

        repository.SaveSquadLimit(limit);
    }

    public List<string> CheckSquadLimit(ObjectId teamId, int season, int playerCountBefore, int playerCountAfter)
    {
        // Varningen gäller bara när en spelare faktiskt har lagts till
        if (playerCountAfter <= playerCountBefore)
        {
            return new List<string>();
        }

        var limit = repository.GetSquadLimit(teamId, season);
        if (limit is null)
        {
            return new List<string>();
        }

        var level = ReachedLevel(playerCountAfter, limit.MaxPlayers);
        if (level is null || HasBeenWarned(limit, level.Value))
        {
            return new List<string>();
        }

        MarkAsWarned(limit, level.Value);
        repository.SaveSquadLimit(limit);

        var teamName = repository.GetTeam(teamId)?.Name ?? "Laget";
        var warning = new SquadWarning(teamId, teamName, season, level.Value, playerCountAfter, limit.MaxPlayers);
        NotifyObservers(warning);

        return new List<string> { warning.Message };
    }

    // Heltalsräkning i stället för MaxPlayers * 0.8, så att avrundning inte ger fel gräns tänker ja
    private static SquadWarningLevel? ReachedLevel(int playerCount, int maxPlayers)
    {
        if (playerCount * 100 >= maxPlayers * (int)SquadWarningLevel.Full)
        {
            return SquadWarningLevel.Full;
        }

        if (playerCount * 100 >= maxPlayers * (int)SquadWarningLevel.EightyPercent)
        {
            return SquadWarningLevel.EightyPercent;
        }

        return null;
    }

    private static bool HasBeenWarned(SquadLimit limit, SquadWarningLevel level) =>
        level == SquadWarningLevel.Full ? limit.WarnedAtFull : limit.WarnedAtEightyPercent;

    // omg laget når 100 % direkt behövs ingen 80 %varning efteråt. så båda markeras.
    private static void MarkAsWarned(SquadLimit limit, SquadWarningLevel level)
    {
        limit.WarnedAtEightyPercent = true;
        if (level == SquadWarningLevel.Full)
        {
            limit.WarnedAtFull = true;
        }
    }

    private void NotifyObservers(SquadWarning warning)
    {
        foreach (var observer in observers)
        {
            observer.OnSquadWarning(warning);
        }
    }
}
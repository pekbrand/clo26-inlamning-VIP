using MongoDB.Bson;

namespace Sportstatistik.Models;

/// <summary>Hur nära truppgränsen ett lag är (funktion 6). Värdet är procent av gränsen.</summary>
public enum SquadWarningLevel
{
    EightyPercent = 80,
    Full = 100
}

/// <summary>
///  varning om att ett lag har nått 80 % eller 100 % av sin truppgräns.
/// Skickas till alla observatörer (ISquadWarningObserver). Sparas inte i databasen
/// </summary>
public record SquadWarning(
    ObjectId TeamId,
    string TeamName,
    int Season,
    SquadWarningLevel Level,
    int PlayerCount,
    int MaxPlayers)
{
    public string Message => $"{TeamName} är på {(int)Level} % av truppgränsen ({PlayerCount} av {MaxPlayers} spelare).";
}
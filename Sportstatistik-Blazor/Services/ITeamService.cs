namespace Sportstatistik.Services;

/// <summary>
/// Lag: regler för att lägga till ett lag (funktion 1).
/// </summary>
public interface ITeamService
{
    /// <summary>Lägger till ett lag. Tomt namn eller ett namn som redan finns ger ArgumentException.</summary>
    void Add(string name);
}
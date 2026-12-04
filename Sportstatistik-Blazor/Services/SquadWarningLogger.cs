using Sportstatistik.Models;

namespace Sportstatistik.Services;

/// <summary>
/// Observatör som skriver varje truppvarning till loggen (terminalen där appen körs),
/// så att det i efterhand går att se vilka varningar som har getts.
/// </summary>
public class SquadWarningLogger(ILogger<SquadWarningLogger> logger) : ISquadWarningObserver
{
    public void OnSquadWarning(SquadWarning warning) =>
        logger.LogInformation("Truppvarning säsong {Season}: {Message}", warning.Season, warning.Message);
}
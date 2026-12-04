using MongoDB.Bson;
using Sportstatistik.Models;

namespace Sportstatistik.Services;

/// <summary>
/// kontrollerar en match innan den sparas. Alla regler för en giltig match finns endast här
/// </summary>
public class MatchValidator(ILeagueRepository repository) : IMatchValidator
{
    public const int MinGoals = 0;
    public const int MaxGoals = 99;
    public const int MaxNoteLength = 200;

    public List<string> Validate(Match match)
    {
        var errors = new List<string>();

        ValidateTeams(match, errors);
        ValidateGoals(match.HomeGoals, "hemma", errors);
        ValidateGoals(match.AwayGoals, "borta", errors);
        ValidateDate(match.Date, errors);
        ValidateNote(match.Note, errors);

        return errors;
    }

    private void ValidateTeams(Match match, List<string> errors)
    {
        if (match.HomeTeamId == ObjectId.Empty || match.AwayTeamId == ObjectId.Empty)
        {
            errors.Add("välj både hemmalag och bortalag.");
            return;
        }

        if (match.HomeTeamId == match.AwayTeamId)
        {
            errors.Add("Ett lag kan inte möta sig självt. Välj två olika lag.");
            return;
        }

        if (repository.GetTeam(match.HomeTeamId) is null)
        {
            errors.Add("Hemmalaget finns inte, Välj ett lag i listan.");
        }

        if (repository.GetTeam(match.AwayTeamId) is null)
        {
            errors.Add("Bortalaget finns inte. Välj ett lag i listan.");
        }
    }

    private static void ValidateGoals(int goals, string side, List<string> errors)
    {
        if (goals < MinGoals || goals > MaxGoals)
        {
            errors.Add($"Antal mål {side} måste vara mellan {MinGoals} och {MaxGoals}.");
        }
    }

    private static void ValidateDate(DateTime date, List<string> errors)
    {
        // DateTime-standardvärdet (år 1) betyder att inget datum har valts.
        if (!Season.IsValid(Season.Of(date)))
        {
            errors.Add($"Okänt datum. Välj ett datum mellan år {Season.First} och {Season.Last}.");
        }
    }

    private static void ValidateNote(string? note, List<string> errors)
    {
        if (note is not null && note.Trim().Length > MaxNoteLength)
        {
            errors.Add($"anteckningen får vara högst {MaxNoteLength} tecken.");
        }
    }
}
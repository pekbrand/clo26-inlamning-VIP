using MongoDB.Bson;
using Sportstatistik.Models;

namespace Sportstatistik.Services;

public class MatchService(ILeagueRepository repository, IMatchValidator validator) : IMatchService
{
    public List<Match> GetAll() =>
        repository.GetAllMatches()
            .OrderByDescending(match => match.Date)
            .ToList();

    public List<string> Validate(Match match) => validator.Validate(match);

    public void Register(Match match)
    {
        var errors = validator.Validate(match);
        if (errors.Count > 0)
        {
            throw new ArgumentException(string.Join(" ", errors));
        }

        // bara datumet sparas, som UTC i detta fall. Annars kan tidszon flytta en match den 1 januari
        // till den 31 december, såå  hamnar den i fel säsong (önskemål 2 lol).
        match.Date = DateTime.SpecifyKind(match.Date.Date, DateTimeKind.Utc);
        match.Note = string.IsNullOrWhiteSpace(match.Note) ? null : match.Note.Trim();

        repository.AddMatch(match);
    }

    public void Delete(ObjectId matchId)
    {
        if (repository.GetMatch(matchId) is null)
        {
            throw new ArgumentException("Matchen finns inte längre");
        }

        repository.DeleteMatch(matchId);
    }
}
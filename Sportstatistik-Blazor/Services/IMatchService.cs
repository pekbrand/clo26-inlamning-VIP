using MongoDB.Bson;
using Sportstatistik.Models;

namespace Sportstatistik.Services;

/// <summary>
/// Matcher; registrera, visa och ta bort (funktion 2). sidorna går via den här tjänsten
/// så att valideringen alltid körs innan något sparas
/// </summary>
public interface IMatchService
{
    
    List<Match> GetAll();

    List<string> Validate(Match match);

    void Register(Match match);

    void Delete(ObjectId matchId);
}
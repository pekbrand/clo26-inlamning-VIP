using MongoDB.Bson;

namespace Sportstatistik.Services;

public class PlayerCountService(ILeagueRepository repository) : IPlayerCountService
{
    public int GetPlayerCount(ObjectId teamId)
    {
        return repository.GetPlayers(teamId).Count;
    }
}
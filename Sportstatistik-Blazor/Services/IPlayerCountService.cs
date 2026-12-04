using MongoDB.Bson;

namespace Sportstatistik.Services;

public interface IPlayerCountService
{
    int GetPlayerCount(ObjectId teamId);
}
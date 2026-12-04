using MongoDB.Bson;
using MongoDB.Driver;
using Sportstatistik.Data;
using Sportstatistik.Models;

namespace Sportstatistik.Services;

public class MongoLeagueRepository(SportDatabase database) : ILeagueRepository
{
    public List<Team> GetAllTeams() =>
        database.Teams.Find(Builders<Team>.Filter.Empty).ToList();

    public Team? GetTeam(ObjectId id) =>
        database.Teams.Find(team => team.Id == id).FirstOrDefault();

    public void AddTeam(Team team)
    {
        if (database.Teams.Find(existing => existing.Name == team.Name).Any())
        {
            throw new ArgumentException($"Det finns redan ett lag som heter {team.Name}.");
        }
        
        database.Teams.InsertOne(team);
    }

    public List<Player> GetPlayers(ObjectId teamId) =>
        database.Players.Find(player => player.TeamId == teamId).ToList();

    public void AddPlayer(Player player) =>
        database.Players.InsertOne(player);

    public List<Match> GetAllMatches() =>
        database.Matches.Find(Builders<Match>.Filter.Empty).ToList();

    public Match? GetMatch(ObjectId id) =>
        database.Matches.Find(match => match.Id == id).FirstOrDefault();

    public void AddMatch(Match match) =>
        database.Matches.InsertOne(match);

    public void DeleteMatch(ObjectId id) =>
        database.Matches.DeleteOne(match => match.Id == id);

    public List<Position> GetAllPositions() =>
        database.Positions.Find(Builders<Position>.Filter.Empty).ToList();

    public void AddPosition(Position position) =>
        database.Positions.InsertOne(position);

    public void DeletePosition(ObjectId id) =>
        database.Positions.DeleteOne(position => position.Id == id);

    public void MovePlayersToPosition(string fromPosition, string toPosition) =>
        database.Players.UpdateMany(
            player => player.Position == fromPosition,
            Builders<Player>.Update.Set(player => player.Position, toPosition));

    public List<SquadLimit> GetSquadLimits(int season) =>
        database.SquadLimits.Find(limit => limit.Season == season).ToList();

    public SquadLimit? GetSquadLimit(ObjectId teamId, int season) =>
        database.SquadLimits.Find(limit => limit.TeamId == teamId && limit.Season == season).FirstOrDefault();

    public void SaveSquadLimit(SquadLimit limit)
    {
        if (limit.Id == ObjectId.Empty)
        {
            database.SquadLimits.InsertOne(limit);
            return;
        }

        database.SquadLimits.ReplaceOne(saved => saved.Id == limit.Id, limit);
    }
}
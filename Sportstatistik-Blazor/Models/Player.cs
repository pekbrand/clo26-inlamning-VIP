using MongoDB.Bson;

namespace Sportstatistik.Models;

/// <summary>
/// En spelare, som hör till ett lag.
/// Vi sparar bara det beställningen kräver: namn, position och lag.
/// Övriga fält från Excel-arket togs bort (dataminimering), se "Fält och data" i README.
/// </summary>
public class Player
{
    public ObjectId Id { get; set; }
    public ObjectId TeamId { get; set; }
    public string Position { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
}

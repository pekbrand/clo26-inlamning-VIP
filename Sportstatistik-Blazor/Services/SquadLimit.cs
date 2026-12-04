using MongoDB.Bson;

namespace Sportstatistik.Models;

/// <summary>
/// Det största antalet spelare ett lag får ha under en säsong.
/// </summary>
public class SquadLimit
{
    public ObjectId Id { get; set; }
    public ObjectId TeamId { get; set; }
    public int Season { get; set; }
    public int MaxPlayers { get; set; }

    // Önskemål 4: varje varning visas en gång per lag och säsong. En ny säsong har en egen
    // truppgräns, och därmed nya flaggor, så varningen kan komma igen först när säsongen byts.
    public bool WarnedAtEightyPercent { get; set; }
    public bool WarnedAtFull { get; set; }
}
using MongoDB.Bson;

namespace Sportstatistik.Models;

/// <summary>
/// En spelarposition, till exempel "Målvakt" eller "Forward".
/// </summary>
public class Position
{
    public ObjectId Id { get; set; }
    public string Name { get; set; } = "";
    public bool IsProtected { get; set; }
}
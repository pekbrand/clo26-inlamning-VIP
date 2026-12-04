namespace Sportstatistik.Models;

/// <summary>
/// en säsong följer kalenderåret (önskemål 2): 1 januari till 31 december
/// gränserna för giltiga säsonger finns bara här. så att alla delar av programmet använder samma regel
/// </summary>
public static class Season
{
    public const int First = 2000;
    public const int Last = 2100;

    public static bool IsValid(int season) => season >= First && season <= Last;

    /// <summary>Säsongen som ett datum hör till. Den 31 december hör till samma säsong som resten av året.</summary>
    public static int Of(DateTime date) => date.Year;
}
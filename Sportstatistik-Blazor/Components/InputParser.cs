namespace Sportstatistik.Components;

/// <summary>
/// Tolkar text från formulären. Formulären binder till text, så att felaktig inmatning
/// kan visas som ett meddelande i stället för att tyst bli 0.
/// </summary>
public static class InputParser
{
    public static bool TryParseInt(string? text, int min, int max, out int value) =>
        int.TryParse((text ?? "").Trim(), out value) && value >= min && value <= max;
}

using Microsoft.AspNetCore.Components;

namespace Sportstatistik.Components;

/// <summary>
/// Basklass för sidorna. Kör anrop mot tjänsterna och gör om fel till meddelanden,
/// så att en sida aldrig kraschar
/// </summary>
public abstract class PageBase : ComponentBase
{
    protected string? SuccessMessage { get; set; }
    protected string? WarningMessage { get; set; }
    protected string? ErrorMessage { get; set; }

    /// <summary>Kör en åtgärd. Returnerar true om den lyckades.</summary>
    protected bool TryRun(Action action)
    {
        ClearMessages();
        try
        {
            action();
            return true;
        }
        catch (ArgumentException ex)
        {
        
            ErrorMessage = ex.Message;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Något gick fel: {ex.Message}";
        }
        return false;
    }


    /// <summary>Hämtar data., returnerar fallback om anropet misslyckades</summary>
    protected T TryGet<T>(Func<T> query, T fallback)
    {
        T result = fallback;
        TryRun(() => result = query());
        return result;
    }

    protected void ClearMessages()
    {
        SuccessMessage = null;
        WarningMessage = null;
        ErrorMessage = null;
    }
}
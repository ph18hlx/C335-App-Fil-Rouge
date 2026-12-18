namespace app_fil_rouge.Logic;

/// <summary>
/// Résumé affiché en fin de séance (les 4 statistiques demandées par le CDC).
/// </summary>
public record SessionSummary(
    TimeSpan Duration,
    int TotalCount,
    int FirstTrySuccessCount,
    string? HardestExerciseName,
    int HardestSkipCount)
{
    /// <summary>% de réussite = réussis du premier coup / total (arrondi à l'unité).</summary>
    public int SuccessPercent => TotalCount == 0
        ? 0
        : (int)Math.Round(FirstTrySuccessCount * 100.0 / TotalCount, MidpointRounding.AwayFromZero);

    /// <summary>Durée au format mm:ss (ou h:mm:ss au-delà d'une heure).</summary>
    public string DurationText => FormatDuration(Duration);

    public static string FormatDuration(TimeSpan duration) =>
        duration.TotalHours >= 1
            ? $"{(int)duration.TotalHours}:{duration.Minutes:00}:{duration.Seconds:00}"
            : $"{duration.Minutes:00}:{duration.Seconds:00}";
}

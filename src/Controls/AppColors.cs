using System.Globalization;
using app_fil_rouge.Logic;
using app_fil_rouge.Models;

namespace app_fil_rouge.Controls;

/// <summary>
/// Couleurs « métier » de l'app (difficulté, catégorie d'IMC, zones d'effort).
/// Séparées de la logique (Logic/) pour que celle-ci reste testable sans MAUI.
/// </summary>
public static class AppColors
{
    public static readonly Color Brand = Color.FromArgb("#4263EB");
    public static readonly Color Muted = Color.FromArgb("#4B5563");
    public static readonly Color Green = Color.FromArgb("#22C55E");
    public static readonly Color Orange = Color.FromArgb("#F59E0B");
    public static readonly Color Red = Color.FromArgb("#EF4444");
    public static readonly Color Blue = Color.FromArgb("#3B82F6");

    public static Color ForDifficulty(string? difficulty) => difficulty switch
    {
        Difficulties.Easy => Green,
        Difficulties.Hard => Red,
        _ => Orange
    };

    public static Color ForBmiCategory(BmiCategory category) => category switch
    {
        BmiCategory.Underweight => Blue,
        BmiCategory.Normal => Green,
        BmiCategory.Overweight => Orange,
        _ => Red
    };

    /// <summary>Couleur d'une zone d'effort selon son rang (0 = échauffement … 3 = intensif).</summary>
    public static Color ForHeartRateZone(int index) => index switch
    {
        0 => Color.FromArgb("#60A5FA"),   // bleu
        1 => Color.FromArgb("#34D399"),   // vert
        2 => Color.FromArgb("#FBBF24"),   // jaune/orange
        _ => Color.FromArgb("#F87171")    // rouge
    };
}

/// <summary>Convertisseur XAML : "Facile"/"Moyen"/"Difficile" → couleur de la pastille.</summary>
public class DifficultyToColorConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        AppColors.ForDifficulty(value as string);

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}

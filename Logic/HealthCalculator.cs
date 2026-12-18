using System.Globalization;

namespace app_fil_rouge.Logic;

public enum BmiCategory
{
    Underweight,   // maigreur
    Normal,
    Overweight,    // surpoids
    Obese          // obésité
}

/// <summary>Une zone d'effort : nom, pourcentages de la FC max et bornes en battements/minute.</summary>
public record HeartRateZone(string Name, int MinPercent, int MaxPercent, int MinBpm, int MaxBpm);

/// <summary>
/// Calculs IMC et zones cardiaques (CDC 2.3). Purement mathématique : testable sans UI.
/// </summary>
public static class HealthCalculator
{
    // Bornes de saisie "plausibles"
    public const double MinWeightKg = 20;
    public const double MaxWeightKg = 300;
    public const double MinHeightCm = 100;
    public const double MaxHeightCm = 250;
    public const int MinAge = 10;
    public const int MaxAge = 110;

    /// <summary>IMC = poids (kg) / taille (m)².</summary>
    public static double CalculateBmi(double weightKg, double heightCm)
    {
        double heightM = heightCm / 100.0;
        return weightKg / (heightM * heightM);
    }

    public static BmiCategory GetBmiCategory(double bmi) => bmi switch
    {
        < 18.5 => BmiCategory.Underweight,
        < 25 => BmiCategory.Normal,
        < 30 => BmiCategory.Overweight,
        _ => BmiCategory.Obese
    };

    public static string GetCategoryLabel(BmiCategory category) => category switch
    {
        BmiCategory.Underweight => "Maigreur",
        BmiCategory.Normal => "Normal",
        BmiCategory.Overweight => "Surpoids",
        _ => "Obésité"
    };

    /// <summary>FC max = 220 − âge.</summary>
    public static int CalculateMaxHeartRate(int age) => 220 - age;

    /// <summary>Les 4 zones d'effort, calculées à partir de la FC max.</summary>
    public static IReadOnlyList<HeartRateZone> GetHeartRateZones(int age)
    {
        int max = CalculateMaxHeartRate(age);

        HeartRateZone Zone(string name, int minPercent, int maxPercent) =>
            new(name, minPercent, maxPercent,
                (int)Math.Round(max * minPercent / 100.0),
                (int)Math.Round(max * maxPercent / 100.0));

        return new List<HeartRateZone>
        {
            Zone("Échauffement", 50, 60),
            Zone("Endurance", 60, 70),
            Zone("Aérobie", 70, 80),
            Zone("Intensif", 80, 90)
        };
    }

    /// <summary>
    /// Valide les 3 saisies (texte brut des champs). Accepte la virgule ou le point.
    /// Renvoie la liste des erreurs (vide si tout est correct).
    /// </summary>
    public static List<string> Validate(string? weightText, string? heightText, string? ageText,
        out double weightKg, out double heightCm, out int age)
    {
        List<string> errors = new();

        if (!TryParseNumber(weightText, out weightKg) || weightKg < MinWeightKg || weightKg > MaxWeightKg)
        {
            errors.Add($"Poids : entre {MinWeightKg} et {MaxWeightKg} kg.");
        }

        if (!TryParseNumber(heightText, out heightCm) || heightCm < MinHeightCm || heightCm > MaxHeightCm)
        {
            errors.Add($"Taille : entre {MinHeightCm} et {MaxHeightCm} cm.");
        }

        bool ageOk = TryParseNumber(ageText, out double ageValue)
                     && ageValue == Math.Floor(ageValue)
                     && ageValue >= MinAge && ageValue <= MaxAge;
        age = ageOk ? (int)ageValue : 0;
        if (!ageOk)
        {
            errors.Add($"Âge : nombre entier entre {MinAge} et {MaxAge} ans.");
        }

        return errors;
    }

    private static bool TryParseNumber(string? text, out double value)
    {
        string normalized = (text ?? string.Empty).Trim().Replace(',', '.');
        return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }
}

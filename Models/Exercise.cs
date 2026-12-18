namespace app_fil_rouge.Models;

/// <summary>
/// Un exercice du catalogue. Classe "pure" (aucune dépendance à MAUI)
/// pour pouvoir être utilisée telle quelle dans les tests unitaires.
/// </summary>
public class Exercise
{
    /// <summary>Longueur maximale des champs texte (exigence du CDC).</summary>
    public const int MaxTextLength = 255;

    public int Id { get; set; }

    /// <summary>Nom de l'exercice (obligatoire, 255 caractères max).</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Consigne d'exécution (obligatoire, 255 caractères max).</summary>
    public string Instruction { get; set; } = string.Empty;

    /// <summary>Groupes musculaires travaillés (facultatif, 255 caractères max).</summary>
    public string Muscles { get; set; } = string.Empty;

    /// <summary>"Renforcement" ou "Stretching" (voir <see cref="ExerciseTypes"/>).</summary>
    public string Type { get; set; } = ExerciseTypes.Strength;

    /// <summary>"Facile", "Moyen" ou "Difficile" (voir <see cref="Difficulties"/>).</summary>
    public string Difficulty { get; set; } = Difficulties.Medium;

    public override string ToString() => $"{Name} (#{Id})";
}

/// <summary>Types d'exercice possibles.</summary>
public static class ExerciseTypes
{
    public const string Strength = "Renforcement";
    public const string Stretching = "Stretching";

    public static readonly string[] All = { Strength, Stretching };
}

/// <summary>Niveaux de difficulté possibles.</summary>
public static class Difficulties
{
    public const string Easy = "Facile";
    public const string Medium = "Moyen";
    public const string Hard = "Difficile";

    public static readonly string[] All = { Easy, Medium, Hard };
}

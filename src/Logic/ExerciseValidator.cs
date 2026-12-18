using app_fil_rouge.Models;

namespace app_fil_rouge.Logic;

/// <summary>
/// Règles de validation du formulaire d'exercice (non vide, 255 caractères max).
/// </summary>
public static class ExerciseValidator
{
    /// <summary>
    /// Renvoie un message d'erreur, ou null si la valeur est valide.
    /// </summary>
    /// <param name="value">Texte saisi.</param>
    /// <param name="fieldLabel">Libellé avec article, ex. "Le nom".</param>
    /// <param name="required">true si le champ ne peut pas être vide.</param>
    public static string? ValidateText(string? value, string fieldLabel, bool required = true)
    {
        string trimmed = value?.Trim() ?? string.Empty;

        if (required && trimmed.Length == 0)
        {
            return $"{fieldLabel} est obligatoire.";
        }

        if (trimmed.Length > Exercise.MaxTextLength)
        {
            return $"{fieldLabel} ne doit pas dépasser {Exercise.MaxTextLength} caractères " +
                   $"({trimmed.Length} actuellement).";
        }

        return null;
    }
}

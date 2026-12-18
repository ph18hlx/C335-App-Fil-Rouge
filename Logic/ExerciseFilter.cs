using app_fil_rouge.Models;

namespace app_fil_rouge.Logic;

/// <summary>
/// Filtre de la liste : texte recherché dans le nom OU la consigne (insensible à la casse),
/// combiné avec un filtre de type (null = tous les types).
/// </summary>
public static class ExerciseFilter
{
    public static List<Exercise> Apply(IEnumerable<Exercise> source, string? query, string? type)
    {
        string text = (query ?? string.Empty).Trim();

        return source
            .Where(e => type is null || e.Type == type)
            .Where(e => text.Length == 0
                        || e.Name.Contains(text, StringComparison.OrdinalIgnoreCase)
                        || e.Instruction.Contains(text, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }
}

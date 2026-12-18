using System.Text.Json;
using app_fil_rouge.Models;

namespace app_fil_rouge.Services;

/// <summary>
/// Accès aux exercices : garde la liste en mémoire et la persiste dans un fichier JSON
/// situé dans le dossier de données de l'application (survit au redémarrage).
/// Une seule instance partagée par toutes les pages (<see cref="Instance"/>).
/// </summary>
public class ExerciseService
{
    public static ExerciseService Instance { get; } = new();

    private readonly string _filePath = Path.Combine(FileSystem.AppDataDirectory, "exercises.json");
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true };

    // null tant que le fichier n'a pas été lu
    private List<Exercise>? _exercises;

    private ExerciseService() { }

    /// <summary>Copie de la liste complète (la liste interne n'est jamais exposée).</summary>
    public async Task<List<Exercise>> GetAllAsync()
    {
        List<Exercise> exercises = await EnsureLoadedAsync();
        return exercises.ToList();
    }

    public async Task<Exercise?> GetByIdAsync(int id)
    {
        List<Exercise> exercises = await EnsureLoadedAsync();
        return exercises.FirstOrDefault(e => e.Id == id);
    }

    public async Task AddAsync(Exercise exercise)
    {
        List<Exercise> exercises = await EnsureLoadedAsync();
        exercise.Id = exercises.Count == 0 ? 1 : exercises.Max(e => e.Id) + 1;
        exercises.Add(exercise);
        await SaveAsync();
    }

    public async Task UpdateAsync(Exercise exercise)
    {
        List<Exercise> exercises = await EnsureLoadedAsync();
        int index = exercises.FindIndex(e => e.Id == exercise.Id);
        if (index < 0) return;

        exercises[index] = exercise;
        await SaveAsync();
    }

    public async Task DeleteAsync(int id)
    {
        List<Exercise> exercises = await EnsureLoadedAsync();
        exercises.RemoveAll(e => e.Id == id);
        await SaveAsync();
    }

    // ---------- Persistance JSON ----------

    private async Task<List<Exercise>> EnsureLoadedAsync()
    {
        if (_exercises is not null) return _exercises;

        try
        {
            if (File.Exists(_filePath))
            {
                string json = await File.ReadAllTextAsync(_filePath);
                _exercises = JsonSerializer.Deserialize<List<Exercise>>(json) ?? new List<Exercise>();
            }
            else
            {
                // Tout premier lancement : on part d'un petit catalogue d'exemple
                _exercises = CreateSampleExercises();
                await SaveAsync();
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erreur de lecture du JSON : {ex.Message}");
            _exercises = new List<Exercise>();
        }

        return _exercises;
    }

    private async Task SaveAsync()
    {
        try
        {
            string json = JsonSerializer.Serialize(_exercises, _jsonOptions);
            await File.WriteAllTextAsync(_filePath, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Erreur d'écriture du JSON : {ex.Message}");
        }
    }

    private static List<Exercise> CreateSampleExercises()
    {
        int id = 1;
        Exercise Create(string name, string instruction, string muscles, string type, string difficulty) =>
            new() { Id = id++, Name = name, Instruction = instruction, Muscles = muscles, Type = type, Difficulty = difficulty };

        return new List<Exercise>
        {
            Create("Squats", "Pieds écartés largeur d'épaules, fléchissez les genoux en gardant le dos droit. 15 répétitions.",
                   "Jambes · Fessiers", ExerciseTypes.Strength, Difficulties.Medium),
            Create("Pompes", "Mains sous les épaules, descendez la poitrine vers le sol puis poussez. 10 répétitions.",
                   "Pectoraux · Triceps", ExerciseTypes.Strength, Difficulties.Hard),
            Create("Gainage", "Maintenez la position planche 30 secondes, corps aligné, abdominaux serrés.",
                   "Abdominaux", ExerciseTypes.Strength, Difficulties.Medium),
            Create("Fentes avant", "Un grand pas en avant, descendez le genou arrière vers le sol, alternez. 10 par jambe.",
                   "Quadriceps · Fessiers", ExerciseTypes.Strength, Difficulties.Easy),
            Create("Étirement des ischio-jambiers", "Assis, jambe tendue, penchez le buste vers le pied sans forcer.",
                   "Arrière des jambes", ExerciseTypes.Stretching, Difficulties.Easy),
            Create("Étirement des quadriceps", "Debout, attrapez votre cheville et ramenez le talon vers la fesse.",
                   "Avant des cuisses", ExerciseTypes.Stretching, Difficulties.Easy),
            Create("Posture de l'enfant", "À genoux, asseyez-vous sur les talons et allongez les bras devant vous au sol.",
                   "Dos · Épaules", ExerciseTypes.Stretching, Difficulties.Easy)
        };
    }
}

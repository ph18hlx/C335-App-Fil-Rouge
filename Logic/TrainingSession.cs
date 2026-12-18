using app_fil_rouge.Models;

namespace app_fil_rouge.Logic;

/// <summary>
/// Logique d'une séance, sans aucune référence à l'interface :
/// - les exercices sont mélangés (ordre aléatoire),
/// - "Fait"   : l'exercice courant sort de la file,
/// - "Passé"  : l'exercice courant est remis en fin de file (il reviendra),
/// - la séance est finie quand la file est vide.
/// </summary>
public class TrainingSession
{
    // File des exercices restants : Peek() = exercice courant
    private readonly Queue<Exercise> _queue;

    // Ordre de départ (après mélange), utile pour le résumé
    private readonly List<Exercise> _exercises;

    // Nombre de "passés" par exercice (clé = l'objet exercice lui-même)
    private readonly Dictionary<Exercise, int> _skipCounts = new();

    // Horloge injectable : permet de tester la durée sans attendre
    private readonly Func<DateTime> _clock;
    private readonly DateTime _startedAt;
    private DateTime? _endedAt;

    public TrainingSession(IEnumerable<Exercise> exercises, Random? random = null, Func<DateTime>? clock = null)
    {
        _clock = clock ?? (() => DateTime.Now);
        _exercises = Shuffle(exercises.ToList(), random ?? Random.Shared);
        _queue = new Queue<Exercise>(_exercises);

        foreach (Exercise exercise in _exercises)
        {
            _skipCounts[exercise] = 0;
        }

        _startedAt = _clock();
        if (_queue.Count == 0)
        {
            _endedAt = _startedAt;
        }
    }

    /// <summary>Exercice affiché actuellement (null si la séance est terminée).</summary>
    public Exercise? CurrentExercise => _queue.Count > 0 ? _queue.Peek() : null;

    public int TotalCount => _exercises.Count;

    public int DoneCount { get; private set; }

    public int RemainingCount => _queue.Count;

    public bool IsFinished => _queue.Count == 0;

    /// <summary>Temps écoulé depuis le début (figé à la fin de la séance).</summary>
    public TimeSpan Elapsed => (_endedAt ?? _clock()) - _startedAt;

    /// <summary>Ordre des exercices après le mélange.</summary>
    public IReadOnlyList<Exercise> InitialOrder => _exercises;

    public int GetSkipCount(Exercise exercise) =>
        _skipCounts.TryGetValue(exercise, out int count) ? count : 0;

    /// <summary>Bouton « Fait » : l'exercice courant est terminé et ne reviendra plus.</summary>
    public void MarkDone()
    {
        EnsureNotFinished();

        _queue.Dequeue();
        DoneCount++;

        if (_queue.Count == 0)
        {
            _endedAt = _clock();
        }
    }

    /// <summary>Secousse (« Passé ») : l'exercice courant est remis en fin de file.</summary>
    public void MarkSkipped()
    {
        EnsureNotFinished();

        Exercise skipped = _queue.Dequeue();
        _skipCounts[skipped]++;
        _queue.Enqueue(skipped);
    }

    /// <summary>Statistiques de la séance (à afficher quand elle est terminée).</summary>
    public SessionSummary Summary
    {
        get
        {
            int firstTry = _exercises.Count(e => _skipCounts[e] == 0);

            // Exercice le plus difficile = le plus souvent passé (au moins une fois)
            Exercise? hardest = _exercises
                .Where(e => _skipCounts[e] > 0)
                .OrderByDescending(e => _skipCounts[e])
                .FirstOrDefault();

            return new SessionSummary(
                Duration: Elapsed,
                TotalCount: TotalCount,
                FirstTrySuccessCount: firstTry,
                HardestExerciseName: hardest?.Name,
                HardestSkipCount: hardest is null ? 0 : _skipCounts[hardest]);
        }
    }

    /// <summary>Mélange de Fisher-Yates : renvoie une nouvelle liste mélangée.</summary>
    public static List<T> Shuffle<T>(IList<T> items, Random random)
    {
        List<T> result = new(items);
        for (int i = result.Count - 1; i > 0; i--)
        {
            int j = random.Next(i + 1);
            (result[i], result[j]) = (result[j], result[i]);
        }
        return result;
    }

    private void EnsureNotFinished()
    {
        if (IsFinished)
        {
            throw new InvalidOperationException("La séance est déjà terminée.");
        }
    }
}

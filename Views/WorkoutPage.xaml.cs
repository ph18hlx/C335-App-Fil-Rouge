using app_fil_rouge.Controls;
using app_fil_rouge.Logic;
using app_fil_rouge.Models;
using app_fil_rouge.Services;

namespace app_fil_rouge;

/// <summary>
/// Écran de séance (renforcement) :
/// - exercices en ordre aléatoire (TrainingSession),
/// - tap sur la carte → flip vers la consigne,
/// - « Fait » → exercice suivant,
/// - secousse → « Passé » : l'exercice est remis en fin de file,
/// - fin → résumé. L'accéléromètre est arrêté dans OnDisappearing.
/// </summary>
public partial class WorkoutPage : ContentPage
{
    private readonly ExerciseService _service = ExerciseService.Instance;
    private readonly ShakeDetector _shakeDetector;
    private readonly IDispatcherTimer _timer;

    private TrainingSession? _session;
    private bool _isBusy;          // empêche deux actions pendant une animation
    private bool? _isLandscape;

    public WorkoutPage()
    {
        InitializeComponent();

        _shakeDetector = new ShakeDetector(OnShake);

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += (_, _) => UpdateTimer();

        // Sans accéléromètre (certains émulateurs), on propose un bouton à la place
        ShakeHint.IsVisible = ShakeDetector.IsSupported;

        SessionLayout.Apply(RootGrid, HeaderPanel, Card, ActionsScroll, landscape: false);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_session is null)
        {
            List<Exercise> exercises = (await _service.GetAllAsync())
                .Where(e => e.Type == ExerciseTypes.Strength)
                .ToList();

            _session = new TrainingSession(exercises);
            if (_session.IsFinished)
            {
                await DisplayAlert("Aucun exercice", "Ajoutez d'abord des exercices de renforcement.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            ShowCurrentExercise();
        }

        _timer.Start();
        _shakeDetector.Start();
    }

    protected override void OnDisappearing()
    {
        // On quitte l'écran (retour, résumé, app en arrière-plan) : capteur et chrono arrêtés
        _shakeDetector.Stop();
        _timer.Stop();
        base.OnDisappearing();
    }

    // ---------- Actions ----------

    private async void OnDoneClicked(object? sender, EventArgs e)
    {
        if (_session is null || _session.IsFinished || _isBusy) return;
        _isBusy = true;

        _session.MarkDone();

        if (_session.IsFinished)
        {
            await FinishAsync();
            return;   // _isBusy reste à true : plus aucune action possible
        }

        await Card.SlideOutAsync();
        ShowCurrentExercise();
        await Card.SlideInAsync();
        _isBusy = false;
    }

    private async void OnShake()
    {
        await SkipCurrentAsync();
    }

    private async void OnSkipClicked(object? sender, EventArgs e)
    {
        await SkipCurrentAsync();
    }

    private async Task SkipCurrentAsync()
    {
        if (_session?.CurrentExercise is null || _isBusy) return;
        _isBusy = true;

        Exercise skipped = _session.CurrentExercise;
        _session.MarkSkipped();
        ShowFeedback($"« {skipped.Name} » passé : il reviendra plus tard.");

        await Card.WobbleAsync();
        await Card.SlideOutAsync();
        ShowCurrentExercise();
        await Card.SlideInAsync();
        _isBusy = false;
    }

    private async Task FinishAsync()
    {
        _timer.Stop();
        _shakeDetector.Stop();

        Dictionary<string, object> parameters = new() { ["summary"] = _session!.Summary };

        // "../" : la page de séance est remplacée par le résumé (le retour ramène à la liste)
        await Shell.Current.GoToAsync("../workoutSummary", parameters);
    }

    // ---------- Affichage ----------

    private void ShowCurrentExercise()
    {
        if (_session?.CurrentExercise is null) return;

        Card.ShowExercise(_session.CurrentExercise);

        ProgressLabel.Text = $"{_session.DoneCount} / {_session.TotalCount} exercices faits";
        SessionProgress.Progress = (double)_session.DoneCount / _session.TotalCount;

        int skips = _session.GetSkipCount(_session.CurrentExercise);
        QueueLabel.Text = skips == 0
            ? $"{_session.RemainingCount} dans la file"
            : $"{_session.RemainingCount} dans la file · cet exercice a été passé {skips} fois";

        UpdateTimer();
    }

    private void UpdateTimer()
    {
        if (_session is null) return;
        TimerLabel.Text = $"⏱ {SessionSummary.FormatDuration(_session.Elapsed)}";
    }

    private async void ShowFeedback(string message)
    {
        FeedbackLabel.AbortAnimation("FadeTo");
        FeedbackLabel.Text = message;
        FeedbackLabel.Opacity = 1;
        await Task.Delay(1500);
        await FeedbackLabel.FadeTo(0, 500);
    }

    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        bool landscape = Width > Height;
        if (landscape == _isLandscape) return;

        _isLandscape = landscape;
        SessionLayout.Apply(RootGrid, HeaderPanel, Card, ActionsScroll, landscape);
    }
}

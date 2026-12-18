using app_fil_rouge.Controls;
using app_fil_rouge.Logic;
using app_fil_rouge.Models;
using app_fil_rouge.Services;

namespace app_fil_rouge;

/// <summary>
/// Écran d'étirements : même mécanique que la séance (ordre aléatoire, flip, shake, résumé)
/// sur les exercices de type « Stretching », avec en plus un compte à rebours de maintien
/// (30 s par étirement).
/// </summary>
public partial class StretchPage : ContentPage
{
    private const int HoldSeconds = 30;

    private readonly ExerciseService _service = ExerciseService.Instance;
    private readonly ShakeDetector _shakeDetector;
    private readonly IDispatcherTimer _timer;

    private TrainingSession? _session;
    private int _holdRemaining = HoldSeconds;
    private bool _isBusy;
    private bool? _isLandscape;

    public StretchPage()
    {
        InitializeComponent();

        _shakeDetector = new ShakeDetector(OnShake);

        _timer = Dispatcher.CreateTimer();
        _timer.Interval = TimeSpan.FromSeconds(1);
        _timer.Tick += OnTimerTick;

        SkipButton.IsVisible = !ShakeDetector.IsSupported;
        ShakeHint.IsVisible = ShakeDetector.IsSupported;

        SessionLayout.Apply(RootGrid, HeaderPanel, Card, ActionsScroll, landscape: false);
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_session is null)
        {
            List<Exercise> stretches = (await _service.GetAllAsync())
                .Where(e => e.Type == ExerciseTypes.Stretching)
                .ToList();

            _session = new TrainingSession(stretches);
            if (_session.IsFinished)
            {
                await DisplayAlert("Aucun étirement", "Ajoutez d'abord des exercices de type Stretching.", "OK");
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
        // On quitte l'écran : capteur et chrono arrêtés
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
            return;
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
        await Shell.Current.GoToAsync("../stretchSummary", parameters);
    }

    // ---------- Affichage ----------

    private void ShowCurrentExercise()
    {
        if (_session?.CurrentExercise is null) return;

        Card.ShowExercise(_session.CurrentExercise);

        ProgressLabel.Text = $"{_session.DoneCount} / {_session.TotalCount} étirements faits";
        SessionProgress.Progress = (double)_session.DoneCount / _session.TotalCount;

        int skips = _session.GetSkipCount(_session.CurrentExercise);
        QueueLabel.Text = skips == 0
            ? $"{_session.RemainingCount} dans la file"
            : $"{_session.RemainingCount} dans la file · cet étirement a été passé {skips} fois";

        // Nouveau maintien pour chaque étirement affiché
        _holdRemaining = HoldSeconds;
        UpdateHold();
        UpdateTimer();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        UpdateTimer();

        if (_holdRemaining > 0)
        {
            _holdRemaining--;
            UpdateHold();
        }
    }

    private void UpdateTimer()
    {
        if (_session is null) return;
        TimerLabel.Text = $"⏱ {SessionSummary.FormatDuration(_session.Elapsed)}";
    }

    private void UpdateHold()
    {
        HoldProgress.Progress = (double)(HoldSeconds - _holdRemaining) / HoldSeconds;
        HoldLabel.Text = _holdRemaining > 0
            ? $"Tenez la position : {_holdRemaining} s"
            : "✓ Position tenue ! Appuyez sur « Fait »";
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

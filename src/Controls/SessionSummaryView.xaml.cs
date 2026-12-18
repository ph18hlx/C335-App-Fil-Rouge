using app_fil_rouge.Logic;

namespace app_fil_rouge.Controls;

public partial class SessionSummaryView : ContentView
{
    public SessionSummaryView()
    {
        InitializeComponent();
    }

    /// <summary>Remplit les 4 tuiles avec les statistiques de la séance.</summary>
    public void Show(SessionSummary summary)
    {
        DurationLabel.Text = summary.DurationText;
        SuccessPercentLabel.Text = $"{summary.SuccessPercent} %";
        SuccessBar.Progress = summary.SuccessPercent / 100.0;
        FirstTryLabel.Text = $"{summary.FirstTrySuccessCount} / {summary.TotalCount}";

        if (summary.HardestExerciseName is null)
        {
            HardestLabel.Text = "Aucun";
            HardestCountLabel.Text = "Aucun exercice passé, bravo !";
        }
        else
        {
            HardestLabel.Text = summary.HardestExerciseName;
            HardestCountLabel.Text = summary.HardestSkipCount == 1
                ? "Passé 1 fois"
                : $"Passé {summary.HardestSkipCount} fois";
        }
    }
}

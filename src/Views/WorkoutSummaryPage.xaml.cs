using app_fil_rouge.Logic;

namespace app_fil_rouge;

/// <summary>
/// Résumé de fin de séance. Le <see cref="SessionSummary"/> est reçu comme paramètre
/// de navigation (objet passé dans un dictionnaire, clé "summary").
/// </summary>
public partial class WorkoutSummaryPage : ContentPage, IQueryAttributable
{
    public WorkoutSummaryPage()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("summary", out object? value) && value is SessionSummary summary)
        {
            SummaryView.Show(summary);
            MessageLabel.Text = GetMessage(summary.SuccessPercent);
        }
    }

    internal static string GetMessage(int successPercent) => successPercent switch
    {
        >= 80 => "Excellent travail, tout s'est enchaîné !",
        >= 50 => "Bien joué, continuez comme ça !",
        _ => "Courage : chaque séance compte, ça viendra !"
    };

    private async void OnRestartClicked(object? sender, EventArgs e)
    {
        // Remplace le résumé par une nouvelle séance (nouvel ordre aléatoire)
        await Shell.Current.GoToAsync("../workout");
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}

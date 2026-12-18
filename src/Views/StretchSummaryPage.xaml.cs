using app_fil_rouge.Logic;

namespace app_fil_rouge;

/// <summary>Résumé de fin d'étirements (mêmes statistiques que la séance).</summary>
public partial class StretchSummaryPage : ContentPage, IQueryAttributable
{
    public StretchSummaryPage()
    {
        InitializeComponent();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("summary", out object? value) && value is SessionSummary summary)
        {
            SummaryView.Show(summary);
            MessageLabel.Text = summary.SuccessPercent >= 80
                ? "Votre corps vous dit merci !"
                : "Bien joué : la souplesse vient avec la régularité.";
        }
    }

    private async void OnRestartClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("../stretch");
    }

    private async void OnBackClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}

using app_fil_rouge.Controls;
using app_fil_rouge.Logic;

namespace app_fil_rouge;

/// <summary>Ligne affichée pour une zone d'effort (données prêtes pour le XAML).</summary>
public record ZoneDisplay(string Name, string PercentText, string BpmText, Color Color, Color LightColor);

/// <summary>
/// Écran IMC & zones d'effort (CDC 2.3).
/// Les calculs sont faits par <see cref="HealthCalculator"/> (testé unitairement) ;
/// cette page ne fait que lire les champs et afficher les résultats en couleur.
/// Les dernières valeurs saisies sont mémorisées avec Preferences.
/// </summary>
public partial class HealthPage : ContentPage
{
    private const string WeightKey = "health_weight";
    private const string HeightKey = "health_height";
    private const string AgeKey = "health_age";

    public HealthPage()
    {
        InitializeComponent();

        WeightEntry.Text = Preferences.Default.Get(WeightKey, string.Empty);
        HeightEntry.Text = Preferences.Default.Get(HeightKey, string.Empty);
        AgeEntry.Text = Preferences.Default.Get(AgeKey, string.Empty);

        // Si des valeurs étaient déjà enregistrées, on affiche directement les résultats
        if (!string.IsNullOrEmpty(WeightEntry.Text))
        {
            Calculate(showErrors: false);
        }
    }

    private void OnCalculateClicked(object? sender, EventArgs e)
    {
        // Ferme le clavier
        WeightEntry.Unfocus();
        HeightEntry.Unfocus();
        AgeEntry.Unfocus();

        Calculate(showErrors: true);
    }

    private void Calculate(bool showErrors)
    {
        List<string> errors = HealthCalculator.Validate(
            WeightEntry.Text, HeightEntry.Text, AgeEntry.Text,
            out double weight, out double height, out int age);

        if (errors.Count > 0)
        {
            ErrorLabel.Text = string.Join("\n", errors);
            ErrorLabel.IsVisible = showErrors;
            ResultsPanel.IsVisible = false;
            return;
        }

        ErrorLabel.IsVisible = false;
        Preferences.Default.Set(WeightKey, (WeightEntry.Text ?? string.Empty).Trim());
        Preferences.Default.Set(HeightKey, (HeightEntry.Text ?? string.Empty).Trim());
        Preferences.Default.Set(AgeKey, (AgeEntry.Text ?? string.Empty).Trim());

        ShowBmi(HealthCalculator.CalculateBmi(weight, height));
        ShowZones(age);
        ResultsPanel.IsVisible = true;
    }

    private void ShowBmi(double bmi)
    {
        BmiCategory category = HealthCalculator.GetBmiCategory(bmi);
        Color color = AppColors.ForBmiCategory(category);

        BmiValueLabel.Text = bmi.ToString("0.0");
        BmiValueLabel.TextColor = color;
        BmiCategoryLabel.Text = HealthCalculator.GetCategoryLabel(category);
        BmiCategoryBadge.BackgroundColor = color;

        // Met en avant la catégorie courante sur l'échelle
        ScaleUnder.Opacity = category == BmiCategory.Underweight ? 1 : 0.35;
        ScaleNormal.Opacity = category == BmiCategory.Normal ? 1 : 0.35;
        ScaleOver.Opacity = category == BmiCategory.Overweight ? 1 : 0.35;
        ScaleObese.Opacity = category == BmiCategory.Obese ? 1 : 0.35;
    }

    private void ShowZones(int age)
    {
        MaxHeartRateLabel.Text = $"FC max : {HealthCalculator.CalculateMaxHeartRate(age)} bpm";

        List<ZoneDisplay> rows = HealthCalculator.GetHeartRateZones(age)
            .Select((zone, index) =>
            {
                Color color = AppColors.ForHeartRateZone(index);
                return new ZoneDisplay(
                    zone.Name,
                    $"{zone.MinPercent} – {zone.MaxPercent} % de la FC max",
                    $"{zone.MinBpm} – {zone.MaxBpm} bpm",
                    color,
                    color.WithAlpha(0.15f));
            })
            .ToList();

        BindableLayout.SetItemsSource(ZonesList, rows);
    }
}

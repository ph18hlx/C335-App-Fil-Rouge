using app_fil_rouge.Controls;
using app_fil_rouge.Models;
using app_fil_rouge.Services;

namespace app_fil_rouge;

/// <summary>
/// Fiche d'un exercice. Reçoit son identifiant en paramètre de navigation (?exerciseId=…).
/// Permet d'aller vers l'édition ou de supprimer (avec confirmation).
/// </summary>
public partial class ExerciseDetailPage : ContentPage, IQueryAttributable
{
    private readonly ExerciseService _service = ExerciseService.Instance;
    private int _exerciseId;

    public ExerciseDetailPage()
    {
        InitializeComponent();
    }

    // Appelé par Shell avec les paramètres de l'URL de navigation
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("exerciseId", out object? value)
            && int.TryParse(value?.ToString(), out int id))
        {
            _exerciseId = id;
        }
    }

    // Rechargé à chaque affichage : la fiche est à jour après une modification
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        Exercise? exercise = await _service.GetByIdAsync(_exerciseId);
        if (exercise is null)
        {
            await DisplayAlert("Introuvable", "Cet exercice n'existe plus.", "OK");
            await Shell.Current.GoToAsync("..");
            return;
        }

        NameLabel.Text = exercise.Name;
        TypeLabel.Text = exercise.Type;
        DifficultyLabel.Text = exercise.Difficulty;
        DifficultyDot.Color = AppColors.ForDifficulty(exercise.Difficulty);
        InstructionLabel.Text = exercise.Instruction;
        MusclesLabel.Text = exercise.Muscles;
        MusclesCard.IsVisible = !string.IsNullOrWhiteSpace(exercise.Muscles);
    }

    private async void OnEditClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"form?exerciseId={_exerciseId}");
    }

    private async void OnDeleteClicked(object? sender, EventArgs e)
    {
        bool confirm = await DisplayAlert("Supprimer l'exercice",
            $"Voulez-vous vraiment supprimer « {NameLabel.Text} » ?\nCette action est définitive.",
            "Supprimer", "Annuler");
        if (!confirm) return;

        await _service.DeleteAsync(_exerciseId);
        await Shell.Current.GoToAsync("..");   // retour à la liste
    }
}

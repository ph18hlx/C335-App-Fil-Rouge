using app_fil_rouge.Logic;
using app_fil_rouge.Models;
using app_fil_rouge.Services;

namespace app_fil_rouge;

/// <summary>
/// Formulaire d'ajout / d'édition.
/// - sans paramètre          → ajout d'un nouvel exercice,
/// - avec ?exerciseId=…      → édition de l'exercice existant (champs pré-remplis).
/// Validation : nom et consigne obligatoires, 255 caractères max (message d'erreur sous le champ).
/// </summary>
public partial class ExerciseFormPage : ContentPage, IQueryAttributable
{
    private readonly ExerciseService _service = ExerciseService.Instance;

    // null = ajout ; sinon identifiant de l'exercice à éditer
    private int? _exerciseId;
    private bool _isLoaded;

    public ExerciseFormPage()
    {
        InitializeComponent();

        TypePicker.ItemsSource = ExerciseTypes.All;
        DifficultyPicker.ItemsSource = Difficulties.All;
        TypePicker.SelectedItem = ExerciseTypes.Strength;
        DifficultyPicker.SelectedItem = Difficulties.Medium;
        ModeLabel.Text = "Nouvel exercice";
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("exerciseId", out object? value)
            && int.TryParse(value?.ToString(), out int id))
        {
            _exerciseId = id;
            Title = "Modifier l'exercice";
            ModeLabel.Text = $"Modification de l'exercice n° {id}";
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // On ne pré-remplit qu'une seule fois (sinon on écraserait la saisie en cours)
        if (_isLoaded || _exerciseId is null) return;
        _isLoaded = true;

        Exercise? exercise = await _service.GetByIdAsync(_exerciseId.Value);
        if (exercise is null)
        {
            await DisplayAlert("Introuvable", "Cet exercice n'existe plus.", "OK");
            await Shell.Current.GoToAsync("..");
            return;
        }

        NameEntry.Text = exercise.Name;
        InstructionEditor.Text = exercise.Instruction;
        MusclesEntry.Text = exercise.Muscles;
        TypePicker.SelectedItem = exercise.Type;
        DifficultyPicker.SelectedItem = exercise.Difficulty;
    }

    // Compteurs de caractères mis à jour en direct (rouge au-delà de 255)
    private void OnTextChanged(object? sender, TextChangedEventArgs e)
    {
        UpdateCounter(NameCounter, NameEntry.Text);
        UpdateCounter(InstructionCounter, InstructionEditor.Text);
        UpdateCounter(MusclesCounter, MusclesEntry.Text);
    }

    private static void UpdateCounter(Label counter, string? text)
    {
        int length = text?.Trim().Length ?? 0;
        counter.Text = $"{length} / {Exercise.MaxTextLength}";
        counter.TextColor = length > Exercise.MaxTextLength
            ? Color.FromArgb("#EF4444")
            : Color.FromArgb("#6B7280");
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        // 1) Validation de chaque champ
        bool nameOk = ShowError(NameError, ExerciseValidator.ValidateText(NameEntry.Text, "Le nom"));
        bool instructionOk = ShowError(InstructionError,
            ExerciseValidator.ValidateText(InstructionEditor.Text, "La consigne"));
        bool musclesOk = ShowError(MusclesError,
            ExerciseValidator.ValidateText(MusclesEntry.Text, "Le champ muscles", required: false));

        if (!nameOk || !instructionOk || !musclesOk)
        {
            await DisplayAlert("Formulaire incomplet", "Corrigez les champs indiqués en rouge.", "OK");
            return;
        }

        // 2) Construction de l'exercice
        Exercise exercise = new()
        {
            Id = _exerciseId ?? 0,
            Name = NameEntry.Text!.Trim(),
            Instruction = InstructionEditor.Text!.Trim(),
            Muscles = MusclesEntry.Text?.Trim() ?? string.Empty,
            Type = TypePicker.SelectedItem as string ?? ExerciseTypes.Strength,
            Difficulty = DifficultyPicker.SelectedItem as string ?? Difficulties.Medium
        };

        // 3) Enregistrement (JSON) puis retour à la page précédente
        if (_exerciseId is null)
        {
            await _service.AddAsync(exercise);
        }
        else
        {
            await _service.UpdateAsync(exercise);
        }

        await Shell.Current.GoToAsync("..");
    }

    private async void OnCancelClicked(object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    /// <summary>Affiche (ou masque) le message d'erreur. Renvoie true si le champ est valide.</summary>
    private static bool ShowError(Label errorLabel, string? message)
    {
        errorLabel.Text = message;
        errorLabel.IsVisible = message is not null;
        return message is null;
    }
}

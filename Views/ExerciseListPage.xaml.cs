using app_fil_rouge.Logic;
using app_fil_rouge.Models;
using app_fil_rouge.Services;

namespace app_fil_rouge;

/// <summary>
/// Page d'accueil : catalogue des exercices (recherche + filtre par type),
/// accès au formulaire d'ajout, aux fiches et aux deux modes séance.
/// </summary>
public partial class ExerciseListPage : ContentPage
{
    private readonly ExerciseService _service = ExerciseService.Instance;

    // Toute la "base" d'exercices (source de vérité, jamais modifiée par le filtre)
    private List<Exercise> _all = new();

    // Filtre de type courant : null = Tous
    private string? _typeFilter;

    public ExerciseListPage()
    {
        InitializeComponent();
        ArrangeControls(wide: false);
    }

    // Rechargé à chaque retour sur la page (après un ajout, une édition ou une suppression)
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _all = await _service.GetAllAsync();
        ApplyFilters();
    }

    // ---------- Recherche + filtre de type combinés ----------
    private void ApplyFilters()
    {
        List<Exercise> result = ExerciseFilter.Apply(_all, SearchEntry.Text, _typeFilter);

        ExerciseCollection.ItemsSource = result;

        // État vide : deux messages différents
        EmptyLabel.Text = _all.Count == 0
            ? "Aucun exercice pour le moment.\nAjoutez-en un avec le bouton +."
            : "Aucun exercice ne correspond à votre recherche.";

        CountLabel.Text = result.Count <= 1
            ? $"{result.Count} exercice"
            : $"{result.Count} exercices";
    }

    // ---------- Responsive ----------
    // Téléphone portrait : 1 colonne, recherche / filtre / boutons empilés.
    // Écran large (tablette, paysage) : 2-3 colonnes, recherche et filtre côte à côte.
    private bool? _isWide;

    private void OnPageSizeChanged(object? sender, EventArgs e)
    {
        int span = Width switch
        {
            >= 900 => 3,
            >= 600 => 2,
            _ => 1
        };
        if (ListLayout.Span != span)
        {
            ListLayout.Span = span;
        }

        bool wide = Width >= 600;
        if (wide != _isWide)
        {
            ArrangeControls(wide);
        }
    }

    private void ArrangeControls(bool wide)
    {
        _isWide = wide;

        ControlsGrid.RowDefinitions.Clear();
        ControlsGrid.ColumnDefinitions.Clear();
        ControlsGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        ControlsGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
        ControlsGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));

        if (wide)
        {
            ControlsGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            Place(SearchBox, row: 0, column: 0);
            Place(FilterBox, row: 0, column: 1);
            Place(ButtonsBox, row: 1, column: 0, columnSpan: 2);
        }
        else
        {
            ControlsGrid.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            Place(SearchBox, row: 0, column: 0);
            Place(FilterBox, row: 1, column: 0);
            Place(ButtonsBox, row: 2, column: 0);
        }
    }

    private static void Place(View view, int row, int column, int columnSpan = 1)
    {
        Grid.SetRow(view, row);
        Grid.SetColumn(view, column);
        Grid.SetColumnSpan(view, columnSpan);
    }

    // ---------- Évènements ----------
    private void OnSearchTextChanged(object? sender, TextChangedEventArgs e)
    {
        ApplyFilters();
    }

    private void OnFilterTapped(object? sender, TappedEventArgs e)
    {
        string? choice = e.Parameter as string;
        _typeFilter = choice == "Tous" ? null : choice;
        UpdateSegmentStyles();
        ApplyFilters();
    }

    private async void OnAddTapped(object? sender, TappedEventArgs e)
    {
        // Pas de paramètre = mode ajout
        await Shell.Current.GoToAsync("form");
    }

    private async void OnExerciseTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is not Exercise exercise) return;

        // Navigation avec paramètre : l'identifiant de l'exercice
        await Shell.Current.GoToAsync($"detail?exerciseId={exercise.Id}");
    }

    private async void OnStartWorkoutClicked(object? sender, EventArgs e)
    {
        await StartSessionAsync(ExerciseTypes.Strength, "workout");
    }

    private async void OnStartStretchClicked(object? sender, EventArgs e)
    {
        await StartSessionAsync(ExerciseTypes.Stretching, "stretch");
    }

    private async Task StartSessionAsync(string type, string route)
    {
        if (!_all.Any(ex => ex.Type == type))
        {
            await DisplayAlert("Aucun exercice",
                $"Ajoutez d'abord au moins un exercice de type « {type} ».", "OK");
            return;
        }

        await Shell.Current.GoToAsync(route);
    }

    // Met en surbrillance le segment actif
    private void UpdateSegmentStyles()
    {
        Color blue = Color.FromArgb("#4263EB");
        Color gray = Color.FromArgb("#4B5563");

        void Style(Border segment, Label label, bool active)
        {
            segment.BackgroundColor = active ? Colors.White : Colors.Transparent;
            label.TextColor = active ? blue : gray;
            label.FontAttributes = active ? FontAttributes.Bold : FontAttributes.None;
        }

        Style(SegAll, LblAll, _typeFilter is null);
        Style(SegStrength, LblStrength, _typeFilter == ExerciseTypes.Strength);
        Style(SegStretch, LblStretch, _typeFilter == ExerciseTypes.Stretching);
    }
}

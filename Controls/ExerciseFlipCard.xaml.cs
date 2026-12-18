using app_fil_rouge.Models;

namespace app_fil_rouge.Controls;

/// <summary>
/// Carte d'exercice avec ses animations :
/// - FlipAsync()    : retournement (rotation Y) nom ⇄ consigne,
/// - SlideInAsync() : arrivée de l'exercice suivant (glissement + fondu),
/// - WobbleAsync()  : petite secousse visuelle quand l'exercice est « passé ».
/// </summary>
public partial class ExerciseFlipCard : ContentView
{
    private static readonly Color FrontBackground = Colors.White;
    private static readonly Color BackBackground = Color.FromArgb("#4263EB");

    private Exercise? _exercise;
    private bool _isAnimating;

    public ExerciseFlipCard()
    {
        InitializeComponent();
    }

    /// <summary>true quand la consigne (verso) est affichée.</summary>
    public bool IsShowingInstruction { get; private set; }

    /// <summary>Affiche un exercice, côté recto (nom), sans animation.</summary>
    public void ShowExercise(Exercise exercise)
    {
        _exercise = exercise;
        ShowFront();
    }

    /// <summary>Animation de retournement : la carte tourne de 90°, on change le contenu, puis elle revient.</summary>
    public async Task FlipAsync()
    {
        if (_exercise is null || _isAnimating) return;
        _isAnimating = true;

        await CardBorder.RotateYTo(90, 180, Easing.CubicIn);

        if (IsShowingInstruction) ShowFront();
        else ShowBack();

        CardBorder.RotationY = -90;
        await CardBorder.RotateYTo(0, 180, Easing.CubicOut);

        _isAnimating = false;
    }

    /// <summary>L'exercice suivant arrive par la droite.</summary>
    public async Task SlideInAsync()
    {
        double distance = Width > 0 ? Width : 400;
        CardBorder.TranslationX = distance;
        CardBorder.Opacity = 0;

        await Task.WhenAll(
            CardBorder.TranslateTo(0, 0, 250, Easing.CubicOut),
            CardBorder.FadeTo(1, 250));
    }

    /// <summary>La carte part vers la gauche (avant de passer à l'exercice suivant).</summary>
    public async Task SlideOutAsync()
    {
        double distance = Width > 0 ? Width : 400;
        await Task.WhenAll(
            CardBorder.TranslateTo(-distance, 0, 200, Easing.CubicIn),
            CardBorder.FadeTo(0, 200));
    }

    /// <summary>Secousse gauche/droite pour montrer qu'un exercice est « passé ».</summary>
    public async Task WobbleAsync()
    {
        for (int i = 0; i < 2; i++)
        {
            await CardBorder.TranslateTo(-15, 0, 50);
            await CardBorder.TranslateTo(15, 0, 50);
        }
        await CardBorder.TranslateTo(0, 0, 50);
    }

    private async void OnCardTapped(object? sender, TappedEventArgs e)
    {
        await FlipAsync();
    }

    private void ShowFront()
    {
        if (_exercise is null) return;

        IsShowingInstruction = false;
        CardBorder.BackgroundColor = FrontBackground;
        SideLabel.Text = "EXERCICE";
        SideLabel.TextColor = AppColors.Brand;
        MainLabel.Text = _exercise.Name;
        MainLabel.FontSize = 26;
        MainLabel.TextColor = Color.FromArgb("#111827");
        DetailLabel.Text = _exercise.Muscles;
        DetailLabel.TextColor = AppColors.Muted;
        DetailLabel.IsVisible = !string.IsNullOrWhiteSpace(_exercise.Muscles);
        HintLabel.Text = "👆 Touchez pour voir la consigne";
        HintLabel.TextColor = Color.FromArgb("#6B7280");
    }

    private void ShowBack()
    {
        if (_exercise is null) return;

        IsShowingInstruction = true;
        CardBorder.BackgroundColor = BackBackground;
        SideLabel.Text = "CONSIGNE";
        SideLabel.TextColor = Colors.White;
        MainLabel.Text = _exercise.Instruction;
        MainLabel.FontSize = 18;
        MainLabel.TextColor = Colors.White;
        DetailLabel.Text = _exercise.Name;
        DetailLabel.TextColor = Color.FromArgb("#C7D2FE");
        DetailLabel.IsVisible = true;
        HintLabel.Text = "👆 Touchez pour revenir au nom";
        HintLabel.TextColor = Color.FromArgb("#C7D2FE");
    }
}

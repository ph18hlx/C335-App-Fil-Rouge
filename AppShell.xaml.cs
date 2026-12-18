namespace app_fil_rouge;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Pages secondaires (hors onglets), ouvertes avec Shell.Current.GoToAsync("nom-de-route")
        Routing.RegisterRoute("detail", typeof(ExerciseDetailPage));
        Routing.RegisterRoute("form", typeof(ExerciseFormPage));
        Routing.RegisterRoute("workout", typeof(WorkoutPage));
        Routing.RegisterRoute("workoutSummary", typeof(WorkoutSummaryPage));
        Routing.RegisterRoute("stretch", typeof(StretchPage));
        Routing.RegisterRoute("stretchSummary", typeof(StretchSummaryPage));
    }
}
namespace app_fil_rouge;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Les maquettes sont en thème clair : on force le thème clair
        // (sinon, en mode sombre, certains textes deviendraient blancs sur fond blanc).
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState)
        => new Window(new AppShell());
}

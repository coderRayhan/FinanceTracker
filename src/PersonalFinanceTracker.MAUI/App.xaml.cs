namespace PersonalFinanceTracker.MAUI;

public partial class App : Microsoft.Maui.Controls.Application
{
    private readonly IServiceProvider _services;

    // Inject IServiceProvider, NOT AppShell. If AppShell were a constructor parameter, DI would build it
    // before InitializeComponent() below has loaded App.xaml, so {StaticResource ...} lookups in the Shell would fail.
    public App(IServiceProvider services)
    {
        InitializeComponent();
        _services = services;
    }

    // Phase 2 swaps this for a Login/Dashboard decision based on the Firebase session.
    protected override Window CreateWindow(IActivationState? activationState) =>
        new(_services.GetRequiredService<AppShell>());
}
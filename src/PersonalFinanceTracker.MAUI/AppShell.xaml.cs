using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.MAUI.ViewModels;
using PersonalFinanceTracker.MAUI.Views;

namespace PersonalFinanceTracker.MAUI;

public partial class AppShell : Shell
{
    public AppShell(ShellViewModel viewModel, IAuthService auth)
    {
        InitializeComponent();
        BindingContext = viewModel;

        // Pushed pages (not part of the tab bar).
        Routing.RegisterRoute("recurring", typeof(RecurringPage));

        // Session check at startup: signed-in users go straight to the tabs, everyone else sees Login.
        CurrentItem = auth.IsSignedIn ? MainTabs : LoginTab;

        // If the session ends for any reason (sign-out, revoked token), fall back to Login.
        auth.AuthStateChanged += (_, user) =>
        {
            if (user is null)
                MainThread.BeginInvokeOnMainThread(async () => await GoToAsync("//login"));
        };
    }
}
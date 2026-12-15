using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.MAUI.ViewModels;

namespace PersonalFinanceTracker.MAUI;

public partial class AppShell : Shell
{
    public AppShell(ShellViewModel viewModel, IAuthService auth)
    {
        InitializeComponent();
        BindingContext = viewModel;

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
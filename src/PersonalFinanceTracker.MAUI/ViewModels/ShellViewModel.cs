using CommunityToolkit.Mvvm.Input;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.MAUI.Helpers;

namespace PersonalFinanceTracker.MAUI.ViewModels;

/// <summary>Backs the shared top bar: the three-dot menu with Sign Out.</summary>
public sealed partial class ShellViewModel : BaseViewModel
{
    private const string RecurringLabel = "Recurring entries";
    private const string SignOutLabel = "Sign Out";

    private readonly IAuthService _auth;
    private readonly INavigationService _navigation;
    private readonly IDialogService _dialogs;

    public ShellViewModel(IAuthService auth, INavigationService navigation, IDialogService dialogs)
    {
        _auth = auth;
        _navigation = navigation;
        _dialogs = dialogs;
    }

    [RelayCommand]
    private async Task ShowMenuAsync()
    {
        var choice = await _dialogs.ShowActionSheetAsync("Cancel", RecurringLabel, SignOutLabel);
        if (choice == RecurringLabel)
            await _navigation.GoToRecurringAsync();
        else if (choice == SignOutLabel)
            await SignOutAsync();
    }

    private async Task SignOutAsync()
    {
        var result = await _auth.SignOutAsync();
        if (result.IsFailure)
        {
            await _dialogs.ShowAlertAsync("Sign out failed", result.Error.Message, "OK");
            return;
        }
        await _navigation.GoToLoginAsync();
    }
}
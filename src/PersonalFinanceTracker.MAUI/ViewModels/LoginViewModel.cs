using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.MAUI.Helpers;

namespace PersonalFinanceTracker.MAUI.ViewModels;

public sealed partial class LoginViewModel : BaseViewModel
{
    private readonly IAuthService _auth;
    private readonly INavigationService _navigation;

    [ObservableProperty] private string _email = string.Empty;
    [ObservableProperty] private string _password = string.Empty;

    public LoginViewModel(IAuthService auth, INavigationService navigation)
    {
        _auth = auth;
        _navigation = navigation;
        Title = "Sign In";
    }

    // The generated AsyncRelayCommand is disabled while it runs, which prevents duplicate submissions.
    [RelayCommand]
    private async Task SignInAsync()
    {
        ErrorMessage = null;
        IsBusy = true;
        try
        {
            var result = await _auth.SignInAsync(Email.Trim(), Password);
            if (result.IsFailure)
            {
                ErrorMessage = result.Error.Message;
                return;
            }

            Password = string.Empty;
            await _navigation.GoToMainAsync();
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>Called when the page appears (e.g. after sign-out) so no credentials linger on screen.</summary>
    public void Reset()
    {
        Password = string.Empty;
        ErrorMessage = null;
    }
}

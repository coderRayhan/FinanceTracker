namespace PersonalFinanceTracker.MAUI.Helpers;

public interface INavigationService
{
    Task GoToLoginAsync();
    Task GoToMainAsync();
    Task GoToRecurringAsync();
}

/// <summary>Absolute Shell routes: "//login" and "//main" replace the whole navigation stack (no back button into login).</summary>
public sealed class NavigationService : INavigationService
{
    public Task GoToLoginAsync() => Shell.Current.GoToAsync("//login");
    public Task GoToMainAsync() => Shell.Current.GoToAsync("//main");
    public Task GoToRecurringAsync() => Shell.Current.GoToAsync("recurring");
}
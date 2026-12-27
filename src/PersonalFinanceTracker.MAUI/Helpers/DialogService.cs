namespace PersonalFinanceTracker.MAUI.Helpers;

public interface IDialogService
{
    Task<string?> ShowActionSheetAsync(string cancel, params string[] buttons);
    Task ShowAlertAsync(string title, string message, string cancel);
    Task<bool> ConfirmAsync(string title, string message, string accept, string cancel);
    Task<string?> PromptAsync(string title, string message, string accept, string cancel, string initialValue);
}

public sealed class DialogService : IDialogService
{
    public Task<string?> ShowActionSheetAsync(string cancel, params string[] buttons) =>
        Shell.Current.DisplayActionSheetAsync(string.Empty, cancel, null, buttons);

    public Task ShowAlertAsync(string title, string message, string cancel) =>
        Shell.Current.DisplayAlertAsync(title, message, cancel);

    public Task<bool> ConfirmAsync(string title, string message, string accept, string cancel) =>
        Shell.Current.DisplayAlertAsync(title, message, accept, cancel);

    public Task<string?> PromptAsync(string title, string message, string accept, string cancel, string initialValue) =>
        Shell.Current.DisplayPromptAsync(title, message, accept, cancel, null, -1, Keyboard.Numeric, initialValue)!;
}
using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersonalFinanceTracker.Application.DTOs;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Models;
using PersonalFinanceTracker.MAUI.Helpers;

namespace PersonalFinanceTracker.MAUI.ViewModels;

public sealed class RecurringItemViewModel
{
    public RecurringItemViewModel(RecurringDto dto, Func<RecurringItemViewModel, Task> edit, Func<RecurringItemViewModel, Task> stop)
    {
        Id = dto.Id;
        Label = dto.Label;
        Amount = dto.Amount;
        AmountText = MoneyFormatter.Format(dto.Amount);
        var month = CultureInfo.InvariantCulture.DateTimeFormat.GetMonthName(dto.NextDue.Month);
        KindText = dto.Kind switch
        {
            RecurringKind.Income => "Income",
            RecurringKind.Expense => "Expense",
            _ => "Expected expense"
        };
        NextText = $"{KindText} · next {month} {dto.NextDue.Year}";
        AccentColor = dto.Kind switch
        {
            RecurringKind.Income => Color.FromArgb("#15803D"),
            RecurringKind.Expense => Color.FromArgb("#DC2626"),
            _ => Color.FromArgb("#1D4ED8")
        };
        EditCommand = new AsyncRelayCommand(() => edit(this));
        StopCommand = new AsyncRelayCommand(() => stop(this));
    }

    public string Id { get; }
    public string Label { get; }
    public decimal Amount { get; }
    public string AmountText { get; }
    public string KindText { get; }
    public string NextText { get; }
    public Color AccentColor { get; }
    public IAsyncRelayCommand EditCommand { get; }
    public IAsyncRelayCommand StopCommand { get; }
}

public sealed partial class RecurringViewModel : BaseViewModel
{
    private readonly IRecurringService _recurring;
    private readonly IDialogService _dialogs;

    [ObservableProperty] private bool _isEmpty;

    public RecurringViewModel(IRecurringService recurring, IDialogService dialogs)
    {
        _recurring = recurring;
        _dialogs = dialogs;
        Title = "Recurring entries";
    }

    public ObservableCollection<RecurringItemViewModel> Items { get; } = new();

    [RelayCommand]
    public async Task LoadAsync()
    {
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var result = await _recurring.GetAllAsync();
            Items.Clear();
            if (result.IsFailure) { ErrorMessage = result.Error.Message; }
            else foreach (var dto in result.Value!) Items.Add(new RecurringItemViewModel(dto, EditAsync, StopAsync));
            IsEmpty = Items.Count == 0 && !HasError;
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task EditAsync(RecurringItemViewModel item)
    {
        var text = await _dialogs.PromptAsync("Change amount",
            $"New monthly amount for \"{item.Label}\". It applies to future months only.", "Save", "Cancel",
            MoneyFormatter.ToInput(item.Amount));
        if (string.IsNullOrWhiteSpace(text)) return;

        if (!MoneyFormatter.TryParse(text, out var amount))
        {
            await _dialogs.ShowAlertAsync("Invalid amount", "Enter a number greater than zero.", "OK");
            return;
        }

        var result = await _recurring.UpdateAmountAsync(item.Id, amount);
        if (result.IsFailure)
        {
            await _dialogs.ShowAlertAsync("Could not update", result.Error.Message, "OK");
            return;
        }
        await LoadAsync();
    }

    private async Task StopAsync(RecurringItemViewModel item)
    {
        var confirmed = await _dialogs.ConfirmAsync("Stop repeating",
            $"Stop adding \"{item.Label}\" every month? Entries that already exist are kept.", "Stop", "Cancel");
        if (!confirmed) return;

        var result = await _recurring.DeleteAsync(item.Id);
        if (result.IsFailure)
        {
            await _dialogs.ShowAlertAsync("Could not stop", result.Error.Message, "OK");
            return;
        }
        await LoadAsync();
    }
}

using CommunityToolkit.Mvvm.Input;
using PersonalFinanceTracker.Application.DTOs;
using PersonalFinanceTracker.MAUI.Helpers;

namespace PersonalFinanceTracker.MAUI.ViewModels;

/// <summary>One row in the list. Carries its own Edit/Delete commands so the row template binds simply.</summary>
public sealed class RecordItemViewModel
{
    public RecordItemViewModel(RecordDto dto, Func<RecordItemViewModel, Task> edit, Func<RecordItemViewModel, Task> delete)
    {
        Id = dto.Id;
        Label = dto.Label;
        Amount = dto.Amount;
        AmountText = MoneyFormatter.Format(dto.Amount);
        EditCommand = new AsyncRelayCommand(() => edit(this));
        DeleteCommand = new AsyncRelayCommand(() => delete(this));
    }

    public string Id { get; }
    public string Label { get; }
    public decimal Amount { get; }
    public string AmountText { get; }
    public IAsyncRelayCommand EditCommand { get; }
    public IAsyncRelayCommand DeleteCommand { get; }
}

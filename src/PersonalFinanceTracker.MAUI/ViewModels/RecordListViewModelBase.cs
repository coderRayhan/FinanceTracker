using System.Collections.ObjectModel;
using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersonalFinanceTracker.Application.Common;
using PersonalFinanceTracker.Application.DTOs;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Models;
using PersonalFinanceTracker.MAUI.Helpers;

namespace PersonalFinanceTracker.MAUI.ViewModels;

/// <summary>
/// Shared logic for the Income and Expenses pages: month/year selection, loading, total, and the
/// add/edit form. New records always use the period selected when the form was opened.
/// </summary>
public abstract partial class RecordListViewModelBase : BaseViewModel
{
    private readonly IDialogService _dialogs;
    private readonly bool _ready;
    private Period _formPeriod;
    private string? _editingId;

    [ObservableProperty] private int _monthIndex;
    [ObservableProperty] private int _selectedYear;
    [ObservableProperty] private string _totalText = MoneyFormatter.Format(0);
    [ObservableProperty] private string _countText = string.Empty;
    [ObservableProperty] private bool _isEmpty;
    [ObservableProperty] private bool _isExpectedMode;

    [ObservableProperty] private bool _isFormOpen;
    [ObservableProperty] private string _formTitle = string.Empty;
    [ObservableProperty] private string _formSubtitle = string.Empty;
    [ObservableProperty] private string _formLabel = string.Empty;
    [ObservableProperty] private string _formAmount = string.Empty;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(HasFormError))] private string? _formError;
    [ObservableProperty, NotifyPropertyChangedFor(nameof(IsNotSaving))] private bool _isSaving;

    protected RecordListViewModelBase(IDialogService dialogs, IClock clock)
    {
        _dialogs = dialogs;
        var now = clock.UtcNow.ToLocalTime();
        _monthIndex = now.Month - 1;
        _selectedYear = now.Year;
        Years = Enumerable.Range(now.Year - 5, 7).ToList();
        _ready = true;
    }

    public ObservableCollection<RecordItemViewModel> Items { get; } = new();

    public IReadOnlyList<string> MonthNames { get; } =
        CultureInfo.InvariantCulture.DateTimeFormat.MonthNames.Take(12).ToArray();

    public IReadOnlyList<int> Years { get; }

    public bool HasFormError => !string.IsNullOrEmpty(FormError);
    public bool IsNotSaving => !IsSaving;

    // Page-specific text and behaviour supplied by Income / Expenses.
    protected abstract IRecordService CurrentService { get; }
    public abstract string PageTitle { get; }
    public abstract string LabelCaption { get; }
    public abstract string TotalCaption { get; }
    public abstract string AddButtonText { get; }
    public abstract string EmptyMessage { get; }
    public abstract Color AccentColor { get; }
    public virtual bool HasModeSwitch => false;

    private Period SelectedPeriod => new(SelectedYear, MonthIndex + 1);
    private string PeriodText => $"{MonthNames[MonthIndex]} {SelectedYear}";

    partial void OnMonthIndexChanged(int value)
    {
        if (_ready && value >= 0) _ = LoadAsync();
    }

    partial void OnSelectedYearChanged(int value)
    {
        if (_ready && value > 0) _ = LoadAsync();
    }

    partial void OnIsExpectedModeChanged(bool value)
    {
        IsFormOpen = false;
        Items.Clear();
        OnPropertyChanged(string.Empty); // refresh every mode-dependent caption and colour
        _ = LoadAsync();
    }

    [RelayCommand] private void ShowActual() => IsExpectedMode = false;
    [RelayCommand] private void ShowExpected() => IsExpectedMode = true;

    [RelayCommand]
    public async Task LoadAsync()
    {
        var period = SelectedPeriod;
        IsBusy = true;
        ErrorMessage = null;
        try
        {
            var result = await CurrentService.GetByPeriodAsync(period);
            if (period != SelectedPeriod) return; // the user changed month/year while this was loading

            Items.Clear();
            if (result.IsFailure)
            {
                ErrorMessage = result.Error.Message;
            }
            else
            {
                foreach (var dto in result.Value!)
                    Items.Add(new RecordItemViewModel(dto, EditAsync, DeleteAsync));
            }
            UpdateSummary();
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private void OpenAdd()
    {
        _editingId = null;
        _formPeriod = SelectedPeriod; // the period shown on screen decides where the record goes
        FormTitle = AddButtonText;
        FormSubtitle = $"Saving to {PeriodText}";
        FormLabel = string.Empty;
        FormAmount = string.Empty;
        FormError = null;
        IsFormOpen = true;
    }

    private Task EditAsync(RecordItemViewModel item)
    {
        _editingId = item.Id;
        _formPeriod = SelectedPeriod;
        FormTitle = "Edit record";
        FormSubtitle = $"Stays in {PeriodText}";
        FormLabel = item.Label;
        FormAmount = MoneyFormatter.ToInput(item.Amount);
        FormError = null;
        IsFormOpen = true;
        return Task.CompletedTask;
    }

    [RelayCommand]
    private void CancelForm() => IsFormOpen = false;

    [RelayCommand]
    private async Task SaveAsync()
    {
        FormError = null;
        if (!MoneyFormatter.TryParse(FormAmount, out var amount))
        {
            FormError = string.IsNullOrWhiteSpace(FormAmount) ? "Amount is required." : "Enter a valid amount.";
            return;
        }

        IsSaving = true; // also guards against double taps
        try
        {
            var request = new SaveRecordRequest(FormLabel ?? string.Empty, amount, _formPeriod);
            Result result = _editingId is null
                ? await CurrentService.AddAsync(request)
                : await CurrentService.UpdateAsync(_editingId, request);

            if (result.IsFailure)
            {
                FormError = result.Error.Message;
                return;
            }

            IsFormOpen = false;
            await LoadAsync();
        }
        finally
        {
            IsSaving = false;
        }
    }

    private async Task DeleteAsync(RecordItemViewModel item)
    {
        var confirmed = await _dialogs.ConfirmAsync("Delete record",
            $"Delete \"{item.Label}\" ({item.AmountText})? This cannot be undone.", "Delete", "Cancel");
        if (!confirmed) return;

        var result = await CurrentService.DeleteAsync(item.Id);
        if (result.IsFailure)
        {
            await _dialogs.ShowAlertAsync("Could not delete", result.Error.Message, "OK");
            return;
        }
        await LoadAsync();
    }

    private void UpdateSummary()
    {
        TotalText = MoneyFormatter.Format(Items.Sum(i => i.Amount));
        CountText = Items.Count == 1 ? "1 record" : $"{Items.Count} records";
        IsEmpty = Items.Count == 0 && !HasError;
    }
}

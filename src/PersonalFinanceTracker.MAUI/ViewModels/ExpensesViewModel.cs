using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Models;
using PersonalFinanceTracker.MAUI.Helpers;

namespace PersonalFinanceTracker.MAUI.ViewModels;

/// <summary>Actual expenses and expected (budgeted) expenses share one page, switched by the Actual | Expected toggle.</summary>
public sealed class ExpensesViewModel : RecordListViewModelBase
{
    private readonly IExpenseService _actual;
    private readonly IExpectedExpenseService _expected;

    public ExpensesViewModel(IExpenseService actual, IExpectedExpenseService expected, IDialogService dialogs, IClock clock,
        IRecurringService recurring)
        : base(dialogs, clock, recurring)
    {
        _actual = actual;
        _expected = expected;
        Title = "Expenses";
    }

    protected override IRecordService CurrentService => IsExpectedMode ? _expected : _actual;
    protected override RecurringKind Kind => IsExpectedMode ? RecurringKind.ExpectedExpense : RecurringKind.Expense;
    public override bool HasModeSwitch => true;
    public override string PageTitle => "Expenses";
    public override string LabelCaption => "Expense Khat";
    public override string TotalCaption => IsExpectedMode ? "Expected Expenses" : "Total Expenses";
    public override string AddButtonText => IsExpectedMode ? "Add Expected Expense" : "Add Expense";
    public override string EmptyMessage => IsExpectedMode
        ? "No expected expenses set for this month yet."
        : "No expenses recorded for this month yet.";
    public override Color AccentColor => IsExpectedMode ? Color.FromArgb("#1D4ED8") : Color.FromArgb("#DC2626");

    // "Copy from <previous month>" only exists in Expected mode.
    public override bool HasExtraAction => IsExpectedMode;
    public override string ExtraActionText => IsExpectedMode ? $"Copy from {PreviousMonthName()}" : string.Empty;

    private string PreviousMonthName()
    {
        var index = MonthIndex == 0 ? 11 : MonthIndex - 1;
        return MonthNames[index];
    }

    protected override async Task OnExtraActionAsync()
    {
        var target = SelectedPeriod;
        Period source;
        try
        {
            source = target.Previous();
        }
        catch (ArgumentOutOfRangeException)
        {
            await Dialogs.ShowAlertAsync("Nothing to copy", "There is no earlier month available.", "OK");
            return;
        }

        var sourceText = $"{MonthNames[source.Month - 1]} {source.Year}";

        var count = await _expected.CountCopyableAsync(source, target);
        if (count.IsFailure)
        {
            await Dialogs.ShowAlertAsync("Could not copy", count.Error.Message, "OK");
            return;
        }

        if (count.Value == 0)
        {
            await Dialogs.ShowAlertAsync("Nothing to copy",
                $"{sourceText} has no expected expenses that are missing from {PeriodText}.", "OK");
            return;
        }

        var n = count.Value;
        var confirmed = await Dialogs.ConfirmAsync("Copy expected expenses",
            $"Copy {n} expected {(n == 1 ? "expense" : "expenses")} from {sourceText} to {PeriodText}? " +
            "Items that already exist in this month are skipped.", "Copy", "Cancel");
        if (!confirmed) return;

        IsBusy = true;
        var result = await _expected.CopyFromPeriodAsync(source, target);
        IsBusy = false;

        if (result.IsFailure)
        {
            await Dialogs.ShowAlertAsync("Could not copy", result.Error.Message, "OK");
            return;
        }

        await LoadAsync();
        await Dialogs.ShowAlertAsync("Done",
            $"Copied {result.Value} expected {(result.Value == 1 ? "expense" : "expenses")} to {PeriodText}.", "OK");
    }
}
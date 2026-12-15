using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.MAUI.Helpers;

namespace PersonalFinanceTracker.MAUI.ViewModels;

/// <summary>Actual expenses and expected (budgeted) expenses share one page, switched by the Actual | Expected toggle.</summary>
public sealed class ExpensesViewModel : RecordListViewModelBase
{
    private readonly IExpenseService _actual;
    private readonly IExpectedExpenseService _expected;

    public ExpensesViewModel(IExpenseService actual, IExpectedExpenseService expected, IDialogService dialogs, IClock clock)
        : base(dialogs, clock)
    {
        _actual = actual;
        _expected = expected;
        Title = "Expenses";
    }

    protected override IRecordService CurrentService => IsExpectedMode ? _expected : _actual;
    public override bool HasModeSwitch => true;
    public override string PageTitle => "Expenses";
    public override string LabelCaption => "Expense Khat";
    public override string TotalCaption => IsExpectedMode ? "Expected Expenses" : "Total Expenses";
    public override string AddButtonText => IsExpectedMode ? "Add Expected Expense" : "Add Expense";
    public override string EmptyMessage => IsExpectedMode
        ? "No expected expenses set for this month yet."
        : "No expenses recorded for this month yet.";
    public override Color AccentColor => IsExpectedMode ? Color.FromArgb("#1D4ED8") : Color.FromArgb("#DC2626");
}
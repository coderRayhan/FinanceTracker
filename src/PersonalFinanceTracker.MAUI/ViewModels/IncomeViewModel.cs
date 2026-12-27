using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Models;
using PersonalFinanceTracker.MAUI.Helpers;

namespace PersonalFinanceTracker.MAUI.ViewModels;

public sealed class IncomeViewModel : RecordListViewModelBase
{
    private readonly IIncomeService _service;

    public IncomeViewModel(IIncomeService service, IDialogService dialogs, IClock clock, IRecurringService recurring)
        : base(dialogs, clock, recurring)
    {
        _service = service;
        Title = "Income";
    }

    protected override IRecordService CurrentService => _service;
    protected override RecurringKind Kind => RecurringKind.Income;
    public override string PageTitle => "Income";
    public override string LabelCaption => "Source of Income";
    public override string TotalCaption => "Total Income";
    public override string AddButtonText => "Add Income";
    public override string EmptyMessage => "No income recorded for this month yet.";
    public override Color AccentColor => Color.FromArgb("#15803D");
}
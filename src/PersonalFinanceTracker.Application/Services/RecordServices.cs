using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Entities;
using PersonalFinanceTracker.Domain.Interfaces;
using PersonalFinanceTracker.Domain.Models;

namespace PersonalFinanceTracker.Application.Services;

public sealed class IncomeService : RecordServiceBase<IncomeRecord>, IIncomeService
{
    public IncomeService(IIncomeRepository repository, IClock clock, IDataChangeNotifier notifier)
        : base(repository, clock, notifier) { }

    protected override string LabelName => "Source of income";
    protected override string LabelOf(IncomeRecord r) => r.Source;
    protected override IncomeRecord Create(string label, decimal amount, Period period, DateTimeOffset now) =>
        IncomeRecord.Create(label, amount, period, now);
    protected override void Apply(IncomeRecord r, string label, decimal amount, DateTimeOffset now) =>
        r.Update(label, amount, now);
}

public sealed class ExpenseService : RecordServiceBase<ExpenseRecord>, IExpenseService
{
    public ExpenseService(IExpenseRepository repository, IClock clock, IDataChangeNotifier notifier)
        : base(repository, clock, notifier) { }

    protected override string LabelName => "Expense khat";
    protected override string LabelOf(ExpenseRecord r) => r.ExpenseKhat;
    protected override ExpenseRecord Create(string label, decimal amount, Period period, DateTimeOffset now) =>
        ExpenseRecord.Create(label, amount, period, now);
    protected override void Apply(ExpenseRecord r, string label, decimal amount, DateTimeOffset now) =>
        r.Update(label, amount, now);
}

public sealed class ExpectedExpenseService : RecordServiceBase<ExpectedExpenseRecord>, IExpectedExpenseService
{
    public ExpectedExpenseService(IExpectedExpenseRepository repository, IClock clock, IDataChangeNotifier notifier)
        : base(repository, clock, notifier) { }

    protected override string LabelName => "Expense khat";
    protected override string LabelOf(ExpectedExpenseRecord r) => r.ExpenseKhat;
    protected override ExpectedExpenseRecord Create(string label, decimal amount, Period period, DateTimeOffset now) =>
        ExpectedExpenseRecord.Create(label, amount, period, now);
    protected override void Apply(ExpectedExpenseRecord r, string label, decimal amount, DateTimeOffset now) =>
        r.Update(label, amount, now);
}

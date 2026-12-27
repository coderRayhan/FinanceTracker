using PersonalFinanceTracker.Application.Common;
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

    public async Task<Result<int>> CountCopyableAsync(Period source, Period target, CancellationToken ct = default)
    {
        try
        {
            var items = await GetCopyableAsync(source, target, ct);
            return Result.Success(items.Count);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Failure<int>(ErrorMapper.From(ex));
        }
    }

    public async Task<Result<int>> CopyFromPeriodAsync(Period source, Period target, CancellationToken ct = default)
    {
        try
        {
            var items = await GetCopyableAsync(source, target, ct);
            if (items.Count == 0) return Result.Success(0);

            // New records belong to the TARGET month. A millisecond offset keeps the original order.
            var now = _clock.UtcNow;
            var copies = items
                .Select((r, i) => ExpectedExpenseRecord.Create(r.ExpenseKhat, r.Amount, target, now.AddMilliseconds(i)))
                .ToList();

            // Concurrent writes: offline, they all wait out the write timeout together instead of one after another.
            await Task.WhenAll(copies.Select(c => _repository.AddAsync(c, ct)));
            _notifier.NotifyChanged();
            return Result.Success(copies.Count);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Failure<int>(ErrorMapper.From(ex));
        }
    }

    private async Task<List<ExpectedExpenseRecord>> GetCopyableAsync(Period source, Period target, CancellationToken ct)
    {
        if (source == target)
            throw new ArgumentException("Choose a different month to copy from.");

        var sourceItems = await _repository.GetByPeriodAsync(source, ct);
        var targetItems = await _repository.GetByPeriodAsync(target, ct);
        var existing = targetItems.Select(t => Key(t.ExpenseKhat)).ToHashSet();

        return sourceItems
            .Where(s => !existing.Contains(Key(s.ExpenseKhat)))
            .OrderBy(s => s.CreatedAt)
            .ToList();
    }

    private static string Key(string label) => label.Trim().ToLowerInvariant();
}
using PersonalFinanceTracker.Application.Common;
using PersonalFinanceTracker.Application.DTOs;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Entities;
using PersonalFinanceTracker.Domain.Interfaces;
using PersonalFinanceTracker.Domain.Models;

namespace PersonalFinanceTracker.Application.Services;

public sealed class RecurringService : IRecurringService
{
    private const int MaxCatchUpMonths = 60;

    private readonly IRecurringRepository _recurring;
    private readonly IIncomeRepository _income;
    private readonly IExpenseRepository _expenses;
    private readonly IExpectedExpenseRepository _expected;
    private readonly ICurrentUserProvider _user;
    private readonly IClock _clock;
    private readonly IDataChangeNotifier _notifier;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private (string? User, DateOnly Day) _lastRun;

    public RecurringService(IRecurringRepository recurring, IIncomeRepository income, IExpenseRepository expenses,
        IExpectedExpenseRepository expected, ICurrentUserProvider user, IClock clock, IDataChangeNotifier notifier)
    {
        _recurring = recurring;
        _income = income;
        _expenses = expenses;
        _expected = expected;
        _user = user;
        _clock = clock;
        _notifier = notifier;
    }

    public async Task<Result<IReadOnlyList<RecurringDto>>> GetAllAsync(CancellationToken ct = default)
    {
        try
        {
            var all = await _recurring.GetAllAsync(ct);
            IReadOnlyList<RecurringDto> dtos = all
                .OrderBy(t => t.Kind).ThenBy(t => t.Label)
                .Select(t => new RecurringDto(t.Id, t.Kind, t.Label, t.Amount, t.LastGenerated.Next()))
                .ToList();
            return Result.Success(dtos);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Failure<IReadOnlyList<RecurringDto>>(ErrorMapper.From(ex));
        }
    }

    public async Task<Result> CreateAsync(RecurringKind kind, string label, decimal amount, Period lastGenerated, CancellationToken ct = default)
    {
        var validation = RecordValidator.Validate("Name", label, amount);
        if (validation.IsFailure) return validation;

        try
        {
            var template = RecurringTemplate.Create(kind, label.Trim(), amount, lastGenerated, _clock.UtcNow);
            await _recurring.AddAsync(template, ct);

            // If the saved month is in the past, fill the gap up to the current month right away.
            var applied = await ApplyDueAsync(force: true, ct);
            return applied.IsFailure ? Result.Failure(applied.Error) : Result.Success();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Failure(ErrorMapper.From(ex));
        }
    }

    public async Task<Result> UpdateAmountAsync(string id, decimal amount, CancellationToken ct = default)
    {
        var validation = RecordValidator.Validate("Name", "x", amount);
        if (validation.IsFailure) return validation;

        try
        {
            var template = await _recurring.GetByIdAsync(id, ct);
            if (template is null) return Result.Failure(Error.NotFound("This recurring entry no longer exists."));
            template.UpdateAmount(amount, _clock.UtcNow);
            await _recurring.UpdateAsync(template, ct);
            return Result.Success();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Failure(ErrorMapper.From(ex));
        }
    }

    public async Task<Result> DeleteAsync(string id, CancellationToken ct = default)
    {
        try
        {
            await _recurring.DeleteAsync(id, ct);
            return Result.Success();
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Failure(ErrorMapper.From(ex));
        }
    }

    public async Task<Result<int>> ApplyDueAsync(bool force = false, CancellationToken ct = default)
    {
        try
        {
            var user = _user.UserId;
            if (user is null) return Result.Success(0);

            var local = _clock.UtcNow.ToLocalTime();
            var today = DateOnly.FromDateTime(local.DateTime);
            if (!force && _lastRun == (user, today)) return Result.Success(0);

            await _gate.WaitAsync(ct);
            try
            {
                if (!force && _lastRun == (user, today)) return Result.Success(0);

                var current = new Period(local.Year, local.Month);
                var templates = await _recurring.GetAllAsync(ct);
                var created = 0;
                foreach (var template in templates)
                    created += await GenerateAsync(template, current, ct);

                _lastRun = (user, today); // only after success, so a failed (offline) run is retried later
                if (created > 0) _notifier.NotifyChanged();
                return Result.Success(created);
            }
            finally
            {
                _gate.Release();
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Failure<int>(ErrorMapper.From(ex));
        }
    }

    private async Task<int> GenerateAsync(RecurringTemplate template, Period upTo, CancellationToken ct)
    {
        var now = _clock.UtcNow;
        var period = template.LastGenerated;
        if (upTo.TotalMonths - period.TotalMonths > MaxCatchUpMonths) // very old rule: only catch up a bounded window
        {
            period = upTo;
            for (var i = 0; i < MaxCatchUpMonths; i++) period = period.Previous();
        }

        var writes = new List<Task>();
        var count = 0;
        while (period.TotalMonths < upTo.TotalMonths)
        {
            period = period.Next();
            var id = $"rec-{template.Id}-{period.Year}{period.Month:00}"; // same rule + month always gives the same id
            if (await ExistsAsync(template.Kind, id, ct)) continue;
            writes.Add(AddAsync(template, id, period, now.AddMilliseconds(count), ct));
            count++;
        }

        await Task.WhenAll(writes);
        if (period != template.LastGenerated)
        {
            template.AdvanceTo(period, now);
            await _recurring.UpdateAsync(template, ct);
        }
        return count;
    }

    private async Task<bool> ExistsAsync(RecurringKind kind, string id, CancellationToken ct) => kind switch
    {
        RecurringKind.Income => await _income.GetByIdAsync(id, ct) is not null,
        RecurringKind.Expense => await _expenses.GetByIdAsync(id, ct) is not null,
        _ => await _expected.GetByIdAsync(id, ct) is not null
    };

    private Task AddAsync(RecurringTemplate t, string id, Period period, DateTimeOffset now, CancellationToken ct) => t.Kind switch
    {
        RecurringKind.Income => _income.AddAsync(IncomeRecord.CreateWithId(id, t.Label, t.Amount, period, now), ct),
        RecurringKind.Expense => _expenses.AddAsync(ExpenseRecord.CreateWithId(id, t.Label, t.Amount, period, now), ct),
        _ => _expected.AddAsync(ExpectedExpenseRecord.CreateWithId(id, t.Label, t.Amount, period, now), ct)
    };
}

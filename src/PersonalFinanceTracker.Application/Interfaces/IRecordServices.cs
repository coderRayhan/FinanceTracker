using PersonalFinanceTracker.Application.Common;
using PersonalFinanceTracker.Application.DTOs;
using PersonalFinanceTracker.Domain.Models;

namespace PersonalFinanceTracker.Application.Interfaces;

public interface IRecordService
{
    Task<Result<IReadOnlyList<RecordDto>>> GetByPeriodAsync(Period period, CancellationToken ct = default);
    Task<Result<RecordDto>> AddAsync(SaveRecordRequest request, CancellationToken ct = default);
    Task<Result<RecordDto>> UpdateAsync(string id, SaveRecordRequest request, CancellationToken ct = default);
    Task<Result> DeleteAsync(string id, CancellationToken ct = default);
}

public interface IIncomeService : IRecordService { }
public interface IExpenseService : IRecordService { }
public interface IExpectedExpenseService : IRecordService
{
    /// <summary>How many expected expenses of <paramref name="source"/> are not yet present (by name) in <paramref name="target"/>.</summary>
    Task<Result<int>> CountCopyableAsync(Period source, Period target, CancellationToken ct = default);

    /// <summary>Copies the source month's expected expenses into the target month, skipping names that already exist there. Returns how many were added.</summary>
    Task<Result<int>> CopyFromPeriodAsync(Period source, Period target, CancellationToken ct = default);
}

public interface IDashboardService
{
    /// <summary>Totals for the selected month, the whole year, expected expenses and the 12-month chart.
    /// Year data is cached, so changing the month costs no Firestore reads; <paramref name="forceRefresh"/> bypasses the cache.</summary>
    Task<Result<DashboardDto>> GetAsync(Period selected, bool forceRefresh = false, CancellationToken ct = default);
}

/// <summary>Raised after any add/edit/delete so open screens and the dashboard can refresh.</summary>
public interface IDataChangeNotifier
{
    event EventHandler? DataChanged;
    void NotifyChanged();
}
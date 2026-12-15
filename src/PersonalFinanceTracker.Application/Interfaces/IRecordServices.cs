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
public interface IExpectedExpenseService : IRecordService { }

public interface IDashboardService
{
    Task<Result<DashboardDto>> GetAsync(Period selected, CancellationToken ct = default);
}

/// <summary>Raised after any add/edit/delete so open screens and the dashboard can refresh.</summary>
public interface IDataChangeNotifier
{
    event EventHandler? DataChanged;
    void NotifyChanged();
}

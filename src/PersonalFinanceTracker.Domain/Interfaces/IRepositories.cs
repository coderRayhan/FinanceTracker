using PersonalFinanceTracker.Domain.Entities;
using PersonalFinanceTracker.Domain.Models;

namespace PersonalFinanceTracker.Domain.Interfaces;

/// <summary>Persistence for one kind of dated record, scoped to the signed-in user.</summary>
public interface IPeriodRecordRepository<T> where T : FinancialRecord
{
    Task<IReadOnlyList<T>> GetByPeriodAsync(Period period, CancellationToken ct = default);

    /// <summary>All records of a year in ONE query; callers group by month in memory.</summary>
    Task<IReadOnlyList<T>> GetByYearAsync(int year, CancellationToken ct = default);

    Task<T?> GetByIdAsync(string id, CancellationToken ct = default);
    Task AddAsync(T record, CancellationToken ct = default);
    Task UpdateAsync(T record, CancellationToken ct = default);
    Task DeleteAsync(string id, CancellationToken ct = default);
}

public interface IIncomeRepository : IPeriodRecordRepository<IncomeRecord> { }
public interface IExpenseRepository : IPeriodRecordRepository<ExpenseRecord> { }
public interface IExpectedExpenseRepository : IPeriodRecordRepository<ExpectedExpenseRecord> { }

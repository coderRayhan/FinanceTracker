using PersonalFinanceTracker.Application.Common;
using PersonalFinanceTracker.Application.DTOs;
using PersonalFinanceTracker.Application.Interfaces;
using PersonalFinanceTracker.Domain.Entities;
using PersonalFinanceTracker.Domain.Interfaces;
using PersonalFinanceTracker.Domain.Models;

namespace PersonalFinanceTracker.Application.Services;

/// <summary>
/// Builds every dashboard number from three yearly queries (income, expenses, expected expenses).
/// The year is cached, so switching months is free; any add/edit/delete or sign-in change clears the cache.
/// </summary>
public sealed class DashboardService : IDashboardService
{
    private sealed record YearData(
        int Year,
        IReadOnlyList<IncomeRecord> Income,
        IReadOnlyList<ExpenseRecord> Expenses,
        IReadOnlyList<ExpectedExpenseRecord> Expected);

    private readonly IIncomeRepository _income;
    private readonly IExpenseRepository _expenses;
    private readonly IExpectedExpenseRepository _expected;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private YearData? _cache;

    public DashboardService(IIncomeRepository income, IExpenseRepository expenses, IExpectedExpenseRepository expected,
        IDataChangeNotifier notifier, IAuthService auth)
    {
        _income = income;
        _expenses = expenses;
        _expected = expected;
        notifier.DataChanged += (_, _) => Volatile.Write(ref _cache, null);
        auth.AuthStateChanged += (_, _) => Volatile.Write(ref _cache, null);
    }

    public async Task<Result<DashboardDto>> GetAsync(Period selected, bool forceRefresh = false, CancellationToken ct = default)
    {
        try
        {
            var data = await GetYearDataAsync(selected.Year, forceRefresh, ct);

            decimal Sum<T>(IEnumerable<T> items, Func<T, int> month, Func<T, decimal> amount, int? onlyMonth = null) =>
                items.Where(i => onlyMonth is null || month(i) == onlyMonth).Sum(amount);

            var monthlyIncome = Sum(data.Income, r => r.Period.Month, r => r.Amount, selected.Month);
            var monthlyExpenses = Sum(data.Expenses, r => r.Period.Month, r => r.Amount, selected.Month);
            var expectedMonthly = Sum(data.Expected, r => r.Period.Month, r => r.Amount, selected.Month);
            var yearlyIncome = data.Income.Sum(r => r.Amount);
            var yearlyExpenses = data.Expenses.Sum(r => r.Amount);

            // Always 12 points; months without records are zero.
            var chart = Enumerable.Range(1, 12)
                .Select(m => new MonthlyChartPointDto(
                    m,
                    Sum(data.Income, r => r.Period.Month, r => r.Amount, m),
                    Sum(data.Expenses, r => r.Period.Month, r => r.Amount, m)))
                .ToList();

            // Expected vs actual per category for the selected month (names matched ignoring case and spacing).
            static string Key(string s) => s.Trim().ToLowerInvariant();
            var expectedByKey = data.Expected.Where(r => r.Period.Month == selected.Month)
                .GroupBy(r => Key(r.ExpenseKhat))
                .ToDictionary(g => g.Key, g => (Label: g.First().ExpenseKhat, Amount: g.Sum(r => r.Amount)));
            var actualByKey = data.Expenses.Where(r => r.Period.Month == selected.Month)
                .GroupBy(r => Key(r.ExpenseKhat))
                .ToDictionary(g => g.Key, g => g.Sum(r => r.Amount));
            var categories = expectedByKey
                .Select(kv => new CategoryBudgetDto(kv.Value.Label, kv.Value.Amount, actualByKey.GetValueOrDefault(kv.Key)))
                .OrderByDescending(c => c.OverBy)
                .ToList();

            var breakdown = ExpenseBreakdownBuilder.Build(
                data.Expenses.Where(r => r.Period.Month == selected.Month).Select(r => (r.ExpenseKhat, r.Amount)));

            return Result.Success(new DashboardDto(
                selected,
                monthlyIncome, monthlyExpenses, monthlyIncome - monthlyExpenses,
                expectedMonthly,
                yearlyIncome, yearlyExpenses, yearlyIncome - yearlyExpenses,
                chart, categories, breakdown));
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            return Result.Failure<DashboardDto>(ErrorMapper.From(ex));
        }
    }

    private async Task<YearData> GetYearDataAsync(int year, bool force, CancellationToken ct)
    {
        var cached = Volatile.Read(ref _cache);
        if (!force && cached?.Year == year) return cached;

        await _gate.WaitAsync(ct);
        try
        {
            cached = Volatile.Read(ref _cache);
            if (!force && cached?.Year == year) return cached;

            var income = _income.GetByYearAsync(year, ct);
            var expenses = _expenses.GetByYearAsync(year, ct);
            var expected = _expected.GetByYearAsync(year, ct);
            await Task.WhenAll(income, expenses, expected);

            var data = new YearData(year, income.Result, expenses.Result, expected.Result);
            Volatile.Write(ref _cache, data);
            return data;
        }
        finally
        {
            _gate.Release();
        }
    }
}
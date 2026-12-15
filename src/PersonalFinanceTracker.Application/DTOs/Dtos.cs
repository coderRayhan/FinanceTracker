using PersonalFinanceTracker.Domain.Models;

namespace PersonalFinanceTracker.Application.DTOs;

/// <summary>One row in the Income, Expenses or Expected list. Label = source / expense khat.</summary>
public sealed record RecordDto(string Id, string Label, decimal Amount, Period Period);

/// <summary>For updates the Period is ignored: an edit never moves a record to another month.</summary>
public sealed record SaveRecordRequest(string Label, decimal Amount, Period Period);

public sealed record MonthlyChartPointDto(int Month, decimal Income, decimal Expenses);

public sealed record DashboardDto(
    Period Period,
    decimal MonthlyIncome,
    decimal MonthlyExpenses,
    decimal MonthlyNet,
    decimal ExpectedMonthlyExpenses,
    decimal YearlyIncome,
    decimal YearlyExpenses,
    decimal YearlyNet,
    IReadOnlyList<MonthlyChartPointDto> Chart);

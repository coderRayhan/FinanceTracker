namespace PersonalFinanceTracker.Domain.Models;

public sealed record MonthlyTotals(int Month, decimal Income, decimal Expenses)
{
    public decimal Net => Income - Expenses;
}

public sealed record PeriodSummary(decimal Income, decimal Expenses)
{
    public decimal Net => Income - Expenses;
    public bool IsPositive => Net >= 0m;
}

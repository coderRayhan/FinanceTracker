using PersonalFinanceTracker.Application.DTOs;

namespace PersonalFinanceTracker.Application.Common;

public enum BudgetAlertLevel
{
    None,
    Warning,
    Over
}

/// <param name="Ratio">Actual / expected for the whole month (0 when nothing is expected).</param>
/// <param name="Remaining">Expected minus actual, never below zero.</param>
/// <param name="OverBy">Actual minus expected, never below zero.</param>
/// <param name="OverCategories">Categories above their own expected amount, worst first (at most three).</param>
/// <param name="CategoryOnly">True when the month total is fine but at least one category is over.</param>
public sealed record BudgetAlert(
    BudgetAlertLevel Level,
    decimal Ratio,
    decimal Remaining,
    decimal OverBy,
    IReadOnlyList<CategoryBudgetDto> OverCategories,
    bool CategoryOnly);

/// <summary>Pure rules for the dashboard's over-budget banner.</summary>
public static class BudgetAlertEvaluator
{
    /// <summary>Warn once this share of the expected total has been spent.</summary>
    public const decimal WarningRatio = 0.90m;

    public static BudgetAlert Evaluate(decimal expectedTotal, decimal actualTotal, IReadOnlyList<CategoryBudgetDto>? categories = null)
    {
        var over = (categories ?? Array.Empty<CategoryBudgetDto>())
            .Where(c => c.Expected > 0 && c.Actual > c.Expected)
            .OrderByDescending(c => c.Actual - c.Expected)
            .Take(3)
            .ToList();

        // Nothing planned for this month means nothing to compare against.
        if (expectedTotal <= 0)
            return new BudgetAlert(BudgetAlertLevel.None, 0m, 0m, 0m, over, false);

        var ratio = actualTotal / expectedTotal;
        var remaining = Math.Max(0m, expectedTotal - actualTotal);
        var overBy = Math.Max(0m, actualTotal - expectedTotal);

        if (actualTotal > expectedTotal)
            return new BudgetAlert(BudgetAlertLevel.Over, ratio, remaining, overBy, over, false);
        if (ratio >= WarningRatio)
            return new BudgetAlert(BudgetAlertLevel.Warning, ratio, remaining, overBy, over, false);
        if (over.Count > 0)
            return new BudgetAlert(BudgetAlertLevel.Warning, ratio, remaining, overBy, over, true);
        return new BudgetAlert(BudgetAlertLevel.None, ratio, remaining, overBy, over, false);
    }
}

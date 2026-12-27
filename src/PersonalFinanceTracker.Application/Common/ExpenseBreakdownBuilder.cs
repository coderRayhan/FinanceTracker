using PersonalFinanceTracker.Application.DTOs;

namespace PersonalFinanceTracker.Application.Common;

/// <summary>Groups a month's expenses by category for the donut chart; a long tail is folded into "Other".</summary>
public static class ExpenseBreakdownBuilder
{
    public const int MaxSlices = 6;
    public const string OtherLabel = "Other";

    public static IReadOnlyList<BreakdownSliceDto> Build(IEnumerable<(string Label, decimal Amount)> expenses)
    {
        // Names are matched ignoring case and spacing, so "grocery " and "Grocery" are one slice.
        var groups = expenses
            .Where(e => e.Amount > 0 && !string.IsNullOrWhiteSpace(e.Label))
            .GroupBy(e => e.Label.Trim().ToLowerInvariant())
            .Select(g => new BreakdownSliceDto(g.First().Label.Trim(), g.Sum(e => e.Amount)))
            .OrderByDescending(s => s.Amount)
            .ThenBy(s => s.Label, StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (groups.Count <= MaxSlices) return groups;

        var top = groups.Take(MaxSlices - 1).ToList();
        top.Add(new BreakdownSliceDto(OtherLabel, groups.Skip(MaxSlices - 1).Sum(s => s.Amount)));
        return top;
    }
}

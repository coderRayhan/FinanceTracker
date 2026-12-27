namespace PersonalFinanceTracker.Domain.Models;

/// <summary>
/// A calendar month in a calendar year. Month and year always travel together so a record
/// can never be filed under "this month" while another period is selected.
/// </summary>
public readonly record struct Period
{
    public const int MinYear = 2000;
    public const int MaxYear = 2100;

    public int Year { get; }
    public int Month { get; }

    public Period(int year, int month)
    {
        if (year is < MinYear or > MaxYear) throw new ArgumentOutOfRangeException(nameof(year), year, "Year is out of range.");
        if (month is < 1 or > 12) throw new ArgumentOutOfRangeException(nameof(month), month, "Month must be 1-12.");
        Year = year;
        Month = month;
    }

    public static Period From(DateTimeOffset date) => new(date.Year, date.Month);

    /// <summary>First instant of the period, in UTC.</summary>
    public DateTimeOffset StartUtc => new(Year, Month, 1, 0, 0, 0, TimeSpan.Zero);

    /// <summary>Returns <paramref name="now"/> if it falls inside this period, otherwise the period start.</summary>
    public DateTimeOffset ClampToPeriod(DateTimeOffset now) =>
        From(now.ToUniversalTime()) == this ? now.ToUniversalTime() : StartUtc;

    /// <summary>Months since year 0; handy for comparing and counting between periods.</summary>
    public int TotalMonths => Year * 12 + Month;

    /// <summary>The month after this one (December wraps to January of the next year).</summary>
    public Period Next() => Month == 12 ? new Period(Year + 1, 1) : new Period(Year, Month + 1);

    /// <summary>The month before this one (January wraps to December of the previous year).</summary>
    public Period Previous() => Month == 1 ? new Period(Year - 1, 12) : new Period(Year, Month - 1);

    public override string ToString() => $"{Year:D4}-{Month:D2}";
}
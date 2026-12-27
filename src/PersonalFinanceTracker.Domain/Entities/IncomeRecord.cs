using PersonalFinanceTracker.Domain.Models;

namespace PersonalFinanceTracker.Domain.Entities;

public sealed class IncomeRecord : FinancialRecord
{
    /// <summary>Rehydrates an existing record (used by repositories).</summary>
    public IncomeRecord(string id, string source, decimal amount, Period period,
        DateTimeOffset transactionDate, DateTimeOffset createdAt, DateTimeOffset updatedAt)
        : base(id, amount, period, transactionDate, createdAt, updatedAt)
    {
        Source = RequireLabel(source, nameof(source));
    }

    public string Source { get; private set; }

    /// <summary>Creates a new record in exactly the given period.</summary>
    public static IncomeRecord Create(string source, decimal amount, Period period, DateTimeOffset now) =>
        new(Guid.NewGuid().ToString("N"), source, amount, period, period.ClampToPeriod(now), now, now);

    /// <summary>Creates a record with a known id (used for generated recurring entries so they can never be created twice).</summary>
    public static IncomeRecord CreateWithId(string id, string source, decimal amount, Period period, DateTimeOffset now) =>
        new(id, source, amount, period, period.ClampToPeriod(now), now, now);

    /// <summary>Edits label and amount. The period is preserved.</summary>
    public void Update(string source, decimal amount, DateTimeOffset now)
    {
        var label = RequireLabel(source, nameof(source));
        ApplyAmount(amount, now);
        Source = label;
    }
}
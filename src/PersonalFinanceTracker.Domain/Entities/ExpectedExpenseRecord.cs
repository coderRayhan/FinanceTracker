using PersonalFinanceTracker.Domain.Models;

namespace PersonalFinanceTracker.Domain.Entities;

public sealed class ExpectedExpenseRecord : FinancialRecord
{
    /// <summary>Rehydrates an existing record (used by repositories).</summary>
    public ExpectedExpenseRecord(string id, string expenseKhat, decimal amount, Period period,
        DateTimeOffset transactionDate, DateTimeOffset createdAt, DateTimeOffset updatedAt)
        : base(id, amount, period, transactionDate, createdAt, updatedAt)
    {
        ExpenseKhat = RequireLabel(expenseKhat, nameof(expenseKhat));
    }

    public string ExpenseKhat { get; private set; }

    /// <summary>Creates a new record in exactly the given period.</summary>
    public static ExpectedExpenseRecord Create(string expenseKhat, decimal amount, Period period, DateTimeOffset now) =>
        new(Guid.NewGuid().ToString("N"), expenseKhat, amount, period, period.ClampToPeriod(now), now, now);

    /// <summary>Creates a record with a known id (used for generated recurring entries so they can never be created twice).</summary>
    public static ExpectedExpenseRecord CreateWithId(string id, string expenseKhat, decimal amount, Period period, DateTimeOffset now) =>
        new(id, expenseKhat, amount, period, period.ClampToPeriod(now), now, now);

    /// <summary>Edits label and amount. The period is preserved.</summary>
    public void Update(string expenseKhat, decimal amount, DateTimeOffset now)
    {
        var label = RequireLabel(expenseKhat, nameof(expenseKhat));
        ApplyAmount(amount, now);
        ExpenseKhat = label;
    }
}
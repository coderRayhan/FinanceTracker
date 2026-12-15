using PersonalFinanceTracker.Domain.Models;

namespace PersonalFinanceTracker.Domain.Entities;

/// <summary>
/// Base for every dated money record. <see cref="Period"/> is get-only: editing a record can change
/// its label and amount but never silently moves it to another month.
/// </summary>
public abstract class FinancialRecord
{
    protected FinancialRecord(string id, decimal amount, Period period,
        DateTimeOffset transactionDate, DateTimeOffset createdAt, DateTimeOffset updatedAt)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Id is required.", nameof(id));
        Money.EnsureValid(amount);
        Id = id;
        Amount = Money.Normalize(amount);
        Period = period;
        TransactionDate = transactionDate;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public string Id { get; }
    public decimal Amount { get; private set; }
    public Period Period { get; }
    public DateTimeOffset TransactionDate { get; }
    public DateTimeOffset CreatedAt { get; }
    public DateTimeOffset UpdatedAt { get; private set; }

    protected void ApplyAmount(decimal amount, DateTimeOffset now)
    {
        Money.EnsureValid(amount);
        Amount = Money.Normalize(amount);
        UpdatedAt = now;
    }

    protected static string RequireLabel(string? value, string name)
    {
        var trimmed = value?.Trim();
        if (string.IsNullOrEmpty(trimmed)) throw new ArgumentException($"{name} is required.", name);
        if (trimmed.Length > 100) throw new ArgumentException($"{name} is too long (max 100).", name);
        return trimmed;
    }
}

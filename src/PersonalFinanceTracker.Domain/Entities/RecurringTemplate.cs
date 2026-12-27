using PersonalFinanceTracker.Domain.Models;

namespace PersonalFinanceTracker.Domain.Entities;

/// <summary>
/// "Repeat every month" rule. <see cref="LastGenerated"/> is the last month an entry exists for;
/// the app creates entries for the months after it. Moving it forward is what stops a deleted entry from coming back.
/// </summary>
public sealed class RecurringTemplate
{
    public RecurringTemplate(string id, RecurringKind kind, string label, decimal amount,
        Period lastGenerated, DateTimeOffset createdAt, DateTimeOffset updatedAt)
    {
        if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Id is required.", nameof(id));
        var trimmed = label?.Trim();
        if (string.IsNullOrEmpty(trimmed)) throw new ArgumentException("Name is required.", nameof(label));
        if (trimmed.Length > 100) throw new ArgumentException("Name is too long (max 100).", nameof(label));
        Money.EnsureValid(amount);

        Id = id;
        Kind = kind;
        Label = trimmed;
        Amount = Money.Normalize(amount);
        LastGenerated = lastGenerated;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public string Id { get; }
    public RecurringKind Kind { get; }
    public string Label { get; }
    public decimal Amount { get; private set; }
    public Period LastGenerated { get; private set; }
    public DateTimeOffset CreatedAt { get; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public static RecurringTemplate Create(RecurringKind kind, string label, decimal amount, Period lastGenerated, DateTimeOffset now) =>
        new(Guid.NewGuid().ToString("N"), kind, label, amount, lastGenerated, now, now);

    /// <summary>Changes the amount used for months generated from now on. Existing entries are not touched.</summary>
    public void UpdateAmount(decimal amount, DateTimeOffset now)
    {
        Money.EnsureValid(amount);
        Amount = Money.Normalize(amount);
        UpdatedAt = now;
    }

    public void AdvanceTo(Period period, DateTimeOffset now)
    {
        LastGenerated = period;
        UpdatedAt = now;
    }
}

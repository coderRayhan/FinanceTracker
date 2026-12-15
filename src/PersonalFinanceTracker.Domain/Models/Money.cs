namespace PersonalFinanceTracker.Domain.Models;

/// <summary>Decimal-safe money helpers. Storage uses integer minor units (amount x 100).</summary>
public static class Money
{
    public const decimal MaxAmount = 999_999_999_999m;

    public static long ToMinorUnits(decimal amount) =>
        checked((long)Math.Round(amount * 100m, 0, MidpointRounding.AwayFromZero));

    public static decimal FromMinorUnits(long minor) => minor / 100m;

    public static decimal Normalize(decimal amount) => Math.Round(amount, 2, MidpointRounding.AwayFromZero);

    public static void EnsureValid(decimal amount)
    {
        if (amount <= 0m) throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be greater than zero.");
        if (amount > MaxAmount) throw new ArgumentOutOfRangeException(nameof(amount), "Amount is too large.");
    }
}

using System.Globalization;

namespace PersonalFinanceTracker.MAUI.Helpers;

public static class MoneyFormatter
{
    public const string Symbol = "৳";

    public static string Format(decimal amount) =>
        Symbol + amount.ToString("#,##0.##", CultureInfo.InvariantCulture);

    /// <summary>Plain editable text for the amount field (no symbol, no thousands separators).</summary>
    public static string ToInput(decimal amount) => amount.ToString("0.##", CultureInfo.InvariantCulture);

    public static bool TryParse(string? text, out decimal value)
    {
        value = 0m;
        var cleaned = text?.Replace(Symbol, string.Empty).Replace(",", string.Empty).Trim();
        if (string.IsNullOrEmpty(cleaned)) return false;
        return decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.InvariantCulture, out value)
            || decimal.TryParse(cleaned, NumberStyles.Number, CultureInfo.CurrentCulture, out value);
    }
}
